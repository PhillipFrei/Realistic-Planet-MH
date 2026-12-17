using HarmonyLib;
using RimWorld.Planet;
using Verse;
using Verse.Noise;
using System.Reflection;
namespace RealisticPlanetMH.VanillaPlus;

internal static class Mountains
{
    static readonly FieldInfo Lines = AccessTools.Field(typeof(WorldGenStep_Terrain), "noiseMountainLines");
    static readonly FieldInfo Elev = AccessTools.Field(typeof(WorldGenStep_Terrain), "noiseElevation");
    internal static void Install()
    {
        if (Lines?.FieldType != typeof(ModuleBase) || Elev?.FieldType != typeof(ModuleBase))
            throw new MissingFieldException("MH mountain noise ABI changed");
        new Harmony("mh.realisticplanetmh.mountains").Patch(
            AccessTools.DeclaredMethod(typeof(WorldGenStep_Tiles), "GenerateFresh", new[]{typeof(string),typeof(PlanetLayer)}),
            prefix:new HarmonyMethod(typeof(Mountains),nameof(Before)),
            finalizer:new HarmonyMethod(typeof(Mountains),nameof(Restore)));
    }
    private sealed record Scope(ModuleBase Lines, ModuleBase Elev, ModuleBase NewLines, ModuleBase NewElev);
    private static void Before(object __instance, PlanetLayer __1, out Scope? __state)
    {
        __state=null;
        if (__instance is not WorldGenStep_Terrain || GeometryHooks.SurfaceRequest(__1) is not {} request) return;
        float frequency=request.MountainFrequency, height=request.MountainHeight;
        if (frequency==1f && height==1f) return;
        var lines=(ModuleBase)Lines.GetValue(__instance)!;
        var elevation=(ModuleBase)Elev.GetValue(__instance)!;
        ModuleBase adjusted=frequency==1f ? lines : new Ranges(lines,frequency);
        ModuleBase relief=height==1f ? elevation : new Relief(elevation,adjusted,height);
        __state=new(lines,elevation,adjusted,relief);
        if (adjusted!=lines) Lines.SetValue(__instance,adjusted);
        if (relief!=elevation) Elev.SetValue(__instance,relief);
        Log.Message($"[MH mountains] height={height}, frequency={frequency}");
    }
    private static void Restore(object __instance, Scope? __state)
    {
        if (__state is not {} s) return;
        if (s.NewLines!=s.Lines && ReferenceEquals(Lines.GetValue(__instance),s.NewLines)) Lines.SetValue(__instance,s.Lines);
        if (s.NewElev!=s.Elev && ReferenceEquals(Elev.GetValue(__instance),s.NewElev)) Elev.SetValue(__instance,s.Elev);
    }
    private sealed class Ranges(ModuleBase source,float frequency):ModuleBase(0)
    {
        public override double GetValue(double x,double y,double z) =>
            MountainMath.Range(source.GetValue(x,y,z),frequency);
    }
    private sealed class Relief(ModuleBase elevation,ModuleBase ranges,float height):ModuleBase(0)
    {
        public override double GetValue(double x,double y,double z) =>
            MountainMath.Height(elevation.GetValue(x,y,z),ranges.GetValue(x,y,z),height);
    }
}
