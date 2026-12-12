using RealisticPlanetMH.Rp2Port.Astronomy;

int checks = 0;
void Check(bool ok, string description)
{
    if (!ok) throw new Exception($"RP2 portable regression failure: {description}");
    checks++;
}

var tilts = new[] {
    (AxialTilt.VeryLow, 0f),
    (AxialTilt.Low, 11.25f),
    (AxialTilt.Normal, 22.5f),
    (AxialTilt.High, 33.75f),
    (AxialTilt.VeryHigh, 45f)
};
Check(AxialTiltUtility.EnumValuesCount == tilts.Length, "RP2 tilt preset count");
foreach (var (tilt, degrees) in tilts)
    Check(AxialTiltDegrees.GetTiltDegrees(tilt) == degrees, $"tilt {tilt} exact degree mapping");
Check(AxialTiltDegrees.GetTiltDegrees((AxialTilt)99) == 22.5f, "invalid tilt uses RP2 Normal");

foreach (float latitude in new[] { -90f, -60f, -30f, 0f, 30f, 60f, 90f })
{
    float normal = AxialAnnualInsolation.TemperatureOffset(latitude, 22.5f);
    Check(MathF.Abs(normal) < 0.0001f, $"normal tilt has no offset at {latitude} degrees");
    foreach (float tilt in new[] { 0f, 11.25f, 22.5f, 33.75f, 45f })
    {
        float north = AxialAnnualInsolation.TemperatureOffset(MathF.Abs(latitude), tilt);
        float south = AxialAnnualInsolation.TemperatureOffset(-MathF.Abs(latitude), tilt);
        Check(float.IsFinite(north), $"finite annual insolation at {latitude}/{tilt}");
        Check(MathF.Abs(north - south) < 0.001f, $"hemisphere symmetry at {latitude}/{tilt}");
    }
}

// These are regression properties of the RP2 70× Legendre-series model,
// not gameplay climate balance assertions.
Check(AxialAnnualInsolation.TemperatureOffset(90f, 45f) > 20f,
    "higher tilt warms polar annual mean");
Check(AxialAnnualInsolation.TemperatureOffset(0f, 45f) < -5f,
    "higher tilt cools equatorial annual mean");
Check(AxialAnnualInsolation.TemperatureOffset(90f, 0f) < -10f,
    "zero tilt cools polar annual mean");
Check(AxialAnnualInsolation.TemperatureOffset(0f, 0f) > 0f,
    "zero tilt warms equatorial annual mean");


foreach (var degrees in new[] { 0f, 11.25f, 22.5f, 33.75f, 45f })
{
    var equator = SolarSolsticeGeometry.GetSolsticeInsolation(0f, degrees);
    Check(MathF.Abs(equator.EquinoxDailyQ - SolarSolsticeGeometry.SolsticeInsolation.EquatorEquinoxReference) < 0.0001f,
        $"equatorial equinox insolation {degrees}");
    Check(MathF.Abs(equator.SummerDayFraction - 0.5f) < 0.0001f &&
          MathF.Abs(equator.WinterDayFraction - 0.5f) < 0.0001f,
        $"equatorial day length at {degrees}");
    foreach (var lat in new[] { 0f, 23f, 45f, 66f, 90f })
    {
        var s = SolarSolsticeGeometry.GetSolsticeInsolation(lat, degrees);
        Check(float.IsFinite(s.SummerDailyQ) && float.IsFinite(s.WinterDailyQ) &&
              float.IsFinite(s.EquinoxDailyQ), $"finite radiation {lat}/{degrees}");
        Check(s.SummerDayFraction >= 0f && s.SummerDayFraction <= 1f &&
              s.WinterDayFraction >= 0f && s.WinterDayFraction <= 1f,
            $"day fractions in bounds {lat}/{degrees}");
        Check(s.PolarNightDepth >= 0f && s.PolarNightDepth <= 1f,
            $"polar-night depth in bounds {lat}/{degrees}");
    }
}
var poleHighTilt = SolarSolsticeGeometry.GetSolsticeInsolation(90f, 45f);
Check(poleHighTilt.SummerDayFraction > 0.99f, "northern summer has midnight sun near pole");
Check(poleHighTilt.WinterDayFraction < 0.01f, "northern winter has polar night near pole");
Check(poleHighTilt.PolarNightDepth > 0.99f, "polar-night depth near pole");
Check(MathF.Abs(SolarSolsticeGeometry.DiurnalAltitudeSpanFactor(0f, 0f) - 1f) < 0.0001f,
    "equator equinox has full diurnal altitude span");
Check(SolarSolsticeGeometry.DiurnalAltitudeSpanFactor(90f, -45f) == 0f,
    "polar-night diurnal swing disabled");

Console.WriteLine($"PASS: {checks} isolated RP2 astronomy checks. No RimWorld API or Ingame test performed.");
