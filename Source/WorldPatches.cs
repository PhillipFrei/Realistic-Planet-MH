using System.Reflection;
using HarmonyLib;
using RealisticPlanetMH.UI;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RealisticPlanetMH;

[HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.GenerateWorld))]
public static class GenerateWorldPatch
{
    public static void Prefix(ref float planetCoverage, out GenerationContext __state)
    {
        __state = new GenerationContext(WorldCreationGenerationPatch.Current?.Grid ?? PlanetMod.Settings.Grid, PlanetMod.Settings.ScaleSettlements);
        planetCoverage = 1f;
    }
    public static void Postfix(World __result, GenerationContext __state)
    {
        if (WorldCreationGenerationPatch.Current?.Name is { } name && !string.IsNullOrWhiteSpace(name)) __result.info.name = name;
        var surface = __result.grid.Surface;
        var expected = PlanetRules.TileCount(__state.Grid);
        if (!__state.Applied || surface.TilesCount != expected || __result.info.planetCoverage != 1f)
            Log.Error($"[Realistic Planet MH] World contract failed: applied={__state.Applied}, tiles={surface.TilesCount}/{expected}, coverage={__result.info.planetCoverage}. Do not use this world without checking the log.");
        else
            Log.Message($"[Realistic Planet MH] Generated grid {__state.Grid}, {surface.TilesCount} tiles, coverage 100%. This does not certify absence of other WorldGen errors.");
    }
    public static Exception? Finalizer(Exception? __exception, GenerationContext? __state)
    {
        __state?.Dispose();
        return __exception;
    }
}

// Only the root-surface call in CreateRequiredLayers supplies both overrides.
// This scope prevents resizing another SurfaceLayer using the same Def.
[HarmonyPatch]
public static class RootRegistrationPatch
{
    private static readonly AccessTools.FieldRef<Scenario, ScenPart_PlanetLayer> SurfacePart = AccessTools.FieldRefAccess<Scenario, ScenPart_PlanetLayer>("surfaceLayer");
    public static MethodBase TargetMethod() => AccessTools.Method(typeof(WorldGrid), nameof(WorldGrid.RegisterPlanetLayer),
        [typeof(PlanetLayerDef), typeof(PlanetLayerSettings), typeof(float?), typeof(Vector3?), typeof(Vector3?), typeof(float?)]);
    public static void Prefix(WorldGrid __instance, PlanetLayerDef layer, Vector3? overrideViewCenter, float? overrideViewAngle, out bool __state)
    {
        var context = GenerationContext.Current;
        __state = context?.RootRegistration ?? false;
        if (context == null) return;
        context.RootRegistration = !context.Applied && __instance.Surface == null
            && layer == SurfacePart(Find.Scenario).layer
            && overrideViewCenter.HasValue && overrideViewAngle.HasValue;
    }
    public static Exception? Finalizer(Exception? __exception, bool __state)
    {
        if (GenerationContext.Current is { } context) context.RootRegistration = __state;
        return __exception;
    }
}

[HarmonyPatch]
public static class GridPatch
{
    public static MethodBase TargetMethod() => AccessTools.Method(typeof(WorldGrid), nameof(WorldGrid.RegisterPlanetLayer),
        [typeof(PlanetLayerDef), typeof(Vector3?), typeof(float), typeof(float), typeof(float), typeof(int), typeof(float), typeof(float), typeof(Vector3?)]);
    public static void Prefix(ref int subdivisions, ref float viewAngle)
    {
        if (GenerationContext.Current is not { RootRegistration: true, Applied: false } context) return;
        subdivisions = context.Grid;
        viewAngle = 180f;
        context.Applied = true;
    }
}

[HarmonyPatch(typeof(Page_CreateWorldParams), nameof(Page_CreateWorldParams.Reset))]
public static class CoverageDefaultPatch
{
    public static void Postfix(Page_CreateWorldParams __instance, ref float ___planetCoverage, bool ___initialized)
    {
        ___planetCoverage = 1f;
        if (__instance is WorldCreationPage page) page.ResetExtras(___initialized);
    }
}

[HarmonyPatch(typeof(Page_CreateWorldParams), "get_PageTitle")]
public static class CoverageNoticePatch
{
    public static void Postfix(ref string __result) => __result += $" — MH: 100%, grid {PlanetMod.Settings.Grid}";
}

[HarmonyPatch(typeof(Page_CreateWorldParams), nameof(Page_CreateWorldParams.DoWindowContents))]
public static class CoverageOptionsPatch
{
    private static readonly float[] FullCoverage = [1f];
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = instructions.Select(c => new CodeInstruction(c)).ToList();
        var normal = AccessTools.Field(typeof(Page_CreateWorldParams), "PlanetCoverages");
        var dev = AccessTools.Field(typeof(Page_CreateWorldParams), "PlanetCoveragesDev");
        var matches = codes.Where(c => c.LoadsField(normal) || c.LoadsField(dev)).ToArray();
        if (matches.Length != 2) throw new InvalidOperationException("MH: coverage menu API changed.");
        foreach (var code in matches) code.operand = AccessTools.Field(typeof(CoverageOptionsPatch), nameof(FullCoverage));
        return codes;
    }
}
