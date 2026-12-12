// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/WorldGen/Astronomy/AxialAnnualInsolation.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: UnityEngine.Mathf -> System.MathF and isolated namespace. Formula unchanged.
using System;

namespace RealisticPlanetMH.Rp2Port.Astronomy;

/// <summary>
/// RP2 annual-mean temperature offset from axial tilt.
/// Series and 70-degree calibration retained from original, not yet attached to WorldGen.
/// </summary>
public static class AxialAnnualInsolation
{
    private const float DegreesPerInsolation = 70f;

    public static float TemperatureOffset(float latitudeDeg, float tiltDeg)
    {
        float sinLat = MathF.Sin(latitudeDeg * (MathF.PI / 180f));
        float reference = AnnualMeanInsolation(sinLat,
            MathF.Cos(AxialTiltDegrees.GetTiltDegrees(AxialTilt.Normal) * (MathF.PI / 180f)));
        float actual = AnnualMeanInsolation(sinLat, MathF.Cos(tiltDeg * (MathF.PI / 180f)));
        return (actual - reference) * DegreesPerInsolation;
    }

    private static float AnnualMeanInsolation(float sinLat, float cosObliquity)
    {
        return 1f
            - (5f / 8f) * Legendre2(cosObliquity) * Legendre2(sinLat)
            - (9f / 64f) * Legendre4(cosObliquity) * Legendre4(sinLat)
            - (65f / 1024f) * Legendre6(cosObliquity) * Legendre6(sinLat);
    }

    private static float Legendre2(float y) => (3f * y * y - 1f) * 0.5f;

    private static float Legendre4(float y)
    {
        float y2 = y * y;
        return (35f * y2 * y2 - 30f * y2 + 3f) / 8f;
    }

    private static float Legendre6(float y)
    {
        float y2 = y * y;
        float y4 = y2 * y2;
        return (231f * y4 * y2 - 315f * y4 + 105f * y2 - 5f) / 16f;
    }
}
