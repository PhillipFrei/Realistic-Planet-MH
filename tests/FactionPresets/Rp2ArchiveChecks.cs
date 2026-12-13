using RealisticPlanetMH.Presets;

internal static class Rp2ArchiveChecks
{
    public static void Run(string dir)
    {
        int checks = 0;
        void Check(bool ok, string name) { if (!ok) throw new Exception(name); checks++; Console.WriteLine("PASS: " + name); }
        void Reject(Action action, string name) { bool rejected = false; try { action(); } catch { rejected = true; } Check(rejected, name); }
        string original = Path.Combine(dir, "rp2world"), archive = Path.Combine(dir, "archive");
        Check(Rp2WorldPresetArchive.List(original).Count == 0 && !Directory.Exists(original), "RP2 absent folder not created");
        Directory.CreateDirectory(original);
        string file = Path.Combine(original, "Original.xml");
        // Synthetic fixture matching the original Scribe root, with unknown nested fields and local path data.
        File.WriteAllText(file, "<WorldGenPreset><name>Test Ä</name><savedDateTicks>42</savedDateTicks><subcount>11</subcount><planetCoverage>0.3</planetCoverage><climateConfig><earthHeightmapPath>/private/map</earthHeightmapPath><futureField>NaN</futureField></climateConfig><hydroConfig><newToggle>True</newToggle></hydroConfig></WorldGenPreset>");
        var bytes = File.ReadAllBytes(file);
        var p = Rp2WorldPresetArchive.Read(file);
        Check(p.Name == "Test Ä" && p.SavedDateTicks == 42 && p.Summary.Contains("grid 11"), "RP2 original metadata and unsupported grid visible");
        Check(p.Details.Contains("futureField") && p.Details.Contains("newToggle"), "RP2 nested and unknown data visible");
        var copy = p.CopyToArchive(archive);
        Check(File.ReadAllBytes(copy).SequenceEqual(bytes) && File.ReadAllBytes(file).SequenceEqual(bytes), "RP2 exact byte archive, original untouched");
        Check(p.CopyToArchive(archive) == copy && Directory.GetFiles(archive).Length == 1, "RP2 repeated archive idempotent");
        File.WriteAllText(Path.Combine(original, "Other.xml"), "<WorldGenPreset><name>Test Ä</name></WorldGenPreset>");
        File.WriteAllText(Path.Combine(original, "broken.xml"), "<WorldGenPreset>");
        int errors = 0; var listed = Rp2WorldPresetArchive.List(original, (_, _) => errors++);
        Check(listed.Count == 2 && errors == 1 && listed[0].Digest != listed[1].Digest, "RP2 names may collide, malformed file isolated");
        Check(listed[1].Summary.Contains("grid 10"), "RP2 omitted fields use original display defaults");
        string bad = Path.Combine(dir, "bad-rp2.xml");
        File.WriteAllText(bad, "<!DOCTYPE WorldGenPreset [<!ENTITY x SYSTEM 'file:///etc/passwd'>]><WorldGenPreset>&x;</WorldGenPreset>"); Reject(() => Rp2WorldPresetArchive.Read(bad), "RP2 DTD rejected");
        File.WriteAllText(bad, "<WorldGenPreset><name>A</name><name>B</name></WorldGenPreset>"); Reject(() => Rp2WorldPresetArchive.Read(bad), "RP2 ambiguous duplicate fields rejected");
        File.WriteAllText(bad, "<WorldGenPreset><savedDateTicks>-1</savedDateTicks></WorldGenPreset>"); Reject(() => Rp2WorldPresetArchive.Read(bad), "RP2 invalid date rejected");
        File.WriteAllText(bad, new string('x', Rp2WorldPresetArchive.MaxBytes + 1)); Reject(() => Rp2WorldPresetArchive.Read(bad), "RP2 oversize rejected");
        File.WriteAllText(copy, "<WorldGenPreset><name>Changed</name></WorldGenPreset>"); Reject(() => p.CopyToArchive(archive), "RP2 tampered archive never overwritten");
        Check(File.ReadAllBytes(file).SequenceEqual(bytes), "RP2 original untouched after every operation");
        Console.WriteLine($"PASS: {checks} RP2 archive checks");
    }
}
