using System;

namespace RealisticPlanetMH.VanillaPlus;

// A request belongs to exactly one native GenerateWorld call on this thread.
// AP04 creates it inside the native long-event callback, never on the UI thread.
public sealed class GeometryRequest : IDisposable
{
    public const int DefaultGrid = 10;
    public const int MinGrid = 5, MaxGrid = 11;
    [ThreadStatic] private static GeometryRequest? current;
    private readonly int thread = Environment.CurrentManagedThreadId;
    private bool disposed;
    internal bool Consumed { get; private set; }
    public int Grid { get; }
    public float Coverage { get; }
    internal static GeometryRequest? Current => current;
    private GeometryRequest(int grid, float coverage)
    {
        FullTileCount(grid);
        if (!float.IsFinite(coverage) || coverage < 0.05f || coverage > 1f)
            throw new ArgumentOutOfRangeException(nameof(coverage));
        if (current != null) throw new InvalidOperationException("Nested MH geometry request");
        Grid = grid; Coverage = coverage; current = this;
    }
    public static GeometryRequest Begin(int grid, float coverage) => new(grid, coverage);
    public static int FullTileCount(int grid)
    {
        if (grid < MinGrid || grid > MaxGrid) throw new ArgumentOutOfRangeException(nameof(grid));
        int n = 10;
        for (int i = 0; i < grid; i++) n = checked(n * 3);
        return n + 2;
    }
    internal static GeometryRequest? Consume()
    {
        if (current == null || current.Consumed) return null;
        current.Consumed = true;
        return current;
    }
    public void Dispose()
    {
        if (disposed) return;
        if (thread != Environment.CurrentManagedThreadId || current != this)
            throw new InvalidOperationException("MH geometry request disposed outside its owning scope");
        current = null; disposed = true;
    }
}

// Identity-based, one-shot gate for the root registration's direct overload.
internal sealed class RootGate
{
    private object? grid, def;
    internal bool Applied { get; private set; }
    internal bool Arm(object candidateGrid, object candidateDef, bool isRoot)
    {
        if (!isRoot || Applied || grid != null) return false;
        grid = candidateGrid; def = candidateDef; return true;
    }
    internal bool Take(object candidateGrid, object candidateDef)
    {
        if (Applied || grid == null || !ReferenceEquals(grid, candidateGrid) || !ReferenceEquals(def, candidateDef)) return false;
        Applied = true; return true;
    }
    internal void Disarm() { grid = null; def = null; }
}
