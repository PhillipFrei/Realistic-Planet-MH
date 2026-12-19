using RealisticPlanetMH.Presets;
using RealisticPlanetMH.VanillaPlus;
using System.Globalization;
var temp=Directory.CreateTempSubdirectory();
try{
 var f=Path.Combine(temp.FullName,"test.xml");
 int n=0;
 void Require(bool ok){if(!ok)throw new Exception($"case {n}");}
 void Reject(Action a){try{a();}catch(InvalidOperationException){return;}throw new Exception("Missing guard");}
 foreach(var culture in new[]{"de-DE","en-US"})
 foreach(var sea in Enum.GetValues<SeaLevel>())
 foreach(var tilt in Enum.GetValues<AxialTilt>())
 foreach(var scale in new[]{0f,1f,2f})
 foreach(var dlc in new[]{0,1,2,3}){
   CultureInfo.CurrentCulture=new CultureInfo(culture);
   bool bio=(dlc&1)!=0,ody=(dlc&2)!=0;
   var p=new NativeWorldPreset("Probe","Ä & <Test>",123,5+n%7,3,3,3,bio?.05f:null,ody?3:null,n%2==0,"AP12-"+n%3,"Welt Ä",new[]{.05f,.3f,1f}[n%3],sea,null,.5f+scale/2,scale,scale,scale,scale,tilt,scale);
   new WorldPresetStore(f).Save(p,overwrite:true,makeDefault:true);
   CultureInfo.CurrentCulture=new CultureInfo(culture=="de-DE"?"en-US":"de-DE");
   var s=new WorldPresetStore(f);
   Require(s.DefaultName=="Probe" && s.Get("Probe")==WorldPresetStore.Validate(p));
   WorldPresetStore.ValidateApplication(p,bio,ody,true,3);
   Reject(()=>WorldPresetStore.ValidateApplication(p,bio,ody,true,4));
   if(bio||ody)Reject(()=>WorldPresetStore.ValidateApplication(p,false,false,false,3));
   s.Rename("Probe","Kopie");
   Require(new WorldPresetStore(f).DefaultName=="Kopie");
   s.Delete("Kopie");
   Require(new WorldPresetStore(f).DefaultName==null);
   n++;
 }
 Console.WriteLine($"PASS {n} combined preset cases");
}finally{temp.Delete(true);}
