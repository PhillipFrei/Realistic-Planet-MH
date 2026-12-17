using Mono.Cecil;
using Mono.Cecil.Cil;
using var asm=AssemblyDefinition.ReadAssembly(args[0]);

int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++; Console.WriteLine("PASS "+name);}
TypeDefinition T(string name)=>asm.MainModule.Types.Single(t=>t.Name==name);

MethodDefinition M(string type,string method)=>T(type).Methods.Single(m=>m.Name==method);
int Calls(MethodDefinition m,string type,string method)=>m.Body.Instructions.Count(i=>i.Operand is MethodReference r&&r.DeclaringType.Name==type&&r.Name==method);
Check(!asm.MainModule.AssemblyReferences.Any(r=>r.Name=="ShipsHaveInsides"),"no hard SOS2 dependency");
var types=asm.MainModule.GetTypes().ToArray();
var methods=types.SelectMany(t=>t.Methods).Where(m=>m.HasBody).ToArray();
var literals=methods.SelectMany(m=>m.Body.Instructions).Where(i=>i.OpCode.Code==Code.Ldstr).Select(i=>(string)i.Operand).ToArray();
Check(!types.Any(t=>t.Name is "PausedOrbitRendering" or "CompatibilitySettings" or "ZoomDecision"),"no orbit types");
Check(!asm.MainModule.GetTypeReferences().Any(t=>t.Name is "MapDrawer" or "SectionLayer" or "CameraDriver" or "MapDrawLayer" or "ModSettings" or "Task"),"no frame or settings dependencies");
Check(!literals.Any(s=>new[]{"SOS2","SaveOurShip2","ShipsHaveInsides","pausedOrbit","DrawMapMesh","UpdatePlay","CameraPlus","MH AP01","SectionThreadManager"}.Any(k=>s.Contains(k,StringComparison.OrdinalIgnoreCase))),"no reflective orbit bindings or settings");
Check(methods.Sum(m=>Calls(m,"Harmony","Patch"))==10 && Calls(M("DensityHooks","Install"),"Harmony","Patch")==5 && Calls(M("Mountains","Install"),"Harmony","Patch")==1,"four geometry, one mountain, five generation density registrations");
Check(T("VanillaPlusMod").Methods.Count==1 && Calls(M("VanillaPlusMod",".ctor"),"Mountains","Install")==1,"entry point without settings or runtime callback");
Check(Calls(M("FactionPresetUI","Apply"),"Messages","Message")==0&&Calls(M("FactionPresetUI","Apply"),"FactionPresetStore","NormalizeProtectedSelection")==1,"silent successful normalized factions");
Check(Calls(M("WorldPresetUI","LoadLegacy"),"Messages","Message")==0&&Calls(M("WorldPresetUI","LoadLegacy"),"WorldCreationPage","ApplyWorldPreset")==1&&Calls(M("WorldPresetUI","LoadLegacy"),"Rp2WorldPresetArchive","CopyToArchive")==1,"direct legacy world load with archive");
Check(Calls(M("WorldPresetUI","Guard"),"Messages","Message")==1&&Calls(M("FactionPresetUI","Guard"),"Messages","Message")==1,"actual errors still visible");
Check(Calls(M("WorldCreationPage","DoPlanetCoverage"),"Widgets","ButtonText")==1&&Calls(M("WorldCreationPage","DoPlanetCoverage"),"Widgets","HorizontalSlider")==0,"original coverage dropdown");
Check(Calls(M("WorldCreationPage","ResetAll"),"WorldCreationPage","ApplyDefaults")==1,"original default reset");
Check(!M("WorldCreationPage","ResetExtras").Body.Instructions.Any(i=>i.Operand is FieldReference f && f.Name=="Coverage"),"native Reset coverage preserved");
Check(M("WorldCreationPage","ResetAll").Body.Instructions.Any(i=>i.Operand is FieldReference f && f.Name=="Coverage"),"RP2 Reset All keeps full coverage before defaults");
Console.WriteLine($"PASS AP029: {checks} new IL contracts (not runtime)");
