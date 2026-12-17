#!/usr/bin/env python3
"""0.2.8 world creation only, only apply after pinned 0.2.4 preparation and faction normalization."""
import hashlib, pathlib, shutil, sys, xml.etree.ElementTree as ET
HERE=pathlib.Path(__file__).resolve().parent
def edit(dest,name,pairs):
    p=dest/name
    s=p.read_text()
    for a,b in pairs:
        if s.count(a)!=1: raise ValueError(f'Unexpected 0.2.4 anchor in {name}: {a[:90]}')
        s=s.replace(a,b)
    p.write_text(s)
PINNED = {'Dialog_SaveNativeWorldPreset.cs': 'a4ddcdb105af9e7377c1d20550911f278756109565033bd2643a013779024eca', 'ElevationNoiseHook.cs': '3f6698ed2b6e6be9d38970cf386405a8edb3a45a9ce73c1ba7e851db7cf935ba', 'ElevationScope.cs': '3f22c204b0d27c7b0033c6b929070027a57db5e13f2e1b02502db16d2a9e3574', 'FactionPresetStore.cs': '6fbfb27107b797d48d385b3beb8600a1539cdf57ca01f527eb133f48f9b844d1', 'FactionPresetUI.cs': '7d0b417b1ed28aa7f6d9ef44959c5aaf87d8b72477d04004a5944d8768941fa7', 'Geometry.cs': 'ac9d207e38bae60044bc6b19d1f705af5b72fa7b8561200f9cb3a8696cc59738', 'GeometryHooks.cs': 'aa6ef3861fa222829288193a8136d544f890ec8a5e0d422cebc93be041f04767', 'LegacyBiomeUI.cs': 'c16cdec01897029d02460c0e0225d0a34a3805fa0b302f5e3e87f19665fe3f03', 'LegacyProfiles.cs': '81fc271cef069a3a5f8bb94f7acc4d8802b1bde7e351e6495b35fcf4c5900e7b', 'Rp2WorldPresetArchive.cs': 'd8969e668ff66b4f378cbcf0a88f9ac0d505d88c35a06aeada1e56292014439b', 'SeaDiagnostics.cs': '3844bafc9233e563de39c91ccb07413dc146651036900074e87bca3a14cc378b', 'UiHooks.cs': 'dda5a85b75fa15f2887c099ae4b853b9a771ac85157cdeda8ed472a1a005948c', 'VanillaPlus.csproj': '4d4c1899aaa93cfca359627904bb73c5022b0791cd1736dd9b3be1e8ad72b450', 'VanillaPlusMod.cs': 'ef36542d7ab8068c092cd9cf987be0a91ad9f48ea27a976a65dde459de4501b3', 'WorldCreationPage.cs': 'f651bfdc5e847b402c2a4708be78767a9c82abe208108a707af49fad0d90785b', 'WorldDiagnostics.cs': 'c1fafedffba2dab4395d787546a94649d1bf0c607b8c3a211e7c1b0c0b8abcbc', 'WorldMetrics.cs': 'ba939ff6973ceaa62f3813ba2f4234c025c512450c1e610be0d1951b2d313476', 'WorldPresetStore.cs': '4038ffab3113170a3b944c16272d3c3ae0d34a27a7863f2d326b5bac5f3c2262', 'WorldPresetUI.cs': '0f16b48d9098dd32421a88d7d0834a87cdf7f53cf4c29fdd518bda7d6393e514'}
def extend(dest):
    for name,digest in PINNED.items():
        if hashlib.sha256((dest/name).read_bytes()).hexdigest()!=digest: raise ValueError(f"Not pinned 0.2.4 source: {name}")
    if set(PINNED)!={p.name for p in dest.glob("*.cs")} | {"VanillaPlus.csproj"}: raise ValueError("Unexpected source set")
    # AP02: quiet successful loading; real errors still use Guard.
    p=dest/'FactionPresetUI.cs'; s=p.read_text(); start=s.index('        if (added.Length > 0) {'); end=s.index('\n    }',start)
    s=s[:start]+s[end:]; p.write_text(s)
    edit(dest,'WorldPresetUI.cs',[
        ('page.ApplyWorldPreset(Store().Get(p.Name), false); Messages.Message("MH.RP2.WorldGenPresetLoaded".Translate(p.Name), MessageTypeDefOf.TaskCompletion, false);','page.ApplyWorldPreset(Store().Get(p.Name), false);'),
        ('var label = p.Name + " [RP2 / native + sea level] (" + p.SourceFile + ")";\n            options.Add(new FloatMenuOption(label, () => Guard(() => Find.WindowStack.Add(new ArchiveWindow(p, page))))','var label = p.Name + " [RP2]";\n            options.Add(new FloatMenuOption(label, () => Guard(() => LoadLegacy(p, page)))'),
        ('    private static int ParseNativeEnum(','''    private static void LoadLegacy(Rp2WorldPresetArchive profile, WorldCreationPage page)
    {
        var native = LegacyProfiles.Project(profile, ParseNativeEnum, ModsConfig.BiotechActive, ModsConfig.OdysseyActive);
        profile.CopyToArchive(ArchiveFolder);
        page.ApplyWorldPreset(native, false);
        Log.Message("[Realistic Planet MH] RP2 world profile loaded: " + profile.Name);
    }
    internal static void InspectLegacy(WorldCreationPage page)
    {
        var options = new List<FloatMenuOption>();
        foreach (var file in LegacyProfiles.Files(GenFilePaths.ConfigFolderPath, "WorldGenPresets"))
        {
            try { var p = Rp2WorldPresetArchive.Read(file); options.Add(new FloatMenuOption(p.Name, () => Guard(() => Find.WindowStack.Add(new ArchiveWindow(p, page))))); }
            catch (Exception ex) { options.Add(new FloatMenuOption(Path.GetFileName(file) + " [unreadable: " + ex.Message + "]", null)); }
        }
        Menu(options);
    }
    private static int ParseNativeEnum('''),
        ('var native = LegacyProfiles.Project(profile, ParseNativeEnum, ModsConfig.BiotechActive, ModsConfig.OdysseyActive);\n                    profile.CopyToArchive(ArchiveFolder); page.ApplyWorldPreset(native, false); Close();\n                    Messages.Message("Loaded native settings and sea level. Other RP2 settings inactive; original archived.", MessageTypeDefOf.TaskCompletion, false);','LoadLegacy(profile, page); Close();')
    ])
    # In the original menu an old profile can be selected as default. Copy into MH
    # storage without overwriting an existing name; preserve read-only source.
    edit(dest,'FactionPresetUI.cs',[
        ('Option("Set as Default...", () => { var s = Store(); Menu(s.Profiles.Select(p => ProfileOption(p, s, () => Store().SetDefault(p.Name))).ToList()); }),','Option("Set as Default...", SetDefaultMenu),'),
        ('Save a new MH profile to edit or make it the default.', 'Set as Default copies into MH; the original is never changed.'),
        ('    private static void Import()','''    private static void SetDefaultMenu()
    {
        var store = Store();
        var options = store.Profiles.Select(p => ProfileOption(p, store, () => Store().SetDefault(p.Name))).ToList();
        foreach (var file in LegacyFiles())
        {
            try
            {
                var profile = FactionPresetStore.ReadLegacy(file);
                options.Add(ProfileOption(profile, store, () => {
                    var current = Store();
                    string name = LegacyProfiles.CopyName(profile.Name, current.Contains);
                    current.Save(profile with { Name = name }, makeDefault: true);
                }, file));
            }
            catch (Exception ex) { options.Add(new FloatMenuOption(Path.GetFileName(file) + " [unreadable: " + ex.Message + "]", null)); }
        }
        Menu(options);
    }
    private static void Import()''')
    ])
    edit(dest,'WorldPresetUI.cs',[
        ('var store = Store(); Menu(store.Profiles.Select(p => ProfileOption(p, store, () => Store().SetDefault(p.Name))).ToList());','''var store = Store();
        var options = store.Profiles.Select(p => ProfileOption(p, store, () => Store().SetDefault(p.Name))).ToList();
        foreach (var file in LegacyProfiles.Files(GenFilePaths.ConfigFolderPath, "WorldGenPresets"))
        {
            try
            {
                var profile = Rp2WorldPresetArchive.Read(file);
                options.Add(new FloatMenuOption(profile.Name + " [RP2]", () => Guard(() => {
                    var native = LegacyProfiles.Project(profile, ParseNativeEnum, ModsConfig.BiotechActive, ModsConfig.OdysseyActive);
                    profile.CopyToArchive(ArchiveFolder);
                    var current = Store();
                    current.Save(native with { Name = LegacyProfiles.CopyName(native.Name, current.Contains) }, makeDefault: true);
                })) { tooltip = new TipSignal(profile.Description + "\\n" + profile.SourceFile) });
            }
            catch (Exception ex) { options.Add(new FloatMenuOption(Path.GetFileName(file) + " [unreadable: " + ex.Message + "]", null)); }
        }
        Menu(options);''')
    ])
    edit(dest,'LegacyProfiles.cs',[
        ('    public static IEnumerable<string> Files(','''    public static string CopyName(string original, Func<string,bool> exists)
    {
        original = FactionPresetStore.ValidateName(original);
        if (!exists(original)) return original;
        for (int i = 1; i < 10_000; i++)
        {
            string suffix = i == 1 ? " (RP2)" : $" (RP2 {i})";
            int length = Math.Min(original.Length,100-suffix.Length);
            if (length < original.Length && char.IsHighSurrogate(original[length-1])) length--;
            string candidate = original[..length].TrimEnd() + suffix;
            if (!exists(candidate)) return candidate;
        }
        throw new InvalidOperationException("Too many profiles with the same name.");
    }
    public static IEnumerable<string> Files(''')
    ])
    # AP03: original coverage picker, original label/rows, reset semantics and direct preset flow.
    edit(dest,'WorldCreationPage.cs',[
        ('"CreateWorld".Translate() + " — Vanilla+ (experimental)"','"CreateWorld".Translate()'),
        ('string scaleLabel = grid.ToString() + (grid >= 9 ? " (large / test)" : " (test)");','string scaleLabel = grid.ToString();'),
        ('Coverage(this) = Widgets.HorizontalSlider(rect, Coverage(this), .05f, 1f, true, Coverage(this).ToStringPercent(), null, null, .05f);','''if (Widgets.ButtonText(rect, Coverage(this).ToStringPercent()))
        {
            var options = new List<FloatMenuOption>();
            for (int i = 1; i <= 20; i++)
            {
                float value = i / 20f;
                options.Add(new FloatMenuOption(value.ToStringPercent(), () => Coverage(this) = value));
            }
            Find.WindowStack.Add(new FloatMenu(options));
        }'''),
        ('rightColumn.y += 20f; rightColumn.height -= 20f;\n            Rect adjustedRightColumn = new Rect(rightColumn.x, rightColumn.y, rightColumn.width - 24f, rightColumn.height);',
         'Rect adjustedRightColumn = new Rect(rightColumn.x, rightColumn.y + 54f, rightColumn.width - 24f, Math.Max(0f, rightColumn.height - 54f));'),
        ('float buttonY = rightColumn.y - 40f;', 'float buttonY = rightColumn.y + 20f;'),
        ('height += 40f; // World Type','height += 40f; // Sea level'),
        ('Coverage(this) = 1f;\n        if (initialized)', '// Keep the native coverage when ignoring presets.\n        if (initialized)'),
        ('if (initialized) FactionPresetUI.State(Factions(this)); // Explicit reset stays neutral.','if (initialized) { var state = FactionPresetUI.State(Factions(this)); state.LoadedName = null; state.LoadedDefNames = null; }'),
        ('height += 40f; // Seed\n        height += 40f; // Scale','height += 40f; // Seed\n        height += 40f; // Randomize\n        height += 40f; // Scale'),
        ('height += 75f;','height += 35f;'),
        ('    private void ResetAll() => Reset(); // Native Reset and the MH postfix restore defaults.','''    private void ResetAll()
    {
        Reset();
        Coverage(this) = 1f;
        ApplyDefaults();
    }'''),
        ('new FloatMenuOption("RP2 climate / hydrology: inactive in Vanilla+", null),','new FloatMenuOption("MH.RP2.Climate".Translate() + " (inactive)", null),'),
        ('new FloatMenuOption("RP2 biome profiles (read-only archive)...", () => WorldPresetUI.Guard(LegacyBiomeUI.Open))','new FloatMenuOption("MH.RP2.Biomes".Translate() + " (read-only)", () => WorldPresetUI.Guard(LegacyBiomeUI.Open)),\n                new FloatMenuOption("Inspect RP2 world profiles...", () => WorldPresetUI.Guard(() => WorldPresetUI.InspectLegacy(this)))'),
        ('new FloatMenuOption("Reset Vanilla defaults (ignore presets)", () => { ResetAll(); SoundDefOf.Tick_Tiny.PlayOneShotOnCamera(null); })','new FloatMenuOption("MH.RP2.ResetAll".Translate(), () => { ResetAll(); SoundDefOf.Tick_Tiny.PlayOneShotOnCamera(null); }), new FloatMenuOption("Reset Vanilla defaults (ignore presets)", () => { Reset(); SoundDefOf.Tick_Tiny.PlayOneShotOnCamera(null); })'),
        ('true, "Inactive (Vanilla)", null, null, step)','true, label + " (inactive)", null, null, step)')
    ])

p=pathlib.Path(sys.argv[1])
extend(p)
shutil.copyfile(HERE/'Mountains.cs',p/'Mountains.cs')
edit(p,'VanillaPlus.csproj',[('<Compile Include="Geometry.cs" />','<Compile Include="Geometry.cs" /><Compile Include="Mountains.cs" />')])
edit(p,'VanillaPlusMod.cs',[('UiHooks.Install();','UiHooks.Install(); Mountains.Install();')])
edit(p,'GeometryHooks.cs',[('0.2.4 AP05','0.2.8 AP06'),('    internal static void ApplyElevation','''    internal static GeometryRequest? SurfaceRequest(PlanetLayer layer) =>
        active is { RootGrid: {} grid } state && state.Gate.Applied &&
        ReferenceEquals(Find.WorldGrid,grid) && ReferenceEquals(grid.Surface,layer) ? state.Request : null;
    internal static void ApplyElevation''')])
edit(p,'Geometry.cs',[('    public int Grid { get; }','''    internal float MountainHeight = 1f, MountainFrequency = 1f;
    public int Grid { get; }''')])
with (p/'Geometry.cs').open('a') as f:f.write('''
public static class MountainMath
{
    // RimWorld 1.7 selects mountains for small distance values. Independent of tile count.
    public static double Range(double distance,float frequency) => frequency==0 ? 1 : distance/frequency;
    public static double Height(double elevation,double distance,float height) =>
        elevation<=0 || height==1 || distance>=0.235 ? elevation :
        elevation*(1+(height-1)*Math.Clamp((0.235-distance)/0.115,0,1));
}
''')
edit(p,'WorldCreationPage.cs',[
('    private SeaLevel seaLevel','    private float mountainHeight=1f, mountainFrequency=1f;\n    private SeaLevel seaLevel'),
('Coverage(this), seaLevel);','Coverage(this), seaLevel, mountainHeight, mountainFrequency);'),
('seaLevel = SeaLevel.Normal; archiveDigest','mountainHeight=mountainFrequency=1f; seaLevel = SeaLevel.Normal; archiveDigest'),
('seaLevel, archiveDigest);','seaLevel, archiveDigest, mountainHeight, mountainFrequency);'),
('seaLevel = p.SeaLevel;', 'mountainHeight=p.MountainHeight; mountainFrequency=p.MountainFrequency; seaLevel = p.SeaLevel;'),
('float Coverage, SeaLevel SeaLevel);','float Coverage, SeaLevel SeaLevel, float Height, float Frequency);'),
('s.Name, s.SeaLevel); }','s.Name, s.SeaLevel); __state.MountainHeight=s.Height; __state.MountainFrequency=s.Frequency; }'),
('LockedSlider(rect, 1f, .5f, 1.5f, "100%", .05f);','mountainHeight=Widgets.HorizontalSlider(rect,mountainHeight,.5f,1.5f,true,mountainHeight.ToStringPercent(),null,null,.05f);'),
('LockedSlider(rect, 1f, 0f, 2f, "100%", .05f);\n        TooltipHandler.TipRegion(new Rect(0f, single, 150f, 30f), "MH.RP2.MountainFrequencyTip"', 'mountainFrequency=Widgets.HorizontalSlider(rect,mountainFrequency,0f,2f,true,mountainFrequency.ToStringPercent(),null,null,.05f);\n        TooltipHandler.TipRegion(new Rect(0f, single, 150f, 30f), "MH.RP2.MountainFrequencyTip"')])
edit(p,'WorldPresetStore.cs',[
('string? ArchiveDigest = null);','string? ArchiveDigest = null, float MountainHeight=1f, float MountainFrequency=1f);'),
('e.Attribute("archiveDigest") : null));','e.Attribute("archiveDigest") : null, (float?)e.Attribute("mountainHeight") ?? 1f, (float?)e.Attribute("mountainFrequency") ?? 1f));'),
('        if (!Enum.IsDefined(p.SeaLevel)', '''        if (!float.IsFinite(p.MountainHeight) || !float.IsFinite(p.MountainFrequency) || p.MountainHeight is < .5f or > 1.5f || p.MountainFrequency is < 0f or > 2f) throw new InvalidDataException("Invalid mountain settings");
        if (!Enum.IsDefined(p.SeaLevel)'''),
('e.Add(new XAttribute("seaLevel",','e.Add(new XAttribute("mountainHeight",p.MountainHeight),new XAttribute("mountainFrequency",p.MountainFrequency));\n            e.Add(new XAttribute("seaLevel",')])

declared=[n.attrib['Include'] for n in ET.parse(p/'VanillaPlus.csproj').getroot().iter('Compile')]
if len(declared)!=19 or set(declared)!=(set(PINNED)-{'VanillaPlus.csproj'})|{'Mountains.cs'} or set(declared)!={f.name for f in p.glob('*.cs')}:
    raise ValueError('Unexpected 0.2.8 sources')
for name in declared:
    src=(p/name).read_text()
    for marker in ('PausedOrbit','ZoomDecision','DrawMapMesh','SectionThreadManager','ShipsHaveInsides','MeshRecalculateHelper','CameraPlus','Task.WaitAll','SaveOurShip2'):
        if marker in src: raise ValueError(f'Unexpected runtime hook {marker} in {name}')
