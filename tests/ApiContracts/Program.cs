using Mono.Cecil;
using System.Security.Cryptography;
var root = Path.GetFullPath(args[0]);
var game = AssemblyDefinition.ReadAssembly(Path.Combine(root, "Assembly-CSharp.dll"));
var checks = new (string Type, string Method, string[] Args)[] {
 ("RimWorld.Planet.WorldGenerator", "GenerateWorld", ["System.Single", "System.String", "RimWorld.Planet.OverallRainfall", "RimWorld.Planet.OverallTemperature", "RimWorld.Planet.OverallPopulation", "RimWorld.Planet.LandmarkDensity", "System.Collections.Generic.List`1<RimWorld.FactionDef>", "System.Single"]),
 ("RimWorld.Planet.WorldGrid", "RegisterPlanetLayer", ["RimWorld.PlanetLayerDef", "System.Nullable`1<UnityEngine.Vector3>", "System.Single", "System.Single", "System.Single", "System.Int32", "System.Single", "System.Single", "System.Nullable`1<UnityEngine.Vector3>"]),
 ("RimWorld.FactionGenerator", "GenerateFactionsIntoWorldLayer", ["RimWorld.Planet.PlanetLayer", "System.Collections.Generic.List`1<RimWorld.FactionDef>"]),
 ("RimWorld.Page_CreateWorldParams", "DoWindowContents", ["UnityEngine.Rect"]),
 ("RimWorld.Planet.PlanetLayer", "ExposeData", []),
};
Console.WriteLine($"# AP01 – API-Prüfung aus den bereitgestellten DLLs\n\nPrüfdatum (UTC): {DateTime.UtcNow:yyyy-MM-dd}. Statische Metadaten-/IL-Prüfung, kein Ingame-Test.\n");
foreach (var file in Directory.GetFiles(root, "*.dll").Order()) {
 using var a = AssemblyDefinition.ReadAssembly(file);
 Console.WriteLine($"- `{Path.GetFileName(file)}`: `{a.Name.FullName}`; SHA-256 `{Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(file)))}`");
 if (Path.GetFileName(file)=="Assembly-CSharp.dll") {
  Console.WriteLine("  - Zielframework: " + a.CustomAttributes.FirstOrDefault(x=>x.AttributeType.Name=="TargetFrameworkAttribute")?.ConstructorArguments[0].Value);
  Console.WriteLine("  - Referenzen: " + string.Join(", ", a.MainModule.AssemblyReferences.Select(x=>x.Name+" "+x.Version)));
 }
}
Console.WriteLine("\n## Bestätigte Signaturen\n");
foreach (var check in checks) {
 var t = game.MainModule.GetType(check.Type) ?? throw new Exception("Missing type: "+check.Type);
 var m = t.Methods.Single(x=>x.Name==check.Method && x.Parameters.Select(p=>p.ParameterType.FullName).SequenceEqual(check.Args));
 Console.WriteLine($"- `{m.ReturnType.FullName} {check.Type}.{m.Name}({string.Join(", ",m.Parameters.Select(p=>p.ParameterType.FullName+" "+p.Name))})`");
}
var faction = game.MainModule.GetType("RimWorld.FactionGenerator").Methods.Single(x=>x.Name=="GenerateFactionsIntoWorldLayer");
var calls = faction.Body.Instructions.Count(x=>x.Operand is MethodReference m && m.DeclaringType.FullName=="Verse.FloatRange" && m.Name=="get_RandomInRange");
if(calls!=1) throw new Exception("Settlement density IL contract changed");
var layer = game.MainModule.GetType("RimWorld.Planet.PlanetLayer");
if(!layer.Fields.Any(f=>f.Name=="subdivisions" && f.FieldType.FullName=="System.Int32")) throw new Exception("Missing subdivisions");
if(!layer.Methods.Single(x=>x.Name=="ExposeData").Body.Instructions.Any(i=>Equals(i.Operand,"subdivisions"))) throw new Exception("Missing save key");
Console.WriteLine("\n## Weitere Verträge\n\n- Genau ein FloatRange.get_RandomInRange-Aufruf in der Fraktionsgenerierung.\n- PlanetLayer speichert subdivisions in ExposeData unter dem gleichnamigen Schlüssel.\n- Alle geprüften Verträge erfüllt. Keine proprietären Methodenimplementierungen in diesem Bericht.\n");

// AP09.2a: native fields, page lifecycle, exact async callback and UI calls.
var page = game.MainModule.GetType("RimWorld.Page_CreateWorldParams");
void Require(bool condition, string description) { if (!condition) throw new Exception("AP09.2a: " + description); }
MethodDefinition Method(TypeDefinition type, string name, string returns, params string[] parameters) {
 var m = type.Methods.Single(x => x.Name == name && x.Parameters.Select(p => p.ParameterType.FullName).SequenceEqual(parameters));
 Require(m.ReturnType.FullName == returns, m.FullName + " return type"); return m;
}
int Calls(MethodDefinition m, string type, string name) => m.Body.Instructions.Count(i => i.Operand is MethodReference r && r.DeclaringType.FullName == type && r.Name == name);
Require(!page.IsSealed && page.IsPublic, "page subclassable");
foreach (var (name,type) in new (string,string)[] { ("initialized","System.Boolean"),("seedString","System.String"),("planetCoverage","System.Single"),("rainfall","RimWorld.Planet.OverallRainfall"),("temperature","RimWorld.Planet.OverallTemperature"),("population","RimWorld.Planet.OverallPopulation"),("landmarkDensity","RimWorld.Planet.LandmarkDensity"),("factions","System.Collections.Generic.List`1<RimWorld.FactionDef>"),("initialFactions","System.Collections.Generic.List`1<RimWorld.FactionDef>"),("pollution","System.Single") }) {
 var f = page.Fields.Single(x=>x.Name==name); Require(!f.IsStatic && f.FieldType.FullName==type && (name=="pollution" ? f.IsPublic : f.IsPrivate), "field "+name);
}
Require(Method(page,".ctor","System.Void").IsPublic,"public constructor");
foreach (var (name,returns) in new[]{("PreOpen","System.Void"),("PostOpen","System.Void"),("get_PageTitle","System.String")}) Require(Method(page,name,returns).IsVirtual && !Method(page,name,returns).IsFinal,name+" virtual");
Require(Method(page,"DoWindowContents","System.Void","UnityEngine.Rect").IsVirtual,"draw override");
Require(Method(page,"CanDoNext","System.Boolean").IsFamily && Method(page,"CanDoNext","System.Boolean").IsVirtual,"native navigation");
Require(Method(page,"Reset","System.Void").IsPublic,"native reset");
Require(Method(page,"ResetFactionCounts","System.Void").IsPrivate,"native faction reset");
Require(Calls(Method(page,"PreOpen","System.Void"),page.FullName,"Reset")==1,"PreOpen resets once in IL");
Require(Calls(Method(page,"Reset","System.Void"),page.FullName,"ResetFactionCounts")==1,"Reset recreates factions");
var callback = Method(page,"<CanDoNext>b__20_0","System.Void");
Require(callback.IsPrivate && Calls(callback,"RimWorld.Planet.WorldGenerator","GenerateWorld")==1,"single native async GenerateWorld call");
Require(Method(page,"CanDoNext","System.Boolean").Body.Instructions.Count(i=>i.Operand is MethodReference r && r.Name==callback.Name)==1,"callback queued by CanDoNext");
var basePage = game.MainModule.GetType("RimWorld.Page");
foreach(var field in new[]{"prev","next"}) Require(basePage.Fields.Single(f=>f.Name==field).FieldType.FullName==basePage.FullName,"page link "+field);
Require(Method(basePage,"GetMainRect","UnityEngine.Rect","UnityEngine.Rect","System.Single","System.Boolean").IsFamily,"native layout helper");
Require(Method(basePage,"DrawPageTitle","System.Void","UnityEngine.Rect").IsFamily,"native title helper");
Require(Method(basePage,"DoBottomButtons","System.Void","UnityEngine.Rect","System.String","System.String","System.Action","System.Boolean","System.Boolean").IsFamily,"native footer helper");
Require(Method(game.MainModule.GetType("RimWorld.PageUtility"),"StitchedPages","RimWorld.Page","System.Collections.Generic.IEnumerable`1<RimWorld.Page>").IsStatic,"stitched pages hook");
Require(Method(game.MainModule.GetType("RimWorld.Planet.WorldFactionsUIUtility"),"DoWindowContents","System.Void","UnityEngine.Rect","System.Collections.Generic.List`1<RimWorld.FactionDef>","System.Boolean").IsStatic,"native faction renderer");
foreach(var name in new[]{"OverallRainfall","OverallTemperature","OverallPopulation","LandmarkDensity"}) {
 var values=game.MainModule.GetType("RimWorld.Planet."+name).Fields.Where(f=>f.HasConstant).ToArray();
 Require(values.Select(f=>Convert.ToInt32(f.Constant)).SequenceEqual(Enumerable.Range(0,7)) && Convert.ToInt32(values.Single(f=>f.Name=="Normal").Constant)==3,name+" seven levels, Normal=3");
}
var info=game.MainModule.GetType("RimWorld.Planet.WorldInfo");
Require(info.Fields.Single(f=>f.Name=="name").FieldType.FullName=="System.String" && info.Fields.Single(f=>f.Name=="name").IsPublic,"world name field");
Require(Method(info,"ExposeData","System.Void").Body.Instructions.Any(i=>Equals(i.Operand,"name")),"name persisted by native Scribe");
Require(Method(game.MainModule.GetType("Verse.GenText"),"RandomSeedString","System.String").IsStatic,"native random seed");
Require(Method(game.MainModule.GetType("RimWorld.Scenario"),"get_AllParts","System.Collections.Generic.IEnumerable`1<RimWorld.ScenPart>").IsPublic,"scenario part API");
Require(game.MainModule.GetType("RimWorld.ScenPartDef").Fields.Single(f=>f.Name=="preventRemovalOfFaction").FieldType.FullName=="RimWorld.FactionDef","scenario protection field");
Require(Calls(Method(game.MainModule.GetType("RimWorld.Planet.WorldFactionsUIUtility"),"DoRow","System.Boolean","UnityEngine.Rect","RimWorld.FactionDef","System.Collections.Generic.List`1<RimWorld.FactionDef>","System.Int32"),"System.Collections.Generic.List`1<RimWorld.FactionDef>","RemoveAt")==1,"native faction removal path");
Console.WriteLine("PASS: AP09.2a real metadata/lifecycle/async callback contracts.");
