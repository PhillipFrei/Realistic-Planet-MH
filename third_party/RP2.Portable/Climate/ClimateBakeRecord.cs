// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/WorldGen/Climate/ClimateBakeRecord.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: extract geometry FNV hash and capture-time immutable header, remove
// RimWorld/Verse/Scribe dependence. Deep settings are opaque snapshots until the
// actual ClimateConfiguration/HydrologyConfiguration types are ported.
using System;
using System.Collections.Generic;
using RealisticPlanetMH.Rp2Port.Astronomy;

namespace RealisticPlanetMH.Rp2Port.Climate;

/// <summary>Original RP2 sea-level ordinal values preserved.</summary>
public enum SeaLevel
{
    Low = 0, Normal = 1, SlightlyHigh = 2, EarthLike = 3, High = 4
}

/// <summary>Original RP2 biome-water classification used by HashGeography.</summary>
public enum ClimateWaterBiome : byte { Other = 0, Ocean = 1, Lake = 2 }

public readonly record struct GeographyHashTile(float ElevationMeters, ClimateWaterBiome WaterBiome);

/// <summary>
/// RP2 FNV-1a hashing of elevation and ocean/lake biome category. This is the
/// original model's inputHash contract, not a cryptographic checksum.
/// </summary>
public static class ClimateGeographyHash
{
    public static int Compute(IReadOnlyList<GeographyHashTile> tiles, float[]? exactElevations = null)
    {
        ArgumentNullException.ThrowIfNull(tiles);
        if (exactElevations is not null && exactElevations.Length != tiles.Count)
            throw new ArgumentException("Exact-elevation count must match surface tiles.", nameof(exactElevations));
        unchecked
        {
            uint hash = 2166136261;
            for (int i = 0; i < tiles.Count; i++)
            {
                float value = exactElevations is null ? tiles[i].ElevationMeters : exactElevations[i];
                if (!float.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(tiles), "Nonfinite elevation.");
                int elevation;
                if (exactElevations is not null)
                    elevation = BitConverter.SingleToInt32Bits(value);
                else
                    elevation = (int)Math.Clamp(MathF.Round(value, MidpointRounding.ToEven), int.MinValue, int.MaxValue);
                hash = (hash ^ (uint)elevation) * 16777619u;
                hash = (hash ^ (uint)tiles[i].WaterBiome) * 16777619u;
            }
            return (int)hash;
        }
    }
}

/// <summary>
/// Port of RP2's 15-field ClimateBakeRecord *data model*, not its IExposable
/// Scribe implementation. Settings values are opaque, deep-copied key/value
/// snapshots; no game settings are silently inferred, and this class must NOT
/// be written into a real RimWorld save until the original config schema is ported.
/// </summary>
public sealed class ClimateBakeRecord
{
    public const int CurrentModelVersion = 39; // Source: RP2 ClimateModelVersion.cs

    public int ModelVersion { get; private set; }
    public IReadOnlyDictionary<string, string> ClimateSettings { get; private set; } =
        new Dictionary<string, string>();
    public IReadOnlyDictionary<string, string> HydrologySettings { get; private set; } =
        new Dictionary<string, string>();
    public SeaLevel SeaLevel { get; private set; } = SeaLevel.Normal;
    public AxialTilt AxialTilt { get; private set; } = AxialTilt.Normal;
    public int Subcount { get; private set; } = 10;
    public float Coverage { get; private set; } = 1f;
    public int RainfallPreset { get; private set; } // adapter must map RimWorld enum
    public int TemperaturePreset { get; private set; } // adapter must map RimWorld enum
    public float RiverDensity { get; private set; } = 1f;
    public int InputHash { get; private set; }
    public int BakedAtTick { get; private set; }
    public string Source { get; private set; } = "Generation";
    public bool EarthHeightmap { get; private set; }
    public bool TectonicHeightmap { get; private set; }

    /// <summary>
    /// Capture the exact inputs used for a baked world, never the player's later
    /// mod settings. Copies dictionaries so future edits do not mutate the record.
    /// </summary>
    public void Capture(
        ClimateBakeInputs inputs,
        IReadOnlyDictionary<string, string> climateSettings,
        IReadOnlyDictionary<string, string> hydrologySettings)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(climateSettings);
        ArgumentNullException.ThrowIfNull(hydrologySettings);
        if (inputs.Subcount < 1 || !float.IsFinite(inputs.Coverage) ||
            inputs.Coverage <= 0f || inputs.Coverage > 1f ||
            !float.IsFinite(inputs.RiverDensity) || inputs.RiverDensity < 0f)
            throw new ArgumentOutOfRangeException(nameof(inputs), "Invalid world generation parameters.");
        // Stage every validation and clone before modifying the record.
        var climateCopy = new Dictionary<string, string>(climateSettings, StringComparer.Ordinal);
        var hydroCopy = new Dictionary<string, string>(hydrologySettings, StringComparer.Ordinal);
        foreach (var pair in climateCopy)
            if (string.IsNullOrEmpty(pair.Key) || pair.Value is null)
                throw new ArgumentException("Invalid climate-settings snapshot.", nameof(climateSettings));
        foreach (var pair in hydroCopy)
            if (string.IsNullOrEmpty(pair.Key) || pair.Value is null)
                throw new ArgumentException("Invalid hydrology-settings snapshot.", nameof(hydrologySettings));
        ModelVersion = CurrentModelVersion;
        ClimateSettings = new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(climateCopy);
        HydrologySettings = new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(hydroCopy);
        SeaLevel = inputs.SeaLevel;
        AxialTilt = inputs.AxialTilt;
        Subcount = inputs.Subcount;
        Coverage = inputs.Coverage;
        RainfallPreset = inputs.RainfallPreset;
        TemperaturePreset = inputs.TemperaturePreset;
        RiverDensity = inputs.RiverDensity;
        InputHash = inputs.InputHash;
        BakedAtTick = inputs.BakedAtTick;
        Source = inputs.Source ?? "Generation";
        EarthHeightmap = inputs.EarthHeightmap;
        TectonicHeightmap = inputs.TectonicHeightmap;
    }
}

public sealed record ClimateBakeInputs(
    SeaLevel SeaLevel,
    AxialTilt AxialTilt,
    int Subcount,
    float Coverage,
    int RainfallPreset,
    int TemperaturePreset,
    float RiverDensity,
    int InputHash,
    int BakedAtTick,
    string? Source = "Generation",
    bool EarthHeightmap = false,
    bool TectonicHeightmap = false);
