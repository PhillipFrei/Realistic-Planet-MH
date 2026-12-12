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

Console.WriteLine($"PASS: {checks} isolated RP2 astronomy checks. No RimWorld API or Ingame test performed.");
