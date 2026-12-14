using System;
namespace RealisticPlanetMH.VanillaPlus;

// Diagnostic only. The scope has already passed its completion contract.
internal static class SeaDiagnostics
{
    internal static object? Report(GeometryRequest? request, ElevationScope? scope)
    {
        if (request == null || scope == null) return null;
        var plan = request.Elevation;
        int applied = scope.AppliedCount;
        return new { requested = request.SeaLevel.ToString(), effective = applied == 1 ? request.SeaLevel.ToString() : SeaLevel.Normal.ToString(),
            appliedCount = applied, nativeMin = ElevationTransform.NativeMin, nativeMax = ElevationTransform.NativeMax,
            targetMin = ElevationTransform.TargetMinimum(request.SeaLevel), targetMax = ElevationTransform.NativeMax,
            scale = plan.Scale, bias = plan.Bias };
    }
}
internal sealed class WaterMetrics
{
    private int total, ocean, lake, otherWater, land, conflicts, missing, invalidElevation, belowZero;
    internal void Add(string biome, bool water, float elevation)
    {
        total++;
        if (biome == "<missing>") missing++;
        if (biome == "Ocean") { ocean++; if (!water) conflicts++; }
        else if (biome == "Lake") { lake++; if (!water) conflicts++; }
        else if (water) otherWater++;
        else land++;
        if (!float.IsFinite(elevation)) invalidElevation++;
        else if (elevation < 0) belowZero++;
    }
    internal object Report() => new { total, ocean, lake, otherWater, land, conflicts, missing, invalidElevation, belowZero };
}
