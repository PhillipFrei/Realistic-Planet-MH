#!/usr/bin/env python3
"""0.2.12 AP11: package the audited main 1.7 assembly; only explicit payloads."""
import argparse, hashlib, pathlib, re, stat, tempfile, zipfile
import xml.etree.ElementTree as ET

ROOT = pathlib.Path(__file__).resolve().parents[2]
MAIN = 'RealisticPlanetMH'
REF = 'MHVanillaReference'
IDS = {MAIN: 'mh.realisticplanetmh', REF: 'mh.realisticplanetmh.reference'}
NAMES = {MAIN: 'RealisticPlanetMH-0.2.12-experimental-RW1.7.zip', REF: 'MHVanillaReference-0.2.3-RW1.7.zip'}
FOLDERS = b'<loadFolders><v1.7><li>/</li><li>1.7</li></v1.7></loadFolders>\n'
KEYED = 'Languages/English/Keyed/RP2WorldCreation.xml'

def require(ok, message):
    if not ok:
        raise ValueError(message)

def pinned(path, sha):
    data = (ROOT / path).read_bytes()
    require(hashlib.sha1(f'blob {len(data)}\0'.encode() + data).hexdigest() == sha, 'Unexpected source: ' + path)
    return data

def about(kind):
    other = REF if kind == MAIN else MAIN
    root = ET.Element('ModMetaData')
    def add(parent, key, value):
        ET.SubElement(parent, key).text = value
    add(root, 'name', 'Realistic Planet MH 0.2.12 (Vanilla+ experimental)' if kind == MAIN else 'MH Vanilla Reference 0.2.3 (test only)')
    add(root, 'author', 'Realistic Planet MH contributors; RP2 UI by Kothliim' if kind == MAIN else 'Realistic Planet MH contributors')
    add(root, 'packageId', IDS[kind])
    add(ET.SubElement(root, 'supportedVersions'), 'li', '1.7')
    add(root, 'description', 'Experimental AP11 build: quiet legacy profile loading, RP2-derived world menu, native world generation, grid 5-11 and coverage 5-100%, native and legacy RP2 profiles, original five sea-level settings. All sizes require in-game acceptance; start with grid 7. Height scales all positive elevations. Ancient roads also scale site counts. Mountain frequency, rivers and both road densities active. Axial tilt changes annual temperatures during generation only. Native day length and seasonal swings retained. Optional cave systems for the verified Geological Landforms 1.8.1 build. Other RP2-only settings inactive. Sea-level calibration and ARM64 in-game acceptance pending. New disposable worlds only. Replace the old mod folder completely; never combine with RP2 or the reference instrument. RP2-derived UI: Kothliim, CC BY-NC-SA 4.0.' if kind == MAIN else 'Read-only GenerateWorld observation instrument. No grid, terrain, biome or climate changes. Schema-1 observation compatible with the 0.2.2 reference. Enable instead of MH and RP2 for a controlled native reference run. Test only.')
    dependency = ET.SubElement(ET.SubElement(root, 'modDependencies'), 'li')
    add(dependency, 'packageId', 'brrainz.harmony')
    add(dependency, 'displayName', 'Harmony')
    add(dependency, 'steamWorkshopUrl', 'steam://url/CommunityFilePage/2009463077')
    after = ET.SubElement(root, 'loadAfter')
    for id in ('brrainz.harmony', 'm00nl1ght.GeologicalLandforms', 'NehsModsForDev.bordersoftherim'):
        add(after, 'li', id)
    conflicts = ET.SubElement(root, 'incompatibleWith')
    for id in (IDS[other], 'koth.realisticplanets2', 'Oblitus.MyLittlePlanet', 'aspctt.planetsmith'):
        add(conflicts, 'li', id)
    ET.indent(root)
    return ET.tostring(root, encoding='utf-8', xml_declaration=True) + b'\n'

def payload(kind, dll, prepared):
    require(kind in IDS and dll.name == kind + '.dll', 'Wrong assembly filename')
    require(dll.is_file() and not dll.is_symlink(), 'Unsafe DLL')
    binary = dll.read_bytes()
    require(binary.startswith(b'MZ') and len(binary) > 1024, 'Not a managed PE candidate; separate IL audit required')
    mit = pinned('LICENSE', '3040ccdf1cf5ce4be8517e112c22953ac9664315')
    license_rp = pinned('upstream/RP2/LICENSE.md', '8d585c1b28bfad21daca660fa7934877e1051f50')
    license_notice = b'AP11, MH 0.2.12 experimental (reference instrument unchanged). RP2-derived UI/translation adapted from Kothliim, original 4c070862e59fb4fef1393c183a2d808ea08f1def, https://github.com/Koth-87/RP2-Public ; distributed CC BY-NC-SA 4.0. MH contributors MIT notice retained.\n\n'
    data = {'About/About.xml': about(kind), 'loadFolders.xml': FOLDERS, 'LICENSE.md': license_notice + license_rp + b'\n\n' + mit, '1.7/Assemblies/' + kind + '.dll': binary}
    if kind == MAIN:
        translation = pinned('RealisticPlanetMH/' + KEYED, '0001015015bb39ec1df030b6b192dd550f447c80')
        sea_translation = pinned('vanilla-plus/sea-level/SeaLevel.xml', '7165377e3fdabb09529a462f62ffac2107beec5b')
        trees = [ET.fromstring(x) for x in (translation, sea_translation)]
        keys = [x.tag for tree in trees for x in tree]
        require(all(tree.tag == 'LanguageData' for tree in trees) and len(keys) == len(set(keys)) and all(x.tag.startswith('MH.RP2.') and len(x) == 0 for tree in trees for x in tree), 'Invalid or duplicate translation')
        required = set(re.findall(r'"(MH\.RP2\.[A-Za-z0-9_]+)"', '\n'.join(p.read_text() for p in prepared.glob('*.cs'))))
        require(len(required) == 68 and required <= set(keys), 'Missing translation keys')
        trees[0].find('MH.RP2.MountainHeightTip').text = 'Scales all positive terrain elevations. Water stays unchanged.'
        data[KEYED] = ET.tostring(trees[0],encoding='utf-8',xml_declaration=True)
        data["Languages/English/Keyed/SeaLevel.xml"] = sea_translation
    return {kind + '/' + p: b for p, b in data.items()}

def verify(path, expected):
    with zipfile.ZipFile(path) as z:
        names = z.namelist()
        require(len(names) == len(expected) and set(names) == set(expected), 'Unexpected or duplicate ZIP member')
        require(not any(stat.S_ISLNK(i.external_attr >> 16) for i in z.infolist()), 'ZIP symlink forbidden')
        require(z.testzip() is None, 'ZIP CRC failure')
        require(all(z.read(name) == data for name, data in expected.items()), 'ZIP payload mismatch')

def write_zip(out, kind, expected):
    path = out / NAMES[kind]
    require(not path.exists(), 'Refusing to overwrite ' + str(path))
    with zipfile.ZipFile(path, 'x', compression=zipfile.ZIP_DEFLATED, compresslevel=9) as z:
        for name, data in sorted(expected.items()):
            info = zipfile.ZipInfo(name, (2026, 12, 17, 0, 0, 0))
            info.compress_type = zipfile.ZIP_DEFLATED
            info.external_attr = (stat.S_IFREG | 0o644) << 16
            z.writestr(info, data)
    verify(path, expected)
    print('PASS', path.name, len(expected), 'files', hashlib.sha256(path.read_bytes()).hexdigest())
    return path

def test_negative(expected):
    with tempfile.TemporaryDirectory() as d:
        p = pathlib.Path(d) / 'bad.zip'
        for extra in ('RealisticPlanetMH/1.7/Assemblies/RealisticPlanets2.dll', 'RealisticPlanetMH/1.7/Assemblies/MapModeFramework.dll', 'RealisticPlanetMH/1.7/Defs/BiomeDefs/RP_Steppe.xml', '../outside'):
            with zipfile.ZipFile(p, 'w') as z:
                for name, data in expected.items(): z.writestr(name, data)
                z.writestr(extra, b'forbidden')
            try: verify(p, expected)
            except ValueError: pass
            else: raise ValueError('Accepted forbidden extra ' + extra)
        print('PASS 4 negative ZIP payload checks')

if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('main', type=pathlib.Path)
    p.add_argument('prepared', type=pathlib.Path)
    p.add_argument('output', type=pathlib.Path)
    args = p.parse_args()
    require(not args.output.exists(), 'Use a fresh output directory outside source tree')
    require(not args.output.resolve().is_relative_to(ROOT.resolve()), 'Do not write inside repository or reference directories')
    main = payload(MAIN, args.main, args.prepared)
    test_negative(main)
    args.output.mkdir(parents=True)
    write_zip(args.output, MAIN, main)
