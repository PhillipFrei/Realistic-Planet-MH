import prepare_0210
from prepare_028 import p,HERE,edit,shutil
shutil.copyfile(HERE/'CaveIntegration.cs',p/'CaveIntegration.cs')
edit(p,'VanillaPlus.csproj',[('<Compile Include="Mountains.cs" />','<Compile Include="Mountains.cs" /><Compile Include="CaveIntegration.cs" />')])
with (p/'Geometry.cs').open('a') as f:f.write('\n'+(HERE/'CaveThreshold.cs').read_text())
edit(p,'Geometry.cs',[('    public int Grid { get; }','    internal float Caves=1f;\n    public int Grid { get; }')])
edit(p,'GeometryHooks.cs',[
('0.2.10 AP09','0.2.11 AP10'),
('        internal WorldGrid? RootGrid;', '        internal WorldGrid? RootGrid;\n        internal CaveThreshold? Caves;'),
('        if (__state != null && ReferenceEquals(active, __state)) active = null;', '''        if (__state != null && ReferenceEquals(active, __state))
        {
            try { EndCaves(); } finally { active=null; }
        }'''),
('    internal static void ApplyElevation(','''    internal static void EndCaves()
    {
        if(active?.Caves is not {} scope) return;
        scope.Dispose();
        active.Caves=null;
    }
    internal static void ApplyElevation('''),
('        if (state == null || !state.Elevation.Enabled','''        if (state!=null && SurfaceRequest(layer) is {} request && state.Caves==null)
            state.Caves=CaveIntegration.Start(request.Caves);
        if (state == null || !state.Elevation.Enabled''')])
edit(p,'Mountains.cs',[('        float frequency=request.MountainFrequency','        GeometryHooks.EndCaves();\n        float frequency=request.MountainFrequency')])
edit(p,'WorldPresetStore.cs',[
('AxialTilt Tilt=AxialTilt.Normal);','AxialTilt Tilt=AxialTilt.Normal, float Caves=1f);'),
('e.Attribute("axialTilt") ?? "Normal")));','e.Attribute("axialTilt") ?? "Normal"), (float?)e.Attribute("caveSystems") ?? 1f));'),
('        if (!Enum.IsDefined(p.Tilt))','        if (!CaveThreshold.Valid(p.Caves)) throw new InvalidDataException("Invalid cave density");\n        if (!Enum.IsDefined(p.Tilt))'),
('e.Add(new XAttribute("axialTilt",','e.Add(new XAttribute("caveSystems",p.Caves));\n            e.Add(new XAttribute("axialTilt",')])
edit(p,'LegacyProfiles.cs',[('Field("axialTilt","Normal"))));','Field("axialTilt","Normal")), Caves: XmlConvert.ToSingle(Field("caveSystems","1"))));')])
edit(p,'WorldCreationPage.cs',[
("    private AxialTilt tilt=", "    private float caves=1f;\n    private AxialTilt tilt="),
('        opened = true;', '        opened = true;\n        CaveIntegration.Bind();'),
('seaLevel, mountainHeight, mountainFrequency, riverDensity, ancientRoadDensity, factionRoadDensity, tilt);','seaLevel, mountainHeight, mountainFrequency, riverDensity, ancientRoadDensity, factionRoadDensity, tilt, caves);'),
('archiveDigest, mountainHeight, mountainFrequency, riverDensity, ancientRoadDensity, factionRoadDensity, tilt);','archiveDigest, mountainHeight, mountainFrequency, riverDensity, ancientRoadDensity, factionRoadDensity, tilt, caves);'),
('tilt=AxialTilt.Normal; riverDensity=', 'caves=1f; tilt=AxialTilt.Normal; riverDensity='),
('tilt=p.Tilt;', 'caves=p.Caves; tilt=p.Tilt;'),
('float FactionRoadDensity, AxialTilt Tilt);','float FactionRoadDensity, AxialTilt Tilt, float Caves);'),
('__state.Tilt=s.Tilt;', '__state.Tilt=s.Tilt; __state.Caves=s.Caves;'),
("// GL's cave system generation uses RP2's actual terrain data via translation layer","// GL computes caves during hilliness setup, before MH wraps terrain noise."),
('''        LockedSlider(rect, 1f, 0f, 2f, "100%", .05f);
        TooltipHandler.TipRegion(new Rect(0f, single, 150f, 30f), "RP2 settings inactive in Vanilla+.");
    }

    private void DoInsectTerritoryScaleSlider''','''        if (!CaveIntegration.Available)
        {
            Widgets.Label(rect,"Unavailable (GL build)");
            TooltipHandler.TipRegion(rect,"Cave settings are preserved but require the verified Geological Landforms build.");
            return;
        }
        caves=Widgets.HorizontalSlider(rect,caves,0f,2f,true,caves.ToStringPercent(),null,null,.05f);
        TooltipHandler.TipRegion(new Rect(0f,single,rect.xMax,30f),"Geological Landforms cave systems during generation. 100% leaves GL unchanged. This does not control all caves.");
    }

    private void DoInsectTerritoryScaleSlider''')])
edit(p,'Rp2WorldPresetArchive.cs',[('annual temperature tilt.', 'annual temperature tilt and GL cave systems when supported.')])
