using System;
using System.Collections.Generic;
using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace RealisticPlanetMH.VanillaPlus;

// Pure data collection: no game API, RNG, or mutation of the input world.
internal sealed class Metric
{
    private readonly List<float> values = new();
    private double sum;
    internal int Invalid { get; private set; }
    internal void Add(float value)
    {
        if (!float.IsFinite(value)) { Invalid++; return; }
        values.Add(value); sum += value;
    }
    internal object Report()
    {
        values.Sort();
        float? P(double p) => values.Count == 0 ? null : values[(int)Math.Floor((values.Count - 1) * p)];
        return new { valid = values.Count, invalid = Invalid, mean = values.Count == 0 ? (double?)null : sum / values.Count, min = P(0), p10 = P(.1), p50 = P(.5), p90 = P(.9), max = P(1) };
    }
}
internal sealed class Fingerprint : IDisposable
{
    private readonly IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
    internal void Int(int value)
    {
        Span<byte> data = stackalloc byte[4]; BinaryPrimitives.WriteInt32LittleEndian(data, value); hash.AppendData(data);
    }
    internal void Float(float value) => Int(BitConverter.SingleToInt32Bits(value));
    internal void Text(string value) { var bytes = Encoding.UTF8.GetBytes(value); Int(bytes.Length); hash.AppendData(bytes); }
    internal string Finish() => Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
    public void Dispose() => hash.Dispose();
}
internal sealed class WorldMetrics : IDisposable
{
    private readonly Fingerprint terrain = new(), topology = new();
    private readonly Metric elevation = new(), temperature = new(), rainfall = new(), swampiness = new();
    private readonly SortedDictionary<string,int> biomes = new(StringComparer.Ordinal), hills = new(StringComparer.Ordinal);
    private int total, land, water, invalidIds, invalidNeighbors, roadTiles, riverTiles;
    internal void Add(int index, int tileId, string biome, string hill, bool isWater, float e, float t, float r, float s, bool road, bool river, IReadOnlyList<int> neighbors, int expectedCount)
    {
        total++; if (tileId != index) invalidIds++;
        terrain.Int(index); terrain.Int(tileId); terrain.Text(biome); terrain.Text(hill); terrain.Int(isWater ? 1 : 0);
        terrain.Float(e); terrain.Float(t); terrain.Float(r); terrain.Float(s);
        topology.Int(index); topology.Int(neighbors.Count);
        for (int j = 0; j < neighbors.Count; j++)
        {
            int id = neighbors[j]; topology.Int(id);
            bool duplicate = false;
            for (int k = 0; k < j; k++) if (neighbors[k] == id) { duplicate = true; break; }
            if (id < 0 || id >= expectedCount || id == index || duplicate) invalidNeighbors++;
        }
        if (road) roadTiles++; if (river) riverTiles++;
        if (isWater) { water++; return; }
        land++; Count(biomes, biome); Count(hills, hill);
        elevation.Add(e); temperature.Add(t); rainfall.Add(r); swampiness.Add(s);
    }
    private static void Count(SortedDictionary<string,int> map, string key) => map[key] = map.TryGetValue(key, out int n) ? n+1 : 1;
    internal object Report() => new { total, land, water, invalidIds, invalidNeighbors, roadTiles, riverTiles, biomes, hills,
        elevation = elevation.Report(), temperature = temperature.Report(), rainfall = rainfall.Report(), swampiness = swampiness.Report(), terrainSha256 = terrain.Finish(), topologySha256 = topology.Finish() };
    public void Dispose() { terrain.Dispose(); topology.Dispose(); }
}
