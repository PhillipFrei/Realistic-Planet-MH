using System.Xml;
using System.Xml.Linq;

namespace RealisticPlanetMH.Presets;

// Independent, versioned storage. RP2 XML is read only, never passed to global Scribe.
public sealed record FactionPreset(string Name, string[] DefNames, string Description = "", long SavedDateTicks = 0);
public sealed class FactionPresetStore
{
    private readonly string path;
    private readonly Dictionary<string, FactionPreset> profiles = new(StringComparer.OrdinalIgnoreCase);
    public string? DefaultName { get; private set; }
    public IReadOnlyList<FactionPreset> Profiles => profiles.Values.OrderByDescending(p => p.SavedDateTicks).ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase).Select(Clone).ToArray();
    private static FactionPreset Clone(FactionPreset p) => p with { DefNames = (string[])p.DefNames.Clone() };
    public FactionPresetStore(string path)
    {
        this.path = path;
        if (!File.Exists(path)) return;
        var root = ReadXml(path);
        if (root.Name != "MhFactionPresets" || (string?)root.Attribute("version") != "1") throw new InvalidDataException("Unsupported MH faction preset format.");
        foreach (var e in root.Elements("Preset"))
        {
            var p = Validate(new((string?)e.Attribute("name") ?? "", e.Elements("Faction").Select(x => x.Value).ToArray(), e.Element("Description")?.Value ?? "", (long?)e.Attribute("savedDateTicks") ?? 0));
            profiles.Add(p.Name, p);
        }
        DefaultName = (string?)root.Attribute("default");
        if (DefaultName != null && !profiles.ContainsKey(DefaultName)) throw new InvalidDataException("Missing default preset.");
    }
    public static string ValidateName(string name)
    {
        name = name.Trim();
        if (name.Length is < 1 or > 100 || name.Any(char.IsControl)) throw new ArgumentException("Profile name must contain 1–100 printable characters.");
        XmlConvert.VerifyXmlChars(name);
        return name;
    }
    private static FactionPreset Validate(FactionPreset p)
    {
        var name = ValidateName(p.Name);
        if (p.DefNames.Length > 10000 || p.DefNames.Any(n => string.IsNullOrWhiteSpace(n) || n.Length > 512 || n.Any(char.IsControl))) throw new InvalidDataException("Invalid faction list.");
        foreach (var n in p.DefNames) XmlConvert.VerifyXmlChars(n);
        if (p.Description.Length > 8000 || p.SavedDateTicks < 0 || p.SavedDateTicks > DateTime.MaxValue.Ticks) throw new InvalidDataException("Invalid profile metadata.");
        XmlConvert.VerifyXmlChars(p.Description);
        return p with { Name = name, DefNames = (string[])p.DefNames.Clone() };
    }
    public bool Contains(string name) => profiles.ContainsKey(name);
    public FactionPreset Get(string name) => Clone(profiles[name]);
    public void Save(FactionPreset preset, bool overwrite = false, bool makeDefault = false)
    {
        var p = Validate(preset);
        var next = Copy();
        if (next.ContainsKey(p.Name) && !overwrite) throw new InvalidOperationException("Profile already exists.");
        next[p.Name] = p;
        Commit(next, makeDefault || DefaultName != null && StringComparer.OrdinalIgnoreCase.Equals(DefaultName, p.Name) ? p.Name : DefaultName);
    }
    public void Rename(string oldName, string newName)
    {
        var p = Get(oldName); newName = ValidateName(newName);
        var next = Copy(); next.Remove(oldName);
        if (next.ContainsKey(newName)) throw new InvalidOperationException("Profile already exists.");
        next.Add(newName, p with { Name = newName });
        Commit(next, StringComparer.OrdinalIgnoreCase.Equals(DefaultName, oldName) ? newName : DefaultName);
    }
    public void Delete(string name)
    {
        var next = Copy(); if (!next.Remove(name)) throw new KeyNotFoundException(name);
        Commit(next, StringComparer.OrdinalIgnoreCase.Equals(DefaultName, name) ? null : DefaultName);
    }
    public void SetDefault(string? name) => Commit(Copy(), name == null ? null : Get(name).Name);
    private Dictionary<string, FactionPreset> Copy() => new(profiles, StringComparer.OrdinalIgnoreCase);
    private void Commit(Dictionary<string, FactionPreset> next, string? defaultName)
    {
        var root = new XElement("MhFactionPresets", new XAttribute("version", 1));
        if (defaultName != null) root.Add(new XAttribute("default", defaultName));
        foreach (var p in next.Values.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase))
            root.Add(new XElement("Preset", new XAttribute("name", p.Name), new XAttribute("savedDateTicks", p.SavedDateTicks), new XElement("Description", p.Description), p.DefNames.Select(n => new XElement("Faction", n))));
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try { new XDocument(root).Save(temp); File.Move(temp, path, true); }
        finally { if (File.Exists(temp)) File.Delete(temp); }
        profiles.Clear(); foreach (var pair in next) profiles.Add(pair.Key, pair.Value); DefaultName = defaultName;
    }
    private static XElement ReadXml(string file)
    {
        using var reader = XmlReader.Create(file, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 4_000_000 });
        return XDocument.Load(reader).Root ?? throw new InvalidDataException("Empty XML.");
    }
    public static FactionPreset ReadLegacy(string file)
    {
        var root = ReadXml(file);
        if (root.Name != "FactionSetupPreset") throw new InvalidDataException("Not an RP2 faction profile.");
        var list = root.Element("factionDefNames") ?? throw new InvalidDataException("Missing RP2 faction list.");
        if (list.Elements().Any(e => e.Name != "li" || e.HasElements) || list.Attribute("IsNull") != null) throw new InvalidDataException("Invalid RP2 faction list.");
        return Validate(new(root.Element("name")?.Value ?? "", list.Elements("li").Select(e => e.Value).ToArray(), root.Element("description")?.Value ?? "", (long?)root.Element("savedDateTicks") ?? 0));
    }
    // RP2 GetAllPresets enumerates the original folder each time Load is opened.
    // MH uses a read-only XML reader rather than RP2's global Scribe lifecycle.
    public static IReadOnlyList<(string Path, FactionPreset Profile)> ReadLegacyProfiles(string folder, Action<string, Exception>? onError = null)
    {
        var result = new List<(string Path, FactionPreset Profile)>();
        if (!Directory.Exists(folder)) return result;
        foreach (var file in Directory.EnumerateFiles(folder, "*.xml").OrderBy(p => p, StringComparer.Ordinal))
        {
            try { result.Add((file, ReadLegacy(file))); }
            catch (Exception ex) { onError?.Invoke(file, ex); }
        }
        return result.OrderByDescending(x => x.Profile.SavedDateTicks).ThenBy(x => x.Profile.Name, StringComparer.OrdinalIgnoreCase).ThenBy(x => x.Path, StringComparer.Ordinal).ToArray();
    }
    // Resolve every entry first. Missing/over-limit entries must never silently change the target.
    public static string[] ValidateProtectedSelection(IEnumerable<string> names, IReadOnlyDictionary<string, int> minimums)
    {
        var counts = names.GroupBy(n => n, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        return minimums.Where(k => counts.GetValueOrDefault(k.Key) < k.Value).Select(k => k.Key + " (protected min " + k.Value + ")").OrderBy(x => x, StringComparer.Ordinal).ToArray();
    }
    public static string[] ValidateSelection(IEnumerable<string> names, IReadOnlyDictionary<string, int> limits)
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var errors = new HashSet<string>(StringComparer.Ordinal);
        foreach (var n in names)
        {
            if (!limits.TryGetValue(n, out var max)) { errors.Add(n + " (missing/unavailable)"); continue; }
            counts[n] = counts.GetValueOrDefault(n) + 1;
            if (counts[n] > max) errors.Add(n + " (max " + max + ")");
        }
        return errors.OrderBy(x => x, StringComparer.Ordinal).ToArray();
    }
}
