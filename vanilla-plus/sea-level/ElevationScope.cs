using System;
namespace RealisticPlanetMH.VanillaPlus;

// Original RP2 serialized identities; policy belongs to AP03, not the scope.
public enum SeaLevel { Low = 0, Normal = 1, SlightlyHigh = 2, EarthLike = 3, High = 4 }

internal sealed class ElevationTransform
{
    internal static readonly ElevationTransform Identity = new(1, 0);
    internal double Scale { get; }
    internal double Bias { get; }
    internal bool IsIdentity => Scale == 1 && Bias == 0;
    internal ElevationTransform(double scale, double bias)
    {
        if (!double.IsFinite(scale) || scale <= 0 || !double.IsFinite(bias))
            throw new ArgumentOutOfRangeException(nameof(scale), "Invalid elevation transform");
        Scale = scale; Bias = bias;
    }
    internal static ElevationTransform Resolve(SeaLevel level) => level switch
    {
        SeaLevel.Normal => Identity,
        SeaLevel.Low or SeaLevel.SlightlyHigh or SeaLevel.EarthLike or SeaLevel.High =>
            throw new NotSupportedException("AP02: non-neutral sea levels await AP03 calibration"),
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };
}

// Owned by one active GenerateWorld invocation, not by global Defs or settings.
internal sealed class ElevationScope(ElevationTransform transform)
{
    internal bool Enabled => !transform.IsIdentity;
    internal int AppliedCount { get; private set; }
    private bool failed, attempted;
    private object? appliedRoot;
    internal void Apply(object? root, object layer, Action<ElevationTransform> apply)
    {
        if (!Enabled || root == null || !ReferenceEquals(root, layer)) return;
        if (attempted) { failed = true; throw new InvalidOperationException("Repeated root elevation setup"); }
        attempted = true;
        try { apply(transform); appliedRoot = root; AppliedCount = 1; }
        catch { failed = true; throw; }
    }
    internal void Verify(object? finalRoot)
    {
        if (Enabled && (failed || AppliedCount != 1 || !ReferenceEquals(appliedRoot, finalRoot)))
            throw new InvalidOperationException("MH sea-level contract failed; generated world must not be used.");
    }
}
