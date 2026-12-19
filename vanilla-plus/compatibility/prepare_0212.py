import prepare_0211
from prepare_028 import p,HERE,edit,shutil
shutil.copyfile(HERE/'DensityHooks0212.cs',p/'DensityHooks.cs')
edit(p,'GeometryHooks.cs',[('0.2.11 AP10','0.2.12 AP11')])
s=(p/'Geometry.cs').read_text()
edit(p,'Geometry.cs',[
(s[s.index('    public static int Minimum('):s.index('\n}',s.index('    public static int Minimum('))],'''    // Kothliim RP2 4c070862, Patch_WorldGen_Densities and WorldGenerationOrchestrator, CC BY-NC-SA 4.0.
    public static float Scale(float value,float factor)=>factor==1f?value:value*factor;
    public static float Cutoff(float chance,float factor)=>chance/Math.Max(.001f,factor);'''),
(s[s.index('    public static double Height('):s.index('\n}',s.index('    public static double Height('))],'''    public static double Height(double elevation,float height) =>
        elevation<=0 || height==1 ? elevation : elevation*height;''')])
edit(p,'Mountains.cs',[('Relief(elevation,adjusted,height)','Relief(elevation,height)'),('Relief(ModuleBase elevation,ModuleBase ranges,float height)','Relief(ModuleBase elevation,float height)'),('ranges.GetValue(x,y,z),height','height')])
edit(p,'LegacyProfiles.cs',[('        return WorldPresetStore.Validate(new NativeWorldPreset(','''        // Original RP2 ClimateConfiguration and WorldGenPresetManager migration.
        var climate=root.Element("climateConfig");
        float Setting(string key,float fallback)
        {
            if(climate==null) return fallback;
            var fields=climate.Elements(key).ToArray();
            if(fields.Length==0) return fallback;
            if(fields.Length!=1 || fields[0].HasElements) throw new InvalidDataException("Invalid RP2 setting: "+key);
            return XmlConvert.ToSingle(fields[0].Value);
        }
        float frequency=Setting("mountainousness",1f);
        foreach(float bias in new[]{Setting("hillinessBias",0f),XmlConvert.ToSingle(Field("hillinessBias","0"))})
        {
            if(!float.IsFinite(bias)) throw new InvalidDataException("Invalid hillinessBias");
            if(frequency==1f && bias!=0f) frequency=Math.Clamp(1f+bias,0f,2f);
        }
        return WorldPresetStore.Validate(new NativeWorldPreset('''),('archive.Digest, RiverDensity:', 'archive.Digest, MountainHeight: Setting("mountainHeight",1f), MountainFrequency: frequency, RiverDensity:')])
edit(p,'WorldCreationPage.cs',[
(' + (ancientRoadDensity==0f ? " (off)" : $" Minimum sites per route: {DensityMath.Minimum(4,ancientRoadDensity)}.")',' + " Also scales ancient sites. At 0% no ancient sites are generated."'),
('population editing is locked; integration verification pending (AP11).','population is controlled by Faction Control.'),
('RP2 settings inactive in Vanilla+. This control is not applied.','Unavailable in this configuration. This value has no effect.')])
edit(p,'Rp2WorldPresetArchive.cs',[('sea level, river','sea level, mountain height and frequency, river')])
edit(p,'WorldPresetUI.cs',[(r'\nRivers {p.RiverDensity',r'\nHeight {p.MountainHeight:P0}, frequency {p.MountainFrequency:P0}, tilt {p.Tilt}, caves {p.Caves:P0} (requires compatible GL)\nRivers {p.RiverDensity')])
