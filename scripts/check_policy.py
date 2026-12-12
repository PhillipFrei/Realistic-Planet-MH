"""Public CI checks: no game references needed, no proprietary binaries permitted."""
from pathlib import Path
import subprocess
import xml.etree.ElementTree as ET
root = Path(__file__).resolve().parents[1]
tracked = subprocess.check_output(['git', 'ls-files'], cwd=root, text=True).splitlines()
assert not any(Path(p).suffix.lower() in {'.dll', '.exe', '.pdb', '.zip'} for p in tracked), 'Binary in source repository'
about = ET.parse(root/'RealisticPlanetMH/About/About.xml').getroot()
assert about.findtext('packageId') == 'mh.realisticplanetmh'
assert [x.text for x in about.findall('supportedVersions/li')] == ['1.7']
assert not list((root/'RealisticPlanetMH').glob('**/Patches/*.xml')), 'Unexpected XML patch'
allowed = {'PlanetMod.cs','GenerationContext.cs','PlanetRules.cs','WorldPatches.cs','SettlementPatch.cs'}
assert {p.name for p in (root/'Source').glob('*.cs')} == allowed, 'Review new patch/source files explicitly'
# RP2-derived code remains quarantined, with required notices for every source file.
rp2 = root/'third_party/RP2.Portable'
assert (rp2/'LICENSE.md').exists() and (rp2/'NOTICE.md').exists(), 'RP2 license/notice missing'
assert 'Creative Commons Attribution-NonCommercial-ShareAlike 4.0 International' in (rp2/'LICENSE.md').read_text(encoding='utf-8'), 'Wrong RP2 license'
assert (rp2/'Rp2Portable.csproj').exists(), 'Standalone RP2 portable project missing'
ported_sources = sorted(rp2.rglob('*.cs'))
expected_rp2 = {
    'Astronomy/AxialTilt.cs',
    'Astronomy/AxialTiltDegrees.cs',
    'Astronomy/AxialAnnualInsolation.cs',
    'Astronomy/SolarSolsticeGeometry.cs',
    'Climate/ClimateData.cs',
    'WorldGenerationState.cs',
}
assert {p.relative_to(rp2).as_posix() for p in ported_sources} == expected_rp2, 'Review each new RP2 port file explicitly'
for source in ported_sources:
    data = source.read_text(encoding='utf-8')
    assert all(t in data for t in ('CC BY-NC-SA 4.0', 'Original:', 'Commit:')), f'Missing provenance in {source}'
game_project = (root/'Source/RealisticPlanetMH.csproj').read_text(encoding='utf-8')
assert 'RP2.Portable' not in game_project and 'Rp2Portable' not in game_project, 'Unreleased RP2 code linked into game mod'
mode_contract = (root/'Source/ClimateModes/WorldClimateMode.cs').read_text(encoding='utf-8')
assert 'Rp2BackendReleased = false;' in mode_contract, 'RP2 backend must stay locked until approved'
assert not any(t in game_project for t in ('ClimateData.cs', 'WorldGenerationState.cs')), 'AP03.2 state must stay outside game assembly'
for source in ported_sources:
    data = source.read_text(encoding='utf-8')
    assert not any(line.strip().startswith('using ' + x) for line in data.splitlines()
                   for x in ('Verse;', 'RimWorld;', 'RimWorld.Planet;', 'UnityEngine;')), f'Game dependency in {source}'
print('PASS: repository binary exclusion, package identity, source inventory, RP2 attribution and release gate')
