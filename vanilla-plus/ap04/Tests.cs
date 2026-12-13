using RealisticPlanetMH.Presets;
using RealisticPlanetMH.VanillaPlus;
using System.Xml.Linq;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
void Reject(Action a,string name){try{a();}catch(Exception){checks++;return;}throw new Exception("Accepted: "+name);}
var root=Path.Combine(Path.GetTempPath(),"mh-ap04-tests-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(root);
try {
 string FileAt(string folder,string name,string xml){var d=Path.Combine(root,folder);Directory.CreateDirectory(d);var p=Path.Combine(d,name);File.WriteAllText(p,xml);return p;}
 const string raw="<WorldGenPreset><name>Test</name><subcount>7</subcount><planetCoverage>1</planetCoverage><rainfall>High</rainfall><temperature>Cold</temperature><population>Normal</population><pollution>0.2</pollution><landmarkDensity>Crowded</landmarkDensity><includeSeedAndName>True</includeSeedAndName><seedString>paprika</seedString><planetName>World</planetName><mountains>999</mountains><climateConfig><oceanEvapCoeff>1000</oceanEvapCoeff></climateConfig><unknown>KEEP</unknown></WorldGenPreset>";
 var orig=FileAt("RealisticPlanets_WorldGenPresets","test.xml",raw); var mh=FileAt("RealisticPlanetMH_RP2_WorldGenPresets","TEST.xml",raw.Replace("<subcount>7","<subcount>8"));
 var second=FileAt("RealisticPlanets_WorldGenPresets","defaults.xml","<WorldGenPreset/>");
 Check(LegacyProfiles.Files(root,"WorldGenPresets").SequenceEqual(new[]{mh,second}),"MH priority");
 var a=Rp2WorldPresetArchive.Read(orig);
 int EnumValue(string key,string value)=>value switch{"Normal"=>3,"High"=>5,"Cold"=>1,"Crowded"=>6,_=>throw new InvalidDataException(key)};
 var p=LegacyProfiles.Project(a,EnumValue,true,true);
 Check(p.Grid==7&&p.Coverage==1f&&p.Rainfall==5&&p.Temperature==1&&p.Population==3,"native values");
 Check(p.Pollution==.2f&&p.Landmarks==6,"DLC values"); Check(p.Seed=="paprika"&&p.PlanetName=="World","identity");
 var noDlc=LegacyProfiles.Project(a,EnumValue,false,false);Check(noDlc.Pollution==null&&noDlc.Landmarks==null,"DLC gating");
 var defaults=LegacyProfiles.Project(Rp2WorldPresetArchive.Read(second),EnumValue,true,true);Check(defaults.Grid==10&&defaults.Coverage==.3f&&defaults.Rainfall==3&&defaults.Pollution==.05f,"omitted Scribe defaults");
 Check(!defaults.IncludeSeedAndName&&defaults.Seed==""&&defaults.PlanetName=="","identity off");
 var archive=a.CopyToArchive(Path.Combine(root,"archive")); Check(File.ReadAllBytes(archive).SequenceEqual(File.ReadAllBytes(orig)),"lossless raw archive");
 Check(a.CopyToArchive(Path.Combine(root,"archive"))==archive,"idempotent archive");
 var own=Path.Combine(root,"own","world.xml");var store=new WorldPresetStore(own);
 foreach(int grid in Enumerable.Range(5,7))foreach(float coverage in new[]{.05f,.3f,.5f,1f}){var q=p with{Name=$"{grid}-{coverage}",Grid=grid,Coverage=coverage};store.Save(q);Check(new WorldPresetStore(own).Get(q.Name)==q,"coverage roundtrip");}
 Check((string?)XDocument.Load(own).Root!.Attribute("version")=="2","schema v2");
 store.SetDefault("7-1");Check(new WorldPresetStore(own).DefaultName=="7-1","default");store.Rename("7-1","renamed");Check(new WorldPresetStore(own).DefaultName=="renamed","rename default");store.Delete("renamed");Check(new WorldPresetStore(own).DefaultName==null,"delete default");
 var old=FileAt("previous","world.xml","<MhNativeWorldPresets version='1'><Preset name='old' savedDateTicks='0' mode='Vanilla' coverage='1' grid='7' rainfall='3' temperature='3' population='3' includeSeedAndName='false'/></MhNativeWorldPresets>"); Check(new WorldPresetStore(old).Get("old").Coverage==1f,"old schema");
 foreach(float v in new[]{float.NaN,float.PositiveInfinity,0f,.01f,1.1f}) Reject(()=>WorldPresetStore.Validate(p with{Coverage=v}),"invalid coverage");
 Reject(()=>LegacyProfiles.Project(Rp2WorldPresetArchive.Read(FileAt("bad","enum.xml",raw.Replace("<rainfall>High","<rainfall>INVALID"))),EnumValue,true,true),"invalid enum");
 Reject(()=>Rp2WorldPresetArchive.Read(FileAt("bad","dtd.xml","<!DOCTYPE WorldGenPreset [<!ENTITY x 'bad'>]><WorldGenPreset>&x;</WorldGenPreset>")),"DTD");
 Reject(()=>WorldPresetStore.ValidateApplication(p,true,true,true,0),"population locked");
 var faction=FileAt("RealisticPlanets_FactionPresets","a.xml","<FactionSetupPreset><name>A</name><factionDefNames><li>F1</li><li>F2</li></factionDefNames></FactionSetupPreset>");var f=FactionPresetStore.ReadLegacy(faction);Check(f.DefNames.SequenceEqual(new[]{"F1","F2"}),"legacy faction");
 var fs=new FactionPresetStore(Path.Combine(root,"own","factions.xml"));fs.Save(f);fs.Delete(f.Name);Check(File.Exists(faction),"original faction intact");
 var b=FileAt("RealisticPlanets_BiomePresets/Desert","a.xml","<PerBiomePreset><data>KEEP</data></PerBiomePreset>");Check(LegacyProfiles.BiomeFiles(root).Contains(b),"per-biome discovery"); var bc=LegacyProfiles.CopyRaw(b,Path.Combine(root,"biome-archive"));Check(File.ReadAllBytes(b).SequenceEqual(File.ReadAllBytes(bc)),"biome archive exact");
 if(!OperatingSystem.IsWindows()){var link=Path.Combine(root,"redirected");Directory.CreateSymbolicLink(link,Path.GetDirectoryName(orig)!);Reject(()=>new WorldPresetStore(Path.Combine(link,"new.xml")).Save(p),"redirected folder");}
 Check(File.ReadAllText(orig)==raw,"original world unchanged");Check(File.ReadAllText(mh)==raw.Replace("<subcount>7","<subcount>8"),"MH 0.2.1 unchanged");
 using(var req=GeometryRequest.Begin(7,1,"World")){Check(req.Name=="World"&&GeometryRequest.Consume()==req,"name geometry request");}
 Check(GeometryRequest.Current==null,"scope cleanup");
 Console.WriteLine($"PASS AP04: {checks} portable profile/geometry checks (synthetic XML; not in-game Scribe).");
} finally {Directory.Delete(root,true);}
