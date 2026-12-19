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
            h.Patch(Target(typeof(WorldGenStep_AncientRoads),"GenerateAncientRoads"),transpiler:Hook(nameof(Ancient)));
            h.Patch(Target(typeof(WorldGenStep_Roads),"GenerateRoadNetwork"),prefix:Hook(nameof(RoadStart)),finalizer:Hook(nameof(RoadEnd)));
            h.Patch(Target(typeof(WorldGenStep_Roads),"GenerateFinalLinks"),transpiler:Hook(nameof(Links)));
            Ready=true;
            Log.Message("[Realistic Planet MH 0.2.9] River and road generation hooks registered.");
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
    static bool RoadStart(PlanetLayer __0,out float? __state)
    {
        __state=roads;
        roads=GeometryHooks.SurfaceRequest(__0)?.FactionRoadDensity;
        return roads!=0f;
    }
    static void RoadEnd(float? __state)=>roads=__state;
    static float Runoff(float value)=>DensityMath.Runoff(value,rivers??1f);
    static float Extra(float value)=>DensityMath.Extra(value,roads??1f);
    static float Hide(float value)=>DensityMath.Hide(value,roads??1f);
    static int Minimum(int value,PlanetLayer layer)=>DensityMath.Minimum(value,GeometryHooks.SurfaceRequest(layer)?.AncientRoadDensity??1f);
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
    static IEnumerable<CodeInstruction> Ancient(IEnumerable<CodeInstruction> instructions)
    {
        var code=instructions.ToList();
        int i=Unique(code,x=>x.opcode==OpCodes.Ldc_I4_4);
        if(code[i-1].operand is not MethodInfo m || m.Name!="get_Count" || (code[i+1].opcode!=OpCodes.Blt && code[i+1].opcode!=OpCodes.Blt_S))
            throw new InvalidOperationException("Ancient chain anchor changed");
        code.Insert(i+1,new CodeInstruction(OpCodes.Ldarg_1));
        code.Insert(i+2,Call(nameof(Minimum)));
        return code;
    }
    static IEnumerable<CodeInstruction> Links(IEnumerable<CodeInstruction> instructions)
    {
        var code=instructions.ToList();
        foreach(var (chance,method) in new[]{(.015f,nameof(Extra)),(.1f,nameof(Hide))}){
            int i=Unique(code,x=>x.opcode==OpCodes.Ldc_R4 && Equals(x.operand,chance));
            if(code[i-1].operand is not MethodInfo m || m.Name!="get_Value" || m.DeclaringType!=typeof(Rand)) throw new InvalidOperationException("Link anchor changed");
            code.Insert(i+1,Call(method));
        }
        return code;
    }
}
