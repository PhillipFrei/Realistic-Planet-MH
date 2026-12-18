using RealisticPlanetMH.VanillaPlus;
using RealisticPlanetMH.Presets;
int n=0;
void Check(bool ok){if(!ok)throw new Exception("Tilt test "+n);n++;}
var dir=Directory.CreateTempSubdirectory();
try{
 var f=Path.Combine(dir.FullName,"rp2.xml");
 NativeWorldPreset Load(string val){
 File.WriteAllText(f,"<WorldGenPreset><name>Test</name><subcount>7</subcount>"+val+"</WorldGenPreset>");
 return LegacyProfiles.Project(Rp2WorldPresetArchive.Read(f),(a,b)=>3,false,false);}
 Check(Load("").Tilt==AxialTilt.Normal);
 foreach(var t in Enum.GetValues<AxialTilt>()){
 Check(AxialTiltDegrees.GetTiltDegrees(t)==11.25f*(int)t);
 var preset=Load($"<axialTilt>{t}</axialTilt>");
 Check(preset.Tilt==t && Load($"<axialTilt>{(int)t}</axialTilt>").Tilt==t);
 var path=Path.Combine(dir.FullName,t+".xml");new WorldPresetStore(path).Save(preset);
 Check(new WorldPresetStore(path).Get("Test")==preset);
 var doc=System.Xml.Linq.XDocument.Load(path);doc.Root!.Elements().First().Attribute("axialTilt")!.Remove();doc.Save(path);
 Check(new WorldPresetStore(path).Get("Test").Tilt==AxialTilt.Normal);
 for(int i=0;i<=90;i++){
 var y=100*Math.Sin(i*Math.PI/180);float x=TiltClimate.Offset(y,100,t);
 Check(float.IsFinite(x)&&x==TiltClimate.Offset(-y,100,t));
 Check(Math.Abs(x-AxialAnnualInsolation.TemperatureOffset(i,AxialTiltDegrees.GetTiltDegrees(t)))<.0001);
 if(t==AxialTilt.Normal)Check(x==0);
 }
 Console.WriteLine($"{t}: equator {TiltClimate.Offset(0,100,t):F2}, pole {TiltClimate.Offset(100,100,t):F2}");
 }
 foreach(var bad in new[]{"","-1","5","undefined","NaN"}){
 try{TiltClimate.Parse(bad);throw new Exception("invalid accepted");}catch(InvalidDataException){n++;}}
 Console.WriteLine($"PASS {n} tilt checks");
}finally{dir.Delete(true);}
