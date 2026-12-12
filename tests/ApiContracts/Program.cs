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
