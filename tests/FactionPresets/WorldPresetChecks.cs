using RealisticPlanetMH.Presets;

internal static class WorldPresetChecks
{
    public static void Run(string dir)
    {
        int checks = 0;
        void Check(bool ok, string name) { if (!ok) throw new Exception(name); checks++; Console.WriteLine("PASS: " + name); }
        void Reject(Action action, string name) { bool rejected = false; try { action(); } catch { rejected = true; } Check(rejected, name); }
        var path = Path.Combine(dir, "world", "NativeWorldPresets.xml");
        var store = new WorldPresetStore(path);
        Check(store.Profiles.Count == 0 && !File.Exists(path), "world read creates no file");
        var profile = new NativeWorldPreset("Welt & < >", "Beschreibung\nZeile 2", 100, 8, 6, 0, 4, .45f, 5, true, "SeedA", "PlanetA");
        store.Save(profile, makeDefault: true);
        store = new WorldPresetStore(path);
        Check(store.Get(profile.Name) == profile, "world all supported values roundtrip");
        Check(store.DefaultName == profile.Name, "world default roundtrip");
        var before = File.ReadAllBytes(path);
        Reject(() => store.Save(profile with { Name = profile.Name.ToUpperInvariant() }), "world case-insensitive collision rejected");
        Check(File.ReadAllBytes(path).SequenceEqual(before), "world rejected write leaves original unchanged");
        store.Save(profile with { Name = "B", IncludeSeedAndName = false, Pollution = null, Landmarks = null, SavedDateTicks = 200 });
        store = new WorldPresetStore(path);
        Check(store.Get("B").Seed == "" && store.Get("B").PlanetName == "" && !store.Get("B").IncludeSeedAndName, "world optional seed/name removed from file");
        Check(store.Get("B").Pollution == null && store.Get("B").Landmarks == null, "world absent DLC parameters stay absent");
        Check(store.Profiles[0].Name == "B", "world newest first");
        Reject(() => WorldPresetStore.ValidateApplication(profile, false, true, false, 4), "world missing Biotech rejected");
        Reject(() => WorldPresetStore.ValidateApplication(profile, true, false, false, 4), "world missing Odyssey rejected");
        Reject(() => WorldPresetStore.ValidateApplication(profile, true, true, true, 3), "world Faction Control population mismatch rejected");
        WorldPresetStore.ValidateApplication(profile, true, true, true, 4); Check(true, "world valid application accepted");
        Reject(() => store.Save(profile with { Name = "bad", Grid = 10 }), "world unsupported grid rejected");
        Reject(() => store.Save(profile with { Name = "bad", Temperature = 7 }), "world unsupported enum rejected");
        Reject(() => store.Save(profile with { Name = "bad", Pollution = float.NaN }), "world nonfinite pollution rejected");
        store.Save(profile with { Grid = 6 }, true); Check(new WorldPresetStore(path).Get(profile.Name).Grid == 6, "world explicit overwrite");
        store.Delete(profile.Name); Check(new WorldPresetStore(path).DefaultName == null, "world delete clears default");
        store.SetDefault("B"); Check(new WorldPresetStore(path).DefaultName == "B", "world set default");
        store.SetDefault(null); Check(new WorldPresetStore(path).DefaultName == null, "world clear default");
        string bad = Path.Combine(dir, "badworld.xml");
        File.WriteAllText(bad, "<!DOCTYPE MhNativeWorldPresets [<!ENTITY x SYSTEM 'file:///etc/passwd'>]><MhNativeWorldPresets version='1'>&x;</MhNativeWorldPresets>");
        Reject(() => new WorldPresetStore(bad), "world DTD forbidden");
        File.WriteAllText(bad, "<MhNativeWorldPresets version='2' />"); Reject(() => new WorldPresetStore(bad), "world unknown schema rejected");
        File.WriteAllText(bad, "<WorldGenPreset><subcount>10</subcount></WorldGenPreset>"); Reject(() => new WorldPresetStore(bad), "original RP2 world file cannot silently be treated as native profile");
        Check(!Directory.EnumerateFiles(Path.GetDirectoryName(path)!, "*.tmp").Any(), "world temporary file cleanup");
        store.SetDefault("B"); store.Rename("B", "Welt neu");
        Check(new WorldPresetStore(path).DefaultName == "Welt neu" && !store.Contains("B"), "world rename retains default");
        store.Save(profile with { Name = "Other" });
        Reject(() => store.Rename("Welt neu", "OTHER"), "world rename collision rejected");
        store.Rename("Welt neu", "WELT NEU"); Check(new WorldPresetStore(path).DefaultName == "WELT NEU", "world case-only rename");
        Console.WriteLine($"PASS: {checks} native world preset checks");
        Rp2ArchiveChecks.Run(dir);
    }
}
