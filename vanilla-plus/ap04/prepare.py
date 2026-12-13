#!/usr/bin/env python3
"""Generate AP04 in a fresh directory from the pinned AP03 and MH 0.1.6 sources."""
import hashlib, pathlib, shutil, sys, xml.etree.ElementTree as ET
here = pathlib.Path(__file__).resolve().parent
root = here.parents[1]
out = pathlib.Path(sys.argv[1]).resolve()
assert not out.exists() and not out.is_relative_to(root)
pinned = {'Source/UI/WorldCreationPage.cs': '97a7f46b3fe5aa88377630b4e7b6bffac7073ece', 'Source/UI/Dialog_SaveNativeWorldPreset.cs': '2cab912e3ea12f33b843c35bf8d6f317c6fabf41', 'Source/Presets/FactionPresetStore.cs': '925cc56c53d2accd3f4331ee841b25f8f982b4b2', 'Source/Presets/FactionPresetUI.cs': '6b73936e58ab22bb5dd656ba07e9c74bc14fcc80', 'Source/Presets/WorldPresetStore.cs': '3a16b94c5c3235b6542139c5128c9f98a1e47f5a', 'Source/Presets/WorldPresetUI.cs': '6be4bc78e1eff30263bd3b62a591b5da967085e5', 'Source/Presets/Rp2WorldPresetArchive.cs': 'f73d837530e6062bda4cc6cd7f6f5868102cb5e5', 'vanilla-plus/ap03/Source/Geometry.cs': '97f47b893750cf8f42b6bb91d96696aa80b7c98d', 'vanilla-plus/ap03/Source/GeometryHooks.cs': 'b25449c4ef61ed5a25c8e9a4da6214fc8c09bd0f', 'vanilla-plus/ap03/Source/VanillaPlusMod.cs': '9d7c04ca69eda795d668f0be22aefddba7439eb1', 'vanilla-plus/ap03/Source/VanillaPlus.csproj': 'aa8779d526e03a31d868575243efa7fe51287047'}
for path, expected in pinned.items():
    data = (root/path).read_bytes()
    assert hashlib.sha1(f"blob {len(data)}\0".encode()+data).hexdigest()==expected, ("Unexpected source",path)
out.mkdir(parents=True)
old = root / 'Source'
for name in ('Geometry.cs','GeometryHooks.cs','VanillaPlusMod.cs','VanillaPlus.csproj'):
    shutil.copyfile(here.parent/'ap03'/'Source'/name,out/name)
for name in ('WorldCreationPage.cs','Dialog_SaveNativeWorldPreset.cs','FactionPresetStore.cs','FactionPresetUI.cs','WorldPresetStore.cs','WorldPresetUI.cs','Rp2WorldPresetArchive.cs'):
    shutil.copyfile(old/('UI' if name in ('WorldCreationPage.cs','Dialog_SaveNativeWorldPreset.cs') else 'Presets')/name,out/name)
for name in ('LegacyProfiles.cs','UiHooks.cs','LegacyBiomeUI.cs'):
    shutil.copyfile(here/name,out/name)
def edit(name, pairs):
    p=out/name; s=p.read_text()
    for a,b in pairs:
        assert a in s,(name,a)
        s=s.replace(a,b)
    p.write_text(s)
edit('Geometry.cs', [('public float Coverage { get; }','public float Coverage { get; }\n    public string Name { get; }'),('GeometryRequest(int grid, float coverage)','GeometryRequest(int grid, float coverage, string name)'),('Grid = grid; Coverage = coverage; current = this;','Grid = grid; Coverage = coverage; Name = name; current = this;'),('Begin(int grid, float coverage) => new(grid, coverage);','Begin(int grid, float coverage, string name = "") => new(grid, coverage, name);')])
edit('GeometryHooks.cs',[('        Log.Message($"[Realistic Planet MH AP03] Grid=', '        if (!string.IsNullOrWhiteSpace(r.Name)) __result!.info.name = r.Name;\n        Log.Message($"[Realistic Planet MH AP03] Grid=')])
edit('VanillaPlusMod.cs',[('=> GeometryHooks.Install();','{ GeometryHooks.Install(); UiHooks.Install(); }')])
# No fallback transpiler, no global default patch. Only custom page owns defaults.
p=out/'FactionPresetUI.cs'; s=p.read_text(); start=s.index('[HarmonyPatch'); end=s.index('internal static class FactionPresetUI'); p.write_text(s[:start]+s[end:])
edit('FactionPresetUI.cs',[
('private static string LegacyFolder => Path.Combine(GenFilePaths.ConfigFolderPath, "RealisticPlanets_FactionPresets");','private static IEnumerable<string> LegacyFiles() => LegacyProfiles.Files(GenFilePaths.ConfigFolderPath, "FactionPresets");'),
('foreach (var entry in FactionPresetStore.ReadLegacyProfiles(LegacyFolder, (file, ex) => Log.Warning("[Realistic Planet MH] Cannot read RP2 profile " + Path.GetFileName(file) + ": " + ex.Message)))\n        {\n            var file = entry.Path;\n            opts.Add(ProfileOption(entry.Profile, store, () => Apply(FactionPresetStore.ReadLegacy(file), target), file));\n        }', '''foreach (var file in LegacyFiles())
        {
            try { opts.Add(ProfileOption(FactionPresetStore.ReadLegacy(file), store, () => Apply(FactionPresetStore.ReadLegacy(file), target), file)); }
            catch (Exception ex) { opts.Add(new FloatMenuOption(Path.GetFileName(file) + " [unreadable: " + ex.Message + "]", null)); }
        }'''),
('        if (!Directory.Exists(LegacyFolder)) throw new DirectoryNotFoundException("No RP2 profiles: " + LegacyFolder);\n',''),('Directory.EnumerateFiles(LegacyFolder, "*.xml").OrderBy(p => p, StringComparer.Ordinal)','LegacyFiles()')])
edit('FactionPresetStore.cs',[('root.Element("name")?.Value ?? "", list.Elements','root.Element("name")?.Value ?? "Unnamed", list.Elements'),('        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);','        LegacyProfiles.CheckWritePath(path);\n        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);')])
edit('WorldPresetStore.cs',[
('bool IncludeSeedAndName, string Seed, string PlanetName);','bool IncludeSeedAndName, string Seed, string PlanetName, float Coverage = 1f);'),
('(string?)root.Attribute("version") != "1"','(string?)root.Attribute("version") is not ("1" or "2")'),
('(float?)e.Attribute("coverage") != 1f','(string?)root.Attribute("version") == "1" && (float?)e.Attribute("coverage") != 1f'),
('e.Element("PlanetName")?.Value ?? ""));','e.Element("PlanetName")?.Value ?? "", (float)e.Attribute("coverage")!));'),
('p.Grid is < 6 or > 8','p.Grid is < 5 or > 11 || !float.IsFinite(p.Coverage) || p.Coverage < .05f || p.Coverage > 1f'),
('new XAttribute("version", 1)','new XAttribute("version", 2)'),('new XAttribute("coverage", 1f)','new XAttribute("coverage", p.Coverage)'),
('        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);','        LegacyProfiles.CheckWritePath(path);\n        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);')])
edit('Rp2WorldPresetArchive.cs', [('RP2 original: archived only; not applicable while RP2 generation is locked.','RP2 profile: native parameters only. All other settings are inactive; original XML preserved.'),('        Directory.CreateDirectory(folder);\n        string destination = Path.Combine(folder, Digest + ".xml");','        string destination = Path.Combine(folder, Digest + ".xml");\n        LegacyProfiles.CheckWritePath(destination);\n        Directory.CreateDirectory(folder);')])
edit('WorldPresetUI.cs', [
('using RimWorld;','using RimWorld;\nusing RimWorld.Planet;'),
('"NativeWorldPresets.xml"','"VanillaPlusWorldPresets.xml"'),
('    private static string LegacyFolder => Path.Combine(GenFilePaths.ConfigFolderPath, "RealisticPlanets_WorldGenPresets");','    private static WorldPresetStore PreviousStore() => new(Path.Combine(GenFilePaths.ConfigFolderPath, "RealisticPlanetMH", "NativeWorldPresets.xml"));'),
('grid {p.Grid}, 100% coverage','grid {p.Grid}, {p.Coverage:P0} coverage'),
('        var originals = Rp2WorldPresetArchive.List(LegacyFolder, Error);','''        foreach (var old in PreviousStore().Profiles.Where(p => !store.Contains(p.Name)))
            options.Add(new FloatMenuOption(old.Name + " [MH 0.1.x / read-only]", () => Guard(() => page.ApplyWorldPreset(old, false))));
        var originals = new List<Rp2WorldPresetArchive>();
        foreach (var file in LegacyProfiles.Files(GenFilePaths.ConfigFolderPath,"WorldGenPresets"))
            try { originals.Add(Rp2WorldPresetArchive.Read(file)); } catch (Exception ex) { Error(file,ex); options.Add(new FloatMenuOption(Path.GetFileName(file) + " [unreadable]", null)); }'''),
(' [RP2 / not applicable]',' [RP2 / native fields only]'),
('new ArchiveWindow(p)','new ArchiveWindow(p, page)'),
('        public ArchiveWindow(Rp2WorldPresetArchive profile) { this.profile = profile;','        private readonly WorldCreationPage page;\n        public ArchiveWindow(Rp2WorldPresetArchive profile, WorldCreationPage page) { this.profile = profile; this.page = page;'),
('                if (Widgets.ButtonText(new Rect(rect.width - 120','''                if (Widgets.ButtonText(new Rect(270, rect.height - 35, 245, 35), "Load native settings")) Guard(() => {
                    var native = LegacyProfiles.Project(profile, ParseNativeEnum, ModsConfig.BiotechActive, ModsConfig.OdysseyActive);
                    profile.CopyToArchive(ArchiveFolder); page.ApplyWorldPreset(native, false); Close();
                    Messages.Message("Loaded native settings. RP2-only settings ignored; original archived.", MessageTypeDefOf.TaskCompletion, false);
                });
                if (Widgets.ButtonText(new Rect(rect.width - 120'''),
('    internal static void SetDefaultMenu()','''    private static int ParseNativeEnum(string field, string value)
    {
        var type = field switch { "rainfall" => typeof(OverallRainfall), "temperature" => typeof(OverallTemperature), "population" => typeof(OverallPopulation), "landmarkDensity" => typeof(LandmarkDensity), _ => throw new InvalidDataException(field) };
        if (!Enum.TryParse(type, value, false, out var parsed) || parsed == null || !Enum.IsDefined(type, parsed)) throw new InvalidDataException("Invalid " + field + ": " + value);
        return Convert.ToInt32(parsed);
    }
    internal static void SetDefaultMenu()''')])
edit('WorldCreationPage.cs',[
('using RealisticPlanetMH.Presets;','using RealisticPlanetMH.Presets;\nusing RealisticPlanetMH.VanillaPlus;'),
('private int grid = 7;','private int grid = GeometryRequest.DefaultGrid;'),
('new(grid is >= 6 and <= 8 ? grid : 7, planetName)','new(grid, planetName, Coverage(this))'),
('"CreateWorld".Translate();','"CreateWorld".Translate() + " — Vanilla+ (experimental)";'),
('        grid = PlanetMod.Settings.Grid;','        grid = GeometryRequest.DefaultGrid;\n        Coverage(this) = 1f;'),
('        WorldPresetUI.Guard(() => WorldPresetUI.ApplyDefault(this));\n    }','        ApplyDefaults();\n    }',),
('        if (!initialized) return; // First-open defaults are applied by PreOpen.\n        WorldPresetUI.Guard','        if (initialized) FactionPresetUI.State(Factions(this)); // Explicit reset stays neutral.\n    }\n    private void ApplyDefaults()\n    {\n        WorldPresetUI.Guard'),
('includeSeedAndName, Seed(this), planetName);','includeSeedAndName, Seed(this), planetName, Coverage(this));'),
('        grid = p.Grid; Rain(this)','        if (!Enum.IsDefined(typeof(OverallRainfall), p.Rainfall) || !Enum.IsDefined(typeof(OverallTemperature), p.Temperature) || !Enum.IsDefined(typeof(OverallPopulation), p.Population) || p.Landmarks is int l && !Enum.IsDefined(typeof(LandmarkDensity), l)) throw new InvalidDataException("Unknown native enum value.");\n        grid = p.Grid; Coverage(this) = p.Coverage; Rain(this)'),
('grid, 6f, 8f','grid, 5f, 11f'),('string scaleLabel = grid.ToString();','string scaleLabel = grid.ToString() + (grid >= 9 ? " (large / test)" : " (test)");'),
('LockedButton(rect, Coverage(this).ToStringPercent(), "AP04: only full coverage is currently validated.");','Coverage(this) = Widgets.HorizontalSlider(rect, Coverage(this), .05f, 1f, true, Coverage(this).ToStringPercent(), null, null, .05f);'),
('Native profiles can be applied. RP2 originals can be inspected and archived without applying them.','Native profiles load directly. RP2 profiles apply native settings only; originals remain unchanged.'),
('RP2 backend not released.','RP2 settings inactive in Vanilla+.'),
('Widgets.HorizontalSlider(r, value, min, max, true, label, null, null, step)','Widgets.HorizontalSlider(r, value, min, max, true, "Inactive (Vanilla)", null, null, step)'),
('new FloatMenuOption("MH.RP2.Climate".Translate(), () => Find.WindowStack.Add(new Dialog_AdvancedClimatePreview(grid))),','new FloatMenuOption("RP2 climate / hydrology: inactive in Vanilla+", null),'),
('new FloatMenuOption("MH.RP2.Biomes".Translate(), () => Find.WindowStack.Add(new Dialog_AdvancedBiomesPreview()))','new FloatMenuOption("RP2 biome profiles (read-only archive)...", () => WorldPresetUI.Guard(LegacyBiomeUI.Open))'),
('new FloatMenuOption("MH.RP2.ResetAll".Translate(),','new FloatMenuOption("Reset Vanilla defaults (ignore presets)",'),
('public sealed record WorldCreationSnapshot(int Grid, string Name);','public sealed record WorldCreationSnapshot(int Grid, string Name, float Coverage);'),
('    [ThreadStatic] private static WorldCreationSnapshot? current;\n    public static WorldCreationSnapshot? Current => current;\n    public static void Prefix(Page_CreateWorldParams __instance, out WorldCreationSnapshot? __state)\n    {\n        __state = current;\n        current = (__instance as WorldCreationPage)?.Snapshot;\n    }\n    public static Exception? Finalizer(Exception? __exception, WorldCreationSnapshot? __state)\n    {\n        current = __state; return __exception;\n    }','''    public static void Prefix(Page_CreateWorldParams __instance, out GeometryRequest? __state)
    {
        __state = null;
        if (__instance is WorldCreationPage page) { var s = page.Snapshot; __state = GeometryRequest.Begin(s.Grid, s.Coverage, s.Name); }
    }
    public static Exception? Finalizer(Exception? __exception, GeometryRequest? __state)
    {
        if (__state == null) return __exception;
        try { if (__exception == null && !__state.Consumed) return new InvalidOperationException("MH geometry request was not consumed."); return __exception; }
        finally { __state.Dispose(); }
    }''')])
# Explicit compile list; no RP2 generator or old fallback patches.
p=out/'VanillaPlus.csproj'; t=ET.parse(p); r=t.getroot(); prop=r.find('PropertyGroup'); ET.SubElement(prop,'ImplicitUsings').text='enable'; group=r.find('ItemGroup')
for e in group.findall('Compile'): group.remove(e)
allowed = {'Geometry.cs','GeometryHooks.cs','VanillaPlusMod.cs','WorldCreationPage.cs','Dialog_SaveNativeWorldPreset.cs','FactionPresetStore.cs','FactionPresetUI.cs','WorldPresetStore.cs','WorldPresetUI.cs','Rp2WorldPresetArchive.cs','LegacyProfiles.cs','UiHooks.cs','LegacyBiomeUI.cs'}
assert {p.name for p in out.glob('*.cs')} == allowed
for name in sorted(allowed): ET.SubElement(group,'Compile',Include=name)
ET.indent(t); t.write(p,encoding='unicode')
print('AP04 prepared: 13 explicit UI, profile and geometry source files.')
