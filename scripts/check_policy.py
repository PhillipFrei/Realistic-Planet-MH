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
print('PASS: repository binary exclusion, package identity and source inventory')
