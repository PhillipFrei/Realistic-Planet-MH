// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/WorldGen/Astronomy/AxialTiltCurves.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: extract ONLY the original tilt enum-to-degrees mapping.
// The original Verse.SimpleCurve and game-state patches are NOT ported or activated.

namespace RealisticPlanetMH.Rp2Port.Astronomy;

/// <summary>RP2's original five tilt presets. No RimWorld/Unity state is accessed.</summary>
public static class AxialTiltDegrees
{
    public static float GetTiltDegrees(AxialTilt tilt) => tilt switch
    {
        AxialTilt.VeryLow => 0f,
        AxialTilt.Low => 11.25f,
        AxialTilt.Normal => 22.5f,
        AxialTilt.High => 33.75f,
        AxialTilt.VeryHigh => 45f,
        _ => 22.5f
    };
}
