using RealisticPlanetMH.VanillaPlus;
using RealisticPlanetMH.Presets;
int n=0;
void Check(bool ok){if(!ok)throw new Exception("Density assertion "+n); n++;}
Check(DensityMath.Minimum(4,0)==int.MaxValue && DensityMath.Minimum(4,1)==4 && DensityMath.Minimum(4,2)==2);
Check(DensityMath.Extra(.015f,1)==.015f && DensityMath.Hide(.1f,1)==.1f && DensityMath.Runoff(123f,1)==123f);
for(int i=1;i<=40;i++){
 float a=(i-1)/20f,b=i/20f;
 Check(DensityMath.Minimum(4,a)>=DensityMath.Minimum(4,b));
 Check(DensityMath.Extra(.015f,a)<DensityMath.Extra(.015f,b));
 Check(DensityMath.Hide(.1f,a)>DensityMath.Hide(.1f,b));
 Check(DensityMath.Runoff(123,a)<DensityMath.Runoff(123,b));
}
var dir=Directory.CreateTempSubdirectory();
try{
 var f=Path.Combine(dir.FullName,"legacy.xml");
 NativeWorldPreset Load(string xml){
 File.WriteAllText(f,"<WorldGenPreset><name>Test</name><subcount>7</subcount>"+xml+"</WorldGenPreset>");
 var p=LegacyProfiles.Project(Rp2WorldPresetArchive.Read(f),(a,b)=>3,false,false);
 Check(File.ReadAllText(f).Contains(xml));return p;}
 var old=Load("");
 Check(old.RiverDensity==1 && old.AncientRoadDensity==1 && old.FactionRoadDensity==1);
 var preset=Load("<riverDensity>1.55</riverDensity><ancientRoadDensity>2</ancientRoadDensity><factionRoadDensity>0</factionRoadDensity>");
 Check(preset.RiverDensity==1.55f&&preset.AncientRoadDensity==2&&preset.FactionRoadDensity==0);
 var path=Path.Combine(dir.FullName,"mh.xml"); new WorldPresetStore(path).Save(preset);
 Check(new WorldPresetStore(path).Get("Test")==preset);
 foreach(var bad in new[]{float.NaN,float.PositiveInfinity,-.01f,2.01f}){
 foreach(var item in new[]{preset with{RiverDensity=bad},preset with{AncientRoadDensity=bad},preset with{FactionRoadDensity=bad}}){
 try{WorldPresetStore.Validate(item);throw new Exception("Invalid accepted");}catch(InvalidDataException){n++;}}}
 Console.WriteLine($"PASS {n} network checks");
}finally{dir.Delete(true);}
