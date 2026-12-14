using RealisticPlanetMH.Presets;
using RealisticPlanetMH.VanillaPlus;
using System.Xml.Linq;
int count=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;}
void Reject(Action a,string name){try{a();}catch(InvalidDataException){count++;return;}catch(InvalidOperationException){count++;return;}catch(IOException){count++;return;}throw new Exception("Accepted: "+name);}
var root=Path.Combine(Path.GetTempPath(),"mh023-ap04-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
try {
 string FileAt(string folder,string name,string xml){var d=Path.Combine(root,folder);Directory.CreateDirectory(d);var p=Path.Combine(d,name);File.WriteAllText(p,xml);return p;}
 int NativeEnum(string field,string value)=>value=="Normal"?3:throw new InvalidDataException(field);
 const string raw="<WorldGenPreset><name>Hyperion</name><subcount>7</subcount><planetCoverage>1</planetCoverage><seaLevel>Low</seaLevel><includeSeedAndName>false</includeSeedAndName><seedString>paprika</seedString><planetName>Old</planetName><climateConfig><oceanEvapCoeff>123</oceanEvapCoeff></climateConfig></WorldGenPreset>";
 var old=FileAt("RealisticPlanets_WorldGenPresets","hyperion.xml",raw);
 var shadow=FileAt("RealisticPlanetMH_RP2_WorldGenPresets","HYPERION.xml",raw.Replace("<subcount>7","<subcount>8"));
 Check(LegacyProfiles.Files(root,"WorldGenPresets").Single()==shadow,"MH shadow priority");
 var archive=Rp2WorldPresetArchive.Read(old);var p=LegacyProfiles.Project(archive,NativeEnum,true,true);
 Check(p.SeaLevel==SeaLevel.Low&&p.Grid==7&&p.Coverage==1f,"Hyperion-style legacy level");
 Check(!p.IncludeSeedAndName&&p.Seed==""&&p.PlanetName=="","identity off does not disable sea level");
 Check(p.ArchiveDigest==archive.Digest,"source lineage");
 var copy=archive.CopyToArchive(Path.Combine(root,"archive"));Check(File.ReadAllBytes(old).SequenceEqual(File.ReadAllBytes(copy)),"raw archive bytes");
 var storePath=Path.Combine(root,"v3","VanillaPlusWorldPresets-v3.xml");var store=new WorldPresetStore(storePath);
 Check(store.InheritLegacyDefault,"initial inheritance");
 foreach(var l in Enum.GetValues<SeaLevel>()){
    Check(WorldPresetStore.ParseSeaLevel(l.ToString())==l,"enum name");Check(WorldPresetStore.ParseSeaLevel(((int)l).ToString())==l,"enum number");
    foreach(var spelling in new[]{l.ToString(),((int)l).ToString()}){
      var f=FileAt("variants","one.xml",raw.Replace("<seaLevel>Low</seaLevel>","<seaLevel>"+spelling+"</seaLevel>"));
      var q=LegacyProfiles.Project(Rp2WorldPresetArchive.Read(f),NativeEnum,false,false);
      Check(q.SeaLevel==l&&q.Pollution==null&&q.Landmarks==null,"legacy projection with DLC gates");
    }
    var snapshot=p with{Name=l.ToString(),SeaLevel=l};store.Save(snapshot);var read=new WorldPresetStore(storePath);
    Check(read.Get(snapshot.Name)==snapshot,"schema3 all-level roundtrip");Check(read.InheritLegacyDefault,"inherit on ordinary save");
    using var req=GeometryRequest.Begin(snapshot.Grid,snapshot.Coverage,snapshot.PlanetName,snapshot.SeaLevel);
    Check(req.SeaLevel==l&&req.Elevation.IsIdentity==(l==SeaLevel.Normal),"loaded profile request");
 }
 Check(GeometryRequest.Current==null,"request cleanup");
 var omitted=FileAt("variants","omitted.xml",raw.Replace("<seaLevel>Low</seaLevel>",""));
 Check(LegacyProfiles.Project(Rp2WorldPresetArchive.Read(omitted),NativeEnum,true,true).SeaLevel==SeaLevel.Normal,"missing legacy sea level defaults");
 foreach(var bad in new[]{"","low","-1","5","Low, Normal","1.0"," 1","999"}){
    Reject(()=>WorldPresetStore.ParseSeaLevel(bad),"strict enum");
    var f=FileAt("bad","invalid.xml",raw.Replace("<seaLevel>Low</seaLevel>","<seaLevel>"+bad+"</seaLevel>"));
    Reject(()=>LegacyProfiles.Project(Rp2WorldPresetArchive.Read(f),NativeEnum,true,true),"legacy invalid rejected");
 }
 var duplicate=FileAt("bad","duplicate.xml",raw.Replace("<seaLevel>Low</seaLevel>","<seaLevel>Low</seaLevel><seaLevel>High</seaLevel>"));
 Reject(()=>Rp2WorldPresetArchive.Read(duplicate),"duplicate legacy field");
 foreach(int version in new[]{1,2}){
    var xml=$"<MhNativeWorldPresets version='{version}' default='old'><Preset name='old' savedDateTicks='0' mode='Vanilla' coverage='1' grid='7' rainfall='3' temperature='3' population='3' includeSeedAndName='false'/></MhNativeWorldPresets>";
    var f=FileAt("previous",$"v{version}.xml",xml);var previous=new WorldPresetStore(f);
    Check(previous.Get("old").SeaLevel==SeaLevel.Normal&&previous.DefaultName=="old","older schema neutral");
    Reject(()=>previous.Save(p),"old store save forbidden");Reject(()=>previous.SetDefault(null),"old default clear forbidden");
    Reject(()=>previous.Delete("old"),"old delete forbidden");Reject(()=>previous.Rename("old","renamed"),"old rename forbidden");
    Check(File.ReadAllText(f)==xml,"older store byte unchanged");
 }
 var schema=XDocument.Load(storePath).Root!;Check((string?)schema.Attribute("version")=="3","schema3 marker");
 store.SetDefault("Low");Check(new WorldPresetStore(storePath).DefaultName=="Low"&&!new WorldPresetStore(storePath).InheritLegacyDefault,"explicit default");
 store.Rename("Low","Renamed");Check(new WorldPresetStore(storePath).DefaultName=="Renamed","renamed default");
 store.SetDefault(null);Check(!new WorldPresetStore(storePath).InheritLegacyDefault&&new WorldPresetStore(storePath).DefaultName==null,"clear disables inherited default");
 store.Delete("Renamed");Check(!new WorldPresetStore(storePath).Contains("Renamed"),"delete new only");
 Reject(()=>store.Save(p with{Name="normal"}),"case collision");
 var before=File.ReadAllBytes(storePath);
 Reject(()=>store.Save(p with{SeaLevel=(SeaLevel)9}),"invalid typed level");Reject(()=>store.Save(p with{ArchiveDigest="../unsafe"}),"invalid digest");
 Check(File.ReadAllBytes(storePath).SequenceEqual(before),"rejected saves unchanged");
 foreach(var attr in new[]{"seaLevel","archiveDigest"}){
    var malformed=XDocument.Load(storePath);var item=malformed.Root!.Elements("Preset").First();item.SetAttributeValue(attr,attr=="seaLevel"?null:"bad");
    var f=FileAt("bad",attr+".xml",malformed.ToString());Reject(()=>new WorldPresetStore(f),"schema3 bad attribute");
 }
 var conflict=XDocument.Load(storePath);conflict.Root!.SetAttributeValue("inheritLegacyDefault",true);conflict.Root.SetAttributeValue("default","Normal");
 Reject(()=>new WorldPresetStore(FileAt("bad","conflict.xml",conflict.ToString())),"conflicting defaults");
 Check(File.ReadAllText(old)==raw&&File.ReadAllText(shadow)==raw.Replace("<subcount>7","<subcount>8"),"RP2 originals unchanged");
 Check(Rp2WorldPresetArchive.Read(copy).Digest==p.ArchiveDigest,"archive retained after save/delete");
 using(var req=GeometryRequest.Begin(7,1,""))Check(req.SeaLevel==SeaLevel.Normal,"fresh neutral after legacy request");
 Console.WriteLine($"PASS AP04-023: {count} profile/schema/legacy checks (synthetic XML)");
} finally {Directory.Delete(root,true);}
