using RealisticPlanetMH.VanillaPlus;
using RealisticPlanetMH.Presets;
int n=0;
void Check(bool ok){if(!ok)throw new Exception("Cave check "+n);n++;}
var field=typeof(Stub).GetField(nameof(Stub.Threshold))!;
Check(CaveThreshold.Begin(null,2)==null);
Check(CaveThreshold.Begin(field,1)==null && Stub.Threshold==.123f);
for(int i=0;i<=40;i++){
 float v=i/20f;
 using(var scope=CaveThreshold.Begin(field,v)){
  Check(Stub.Threshold==(v==1?.123f:v==0?1f:.4f-v*.7f));
 }
 Check(Stub.Threshold==.123f);
}
try{using var scope=CaveThreshold.Begin(field,2);throw new IOException();}catch(IOException){}
Check(Stub.Threshold==.123f);
using(var scope=CaveThreshold.Begin(field,0)){Stub.Threshold=.456f;}
Check(Stub.Threshold==.456f);
var dir=Directory.CreateTempSubdirectory();
try{
 var f=Path.Combine(dir.FullName,"rp2.xml");
 NativeWorldPreset Load(string val){
 File.WriteAllText(f,"<WorldGenPreset><name>Test</name><subcount>7</subcount>"+val+"</WorldGenPreset>");
 return LegacyProfiles.Project(Rp2WorldPresetArchive.Read(f),(a,b)=>3,false,false);}
 Check(Load("").Caves==1);
 foreach(var v in new[]{0f,.35f,1f,1.55f,2f}){
 var preset=Load("<caveSystems>"+System.Xml.XmlConvert.ToString(v)+"</caveSystems>");
 Check(preset.Caves==v);
 var path=Path.Combine(dir.FullName,v+".xml");new WorldPresetStore(path).Save(preset);
 Check(new WorldPresetStore(path).Get("Test")==preset);
 var doc=System.Xml.Linq.XDocument.Load(path);doc.Root!.Elements().First().Attribute("caveSystems")!.Remove();doc.Save(path);
 Check(new WorldPresetStore(path).Get("Test").Caves==1f);
 }
 foreach(var bad in new[]{"-1","2.1","NaN","INF"}){
 try{Load("<caveSystems>"+bad+"</caveSystems>");throw new Exception("invalid accepted");}catch(InvalidDataException){n++;}}
 Console.WriteLine($"PASS {n} cave checks");
}finally{dir.Delete(true);}
static class Stub {public static float Threshold=.123f;}
