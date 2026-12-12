// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/WorldGen/Astronomy/SolarGeometry.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: extract independent solstice/diurnal calculations, use System.Math/MathF
// instead of UnityEngine.Mathf and game-specific tick APIs. Other methods not ported.
using System;

namespace RealisticPlanetMH.Rp2Port.Astronomy;

/// <summary>Game-independent RP2 spherical solar geometry. NOT hooked into Vanilla WorldGen.</summary>
public static class SolarSolsticeGeometry
{
    public readonly struct SolsticeInsolation
    {
        public const float EquatorEquinoxReference = 1f / MathF.PI;
        public readonly float SummerDailyQ;
        public readonly float WinterDailyQ;
        public readonly float EquinoxDailyQ;
        public readonly float SummerDayFraction;
        public readonly float WinterDayFraction;
        public readonly float SummerNoonSin;
        public readonly float WinterNoonSin;
        public readonly float PolarNightDepth;

        public SolsticeInsolation(float summerDailyQ, float winterDailyQ, float equinoxDailyQ,
            float summerDayFraction, float winterDayFraction, float summerNoonSin, float winterNoonSin,
            float polarNightDepth)
        {
            SummerDailyQ = summerDailyQ;
            WinterDailyQ = winterDailyQ;
            EquinoxDailyQ = equinoxDailyQ;
            SummerDayFraction = summerDayFraction;
            WinterDayFraction = winterDayFraction;
            SummerNoonSin = summerNoonSin;
            WinterNoonSin = winterNoonSin;
            PolarNightDepth = polarNightDepth;
        }
    }

    /// <summary>
    /// Original RP2 summer/winter solstice and equinox insolation, day fraction and polar-night depth.
    /// Input latitude is absolute degrees (0..90) and tilt is degrees.
    /// </summary>
    public static SolsticeInsolation GetSolsticeInsolation(float absLatDeg, float tiltDeg)
    {
        double phi = Math.Clamp(Math.Abs(absLatDeg), 0.0, 89.999) * (Math.PI / 180.0);
        double delta = tiltDeg * (Math.PI / 180.0);
        double sinPhi = Math.Sin(phi);
        double cosPhi = Math.Cos(phi);
        double tanPhi = Math.Tan(phi);

        void Step(double decl, out float q, out float dayFrac, out float noonSin)
        {
            double sinDec = Math.Sin(decl);
            double cosDec = Math.Cos(decl);
            double x = Math.Clamp(-tanPhi * Math.Tan(decl), -1.0, 1.0);
            double h0 = Math.Acos(x);
            double rawQ = (1.0 / Math.PI) *
                (h0 * sinPhi * sinDec + cosPhi * cosDec * Math.Sin(h0));
            q = (float)Math.Max(0.0, rawQ);
            dayFrac = (float)(h0 / Math.PI);
            noonSin = (float)Math.Max(0.0, sinPhi * sinDec + cosPhi * cosDec);
        }

        Step(delta, out float qSummer, out float daySummer, out float noonSummer);
        Step(-delta, out float qWinter, out float dayWinter, out float noonWinter);
        Step(0.0, out float qEquinox, out _, out _);

        double sinNoonWinter = sinPhi * Math.Sin(-delta) + cosPhi * Math.Cos(delta);
        double sinTilt = Math.Max(Math.Abs(Math.Sin(delta)), 1e-6);
        float polarNightDepth = Math.Clamp((float)(-sinNoonWinter / sinTilt), 0f, 1f);

        return new SolsticeInsolation(qSummer, qWinter, qEquinox, daySummer, dayWinter,
            noonSummer, noonWinter, polarNightDepth);
    }

    /// <summary>RP2 diurnal solar altitude span in [0,1] at signed latitude and declination in degrees.</summary>
    public static float DiurnalAltitudeSpanFactor(float latDeg, float declinationDeg)
    {
        float latRad = latDeg * (MathF.PI / 180f);
        float decRad = declinationDeg * (MathF.PI / 180f);
        float sinMean = MathF.Sin(latRad) * MathF.Sin(decRad);
        float meanAlt = MathF.Asin(Math.Clamp(sinMean, -1f, 1f)) * (180f / MathF.PI);
        float sinNoon = sinMean + MathF.Cos(latRad) * MathF.Cos(decRad);
        float noonAlt = MathF.Asin(Math.Clamp(sinNoon, -1f, 1f)) * (180f / MathF.PI);
        float maxDelta = MathF.Max(0f, noonAlt - meanAlt);
        if (meanAlt + maxDelta <= 0f || maxDelta < 0.5f)
            return 0f;
        return Math.Clamp(maxDelta / 90f, 0f, 1f);
    }
}
