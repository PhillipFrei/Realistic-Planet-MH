using Mono.Cecil;
using Mono.Cecil.Cil;
int count=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;}
using var game=AssemblyDefinition.ReadAssembly(args[0]);
using var mod=AssemblyDefinition.ReadAssembly(args[1]);
var g=game.MainModule;
MethodDefinition Method(string t,string name,params string[] p)=>g.GetType(t).Methods.Single(m=>m.Name==name&&m.Parameters.Select(x=>x.ParameterType.FullName).SequenceEqual(p));
int Calls(MethodDefinition m,string t,string n)=>m.Body.Instructions.Count(i=>i.Operand is MethodReference r&&r.DeclaringType.FullName==t&&r.Name==n);
const string grid="RimWorld.Planet.WorldGrid",layer="RimWorld.Planet.PlanetLayer",def="RimWorld.PlanetLayerDef",settings="RimWorld.PlanetLayerSettings",vec="System.Nullable`1<UnityEngine.Vector3>",flt="System.Nullable`1<System.Single>";
var generate=Method("RimWorld.Planet.WorldGenerator","GenerateWorld","System.Single","System.String","RimWorld.Planet.OverallRainfall","RimWorld.Planet.OverallTemperature","RimWorld.Planet.OverallPopulation","RimWorld.Planet.LandmarkDensity","System.Collections.Generic.List`1<RimWorld.FactionDef>","System.Single");
Check(generate.Parameters[0].Name=="planetCoverage"&&generate.ReturnType.FullName=="RimWorld.Planet.World","generation target");
var outer=Method(grid,"RegisterPlanetLayer",def,settings,flt,vec,vec,flt); var inner=Method(grid,"RegisterPlanetLayer",def,vec,"System.Single","System.Single","System.Single","System.Int32","System.Single","System.Single",vec);
Check(outer.Parameters[0].Name=="layer"&&outer.Parameters[4].Name=="overrideViewCenter"&&outer.Parameters[5].Name=="overrideViewAngle","outer binding");
Check(inner.Parameters[0].Name=="def"&&inner.Parameters[5].Name=="subdivisions","inner binding");
Check(Calls(outer,grid,"RegisterPlanetLayer")==1&&outer.Body.Instructions.Any(i=>i.Operand is FieldReference f&&f.Name=="subdivisions"),"forwarding");
var root=Method(grid,"CreateRequiredLayers"); Check(root.Body.Instructions.Any(i=>i.Operand is FieldReference f&&f.DeclaringType.FullName=="RimWorld.Scenario"&&f.Name=="surfaceLayer"),"root scenario identity");
Check(root.Body.Instructions.Any(i=>i.Operand is FieldReference f&&f.Name=="surfaceViewCenter")&&root.Body.Instructions.Any(i=>i.Operand is FieldReference f&&f.Name=="surfaceViewAngle"),"root overrides");
var angle=Method(grid,"CalculateViewCenterAndAngle"); Check(angle.Body.Instructions.Any(i=>i.OpCode.Code==Code.Ldc_R4&&Equals(i.Operand,180f))&&Calls(angle,"RimWorld.Planet.World","get_PlanetCoverage")==1&&angle.Body.Instructions.Any(i=>i.OpCode.Code==Code.Mul),"native angle formula");
foreach(var n in new[]{"subdivisions","viewAngle"}) Check(Method(layer,"ExposeData").Body.Instructions.Any(i=>Equals(i.Operand,n)),"native persistence "+n);
Check(Method(settings,".ctor").Body.Instructions.Any(i=>i.OpCode.Code==Code.Ldc_I4_S&&Convert.ToInt32(i.Operand)==10),"native default");
IEnumerable<TypeDefinition> Types(IEnumerable<TypeDefinition> ts){foreach(var t in ts){yield return t;foreach(var n in Types(t.NestedTypes))yield return n;}}
var types=Types(mod.MainModule.Types).ToArray(); Check(types.All(t=>t.Namespace is "RealisticPlanetMH.VanillaPlus" or "RealisticPlanetMH.UI" or "RealisticPlanetMH.Presets"||t.IsNested||t.Name=="<Module>"),"type allowlist namespace");
Check(types.All(t=>!t.CustomAttributes.Any(a=>a.AttributeType.FullName=="Verse.StaticConstructorOnStartup")),"no startup hooks");
Check(types.Where(t=>t.CustomAttributes.Any(a=>a.AttributeType.FullName=="HarmonyLib.HarmonyPatch")).Select(t=>t.Name).Order().SequenceEqual(new[]{"PageResetPatch","WorldCreationGenerationPatch","WorldCreationPagePatch"}),"three explicit UI patch classes");
Check(types.Count(t=>t.BaseType?.FullName=="Verse.Mod")==1&&types.All(t=>!(t.BaseType?.FullName.EndsWith("Component")??false)),"no game components");
var refs=mod.MainModule.GetMemberReferences().ToArray();
Check(!refs.Any(r=>r.DeclaringType.FullName.StartsWith("Planets.")||r.DeclaringType.FullName.Contains("WorldGenStep")||r.DeclaringType.FullName.Contains("BiomeWorker")||r.DeclaringType.FullName.Contains("BiomeDef")),"no terrain/biome references");
Check(!refs.Any(r=>r.DeclaringType.FullName=="HarmonyLib.Harmony"&&r.Name=="PatchAll"),"no PatchAll");
var install=types.Single(t=>t.Name=="GeometryHooks").Methods.Single(m=>m.Name=="Install");
Check(Calls(install,"HarmonyLib.Harmony","Patch")==3,"three patch targets");
Check(Calls(install,"HarmonyLib.Harmony","UnpatchAll")==1,"rollback");
foreach(var i in types.SelectMany(t=>t.Methods).Where(m=>m.HasBody).SelectMany(m=>m.Body.Instructions).Where(i=>i.OpCode.Code==Code.Stfld&&i.Operand is FieldReference f&&f.DeclaringType.Scope is AssemblyNameReference a&&a.Name=="Assembly-CSharp")) Console.WriteLine(i);
Check(types.SelectMany(t=>t.Methods).Where(m=>m.HasBody).SelectMany(m=>m.Body.Instructions).All(i=>i.OpCode.Code!=Code.Stfld||i.Operand is not FieldReference f||f.DeclaringType.Scope is not AssemblyNameReference a||a.Name!="Assembly-CSharp"||(f.DeclaringType.FullName=="RimWorld.Planet.WorldInfo"&&f.Name=="name")||(f.DeclaringType.FullName=="RimWorld.Page_CreateWorldParams"&&f.Name=="pollution")||(f.DeclaringType.FullName=="RimWorld.Page"&&f.Name=="nextAct")||(f.DeclaringType.FullName=="Verse.FloatMenuOption"&&f.Name=="tooltip")||(f.DeclaringType.FullName=="Verse.Window"&&new[]{"doCloseX","absorbInputAroundWindow","closeOnClickedOutside","forcePause","doCloseButton"}.Contains(f.Name))),"only permitted name/page/window field writes");
Check(!mod.MainModule.HasResources&&!mod.MainModule.HasExportedTypes,"no embedded content/forwarders");
var callback=Method("RimWorld.Page_CreateWorldParams","<CanDoNext>b__20_0");
Check(Calls(callback,"RimWorld.Planet.WorldGenerator","GenerateWorld")==1&&Calls(callback,"Verse.Game","set_World")==1,"native async callback");
Check(Method("RimWorld.Page_CreateWorldParams","CanDoNext").Body.Instructions.Any(i=>i.Operand is MethodReference m&&m.Name==callback.Name),"callback binding");
foreach(var n in new[]{"OverallRainfall","OverallTemperature","OverallPopulation","LandmarkDensity"}) {
 var t=g.GetType("RimWorld.Planet."+n); Check(t.Fields.Where(f=>f.HasConstant).Select(f=>Convert.ToInt32(f.Constant)).Order().SequenceEqual(Enumerable.Range(0,7)),"native enum "+n);
}
var ui=types.Single(t=>t.Name=="UiHooks").Methods.Single(m=>m.Name=="Install");
Check(ui.Body.Instructions.Where(i=>i.OpCode.Code==Code.Ldtoken&&i.Operand is TypeReference).Select(i=>((TypeReference)i.Operand).Name).Order().SequenceEqual(new[]{"PageResetPatch","WorldCreationGenerationPatch","WorldCreationPagePatch"}),"UI explicit class registrations");
Check(Calls(ui,"HarmonyLib.Harmony","CreateClassProcessor")==1&&Calls(ui,"HarmonyLib.Harmony","UnpatchAll")==2,"UI registration rollback");
var generation=types.Single(t=>t.Name=="WorldCreationGenerationPatch");
Check(Calls(generation.Methods.Single(m=>m.Name=="Prefix"),"RealisticPlanetMH.VanillaPlus.GeometryRequest","Begin")==1,"scope created on native callback");
Check(Calls(generation.Methods.Single(m=>m.Name=="Finalizer"),"RealisticPlanetMH.VanillaPlus.GeometryRequest","Dispose")==1,"scope disposed on native callback");
Console.WriteLine($"PASS: {count} actual 1.7 API and mod IL checks; static only.");
