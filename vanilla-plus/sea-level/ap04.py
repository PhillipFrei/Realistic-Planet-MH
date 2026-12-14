#!/usr/bin/env python3
"""AP04: layer original sea-level UI and schema 3 over the pinned AP03 port."""
import hashlib, pathlib, subprocess, sys
HERE = pathlib.Path(__file__).resolve().parent
BASE = {
    'Dialog_SaveNativeWorldPreset.cs': 'e08402243171c43eac7876d9b19a3013925171839c8b4eb23bfc3460dca09461',
    'WorldCreationPage.cs': 'e3863f8ca73385be1be8519783acc05775b6991d69772dd01196ab08283cc9b4',
    'WorldPresetStore.cs': '582a9a95660659a59c4cc0eab1a2a5c2f48a4f3c34e22a49a6b5ef10bc67a178',
    'LegacyProfiles.cs': '5cf1f47d1a46ad6cd2cf8f83ecbf41cc5b9950698a34a66cf35e9bd81acb899f',
    'WorldPresetUI.cs': '87c442a205806502d539c5b6e4a2b7cfddf58d5e2c9ffcb77ab1c6f10bf8e57a',
    'Rp2WorldPresetArchive.cs': 'c7c01a98853221bc3ef84cc879c23e8eaba2daf03563ed7ad703cb797505e76d',
    'GeometryHooks.cs': '5c21560bbbe528a3f3038b71d3cce1b051a75d1ffb648dab0b13ee29a6a3bc10',
}

def extend(dest):
    for name, digest in BASE.items():
        if hashlib.sha256((dest/name).read_bytes()).hexdigest() != digest:
            raise ValueError('AP03 input mismatch: '+name)
    def edit(name, pairs):
        p=dest/name
        s=p.read_text()
        for a,b in pairs:
            if s.count(a)!=1: raise ValueError('Missing or ambiguous anchor: '+name+': '+a)
            s=s.replace(a,b)
        p.write_text(s)
    edit('WorldPresetStore.cs', [
        ('// Native-only v1 snapshot. RP2 WorldGenPreset fields are not silently projected or discarded.', '// Schema 3: native values, original sea level and optional raw archive lineage.'),
        ('using System.Xml.Linq;', 'using System.Xml.Linq;\nusing RealisticPlanetMH.VanillaPlus;'),
        ('float Coverage = 1f);', 'float Coverage = 1f, SeaLevel SeaLevel = SeaLevel.Normal, string? ArchiveDigest = null);'),
        ('    private readonly string path;', '    private readonly string path;\n    private readonly bool readOnly;\n    public bool InheritLegacyDefault { get; private set; } = true;'),
        ('public WorldPresetStore(string path)', 'public WorldPresetStore(string path, bool readOnly = false)'),
        ('        this.path = path;', '        this.path = path; this.readOnly = readOnly;'),
        ('        if (root.Name != "MhNativeWorldPresets" || (string?)root.Attribute("version") is not ("1" or "2")) throw new InvalidDataException("Unsupported world preset schema.");', '''        string? version = (string?)root.Attribute("version");
        if (root.Name != "MhNativeWorldPresets" || version is not ("1" or "2" or "3")) throw new InvalidDataException("Unsupported world preset schema.");
        this.readOnly |= version != "3";
        InheritLegacyDefault = version == "3" && ((bool?)root.Attribute("inheritLegacyDefault") ?? false);'''),
        ('(float)e.Attribute("coverage")!));', '''(float)e.Attribute("coverage")!,
                version == "3" ? ParseSeaLevel((string?)e.Attribute("seaLevel") ?? throw new InvalidDataException("Missing sea level")) : SeaLevel.Normal,
                version == "3" ? (string?)e.Attribute("archiveDigest") : null));'''),
        ('        if (DefaultName != null && !profiles.ContainsKey(DefaultName))', '        if (DefaultName != null && InheritLegacyDefault) throw new InvalidDataException("Conflicting default settings.");\n        if (DefaultName != null && !profiles.ContainsKey(DefaultName))'),
        ('    public static NativeWorldPreset Validate(NativeWorldPreset p)', '''    public static SeaLevel ParseSeaLevel(string value) => value switch
    {
        "Low" or "0" => SeaLevel.Low, "Normal" or "1" => SeaLevel.Normal,
        "SlightlyHigh" or "2" => SeaLevel.SlightlyHigh, "EarthLike" or "3" => SeaLevel.EarthLike,
        "High" or "4" => SeaLevel.High, _ => throw new InvalidDataException("Invalid seaLevel: " + value)
    };
    public static NativeWorldPreset Validate(NativeWorldPreset p)'''),
        ('        string name = FactionPresetStore.ValidateName(p.Name);', '''        string name = FactionPresetStore.ValidateName(p.Name);
        if (!Enum.IsDefined(p.SeaLevel) || p.ArchiveDigest is string digest && (digest.Length != 64 || digest.Any(c => !((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f')))))
            throw new InvalidDataException("Invalid sea level or archive digest.");'''),
        ('Commit(next, makeDefault || StringComparer.OrdinalIgnoreCase.Equals(DefaultName, p.Name) ? p.Name : DefaultName);','Commit(next, makeDefault || StringComparer.OrdinalIgnoreCase.Equals(DefaultName, p.Name) ? p.Name : DefaultName, makeDefault ? false : InheritLegacyDefault);'),
        ('Commit(next, StringComparer.OrdinalIgnoreCase.Equals(DefaultName, oldName) ? p.Name : DefaultName);', 'Commit(next, StringComparer.OrdinalIgnoreCase.Equals(DefaultName, oldName) ? p.Name : DefaultName, InheritLegacyDefault);'),
        ('Commit(next, StringComparer.OrdinalIgnoreCase.Equals(DefaultName, name) ? null : DefaultName);','Commit(next, StringComparer.OrdinalIgnoreCase.Equals(DefaultName, name) ? null : DefaultName, InheritLegacyDefault);'),
        ('Commit(Copy(), name == null ? null : Get(name).Name);','Commit(Copy(), name == null ? null : Get(name).Name, false);'),
        ('private void Commit(Dictionary<string, NativeWorldPreset> next, string? defaultName)','private void Commit(Dictionary<string, NativeWorldPreset> next, string? defaultName, bool inheritLegacyDefault)'),
        ('var root = new XElement("MhNativeWorldPresets", new XAttribute("version", 2));','if (readOnly) throw new InvalidOperationException("Older profile store is read-only.");\n        var root = new XElement("MhNativeWorldPresets", new XAttribute("version", 3), new XAttribute("inheritLegacyDefault", inheritLegacyDefault));'),
        ('            if (p.Pollution.HasValue)', '            e.Add(new XAttribute("seaLevel", p.SeaLevel.ToString()));\n            if (p.ArchiveDigest != null) e.Add(new XAttribute("archiveDigest", p.ArchiveDigest));\n            if (p.Pollution.HasValue)'),
        ('profiles = next; DefaultName = defaultName;', 'profiles = next; DefaultName = defaultName; InheritLegacyDefault = inheritLegacyDefault;'),
    ])
    edit('LegacyProfiles.cs', [('XmlConvert.ToSingle(Field("planetCoverage","0.3"))));','XmlConvert.ToSingle(Field("planetCoverage","0.3")), WorldPresetStore.ParseSeaLevel(Field("seaLevel","Normal")), archive.Digest));')])
    edit('Rp2WorldPresetArchive.cs', [('RP2 profile: native parameters only. All other settings are inactive; original XML preserved.','RP2 profile: native parameters and sea level. Other RP2 settings inactive; original XML preserved.'), ('{Field("temperature", "Normal")}, {Field("rainfall", "Normal")}','{Field("temperature", "Normal")}, {Field("rainfall", "Normal")}, sea level {Field("seaLevel", "Normal")}')])
    edit('Dialog_SaveNativeWorldPreset.cs', [('Saves the supported Vanilla settings only. RP2 climate, biome and terrain settings are not included.', 'Saves native settings and sea level. Other RP2 settings remain inactive; imported originals stay archived.')])
    edit('WorldCreationPage.cs', [
        ('RP2 profiles apply native settings only; originals remain unchanged.', 'RP2 profiles apply native settings and sea level; originals remain unchanged.'),
        ('    internal WorldCreationSnapshot Snapshot => new(grid, planetName, Coverage(this));', '    private SeaLevel seaLevel = SeaLevel.Normal;\n    private string? archiveDigest;\n    internal WorldCreationSnapshot Snapshot => new(grid, planetName, Coverage(this), seaLevel);'),
        ('        planetName = "";\n        grid = GeometryRequest.DefaultGrid;', '        planetName = "";\n        seaLevel = SeaLevel.Normal; archiveDigest = null;\n        grid = GeometryRequest.DefaultGrid;'),
        ('planetName, Coverage(this));','planetName, Coverage(this), seaLevel, archiveDigest);'),
        ('grid = p.Grid; Coverage(this) = p.Coverage;', 'seaLevel = p.SeaLevel; archiveDigest = p.ArchiveDigest;\n        grid = p.Grid; Coverage(this) = p.Coverage;'),
        ('        LockedSlider(rect, 1f, 0f, 4f, "MH.RP2.SeaLevel_Normal".Translate(), 1f);\n        TooltipHandler.TipRegion(new Rect(0f, single, 150f, 30f), "MH.RP2.SeaLevelTip".Translate());', '''        seaLevel = (SeaLevel)Mathf.RoundToInt(Widgets.HorizontalSlider(rect, (float)seaLevel, 0f, 4f, true, SeaLevelLabel(seaLevel), null, null, 1f));
        TooltipHandler.TipRegion(new Rect(0f, single, rect.xMax, rect.height), "MH.RP2.SeaLevelTip".Translate());'''),
        ('    private void DoAxialTiltSlider(', '''    internal static string SeaLevelLabel(SeaLevel level) => level switch
    {
        SeaLevel.Low => "MH.RP2.SeaLevel_Low".Translate(),
        SeaLevel.Normal => "MH.RP2.SeaLevel_Normal".Translate(),
        SeaLevel.SlightlyHigh => "MH.RP2.SeaLevel_SlightlyHigh".Translate(),
        SeaLevel.EarthLike => "MH.RP2.SeaLevel_EarthLike".Translate(),
        SeaLevel.High => "MH.RP2.SeaLevel_High".Translate(),
        _ => throw new InvalidDataException("Unknown sea level")
    };
    private void DoAxialTiltSlider('''),
        ('(OverallRainfall rain, OverallTemperature temp, OverallPopulation pop)[] presets', '(OverallRainfall rain, OverallTemperature temp, OverallPopulation pop, SeaLevel sea)[] presets'),
        ('        Rain(this) = p.rain; Temperature(this) = p.temp;', '        seaLevel = p.sea; archiveDigest = null;\n        Rain(this) = p.rain; Temperature(this) = p.temp;'),
        ('public sealed record WorldCreationSnapshot(int Grid, string Name, float Coverage);','public sealed record WorldCreationSnapshot(int Grid, string Name, float Coverage, SeaLevel SeaLevel);'),
        ('GeometryRequest.Begin(s.Grid, s.Coverage, s.Name);','GeometryRequest.Begin(s.Grid, s.Coverage, s.Name, s.SeaLevel);'),
    ] + [('), // '+n, ', SeaLevel.'+level+'), // '+n) for n,level in [('Vanilla','Normal'),('Desert','Low'),('Frozen','Low'),('Earthlike','EarthLike'),('Boreal','Normal'),('Iceball','Normal'),('Jungle','EarthLike'),('Ocean','High'),('AlienDiversity','EarthLike'),('ExoticWetlands','High'),('AlienBadlands','Normal')]])
    edit('WorldPresetUI.cs', [
        ('"VanillaPlusWorldPresets.xml"','"VanillaPlusWorldPresets-v3.xml"'),
        ('    private static WorldPresetStore PreviousStore() => new(Path.Combine(GenFilePaths.ConfigFolderPath, "RealisticPlanetMH", "NativeWorldPresets.xml"));', '''    private static string PreviousPath(string file) => Path.Combine(GenFilePaths.ConfigFolderPath, "RealisticPlanetMH", file);
    private static WorldPresetStore PreviousStore(string file) => new(PreviousPath(file), readOnly: true);'''),
        ('{p.Coverage:P0} coverage\\nSeed:', '{p.Coverage:P0} coverage, sea level {WorldCreationPage.SeaLevelLabel(p.SeaLevel)}\\nOriginal archive: {p.ArchiveDigest ?? "none"}\\nSeed:'),
        ('        foreach (var old in PreviousStore().Profiles.Where(p => !store.Contains(p.Name)))\n            options.Add(new FloatMenuOption(old.Name + " [MH 0.1.x / read-only]", () => Guard(() => page.ApplyWorldPreset(old, false))));', '''        foreach (var (file, label) in new[]{ ("VanillaPlusWorldPresets.xml", "MH 0.2.2"), ("NativeWorldPresets.xml", "MH 0.1.x") })
            try {
                foreach (var old in PreviousStore(file).Profiles)
                    options.Add(new FloatMenuOption(old.Name + " [" + label + " / read-only]", () => Guard(() => page.ApplyWorldPreset(old, false))));
            } catch (Exception ex) { Error(file,ex); options.Add(new FloatMenuOption(file + " [unreadable]", null)); }'''),
        ('[RP2 / native fields only]','[RP2 / native + sea level]'),
        ('"Load native settings"','"Load native + sea level"'),
        ('Loaded native settings. RP2-only settings ignored; original archived.','Loaded native settings and sea level. Other RP2 settings inactive; original archived.'),
        ('var store = Store(); if (store.DefaultName is { } name) page.ApplyWorldPreset(store.Get(name), true);','''var store = Store();
        if (store.DefaultName is { } name) { page.ApplyWorldPreset(store.Get(name), true); return; }
        if (!store.InheritLegacyDefault) return;
        var previous = PreviousStore(File.Exists(PreviousPath("VanillaPlusWorldPresets.xml")) ? "VanillaPlusWorldPresets.xml" : "NativeWorldPresets.xml");
        if (previous.DefaultName is { } oldName) page.ApplyWorldPreset(previous.Get(oldName), true);'''),
    ])
    edit('GeometryHooks.cs', [('0.2.3 AP03] Geometry and local elevation hooks registered: 4 targets. Sea-level policy available; UI still neutral.', '0.2.3 AP04] Geometry and local elevation hooks registered: 4 targets. Sea-level UI enabled.')])
    print('PASS AP04 original sea-level UI and schema-3 overlay')

def regression(dest):
    source=HERE.parent/'ap04'/'Tests.cs'
    data=source.read_bytes()
    if hashlib.sha1(f'blob {len(data)}\0'.encode()+data).hexdigest() != 'e8517e08d303060ea95ddcd95fb1632493786a35':
        raise ValueError('AP04 0.2.2 regression source changed')
    s=data.decode('utf-8')
    old='Attribute("version")=="2","schema v2"'
    if s.count(old)!=1: raise ValueError('schema assertion missing')
    if dest.exists(): raise ValueError('Require fresh regression output')
    dest.write_text(s.replace(old,'Attribute("version")=="3","schema v3"'))

if __name__ == '__main__':
    if len(sys.argv)==3 and sys.argv[1]=='--regression':
        regression(pathlib.Path(sys.argv[2])); sys.exit(0)
    dest=pathlib.Path(sys.argv[1]).resolve()
    subprocess.run([sys.executable,str(HERE/'prepare.py'),str(dest)],check=True)
    extend(dest)
