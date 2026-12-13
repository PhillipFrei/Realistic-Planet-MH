"""Verify source completeness, the intentional source changes and unchanged resources."""
import pathlib, sys, xml.etree.ElementTree as ET
orig, port = map(pathlib.Path, sys.argv[1:3])
changed = {
    'Source/DebugTools/ExportWriter.cs','Source/MMF/MapModeUI.cs','Source/Core/Controller.cs',
    'Source/Compatibility/FernyMods/Worldbuilder_PresetData.cs','Source/Presets/Factions/FactionPresetManager.cs',
    'Source/Presets/WorldGen/WorldGenPresetManager.cs','Source/Presets/Biomes/BiomeProfileManager.cs',
    'Source/Presets/Biomes/PerBiomePreset.cs','Source/Presets/Biomes/PerBiomePresetManager.cs',
    'Source/Presets/Biomes/BiomePresetManager.cs','Source/Core/Configuration/ProfileManagerConfiguration.cs',
    'Source/Patches/UI/PlanetInfoPanelPatch.cs','Source/Patches/Biomes/Patch_BiomeDef_Worker.cs',
}
def cs(root):
    return {p.relative_to(root).as_posix():p for p in (root/'Source').rglob('*.cs') if not any(x in ('obj','bin') for x in p.relative_to(root).parts)}
old,new=cs(orig),cs(port)
assert len(old)==228 and set(new)==set(old)|{'Source/AccessChecks.cs'}
assert {p for p in old if old[p].read_bytes()!=new[p].read_bytes()}==changed
for name in ('Languages','Textures'):
    for p in (orig/name).rglob('*'):
        if p.is_file(): assert p.read_bytes()==(port/p.relative_to(orig)).read_bytes(),p
for p in (orig/'1.6').rglob('*.xml'):
    assert p.read_bytes()==(port/'1.7'/p.relative_to(orig/'1.6')).read_bytes(),p
for p in [*port.glob('Languages/**/*.xml'),*port.glob('1.7/**/*.xml'),*port.glob('About/*.xml'),port/'loadFolders.xml']:
    ET.parse(p)
about=ET.parse(port/'About/About.xml').getroot()
assert about.findtext('packageId')=='mh.realisticplanetmh'
assert [n.text for n in about.findall('supportedVersions/li')]==['1.7']
assert not (port/'About/PublishedFileId.txt').exists()
assert ET.parse(port/'loadFolders.xml').getroot().findtext('v1.7/li[2]')=='1.7'
assert not list((port/'1.7').rglob('*.dll'))
for p in new.values():
    s=p.read_text(encoding='utf-8-sig')
    assert '"RealisticPlanets_' not in s and '"RealisticPlanets2_Presets' not in s,p
    assert '"rimworld.mod.koth.realisticplanets2"' not in s,p
print('PASS: 228 original C# files; 215 unchanged; 13 identity/storage/diagnostic changes; 1 new access attribute. Original resources and XML preserved, no old DLLs or Workshop ID.')
