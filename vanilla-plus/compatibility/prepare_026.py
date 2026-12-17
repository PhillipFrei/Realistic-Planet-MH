from prepare_025 import extend,edit,HERE
import pathlib,sys,shutil
p=pathlib.Path(sys.argv[1])
extend(p)
shutil.copyfile(HERE/'Mountains.cs',p/'Mountains.cs')
edit(p,'VanillaPlus.csproj',[('<Compile Include="Geometry.cs" />','<Compile Include="Geometry.cs" /><Compile Include="Mountains.cs" />')])
edit(p,'VanillaPlusMod.cs',[('UiHooks.Install();','UiHooks.Install(); Mountains.Install();')])
edit(p,'GeometryHooks.cs',[('0.2.5-r1 AP01-04','0.2.6 AP05'),('    internal static void ApplyElevation','''    internal static GeometryRequest? SurfaceRequest(PlanetLayer layer) =>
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
