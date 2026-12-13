using System.Xml;
using System.Xml.Linq;
using System.Security.Cryptography;

namespace RealisticPlanetMH.Presets;

// Read-only RP2 and MH-0.2.1 sources. A same-named MH-0.2.1 file shadows an original.
public static class LegacyProfiles
{
    public static IEnumerable<string> Files(string config, string suffix)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var prefix in new[] { "RealisticPlanetMH_RP2_", "RealisticPlanets_" })
        {
            var folder = Path.Combine(config, prefix + suffix);
            if (!Directory.Exists(folder)) continue;
            foreach (var file in Directory.EnumerateFiles(folder, "*.xml").OrderBy(x => x, StringComparer.Ordinal))
                if (seen.Add(Path.GetFileName(file))) yield return file;
        }
    }
    public static IEnumerable<string> BiomeFiles(string config)
    {
        foreach (var suffix in new[] { "BiomeProfiles", "BiomePresets_Legacy", "BiomePresets" })
            foreach (var file in Files(config, suffix)) yield return file;
        var dirs = new[] { "RealisticPlanetMH_RP2_BiomePresets", "RealisticPlanets_BiomePresets" }
            .Select(x => Path.Combine(config, x)).Where(Directory.Exists).SelectMany(Directory.GetDirectories)
            .Select(Path.GetFileName).Distinct(StringComparer.OrdinalIgnoreCase);
        foreach (var dir in dirs)
            foreach (var file in Files(config, Path.Combine("BiomePresets", dir!))) yield return file;
    }
    public static NativeWorldPreset Project(Rp2WorldPresetArchive archive, Func<string,string,int> parseEnum, bool biotech, bool odyssey)
    {
        var root = XElement.Parse(archive.Details);
        string Field(string key, string fallback) => root.Element(key) is { } e ? (!e.HasElements ? e.Value : throw new InvalidDataException("Invalid native field: " + key)) : fallback;
        return WorldPresetStore.Validate(new NativeWorldPreset(archive.Name, archive.Description, archive.SavedDateTicks,
            XmlConvert.ToInt32(Field("subcount", "10")), parseEnum("rainfall",Field("rainfall","Normal")),
            parseEnum("temperature",Field("temperature","Normal")),parseEnum("population",Field("population","Normal")),
            biotech ? XmlConvert.ToSingle(Field("pollution","0.05")) : null,
            odyssey ? parseEnum("landmarkDensity",Field("landmarkDensity","Normal")) : null,
            XmlConvert.ToBoolean(Field("includeSeedAndName","false").ToLowerInvariant()),Field("seedString",""),Field("planetName",""),
            XmlConvert.ToSingle(Field("planetCoverage","0.3"))));
    }
    public static void CheckWritePath(string path)
    {
        if (new FileInfo(path).LinkTarget != null) throw new IOException("Redirected profile file: " + path);
        for (var dir = new DirectoryInfo(Path.GetDirectoryName(Path.GetFullPath(path))!); dir != null; dir = dir.Parent)
            if (dir.LinkTarget != null) throw new IOException("Redirected profile directory: " + dir.FullName);
    }
    // Raw byte archive, never passed to Scribe or the generator.
    public static string CopyRaw(string source, string destinationFolder)
    {
        using var stream = File.OpenRead(source);
        if (stream.Length > Rp2WorldPresetArchive.MaxBytes) throw new InvalidDataException("Profile too large.");
        var bytes = new byte[(int)stream.Length]; stream.ReadExactly(bytes);
        if (stream.ReadByte() != -1) throw new IOException("Profile changed while reading.");
        using var reader = XmlReader.Create(new MemoryStream(bytes),new XmlReaderSettings { DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=Rp2WorldPresetArchive.MaxBytes });
        _ = XDocument.Load(reader);
        var path = Path.Combine(destinationFolder,Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()+".xml");
        CheckWritePath(path); Directory.CreateDirectory(destinationFolder);
        if (File.Exists(path)) { if (!File.ReadAllBytes(path).SequenceEqual(bytes)) throw new IOException("Archive collision."); return path; }
        var tmp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try { File.WriteAllBytes(tmp,bytes); File.Move(tmp,path,false); } finally { if (File.Exists(tmp)) File.Delete(tmp); }
        return path;
    }
}
