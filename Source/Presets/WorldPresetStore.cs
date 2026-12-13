using System.Xml;
using System.Xml.Linq;

namespace RealisticPlanetMH.Presets;

// Native-only v1 snapshot. RP2 WorldGenPreset fields are not silently projected or discarded.
public sealed record NativeWorldPreset(string Name, string Description, long SavedDateTicks, int Grid,
    int Rainfall, int Temperature, int Population, float? Pollution, int? Landmarks,
    bool IncludeSeedAndName, string Seed, string PlanetName);

public sealed class WorldPresetStore
{
    private readonly string path;
    private Dictionary<string, NativeWorldPreset> profiles = new(StringComparer.OrdinalIgnoreCase);
    public string? DefaultName { get; private set; }
    public IReadOnlyList<NativeWorldPreset> Profiles => profiles.Values.OrderByDescending(p => p.SavedDateTicks).ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase).ToArray();
    public WorldPresetStore(string path)
    {
        this.path = path;
        if (!File.Exists(path)) return;
        using var reader = XmlReader.Create(path, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 4_000_000 });
        var root = XDocument.Load(reader).Root ?? throw new InvalidDataException("Empty world preset XML.");
        if (root.Name != "MhNativeWorldPresets" || (string?)root.Attribute("version") != "1") throw new InvalidDataException("Unsupported world preset schema.");
        foreach (var e in root.Elements("Preset"))
        {
            if ((string?)e.Attribute("mode") != "Vanilla" || (float?)e.Attribute("coverage") != 1f) throw new InvalidDataException("Unsupported generator or coverage.");
            var p = Validate(new((string?)e.Attribute("name") ?? "", e.Element("Description")?.Value ?? "", (long)e.Attribute("savedDateTicks")!,
                (int)e.Attribute("grid")!, (int)e.Attribute("rainfall")!, (int)e.Attribute("temperature")!, (int)e.Attribute("population")!,
                (float?)e.Attribute("pollution"), (int?)e.Attribute("landmarks"), (bool)e.Attribute("includeSeedAndName")!, e.Element("Seed")?.Value ?? "", e.Element("PlanetName")?.Value ?? ""));
            profiles.Add(p.Name, p);
        }
        DefaultName = (string?)root.Attribute("default");
        if (DefaultName != null && !profiles.ContainsKey(DefaultName)) throw new InvalidDataException("Missing world preset default.");
    }
    public static NativeWorldPreset Validate(NativeWorldPreset p)
    {
        string name = FactionPresetStore.ValidateName(p.Name);
        if (p.Grid is < 6 or > 8 || p.Rainfall is < 0 or > 6 || p.Temperature is < 0 or > 6 || p.Population is < 0 or > 6 || p.Landmarks is < 0 or > 6 ||
            p.Pollution is float f && (!float.IsFinite(f) || f < 0f || f > 1f)) throw new InvalidDataException("World preset has unsupported parameter values.");
        if (p.SavedDateTicks < 0 || p.SavedDateTicks > DateTime.MaxValue.Ticks || p.Description.Length > 8000 || p.Seed.Length > 512 || p.PlanetName.Length > 512 ||
            p.Seed.Any(char.IsControl) || p.PlanetName.Any(char.IsControl)) throw new InvalidDataException("Invalid world preset metadata.");
        XmlConvert.VerifyXmlChars(p.Description); XmlConvert.VerifyXmlChars(p.Seed); XmlConvert.VerifyXmlChars(p.PlanetName);
        return p with { Name = name, Seed = p.IncludeSeedAndName ? p.Seed : "", PlanetName = p.IncludeSeedAndName ? p.PlanetName : "" };
    }
    public static void ValidateApplication(NativeWorldPreset p, bool biotech, bool odyssey, bool populationLocked, int currentPopulation)
    {
        Validate(p);
        if (p.Pollution.HasValue && !biotech || p.Landmarks.HasValue && !odyssey) throw new InvalidOperationException("Profile requires a DLC that is not active.");
        if (populationLocked && p.Population != currentPopulation) throw new InvalidOperationException("Profile would change population while Faction Control is active.");
    }
    public bool Contains(string name) => profiles.ContainsKey(name);
    public NativeWorldPreset Get(string name) => profiles[name];
    private Dictionary<string, NativeWorldPreset> Copy() => new(profiles, StringComparer.OrdinalIgnoreCase);
    public void Save(NativeWorldPreset preset, bool overwrite = false, bool makeDefault = false)
    {
        var p = Validate(preset); var next = Copy();
        if (next.ContainsKey(p.Name) && !overwrite) throw new InvalidOperationException("World preset already exists.");
        next[p.Name] = p; Commit(next, makeDefault || StringComparer.OrdinalIgnoreCase.Equals(DefaultName, p.Name) ? p.Name : DefaultName);
    }
    public void Rename(string oldName, string newName)
    {
        var p = Validate(Get(oldName) with { Name = newName });
        var next = Copy(); next.Remove(oldName);
        if (next.ContainsKey(p.Name)) throw new InvalidOperationException("World preset already exists.");
        next.Add(p.Name, p);
        Commit(next, StringComparer.OrdinalIgnoreCase.Equals(DefaultName, oldName) ? p.Name : DefaultName);
    }
    public void Delete(string name)
    {
        var next = Copy(); if (!next.Remove(name)) throw new KeyNotFoundException(name);
        Commit(next, StringComparer.OrdinalIgnoreCase.Equals(DefaultName, name) ? null : DefaultName);
    }
    public void SetDefault(string? name) => Commit(Copy(), name == null ? null : Get(name).Name);
    private void Commit(Dictionary<string, NativeWorldPreset> next, string? defaultName)
    {
        var root = new XElement("MhNativeWorldPresets", new XAttribute("version", 1));
        if (defaultName != null) root.Add(new XAttribute("default", defaultName));
        foreach (var p in next.Values.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase))
        {
            var e = new XElement("Preset", new XAttribute("name", p.Name), new XAttribute("savedDateTicks", p.SavedDateTicks),
                new XAttribute("mode", "Vanilla"), new XAttribute("coverage", 1f), new XAttribute("grid", p.Grid), new XAttribute("rainfall", p.Rainfall),
                new XAttribute("temperature", p.Temperature), new XAttribute("population", p.Population), new XAttribute("includeSeedAndName", p.IncludeSeedAndName));
            if (p.Pollution.HasValue) e.Add(new XAttribute("pollution", p.Pollution.Value));
            if (p.Landmarks.HasValue) e.Add(new XAttribute("landmarks", p.Landmarks.Value));
            e.Add(new XElement("Description", p.Description), new XElement("Seed", p.Seed), new XElement("PlanetName", p.PlanetName)); root.Add(e);
        }
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try { new XDocument(root).Save(temp); File.Move(temp, path, true); }
        finally { if (File.Exists(temp)) File.Delete(temp); }
        profiles = next; DefaultName = defaultName;
    }
}
