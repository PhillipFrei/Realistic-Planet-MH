// Original schema: RP2 WorldGenPreset.cs / WorldGenPresetManager.cs, Kothliim,
// CC BY-NC-SA 4.0, commit 4c070862e59fb4fef1393c183a2d808ea08f1def.
// MH archive adapter: preserve the entire original document, never apply it implicitly.
using System.Security.Cryptography;
using System.Xml;
using System.Xml.Linq;

namespace RealisticPlanetMH.Presets;

public sealed class Rp2WorldPresetArchive
{
    public const int MaxBytes = 4_000_000;
    private readonly byte[] bytes;
    public string Name { get; }
    public string Description { get; }
    public long SavedDateTicks { get; }
    public string Summary { get; }
    public string Details { get; }
    public string Digest { get; }
    public string SourceFile { get; }
    public const string Status = "RP2 original: archived only; not applicable while RP2 generation is locked.";

    private Rp2WorldPresetArchive(string path, byte[] data)
    {
        bytes = data;
        SourceFile = Path.GetFileName(path);
        Digest = Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
        using var stream = new MemoryStream(data, false);
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = MaxBytes });
        var root = XDocument.Load(reader).Root ?? throw new InvalidDataException("Empty RP2 world profile.");
        if (root.Name != "WorldGenPreset") throw new InvalidDataException("Not an original RP2 WorldGenPreset.");
        if (root.Elements().GroupBy(e => e.Name).Any(g => g.Count() > 1)) throw new InvalidDataException("Duplicate RP2 profile fields.");
        Name = FactionPresetStore.ValidateName(root.Element("name")?.Value ?? "Unnamed");
        Description = root.Element("description")?.Value ?? "";
        var date = root.Element("savedDateTicks")?.Value;
        if (date != null && (!long.TryParse(date, out var ticks) || ticks < 0 || ticks > DateTime.MaxValue.Ticks)) throw new InvalidDataException("Invalid RP2 profile date.");
        SavedDateTicks = date == null ? 0 : long.Parse(date);
        string Field(string name, string fallback) => root.Element(name)?.Value ?? fallback;
        Summary = $"grid {Field("subcount", "10")}, coverage {Field("planetCoverage", "0.3")}, {Field("temperature", "Normal")}, {Field("rainfall", "Normal")}";
        Details = root.ToString();
    }
    public static Rp2WorldPresetArchive Read(string path)
    {
        using var stream = File.OpenRead(path);
        if (stream.Length > MaxBytes) throw new InvalidDataException("RP2 world profile exceeds size limit.");
        var data = new byte[(int)stream.Length];
        stream.ReadExactly(data);
        if (stream.ReadByte() != -1) throw new InvalidDataException("RP2 world profile changed while reading.");
        return new(path, data);
    }
    public static IReadOnlyList<Rp2WorldPresetArchive> List(string folder, Action<string, Exception>? onError = null)
    {
        var result = new List<Rp2WorldPresetArchive>();
        if (!Directory.Exists(folder)) return result;
        foreach (var path in Directory.EnumerateFiles(folder, "*.xml"))
            try { result.Add(Read(path)); } catch (Exception ex) { onError?.Invoke(Path.GetFileName(path), ex); }
        return result.OrderByDescending(p => p.SavedDateTicks).ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase).ThenBy(p => p.SourceFile, StringComparer.Ordinal).ToArray();
    }
    // Only the MH-owned archive directory is passed here. SHA filenames avoid path/name collisions.
    // Never overwrite an existing file, even if an external process changes the archive.
    public string CopyToArchive(string folder)
    {
        Directory.CreateDirectory(folder);
        string destination = Path.Combine(folder, Digest + ".xml");
        if (File.Exists(destination))
        {
            if (Read(destination).Digest != Digest) throw new InvalidDataException("Archive digest mismatch; existing file not overwritten.");
            return destination;
        }
        string temp = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".tmp");
        try { File.WriteAllBytes(temp, bytes); File.Move(temp, destination, false); }
        finally { if (File.Exists(temp)) File.Delete(temp); }
        return destination;
    }
}
