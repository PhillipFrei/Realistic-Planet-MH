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
assert {p.name for p in (root/'Source/Presets').glob('*.cs')} == {'FactionPresetStore.cs','FactionPresetUI.cs','WorldPresetStore.cs','WorldPresetUI.cs','Rp2WorldPresetArchive.cs'}, 'Review preset sources explicitly'
assert 'WorldFactionsUIUtility' in (root/'Source/Presets/FactionPresetUI.cs').read_text(encoding='utf-8'), 'Native faction UI integration missing'
# The AP09.2a UI is an attributed adaptation, not a released RP2 backend.
ui = root/'Source/UI/WorldCreationPage.cs'
assert {p.name for p in (root/'Source/UI').glob('*.cs')} == {'WorldCreationPage.cs','Dialog_AdvancedClimatePreview.cs','Dialog_AdvancedBiomesPreview.cs','Dialog_SaveNativeWorldPreset.cs'}, 'Review each UI source explicitly'
assert all(t in ui.read_text(encoding='utf-8') for t in ('CC BY-NC-SA 4.0','Original:','Commit:','WorldCreationPage : Page_CreateWorldParams','<CanDoNext>b__20_0')), 'UI provenance or native page contract missing'
# The namespaced English keys are copied from RP2, with no dangling UI keys.
import re
ui_source = ui.read_text(encoding='utf-8')
keys = {el.tag for el in ET.parse(root/'RealisticPlanetMH/Languages/English/Keyed/RP2WorldCreation.xml').getroot()}
assert keys and all(k.startswith('MH.RP2.') for k in keys)
all_ui = '\n'.join(p.read_text(encoding='utf-8') for p in (root/'Source/UI').glob('*.cs')) + (root/'Source/Presets/WorldPresetUI.cs').read_text(encoding='utf-8')
assert set(re.findall(r'"(MH\.RP2\.[A-Za-z0-9_.]+)"', all_ui)) <= keys
preview_dir = root/'Source/UI/PreviewConfiguration'
assert {p.name for p in preview_dir.glob('*.cs')} == {'ClimateConfiguration.cs','HydrologyConfiguration.cs','ConfigValue.cs'}
for p in [*preview_dir.glob('*.cs'), *(root/'Source/UI').glob('Dialog_*.cs')]:
 assert all(t in p.read_text(encoding='utf-8') for t in ('CC BY-NC-SA 4.0','Original:','Commit:')), f'Missing preview attribution: {p}'
for p in preview_dir.glob('*.cs'):
 staged = (root/'staging/Rp2Bridge/Configuration'/p.name).read_text(encoding='utf-8')
 expected = staged.replace('namespace RealisticPlanetMH.Rp2Bridge.Configuration','namespace RealisticPlanetMH.UI.PreviewConfiguration').replace('// No modifications to live MH 0.1.0 or any RimWorld game files.','// MH 0.1.5: isolated read-only dialog defaults; no generator hooks or Scribe calls from the UI.')
 assert p.read_text(encoding='utf-8') == expected, f'Preview configuration diverges from original port: {p}'
preview = (root/'Source/UI/Dialog_AdvancedClimatePreview.cs').read_text(encoding='utf-8')
assert 'Controller.Settings' not in preview and 'ResetToDefaults(' not in preview and not re.search(r'CurrentValue\s*=', preview), 'Preview must not modify settings'
assert 'new Dialog_AdvancedGameConfig()' in ui_source and 'ReadLegacyProfiles' in (root/'Source/Presets/FactionPresetUI.cs').read_text(encoding='utf-8')
assert 'buttonY - 18f' in ui_source and 'TextAnchor.UpperRight' in ui_source, 'Visible original profile label missing'
assert 'rightColumn.y += 20f' in ui_source, 'Profile header must not clip'
assert 'PlanetLayerSettingsDefOf.Surface.settings.subdivisions =' not in ui_source, 'No global subdivision mutation'
assert 'BackendAvailable = false;' in (root/'staging/Rp2Bridge/Rp2ReleaseGate.cs').read_text(encoding='utf-8')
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
    'Climate/ClimatePackCodec.cs',
    'Climate/ClimatePackEnvelope.cs',
    'Climate/ClimateGameplayPack.cs',
    'Climate/ClimateBakeRecord.cs',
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
# AP03.3: game-facing bridge must remain a staging project, never a shipped
# source file or Harmony patch in the released MH 0.1.0 assembly.
bridge = root/'staging/Rp2Bridge'
allowed_bridge_sources = {
    'Rp2ReleaseGate.cs',
    'WorldClimateComponent.cs',
    'WorldTileReader.cs',
    'RimWorldGenerationReferences.cs',
    'StagedClimateSavePayload.cs',
}
assert {p.name for p in bridge.glob('*.cs')} == allowed_bridge_sources, 'Review each bridge source explicitly'
config_sources = {
    'ConfigValue.cs',
    'ClimateConfiguration.cs',
    'HydrologyConfiguration.cs',
    'StagedClimateBakeRecord.cs',
}
assert {p.name for p in (bridge/'Configuration').glob('*.cs')} == config_sources, 'Review each RP2 config port file explicitly'
for source in (bridge/'Configuration').glob('*.cs'):
    data = source.read_text(encoding='utf-8')
    assert all(t in data for t in ('CC BY-NC-SA 4.0', 'Original:', 'Commit:')), f'Missing RP2 config attribution: {source}'
payload_source = (bridge/'StagedClimateSavePayload.cs').read_text(encoding='utf-8')
assert all(t in payload_source for t in ('CC BY-NC-SA 4.0', 'Original:', 'Commit:')), 'Staged save payload provenance missing'
assert 'Scribe_Deep.Look(ref climateSettings' in (bridge/'Configuration/StagedClimateBakeRecord.cs').read_text(encoding='utf-8'), 'Deep climate config save hook missing'
assert 'Scribe_Deep.Look(ref hydrologySettings' in (bridge/'Configuration/StagedClimateBakeRecord.cs').read_text(encoding='utf-8'), 'Deep hydrology config save hook missing'
assert 'Scribe_Deep.Look(ref bakeRecord' in payload_source, 'Bake record deep save missing'

assert (bridge/'Rp2Bridge.csproj').exists(), 'Missing RP2 bridge project'
bridge_notice = bridge/'NOTICE.md'
assert bridge_notice.exists() and 'CC BY-NC-SA 4.0' in bridge_notice.read_text(encoding='utf-8'), 'Missing bridge source provenance'
bridge_project = (bridge/'Rp2Bridge.csproj').read_text(encoding='utf-8')
assert 'GameRefs' in bridge_project and 'UseGameStubs' in bridge_project, 'Missing game/stub reference split'
assert 'RP2.Portable' in bridge_project, 'Portable data library not referenced in bridge'
assert not any(x in game_project for x in ('Rp2Bridge', 'staging/', 'BridgeStubs')), 'Bridge included in released MH'
assert 'BackendAvailable = false;' in (bridge/'Rp2ReleaseGate.cs').read_text(encoding='utf-8'), 'AP03.3 bridge must remain unreleased'
for source in bridge.glob('*.cs'):
    c = source.read_text(encoding='utf-8')
    assert '[HarmonyPatch' not in c and 'PatchAll(' not in c, f'Unexpected Harmony patch in staged bridge: {source}'
assert (root/'tests/BridgeStubs/GameApiStubs.cs').exists(), 'Missing stub-only reference declarations'
api_contract = (root/'tests/BridgeApiContracts/Program.cs').read_text(encoding='utf-8')
assert 'RimWorld.Planet.WorldComponent' in api_contract, 'Verify actual 1.7 WorldComponent namespace'
assert 'RequireMethod(layer, "LongLatOf", "System.Int32")' in api_contract, 'Coordinate methods must be checked on PlanetLayer'
assert 'RequireMethod(layer, "GetTileCenter", "System.Int32")' in api_contract, 'Coordinate methods must be checked on PlanetLayer'
print('PASS: source policy, RP2 provenance, staged 1.7 adapter isolation and release gates')
