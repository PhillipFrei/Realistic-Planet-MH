using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using RealisticPlanetMH;
using RealisticPlanetMH.Presets;
using RealisticPlanetMH.UI;
using Verse;

// Optional private game runtime directory supplies transitive dependencies for registration.
if(args.Length>0) System.Runtime.Loader.AssemblyLoadContext.Default.Resolving += (context,name) => {
 var file=Path.Combine(Path.GetFullPath(args[0]),name.Name+".dll");
 return File.Exists(file) ? context.LoadFromAssemblyPath(file) : null;
};
int count=0;
void Check(bool ok,string name) { if(!ok) throw new Exception(name); count++; }
var method=AccessTools.Method(typeof(FactionGenerator),nameof(FactionGenerator.GenerateFactionsIntoWorldLayer));
var original=PatchProcessor.GetOriginalInstructions(method);
var transformed=SettlementPatch.Transpiler(original).ToList();
Check(transformed.Count==original.Count+2,"one IL injection");
var helper=AccessTools.Method(typeof(SettlementPatch),nameof(SettlementPatch.AdjustDensity));
Check(transformed.Count(x=>x.Calls(helper))==1,"one density adjustment");
foreach(var originalCode in original) Check(transformed.Contains(originalCode),"original instructions retained");
bool failed=false;
try { SettlementPatch.Transpiler([]).ToList(); } catch(InvalidOperationException) { failed=true; }
Check(failed,"changed API rejected");
var getter=AccessTools.PropertyGetter(typeof(FloatRange),nameof(FloatRange.RandomInRange));
failed=false;
try { SettlementPatch.Transpiler([new(OpCodes.Call,getter),new(OpCodes.Call,getter)]).ToList(); } catch(InvalidOperationException) { failed=true; }
Check(failed,"ambiguous API rejected");
int subdivisions=10; float angle=72;
GridPatch.Prefix(ref subdivisions,ref angle);
Check(subdivisions==10 && angle==72,"save/load outside scope unchanged");
foreach(int grid in new[]{6,7,8}) {
 using var context=new GenerationContext(grid,true);
 GridPatch.Prefix(ref subdivisions,ref angle);
 Check(subdivisions==10,"non-root untouched");
 context.RootRegistration=true;
 GridPatch.Prefix(ref subdivisions,ref angle);
 Check(subdivisions==grid && angle==180 && context.Applied,"root resized");
 subdivisions=10; angle=72;
 GridPatch.Prefix(ref subdivisions,ref angle);
 Check(subdivisions==10 && angle==72,"second layer untouched");
}
var menu=PatchProcessor.GetOriginalInstructions(AccessTools.Method(typeof(Page_CreateWorldParams),nameof(Page_CreateWorldParams.DoWindowContents)));
var menuPatched=CoverageOptionsPatch.Transpiler(menu).ToArray();
Check(menuPatched.Length==menu.Count,"coverage menu control flow unchanged");
Check(menuPatched.Count(c=>c.LoadsField(AccessTools.Field(typeof(CoverageOptionsPatch),"FullCoverage")))==2,"both menu modes only full coverage");
Check(menu.Count(c=>c.LoadsField(AccessTools.Field(typeof(Page_CreateWorldParams),"PlanetCoverages")))==1,"input IL unmodified");
failed=false;
try { CoverageOptionsPatch.Transpiler([]).ToList(); } catch(InvalidOperationException) { failed=true; }
Check(failed,"changed menu rejected");
var nativeFactionUi=AccessTools.Method(typeof(WorldFactionsUIUtility), "DoWindowContents", [typeof(UnityEngine.Rect), typeof(List<FactionDef>), typeof(bool)]);
var customFactionUi=AccessTools.Method(typeof(FactionPresetMenuPatch),nameof(FactionPresetMenuPatch.Draw));
var withPresets=FactionPresetMenuPatch.Transpiler(menuPatched).ToArray();
Check(withPresets.Length==menuPatched.Length,"preset UI replaces exactly one call without changing stack or control flow");
Check(withPresets.Count(c=>c.Calls(customFactionUi))==1 && withPresets.Count(c=>c.Calls(nativeFactionUi))==0,"one faction wrapper in native menu");
Check(menuPatched.Count(c=>c.Calls(nativeFactionUi))==1,"input IL remains unchanged");
Check(withPresets.Count(c=>c.LoadsField(AccessTools.Field(typeof(CoverageOptionsPatch),"FullCoverage")))==2,"coverage patch preserved");
failed=false;
try { FactionPresetMenuPatch.Transpiler([]).ToList(); } catch(InvalidOperationException) { failed=true; }
Check(failed,"missing native faction call rejected");
failed=false;
try { FactionPresetMenuPatch.Transpiler([new(OpCodes.Call,nativeFactionUi),new(OpCodes.Call,nativeFactionUi)]).ToList(); } catch(InvalidOperationException) { failed=true; }
Check(failed,"ambiguous native faction calls rejected");
FactionPresetDefaultPatch.Prefix(false,out var initialOpen);
Check(initialOpen,"default only on first open");
FactionPresetDefaultPatch.Prefix(true,out var reopened);
Check(!reopened,"reopen does not reapply default");
var state=new GenerationContext(7,true);
var error=new Exception("injected failure");
Check(GenerateWorldPatch.Finalizer(error,state)==error,"original exception retained");
Check(GenerationContext.Current==null,"actual finalizer clears context");
Check(GridPatch.TargetMethod()!=null && RootRegistrationPatch.TargetMethod()!=null,"exact overload targets resolve");
var newPageType = typeof(WorldCreationPage);
Check(newPageType.BaseType==typeof(Page_CreateWorldParams),"native page inheritance");
Check(newPageType.GetMethod("DoWindowContents")!.DeclaringType==newPageType,"own renderer bypasses old base transpilers");
Check(newPageType.GetMethod("CanDoNext",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.DeclaringType==typeof(Page_CreateWorldParams),"native CanDoNext retained");
var asyncCallback = AccessTools.Method(typeof(Page_CreateWorldParams),"<CanDoNext>b__20_0");
Check(PatchProcessor.GetOriginalInstructions(asyncCallback).Count(c=>c.Calls(AccessTools.Method(typeof(WorldGenerator),nameof(WorldGenerator.GenerateWorld))))==1,"one async generator call");
Check(WorldCreationGenerationPatch.Current==null,"no global pending draft");
WorldCreationGenerationPatch.Prefix(null!,out var previous);
Check(previous==null && WorldCreationGenerationPatch.Current==null,"foreign/native fallback has no draft");
Check(WorldCreationGenerationPatch.Finalizer(error,previous)==error && WorldCreationGenerationPatch.Current==null,"draft scope exception cleanup");
var uiFlags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
foreach(var name in new[]{"DrawLeftColumnContent","CalculateLeftColumnHeight","DrawFactionPresetButtons","DoVanillaRainfallSlider","DoTemperatureSlider","DoPopulationSlider","DoLandmarksSlider","DoPollutionSlider","DoCustomBottomButtons"})
 Check(newPageType.GetMethod(name,uiFlags)!=null,"direct RP2 method port "+name);
Check(typeof(Dialog_AdvancedClimatePreview).BaseType == typeof(Window),"original climate preview window");
Check(typeof(Dialog_AdvancedBiomesPreview).BaseType == typeof(Window),"original biome preview window");
Check(typeof(Dialog_SaveNativeWorldPreset).BaseType == typeof(Window),"native world preset save window");
Check(PatchProcessor.GetOriginalInstructions(newPageType.GetMethod("DrawLeftColumnContent",uiFlags)!).Any(i=>i.opcode==OpCodes.Newobj && i.operand is System.Reflection.ConstructorInfo ctor && ctor.DeclaringType==typeof(Dialog_AdvancedGameConfig)),"native Misc dialog constructor");
Check(newPageType.GetMethod("ApplyWorldPreset",uiFlags)!=null,"native world preset apply entry");
Check(PatchProcessor.GetOriginalInstructions(newPageType.GetMethod("ApplyWorldPreset",uiFlags)!).Any(i=>i.Calls(AccessTools.Method(typeof(RealisticPlanetMH.Presets.WorldPresetStore),"ValidateApplication"))),"world profile validates before apply");
var registrar=typeof(PlanetMod).GetMethod("RegisterPatches",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!;
Check(PatchProcessor.GetOriginalInstructions(registrar).Any(i=>i.Calls(AccessTools.Method(typeof(Harmony),nameof(Harmony.CreateClassProcessor)))),"class-by-class registration");
if(args.Length>0) {
var harmony=new Harmony("mh.realisticplanetmh.contracttests");
try {
 typeof(PlanetMod).GetMethod("RegisterPatches",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!.Invoke(null,[harmony]);
 var patched=harmony.GetPatchedMethods().ToArray();
 Check(patched.Length==10,"exactly ten intended patch targets");
 foreach(var target in patched) Check(!new[]{"WorldGenStep_Terrain","WorldGenStep_Rivers","WorldGenStep_Lakes","BiomeDef"}.Contains(target.DeclaringType!.Name),"vanilla generation target exclusion");
} finally { harmony.UnpatchAll("mh.realisticplanetmh.contracttests"); }
}
Console.WriteLine($"PASS: {count} IL/patch contract checks against supplied assemblies; no game world generated.");
