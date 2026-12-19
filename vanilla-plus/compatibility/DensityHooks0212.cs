// Adapted from Kothliim, RP2 Patch_WorldGen_Densities.cs, 4c070862, CC BY-NC-SA 4.0. MH scopes factors to surface generation and scales the draw without editing shared defs.
using HarmonyLib;
using RimWorld.Planet;
using System.Reflection;
using System.Reflection.Emit;
using Verse;
namespace RealisticPlanetMH.VanillaPlus;

internal static class DensityHooks
{
    const string Owner="mh.realisticplanetmh.densities";
    [ThreadStatic] static float? roads;
    [ThreadStatic] static float? rivers;
    internal static bool Ready { get; private set; }
    internal static void Install()
    {
        var h=new Harmony(Owner);
        HarmonyMethod Hook(string name)=>new(typeof(DensityHooks),name);
        MethodInfo Target(Type t,string name)=>AccessTools.DeclaredMethod(t,name)??throw new MissingMethodException(name);
        try {
            h.Patch(Target(typeof(WorldGenStep_Rivers),"GenerateRivers"),prefix:Hook(nameof(RiverStart)),finalizer:Hook(nameof(RiverEnd)));
            h.Patch(Target(typeof(WorldGenStep_Rivers),"AccumulateFlow"),transpiler:Hook(nameof(Flow)));
            h.Patch(Target(typeof(WorldGenStep_AncientSites),"GenerateAncientSites"),transpiler:Hook(nameof(Ancient)));
            h.Patch(Target(typeof(WorldGenStep_Roads),"GenerateRoadEndpoints"),prefix:Hook(nameof(RoadStart)),finalizer:Hook(nameof(RoadEnd)),transpiler:Hook(nameof(Nodes)));
            h.Patch(EndpointPredicate(),transpiler:Hook(nameof(Threshold)));
            Ready=true;
            Log.Message("[Realistic Planet MH 0.2.12] River and road generation hooks registered.");
        } catch(Exception e) {
            h.UnpatchAll(Owner);
            Log.Warning("[Realistic Planet MH] Density controls unavailable: "+e);
        }
    }
    static bool RiverStart(PlanetLayer __0,out float? __state)
    {
        __state=rivers;
        rivers=GeometryHooks.SurfaceRequest(__0)?.RiverDensity;
        return rivers!=0f;
    }
    static void RiverEnd(float? __state)=>rivers=__state;
    static void RoadStart(PlanetLayer __0,out float? __state)
    {
        __state=roads;
        roads=GeometryHooks.SurfaceRequest(__0)?.FactionRoadDensity;
    }
    static void RoadEnd(float? __state)=>roads=__state;
    static float Runoff(float value)=>DensityMath.Runoff(value,rivers??1f);
    static float NodesScaled(float count)=>DensityMath.Scale(count,roads??1f);
    static float Cutoff(float chance)=>DensityMath.Cutoff(chance,roads??1f);
    static float Sites(float count,PlanetLayer layer)=>DensityMath.Scale(count,GeometryHooks.SurfaceRequest(layer)?.AncientRoadDensity??1f);
    static MethodInfo EndpointPredicate()=>typeof(WorldGenStep_Roads).GetNestedTypes(BindingFlags.NonPublic|BindingFlags.Public)
        .SelectMany(t=>AccessTools.GetDeclaredMethods(t))
        .Single(m=>m.Name.StartsWith("<GenerateRoadEndpoints>b__",StringComparison.Ordinal) && m.ReturnType==typeof(bool));
    static CodeInstruction Call(string name)=>new(OpCodes.Call,AccessTools.Method(typeof(DensityHooks),name));
    static int Unique(List<CodeInstruction> code,Func<CodeInstruction,bool> predicate)
        =>Enumerable.Range(0,code.Count).Single(i=>predicate(code[i]));
    static IEnumerable<CodeInstruction> Flow(IEnumerable<CodeInstruction> instructions)
    {
        var code=instructions.ToList();
        int i=Unique(code,x=>x.opcode==OpCodes.Ldfld && x.operand is FieldInfo f && f.Name=="rainfall" && f.FieldType==typeof(float));
        if(code[i+1].opcode!=OpCodes.Add) throw new InvalidOperationException("Runoff anchor changed");
        code.Insert(i+1,Call(nameof(Runoff)));
        return code;
    }
    static int RangeDraw(List<CodeInstruction> code)=>Unique(code,x=>x.Calls(AccessTools.PropertyGetter(typeof(FloatRange),"RandomInRange")));
    static IEnumerable<CodeInstruction> Ancient(IEnumerable<CodeInstruction> instructions)
    {
        var code=instructions.ToList();
        int i=RangeDraw(code);
        if(code[i-1].operand is not FieldInfo field || field.Name!="ancientSitesPer100kTiles")
            throw new InvalidOperationException("Ancient site anchor changed");
        code.Insert(i+1,new CodeInstruction(OpCodes.Ldarg_1));
        code.Insert(i+2,Call(nameof(Sites)));
        return code;
    }
    static IEnumerable<CodeInstruction> Nodes(IEnumerable<CodeInstruction> instructions)
    {
        var code=instructions.ToList();
        code.Insert(RangeDraw(code)+1,Call(nameof(NodesScaled)));
        return code;
    }
    static IEnumerable<CodeInstruction> Threshold(IEnumerable<CodeInstruction> instructions)
    {
        var code=instructions.ToList();
        int i=Unique(code,x=>x.opcode==OpCodes.Ldc_R4 && Equals(x.operand,.05f));
        if(code[i-1].operand is not MethodInfo m || m.Name!="get_Value" || m.DeclaringType!=typeof(Rand))
            throw new InvalidOperationException("Endpoint anchor changed");
        code.Insert(i+1,Call(nameof(Cutoff)));
        return code;
    }
}
