import prepare_029
from prepare_029 import p,HERE,edit
astro=HERE.parents[1]/'third_party/RP2.Portable/Astronomy'
with (p/'Geometry.cs').open('a') as f:
    for name in ['AxialTilt','AxialTiltDegrees','AxialAnnualInsolation']:
        src=(astro/(name+'.cs')).read_text()
        f.write('\n// AP09: combined into the generation namespace.\n'+src.replace('using System;','').replace('namespace RealisticPlanetMH.Rp2Port.Astronomy;','')+'\n')
    f.write("""
public static class TiltClimate
{
    public static AxialTilt Parse(string s) => s switch {
        "VeryLow" or "0"=>AxialTilt.VeryLow, "Low" or "1"=>AxialTilt.Low,
        "Normal" or "2"=>AxialTilt.Normal, "High" or "3"=>AxialTilt.High,
        "VeryHigh" or "4"=>AxialTilt.VeryHigh, _=>throw new InvalidDataException("Invalid axial tilt")};
    public static float Offset(double y,double radius,AxialTilt tilt)
    {
        if(tilt==AxialTilt.Normal) return 0f;
        if(!double.IsFinite(y)||!double.IsFinite(radius)||radius<=0 || !Enum.IsDefined(tilt))
            throw new InvalidDataException("Invalid tilt coordinates");
        float latitude=(float)(Math.Asin(Math.Clamp(y/radius,-1,1))*180/Math.PI);
        return AxialAnnualInsolation.TemperatureOffset(latitude,AxialTiltDegrees.GetTiltDegrees(tilt));
    }
}
""")
edit(p,'Geometry.cs',[('    public int Grid { get; }','    internal AxialTilt Tilt=AxialTilt.Normal;\n    public int Grid { get; }')])
edit(p,'GeometryHooks.cs',[('0.2.9 AP07-08','0.2.10 AP09')])
edit(p,'Mountains.cs',[
('    internal static void Install()', '''    static readonly FieldInfo Temperature=AccessTools.Field(typeof(WorldGenStep_Terrain),"noiseTemperatureOffset");
    internal static bool TiltAvailable=>Temperature?.FieldType==typeof(ModuleBase) && !Temperature.IsInitOnly;
    private sealed class TiltNoise(ModuleBase source,double radius,AxialTilt tilt):ModuleBase(0)
    {
        public override double GetValue(double x,double y,double z)=>
            source.GetValue(x,y,z)+TiltClimate.Offset(y,radius,tilt);
    }
    internal static void Install()'''),
('ModuleBase NewElev);','ModuleBase NewElev, ModuleBase? OldTemp, ModuleBase? NewTemp);'),
('if (frequency==1f && height==1f) return;', '''bool applyTilt=request.Tilt!=AxialTilt.Normal && TiltAvailable;
        if (frequency==1f && height==1f && !applyTilt) return;'''),
('__state=new(lines,elevation,adjusted,relief);','''var oldTemp=applyTilt ? (ModuleBase?)Temperature.GetValue(__instance) : null;
        var newTemp=oldTemp==null ? null : new TiltNoise(oldTemp,__1.Radius,request.Tilt);
        __state=new(lines,elevation,adjusted,relief,oldTemp,newTemp);
        if(newTemp!=null) {
            Temperature.SetValue(__instance,newTemp);
            Log.Message($"[MH AP09] Annual temperature tilt: {request.Tilt}");
        }'''),
('        if (s.NewLines!=s.Lines','        if(s.NewTemp!=null && ReferenceEquals(Temperature.GetValue(__instance),s.NewTemp)) Temperature.SetValue(__instance,s.OldTemp);\n        if (s.NewLines!=s.Lines')])
edit(p,'WorldPresetStore.cs',[
('float FactionRoadDensity=1f);','float FactionRoadDensity=1f, AxialTilt Tilt=AxialTilt.Normal);'),
('e.Attribute("factionRoadDensity") ?? 1f));','e.Attribute("factionRoadDensity") ?? 1f, TiltClimate.Parse((string?)e.Attribute("axialTilt") ?? "Normal")));'),
('        if (!DensityMath.Valid(p.RiverDensity)', '        if (!Enum.IsDefined(p.Tilt)) throw new InvalidDataException("Invalid axial tilt");\n        if (!DensityMath.Valid(p.RiverDensity)'),
('e.Add(new XAttribute("riverDensity",','e.Add(new XAttribute("axialTilt",p.Tilt.ToString()));\n            e.Add(new XAttribute("riverDensity",')])
edit(p,'LegacyProfiles.cs',[('using System.Xml;', 'using System.Xml;\nusing RealisticPlanetMH.VanillaPlus;'),('Field("factionRoadDensity","1"))));','Field("factionRoadDensity","1")), Tilt: TiltClimate.Parse(Field("axialTilt","Normal"))));')])
edit(p,'WorldCreationPage.cs',[
('    private float riverDensity=', '    private AxialTilt tilt=AxialTilt.Normal;\n    private float riverDensity='),
('seaLevel, mountainHeight, mountainFrequency, riverDensity, ancientRoadDensity, factionRoadDensity);','seaLevel, mountainHeight, mountainFrequency, riverDensity, ancientRoadDensity, factionRoadDensity, tilt);'),
('archiveDigest, mountainHeight, mountainFrequency, riverDensity, ancientRoadDensity, factionRoadDensity);','archiveDigest, mountainHeight, mountainFrequency, riverDensity, ancientRoadDensity, factionRoadDensity, tilt);'),
('riverDensity=ancientRoadDensity=', 'tilt=AxialTilt.Normal; riverDensity=ancientRoadDensity='),
('riverDensity=p.RiverDensity;', 'tilt=p.Tilt; riverDensity=p.RiverDensity;'),
('float FactionRoadDensity);','float FactionRoadDensity, AxialTilt Tilt);'),
('__state.FactionRoadDensity=s.FactionRoadDensity;', '__state.FactionRoadDensity=s.FactionRoadDensity; __state.Tilt=s.Tilt;'),
('''        LockedSlider(rect, 2f, 0f, 4f, "MH.RP2.AxialTilt_Normal".Translate(), 1f);
        TooltipHandler.TipRegion(new Rect(0f, single, 150f, 30f), "RP2 settings inactive in Vanilla+.");''','''        if(!Mountains.TiltAvailable) { LockedSlider(rect,2f,0f,4f,"Unavailable",1f); return; }
        string label=tilt==AxialTilt.Normal ? "MH.RP2.AxialTilt_Normal".Translate().ToString() : $"{AxialTiltDegrees.GetTiltDegrees(tilt):0.##}°";
        tilt=(AxialTilt)Mathf.RoundToInt(Widgets.HorizontalSlider(rect,(float)tilt,0f,4f,true,label,null,null,1f));
        TooltipHandler.TipRegion(new Rect(0f,single,rect.xMax,30f),"Annual mean temperature by latitude during world creation only. Day length and seasonal swings stay native. 22.5° keeps native temperatures.");''')])
edit(p,'Rp2WorldPresetArchive.cs',[('river and road densities.', 'river and road densities, annual temperature tilt.')])
