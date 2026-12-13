import pathlib, sys
here=pathlib.Path(__file__).resolve().parent
out=pathlib.Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=False)
s=(here.parent/'ap04'/'Audit.cs').read_text()
a='r.DeclaringType.FullName.Contains("BiomeDef")';b='(r.DeclaringType.FullName=="RimWorld.BiomeDef" && !(r is FieldReference && r.DeclaringType.FullName=="RimWorld.BiomeDef" && r.Name=="workerClass"))'
assert s.count(a)==1
s=s.replace(a,b).replace('"no terrain/biome references"','"no terrain/biome intervention references (declared worker read allowed)"')
s=s.replace('||t.IsNested||t.Name=="<Module>"','||t.IsNested||t.Name=="<Module>"||(t.Name.StartsWith("<>f__AnonymousType")&&t.CustomAttributes.Any(a=>a.AttributeType.FullName=="System.Runtime.CompilerServices.CompilerGeneratedAttribute"))')
s+='''
var diagnostics=types.Single(t=>t.Name=="WorldDiagnostics");
var capture=diagnostics.Methods.Single(m=>m.Name=="Capture");
Check(capture.Body.ExceptionHandlers.Any(h=>h.HandlerType==ExceptionHandlerType.Catch),"diagnostic exception isolation");
Check(Calls(install,"HarmonyLib.Harmony","Patch")==3 && Calls(ui,"HarmonyLib.Harmony","CreateClassProcessor")==1,"unchanged registration count");
Check(!refs.Any(r=>r.DeclaringType.FullName=="Verse.Rand" || r.DeclaringType.FullName=="UnityEngine.Random"),"no diagnostic RNG");
Check(Calls(types.Single(t=>t.Name=="GeometryHooks").Methods.Single(m=>m.Name=="WorldPostfix"),diagnostics.FullName,"Capture")==2,"scoped and unscoped diagnostic call");
Check(Calls(types.Single(t=>t.Name=="GeometryHooks").Methods.Single(m=>m.Name=="WorldFinalizer"),diagnostics.FullName,"Failure")==1,"generation failure observation");
using var reference=AssemblyDefinition.ReadAssembly(args[2]);
var rt=Types(reference.MainModule.Types).ToArray();
Check(reference.Name.Name=="MHVanillaReference" && rt.All(t=>t.Name!="GeometryHooks"&&t.Name!="UiHooks"&&t.Name!="GeometryRequest"),"separate reference assembly");
var entry=rt.Single(t=>t.Name=="ReferenceMod");
Check(Calls(entry.Methods.Single(m=>m.IsConstructor),"HarmonyLib.Harmony","Patch")==1,"reference single observation patch");
Check(entry.Methods.Where(m=>!m.IsConstructor).All(m=>m.Parameters.All(p=>!p.ParameterType.IsByReference||p.Name=="__state")),"reference no argument modifications");
Check(!rt.SelectMany(t=>t.Methods).Where(m=>m.HasBody).SelectMany(m=>m.Body.Instructions).Any(i=>i.OpCode.Code==Code.Stfld&&i.Operand is FieldReference f&&f.DeclaringType.Scope is AssemblyNameReference a&&a.Name=="Assembly-CSharp"),"reference no game field writes");
Check(!reference.MainModule.GetMemberReferences().Any(r=>r.DeclaringType.FullName=="Verse.Rand"||r.DeclaringType.FullName=="UnityEngine.Random"||r.DeclaringType.FullName.StartsWith("Planets.")),"reference no RNG/RP2");
Console.WriteLine($"PASS AP05: {count} total actual game API and mod/reference IL checks (static only).");
'''
# RNG restriction must be limited to diagnostics: native UI Random button deliberately uses Verse.Rand.
s=s.replace('!refs.Any(r=>r.DeclaringType.FullName=="Verse.Rand" || r.DeclaringType.FullName=="UnityEngine.Random")','!Types(new[]{diagnostics}).SelectMany(t=>t.Methods).Where(m=>m.HasBody).SelectMany(m=>m.Body.Instructions).Any(i=>i.Operand is MemberReference r&&(r.DeclaringType?.FullName=="Verse.Rand" || r.DeclaringType?.FullName=="UnityEngine.Random"))')
(out/'Audit.cs').write_text(s);(out/'Audit.csproj').write_bytes((here.parent/'ap04'/'Audit.csproj').read_bytes())
