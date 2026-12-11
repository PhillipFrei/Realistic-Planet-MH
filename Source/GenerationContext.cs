namespace RealisticPlanetMH;

// No Def values or random state are stored or changed here.
public sealed class GenerationContext : IDisposable
{
    [ThreadStatic] private static GenerationContext? current;
    private readonly GenerationContext? previous;
    private bool disposed;
    public static GenerationContext? Current => current;
    public int Grid { get; }
    public bool ScaleSettlements { get; }
    public bool RootRegistration;
    public bool Applied;
    public GenerationContext(int grid, bool scaleSettlements)
    {
        previous = current;
        Grid = grid is >= 6 and <= 8 ? grid : 7;
        ScaleSettlements = scaleSettlements;
        current = this;
    }
    public void Dispose()
    {
        if (disposed) return;
        current = previous;
        disposed = true;
    }
}
