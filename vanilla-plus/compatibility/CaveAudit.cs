using Mono.Cecil;
using Mono.Cecil.Cil;
using var gl=AssemblyDefinition.ReadAssembly(args[0]);
using var game=AssemblyDefinition.ReadAssembly(args[1]);
using var mh=AssemblyDefinition.ReadAssembly(args[2]);
void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS "+label);}
var patch=gl.MainModule.GetType("GeologicalLandforms.Patches.Patch_RimWorld_WorldGenStep_Terrain");
var f=patch.Fields.Single(x=>x.Name=="CaveSystemNoiseThreshold");
Check(gl.MainModule.Mvid==Guid.Parse("fd499506-7164-4087-81c0-01754755aa0a")&&f.IsStatic&&!f.IsInitOnly&&f.FieldType.FullName=="System.Single","verified GL field");
int Call(TypeDefinition t,string method,string name)=>t.Methods.Single(m=>m.Name==method).Body.Instructions.ToList().FindIndex(i=>i.Operand is MethodReference r&&r.Name==name);
Check(Call(patch,"SetupHillinessNoise_Postfix","CalcCaveSystems")>=0&&Call(patch,"CalcCaveSystems","InCaveSystemNoiseThreshold")>=0,"GL cave calculation phase");
Check(patch.Methods.Single(x=>x.Name=="InCaveSystemNoiseThreshold").Body.Instructions.Any(i=>i.OpCode.Code==Code.Ldsfld&&i.Operand is FieldReference rf&&rf.FullName==f.FullName),"GL reads threshold");
var t=game.MainModule.GetType("RimWorld.Planet.WorldGenStep_Terrain");
int start=Call(t,"GenerateFresh","SetupElevationNoise"),mid=Call(t,"GenerateFresh","SetupHillinessNoise"),end=Call(t,"GenerateFresh","GenerateFresh");
Check(start>=0&&mid>start&&end>mid,"game phase ordering");
var hooks=mh.MainModule.Types.Single(x=>x.Name=="GeometryHooks");
Check(Call(hooks,"ApplyElevation","Start")>=0&&Call(hooks,"WorldFinalizer","EndCaves")>=0&&Call(mh.MainModule.Types.Single(x=>x.Name=="Mountains"),"Before","EndCaves")>=0,"scope and fallback cleanup");
Check(!mh.MainModule.AssemblyReferences.Any(r=>r.Name=="GeologicalLandforms"),"no hard GL dependency");
