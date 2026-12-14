using System;
namespace RealisticPlanetMH.VanillaPlus;

// Original RP2 serialized identities; never reorder or rename.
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
    // Nominal native noise range, verified against RimWorld 1.7 IL.
    internal const double NativeMin = -500d, NativeMax = 5000d;
    // Initial calibration: original RP2 minima scaled by 5000/9000.
    // This is a relative height mapping, not a measured ocean-area target.
    internal static double TargetMinimum(SeaLevel level) => level switch
    {
        SeaLevel.Low => -600d * NativeMax / 9000d,
        SeaLevel.Normal => NativeMin,
        SeaLevel.SlightlyHigh => -1200d * NativeMax / 9000d,
        SeaLevel.EarthLike => -1500d * NativeMax / 9000d,
        SeaLevel.High => -2000d * NativeMax / 9000d,
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };
    internal static ElevationTransform Resolve(SeaLevel level)
    {
        if (level == SeaLevel.Normal) return Identity;
        double minimum = TargetMinimum(level);
        double scale = (NativeMax - minimum) / (NativeMax - NativeMin);
        double bias = minimum - scale * NativeMin;
        return new ElevationTransform(scale, bias);
    }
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
