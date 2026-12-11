using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace RealisticPlanetMH;

[HarmonyPatch(typeof(FactionGenerator), nameof(FactionGenerator.GenerateFactionsIntoWorldLayer))]
public static class SettlementPatch
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = instructions.ToList();
        var getter = AccessTools.PropertyGetter(typeof(FloatRange), nameof(FloatRange.RandomInRange));
        var matches = codes.Select((code, index) => (code, index)).Where(x => x.code.Calls(getter)).ToArray();
        if (matches.Length != 1)
            throw new InvalidOperationException("MH: expected exactly one settlement density draw; refusing changed API.");
        codes.InsertRange(matches[0].index + 1,
            [new CodeInstruction(OpCodes.Ldarg_0), new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(SettlementPatch), nameof(AdjustDensity)))]);
        return codes;
    }

    public static float AdjustDensity(float vanillaDensity, PlanetLayer layer)
    {
        if (GenerationContext.Current is not { Applied: true, ScaleSettlements: true }
            || !layer.IsRootSurface || Compatibility.BordersActive) return vanillaDensity;
        int available = 0;
        foreach (var tile in layer.Tiles)
            if (tile.PrimaryBiome is { canBuildBase: true, implemented: true, settlementSelectionWeight: > 0 }
                && tile.hilliness != Hilliness.Impassable
                && TileFinder.IsValidTileForNewSettlement(tile.tile)) available++;
        int existing = Find.WorldObjects.AllSettlementsOnLayer(layer).Count;
        float population = Find.World.info.overallPopulation.GetScaleFactor();
        float adjusted = PlanetRules.AdjustDensity(vanillaDensity, layer.TilesCount, available, existing, population);
        Log.Message($"[Realistic Planet MH] Settlement density {vanillaDensity:F2} -> {adjusted:F2}; available={available}, existing={existing}, population={population}. Vanilla selects factions and locations.");
        return adjusted;
    }
}

public static class Compatibility
{
    public static bool BordersActive => ModsConfig.IsActive("nehsmodsfordev.bordersoftherim");
    public static bool ConflictingGenerator => ModsConfig.IsActive("koth.realisticplanets2");
}
