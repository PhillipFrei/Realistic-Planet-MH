using Mono.Cecil;
using Mono.Cecil.Cil;

static IEnumerable<TypeDefinition> Types(IEnumerable<TypeDefinition> roots)
{
    foreach (var t in roots) { yield return t; foreach (var n in Types(t.NestedTypes)) yield return n; }
}
static void Require(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}
Require(args.Length is 1 or 2, "Usage: audit new-assembly [old-RP2-assembly]");
using var current = AssemblyDefinition.ReadAssembly(args[0]);
var module = current.MainModule;
Require(current.Name.Name == "RealisticPlanetMH", "Unexpected assembly identity");
var types = Types(module.Types).ToArray();
Require(types.Select(t => t.FullName).Order().SequenceEqual(new[] { "<Module>", "RealisticPlanetMH.VanillaPlus.VanillaPlusMod" }.Order()), "Unexpected types or components");
Require(types.All(t => !t.HasFields && !t.HasProperties && !t.HasEvents && !t.HasCustomAttributes), "Unexpected type state or attributes");
var entry = types.Single(t => t.Name == "VanillaPlusMod");
Require(entry.BaseType.FullName == "Verse.Mod", "Unexpected entry type");
Require(types.Sum(t => t.Methods.Count) == 1, "Unexpected methods or initializers");
var ctor = entry.Methods.Single();
Require(ctor.IsConstructor && !ctor.IsStatic && ctor.Parameters.Count == 1 && ctor.Parameters[0].ParameterType.FullName == "Verse.ModContentPack" && ctor.HasBody && !ctor.IsPInvokeImpl, "Unexpected constructor");
var calls = ctor.Body.Instructions.Where(i => i.OpCode.Code is Code.Call or Code.Callvirt or Code.Newobj).Select(i => ((MethodReference)i.Operand).FullName).ToArray();
Require(calls.SequenceEqual(new[] { "System.Void Verse.Mod::.ctor(Verse.ModContentPack)", "System.Void Verse.Log::Message(System.String)" }), "Unexpected runtime calls: " + string.Join(", ", calls));
Require(ctor.Body.Instructions.All(i => i.OpCode.Code is Code.Nop or Code.Ldarg_0 or Code.Ldarg_1 or Code.Call or Code.Ldstr or Code.Ret), "Unexpected constructor IL");
Require(module.AssemblyReferences.All(a => a.Name is "System.Runtime" or "Assembly-CSharp"), "Unexpected assembly dependency");
Require(module.GetTypeReferences().Where(t => t.Scope is AssemblyNameReference a && a.Name == "Assembly-CSharp").Select(t => t.FullName).Order().SequenceEqual(new[] { "Verse.Log", "Verse.Mod", "Verse.ModContentPack" }.Order()), "Unexpected game type references");
Require(!module.HasResources && !module.HasExportedTypes && !module.HasModuleReferences, "Unexpected resources/forwarders/native dependencies");
Console.WriteLine("PASS AP02 IL: one Mod constructor, zero Harmony hooks, zero startup initializers, zero components, only base constructor and Log.Message.");
if (args.Length == 2)
{
    using var previous = AssemblyDefinition.ReadAssembly(args[1]);
    var old = Types(previous.MainModule.Types).ToArray();
    var patches = old.Where(t => t.CustomAttributes.Any(a => a.AttributeType.FullName == "HarmonyLib.HarmonyPatch")).Select(t => t.FullName).Order().ToArray();
    var startup = old.Where(t => t.CustomAttributes.Any(a => a.AttributeType.FullName == "Verse.StaticConstructorOnStartup")).Select(t => t.FullName).Order().ToArray();
    var components = old.Where(t => t.BaseType?.FullName is "Verse.Mod" or "Verse.GameComponent" or "Verse.WorldComponent" or "RimWorld.Planet.WorldComponent" or "Verse.MapComponent").Select(t => t.FullName + " : " + t.BaseType.FullName).Order().ToArray();
    Require(patches.Length == 45 && startup.Length == 31 && components.Length == 4, "Unexpected old RP2 entry-point inventory");
    foreach (var name in patches) Console.WriteLine("EXCLUDED Harmony: " + name);
    foreach (var name in startup) Console.WriteLine("EXCLUDED startup: " + name);
    foreach (var name in components) Console.WriteLine("EXCLUDED entry/component: " + name);
    Console.WriteLine($"PASS old assembly inventory: {patches.Length} patch classes, {startup.Length} startup types, {components.Length} Mod/component types.");
}
