// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/WorldGen/Astronomy/AxialTilt.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: namespace only; remains game-independent.
using System;

namespace RealisticPlanetMH.Rp2Port.Astronomy;

/// <summary>RP2 planetary obliquity categories.</summary>
public enum AxialTilt
{
    VeryLow,
    Low,
    Normal,
    High,
    VeryHigh
}

public static class AxialTiltUtility
{
    private static int cachedEnumValuesCount = -1;

    public static int EnumValuesCount
    {
        get
        {
            if (cachedEnumValuesCount < 0)
                cachedEnumValuesCount = Enum.GetNames(typeof(AxialTilt)).Length;
            return cachedEnumValuesCount;
        }
    }
}
