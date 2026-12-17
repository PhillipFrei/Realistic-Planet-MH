using RealisticPlanetMH.VanillaPlus;
using RealisticPlanetMH.Presets;
void Check(bool ok){if(!ok)throw new Exception("Mountain regression");}
foreach(double x in new[]{-1d,0d,.0363,.12,.235,1d}){
 Check(MountainMath.Range(x,1)==x);
 Check(MountainMath.Range(x,0)>.235);
 Check(MountainMath.Height(1234,x,1)==1234);
 Check(MountainMath.Height(-1,x,1.5f)==-1);
 Check(MountainMath.Height(0,x,.5f)==0);
}
Check(MountainMath.Height(1000,.1,1.5f)==1500);
Check(MountainMath.Height(1000,.1,.5f)==500);
Check(MountainMath.Height(1000,.3,1.5f)==1000);
Check(MountainMath.Range(.25,2)<.235 && MountainMath.Range(.15f,.5f)>.235);
var dir=Directory.CreateTempSubdirectory();
try{
 var path=Path.Combine(dir.FullName,"test.xml");
 var s=new WorldPresetStore(path);
 var p=new NativeWorldPreset("x","",0,7,3,3,3,null,null,false,"","",1f);
 s.Save(p with {MountainHeight=1.35f, MountainFrequency=.55f});
 Check(new WorldPresetStore(path).Get("x")==p with {MountainHeight=1.35f, MountainFrequency=.55f});
 var doc=System.Xml.Linq.XDocument.Load(path);
 foreach(var e in doc.Root!.Elements()){e.Attribute("mountainHeight")!.Remove();e.Attribute("mountainFrequency")!.Remove();}
 doc.Save(path);
 Check(new WorldPresetStore(path).Get("x")==p);
 foreach(var bad in new[]{float.NaN,float.PositiveInfinity,-1f,2.1f}){
 try {WorldPresetStore.Validate(p with {MountainFrequency=bad}); throw new Exception();}catch(InvalidDataException){}
 }
 Console.WriteLine("PASS mountain controls, neutral generation, water, profile compatibility");
} finally{dir.Delete(true);}
