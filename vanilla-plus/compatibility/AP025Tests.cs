using RealisticPlanetMH.Presets;
using RealisticPlanetMH.VanillaPlus;
int checks = 0;
void Check(bool ok, string description) { if (!ok) throw new Exception(description); checks++; }
var root = Path.Combine(Path.GetTempPath(), "mh025-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
try {
    var factionFile = Path.Combine(root,"factions.xml");
    var factionStore = new FactionPresetStore(factionFile);
    var p = new FactionPreset("Old",new[]{"A","B"},"RP2",0);
    factionStore.Save(p);
    var name = LegacyProfiles.CopyName("old", factionStore.Contains);
    Check(name == "old (RP2)", "case-insensitive non-overwrite");
    factionStore.Save(p with { Name = name, DefNames = new[]{"B"} }, makeDefault:true);
    Check(factionStore.Get("Old").DefNames.SequenceEqual(new[]{"A","B"}), "old MH profile intact");
    Check(new FactionPresetStore(factionFile).DefaultName == name, "copied faction default persists");
    Check(LegacyProfiles.CopyName("old",factionStore.Contains) == "old (RP2 2)", "numbered collision");
    Check(LegacyProfiles.CopyName("free",factionStore.Contains) == "free", "free original name");
    var unicode = new string('a',93)+"🌍"+new string('b',5);
    var candidate = LegacyProfiles.CopyName(unicode,n=>n==unicode||n.EndsWith(" (RP2)"));
    Check(candidate.Length <= 100 && FactionPresetStore.ValidateName(candidate)==candidate, "valid Unicode at truncation boundary");
    var raw = "<WorldGenPreset><name>Old</name><subcount>7</subcount><planetCoverage>1</planetCoverage><seaLevel>High</seaLevel><climateConfig><oceanEvapCoeff>123</oceanEvapCoeff></climateConfig></WorldGenPreset>";
    var path = Path.Combine(root,"rp2.xml"); File.WriteAllText(path,raw);
    var original = Rp2WorldPresetArchive.Read(path);
    var projected = LegacyProfiles.Project(original,(field,value)=>3,false,false);
    var archive = original.CopyToArchive(Path.Combine(root,"archive"));
    var worldFile = Path.Combine(root,"world.xml");
    var world = new WorldPresetStore(worldFile);
    world.Save(projected with {SeaLevel=SeaLevel.Low});
    var worldName = LegacyProfiles.CopyName(projected.Name,world.Contains);
    world.Save(projected with {Name=worldName},makeDefault:true);
    Check(new WorldPresetStore(worldFile).Get("Old").SeaLevel==SeaLevel.Low,"old world profile intact");
    Check(new WorldPresetStore(worldFile).Get(worldName).SeaLevel==SeaLevel.High,"legacy copied level retained");
    Check(new WorldPresetStore(worldFile).DefaultName==worldName,"legacy default persisted");
    Check(File.ReadAllText(path)==raw&&File.ReadAllText(archive)==raw,"RP2 original and archive byte-identical");
    Check(new WorldPresetStore(worldFile).Get(worldName).ArchiveDigest==original.Digest,"lineage preserved");
    Console.WriteLine($"PASS AP025: {checks} new portable default-copy/legacy checks");
} finally { Directory.Delete(root,true); }
