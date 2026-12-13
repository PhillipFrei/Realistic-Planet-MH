"""Package only our built DLL and an explicit documentation allowlist."""
from pathlib import Path
import hashlib, json, zipfile
root=Path(__file__).resolve().parents[1]
out=root/'artifacts'
out.mkdir(exist_ok=True)
entries={
 'About/About.xml': root/'RealisticPlanetMH/About/About.xml',
 '1.7/Assemblies/RealisticPlanetMH.dll': root/'RealisticPlanetMH/1.7/Assemblies/RealisticPlanetMH.dll',
 'LICENSE': root/'LICENSE',
 'README.md': root/'README.md',
 'CHANGELOG.md': root/'CHANGELOG.md',
 'TEST_STATUS.md': root/'docs/AP09_WORLD_PROFILES_016.md',
 'Languages/English/Keyed/RP2WorldCreation.xml': root/'RealisticPlanetMH/Languages/English/Keyed/RP2WorldCreation.xml',
 'RP2-LICENSE.md': root/'third_party/RP2.Portable/LICENSE.md',
}
for name in ['BUILD.md','AP01_API_VERIFIED.md','AP06_KOMPATIBILITAET.md','AP04_VANILLA.md','AP07_TESTSTATUS.md','AP09_1_FRAKTIONSPROFILE.md','AP09_1_UI_012.md','AP09_2A_WORLD_CREATION_UI.md','AP09_2A_DIRECT_PORT_014.md','UMSETZUNGSPLAN_RP2_DIREKTPORT.md','AP09_UI_015.md','AP09_WORLD_PROFILES_016.md']:
 entries['docs/'+name]=root/'docs'/name
assert all(p.is_file() for p in entries.values()), 'Build and test before packaging'
manifest={name:hashlib.sha256(p.read_bytes()).hexdigest() for name,p in entries.items()}
archive=out/'RealisticPlanetMH-0.1.6-experimental-RW1.7.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED) as z:
 for name,p in sorted(entries.items()):
  info=zipfile.ZipInfo('RealisticPlanetMH/'+name,(2026,12,11,0,0,0))
  info.compress_type=zipfile.ZIP_DEFLATED
  info.external_attr=0o100644 << 16
  z.writestr(info,p.read_bytes())
 info=zipfile.ZipInfo('RealisticPlanetMH/MANIFEST.json',(2026,12,11,0,0,0))
 info.compress_type=zipfile.ZIP_DEFLATED
 info.external_attr=0o100644 << 16
 z.writestr(info,json.dumps(manifest,indent=2)+'\n')
with zipfile.ZipFile(archive) as z:
 assert z.testzip() is None
 assert [n for n in z.namelist() if n.endswith('.dll')]==['RealisticPlanetMH/1.7/Assemblies/RealisticPlanetMH.dll']
 for name,digest in manifest.items(): assert hashlib.sha256(z.read('RealisticPlanetMH/'+name)).hexdigest()==digest
checksum=hashlib.sha256(archive.read_bytes()).hexdigest()
archive.with_suffix('.zip.sha256').write_text(checksum+'  '+archive.name+'\n')
print(f'PASS: package integrity and DLL allowlist\n{archive}\nSHA-256 {checksum}')
