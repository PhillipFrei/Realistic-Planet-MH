namespace RealisticPlanetMH;
public static class PlanetRules
{
    public static int TileCount(int grid) => grid is >= 0 and <= 10
        ? checked(10 * (int)Math.Pow(3, grid) + 2) : throw new ArgumentOutOfRangeException(nameof(grid));
}
