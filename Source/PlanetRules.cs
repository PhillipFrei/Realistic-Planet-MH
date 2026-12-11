namespace RealisticPlanetMH;
public static class PlanetRules
{
    public static int TileCount(int grid) => grid is >= 0 and <= 10
        ? checked(10 * (int)Math.Pow(3, grid) + 2) : throw new ArgumentOutOfRangeException(nameof(grid));
    // Match Vanilla's full-grid total, then cap additional settlements by available land.
    // This controls a target; faction-specific placement and mandatory bases stay Vanilla.
    public static float AdjustDensity(float density, int tiles, int available, int existing, float population)
    {
        if (!float.IsFinite(density) || density < 0 || !float.IsFinite(population) || population <= 0 || tiles <= 0) return 0;
        double vanillaTarget = density * (double)TileCount(10) / 100000 * population;
        double capacity = Math.Max(0, existing) + Math.Max(0, available) / 50;
        double target = Math.Min(vanillaTarget, capacity);
        return (float)(target * 100000 / tiles / population);
    }
}
