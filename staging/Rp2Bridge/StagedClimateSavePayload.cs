// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/WorldGen/Climate/ClimateData.cs, ExposeData/ExposeGameplayPack;
//           Source/WorldGen/Climate/ClimatePack.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: a staged Scribe adapter uses the original v2 keys and Scribe_Deep,
// but delegates binary codecs to the separately ported .NET 10 ClimateGameplayPack.
// Never automatically publish or mark climate arrays ready after loading.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RealisticPlanetMH.Rp2Bridge.Configuration;
using RealisticPlanetMH.Rp2Port.Climate;
using Verse;

namespace RealisticPlanetMH.Rp2Bridge;

/// <summary>
/// RP2 v2 Scribe field adapter only, deliberately separate from the MH game
/// assembly. Allows deterministic testing of complete config snapshots and
/// quantized arrays without accepting an unverified RP2 world for normal play.
/// </summary>
public sealed class StagedClimateSavePayload : IExposable
{
    public int climateFormat = ClimateGameplayPack.FormatVersion;
    public float poleMean;
    public float equatorMean;
    public float baseRain;
    public StagedClimateBakeRecord bakeRecord = new();

    private Dictionary<string, string> encodedFields = new(StringComparer.Ordinal);

    public int SavedFieldCount => encodedFields.Count;
    public IReadOnlyDictionary<string, string> EncodedFields =>
        new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(encodedFields);

    public void Capture(
        ClimateData data,
        StagedClimateBakeRecord record,
        float capturedPoleMean,
        float capturedEquatorMean,
        float capturedBaseRain)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(record);
        if (!data.ArraysReady || record.modelVersion != ClimateBakeRecord.CurrentModelVersion)
            throw new InvalidOperationException("RP2 bake record and validated completed climate are required.");
        if (!float.IsFinite(capturedPoleMean) || !float.IsFinite(capturedEquatorMean) ||
            !float.IsFinite(capturedBaseRain))
            throw new ArgumentOutOfRangeException(nameof(capturedPoleMean), "Nonfinite gameplay climate scalar.");

        // Do all potentially failing encoding first: never partially replace
        // an existing staged payload if one array is invalid.
        var encoded = ClimateGameplayPack.Encode(data);
        if (encoded.Count == 0)
            throw new InvalidDataException("A completed climate must contain gameplay pack data.");
        encodedFields = encoded;
        bakeRecord = record;
        climateFormat = ClimateGameplayPack.FormatVersion;
        poleMean = capturedPoleMean;
        equatorMean = capturedEquatorMean;
        baseRain = capturedBaseRain;
    }

    public void ExposeData()
    {
        if (Scribe.mode == LoadSaveMode.Saving)
        {
            if (climateFormat != ClimateGameplayPack.FormatVersion ||
                bakeRecord is null || encodedFields.Count == 0)
                throw new InvalidOperationException("Cannot save missing or unverified RP2 v2 data.");
        }

        Scribe_Values.Look(ref climateFormat, "climateFormat", 1);
        Scribe_Values.Look(ref poleMean, "poleMean", 0f);
        Scribe_Values.Look(ref equatorMean, "equatorMean", 0f);
        Scribe_Values.Look(ref baseRain, "baseRain", 0f);

        if (Scribe.mode == LoadSaveMode.LoadingVars)
            encodedFields = new Dictionary<string, string>(StringComparer.Ordinal);
        if (Scribe.mode == LoadSaveMode.LoadingVars && climateFormat != ClimateGameplayPack.FormatVersion)
            throw new InvalidDataException("RP2 legacy-v1 climate saves are not supported by this staged v2 adapter.");

        // Original RP2 writes a _z key, with old noncompressed label fallback.
        // Scribe owns XML; these separate string entries carry identical Base64.
        foreach (string label in ClimateGameplayPack.Labels)
        {
            string compressed = Scribe.mode == LoadSaveMode.Saving
                ? (encodedFields.TryGetValue(label + "_z", out var value) ? value : null)
                : null;
            Scribe_Values.Look(ref compressed, label + "_z");

            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                if (!string.IsNullOrEmpty(compressed))
                {
                    encodedFields[label + "_z"] = compressed;
                }
                else
                {
                    string legacy = null;
                    Scribe_Values.Look(ref legacy, label);
                    if (!string.IsNullOrEmpty(legacy))
                        encodedFields[label] = legacy;
                }
            }
        }

        Scribe_Deep.Look(ref bakeRecord, "bakeRecord");
    }

    /// <summary>
    /// Decode to a new detached container after caller checks world grid size and
    /// model version. Never call this in WorldComponent.FinalizeInit before the
    /// genuine 1.7 WorldGen and saved-world compatibility tests are completed.
    /// </summary>
    public ClimateData DecodeDetached(int tileCount)
    {
        if (climateFormat != ClimateGameplayPack.FormatVersion ||
            bakeRecord is null || bakeRecord.modelVersion != ClimateBakeRecord.CurrentModelVersion)
            throw new InvalidDataException("Incompatible or missing RP2 climate bake record.");
        if (tileCount <= 0 || tileCount > ClimatePackCodec.MaximumArrayElements)
            throw new ArgumentOutOfRangeException(nameof(tileCount));
        var detached = new ClimateData();
        detached.InitializeArrays(tileCount);
        ClimateGameplayPack.DecodeInto(detached, encodedFields);
        // No ArraysReady flag; diagnostics, exact elevation, world geometry,
        // temperature and biome reconstruction are still pending.
        return detached;
    }
}
