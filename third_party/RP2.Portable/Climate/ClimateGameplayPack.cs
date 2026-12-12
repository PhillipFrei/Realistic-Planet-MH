// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/WorldGen/Climate/ClimateData.cs (ExposeGameplayPack)
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: extract exact 19 original v2 gameplay-pack field names into a pure
// .NET 10 encode/decode adapter, using separate storage instead of Verse.Scribe.
// Decode is transactional: validate every field before changing ClimateData.
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;

namespace RealisticPlanetMH.Rp2Port.Climate;

/// <summary>
/// Compact RP2 v2 gameplay arrays only. Does not serialize ClimateBakeRecord,
/// pole/equator/rain scalar values, or any of the legacy-v1 fields.
/// </summary>
public static class ClimateGameplayPack
{
    public const int FormatVersion = 2;

    public static readonly IReadOnlyList<string> Labels = Array.AsReadOnly(new[]
    {
        "seasonalAmp_q", "aridity_q", "continentality_q", "upwindRelief_q",
        "leeward_q", "monsoonBoost_q", "flowAccum_q", "driestRain_q",
        "wettestRain_q", "exactElevationM", "summerWind_q", "winterWind_q",
        "equinoxWind_q", "transportJune_q", "transportDecember_q",
        "transportEquinox_q", "juneConv_q", "decemberConv_q", "equinoxConv_q"
    });

    public static Dictionary<string, string> Encode(ClimateData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.TileCount <= 0) throw new InvalidOperationException("ClimateData is uninitialized.");
        var store = new Dictionary<string, string>(StringComparer.Ordinal);

        void Float(string label, float[]? values, Func<float[], byte[]> codec)
        {
            if (values is not null) ClimatePackEnvelope.Write(store, label, codec(ExpectTileCount(values, data.TileCount, label)));
        }
        void Vector(string label, Vector3[]? values)
        {
            if (values is not null)
                ClimatePackEnvelope.Write(store, label, ClimatePackCodec.EncodeVector3Hundredths(ExpectTileCount(values, data.TileCount, label)));
        }

        Float("seasonalAmp_q", data.SeasonalAmp, ClimatePackCodec.EncodeHundredths);
        Float("aridity_q", data.AridityIndex, ClimatePackCodec.EncodeThousandths);
        Float("continentality_q", data.Continentality, ClimatePackCodec.EncodeUnitByte);
        Float("upwindRelief_q", data.UpwindReliefIndex, ClimatePackCodec.EncodeThousandths);
        Float("leeward_q", data.LeewardShadowIndex, ClimatePackCodec.EncodeThousandths);
        Float("monsoonBoost_q", data.MonsoonBoost, ClimatePackCodec.EncodeMillimeters);
        Float("flowAccum_q", data.FlowAccumulationTopology, ClimatePackCodec.EncodeFlow);
        Float("driestRain_q", data.DriestSeasonRainMm, ClimatePackCodec.EncodeMillimeters);
        Float("wettestRain_q", data.WettestSeasonRainMm, ClimatePackCodec.EncodeMillimeters);
        Float("exactElevationM", data.ExactElevationMeters, ClimatePackCodec.EncodeExactFloat32);
        Vector("summerWind_q", data.SummerWind);
        Vector("winterWind_q", data.WinterWind);
        Vector("equinoxWind_q", data.EquinoxWind);
        Vector("transportJune_q", data.TransportJune);
        Vector("transportDecember_q", data.TransportDecember);
        Vector("transportEquinox_q", data.TransportEquinox);
        Float("juneConv_q", data.JuneConvergence, ClimatePackCodec.EncodeHundredths);
        Float("decemberConv_q", data.DecemberConvergence, ClimatePackCodec.EncodeHundredths);
        Float("equinoxConv_q", data.EquinoxConvergence, ClimatePackCodec.EncodeHundredths);
        return store;
    }

    /// <summary>
    /// Does NOT call MarkArraysReady: RP2 world load reconstructs diagnostics and
    /// gameplay fields from tiles later, after the record/geometry have been checked.
    /// Throws on corrupt or wrong-sized fields without mutating target.
    /// </summary>
    public static void DecodeInto(ClimateData target, IReadOnlyDictionary<string, string> store)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(store);
        int n = target.TileCount;
        if (n <= 0) throw new InvalidOperationException("Initialize arrays before loading climate.");
        if (!Labels.Any(label => store.ContainsKey(label + "_z") || store.ContainsKey(label)))
            throw new InvalidDataException("Not a v2 climate gameplay pack: no known field names.");

        float[]? Float(string label, Func<byte[], float[]> decoder)
        {
            byte[]? bytes = ClimatePackEnvelope.Read(store, label);
            return bytes is null ? null : ExpectTileCount(decoder(bytes), n, label);
        }
        Vector3[]? Vector(string label)
        {
            byte[]? bytes = ClimatePackEnvelope.Read(store, label);
            return bytes is null ? null : ExpectTileCount(ClimatePackCodec.DecodeVector3Hundredths(bytes), n, label);
        }

        // Decode and validate ALL values locally before touching any existing arrays.
        var seasonalAmp = Float("seasonalAmp_q", ClimatePackCodec.DecodeHundredths);
        var aridity = Float("aridity_q", ClimatePackCodec.DecodeThousandths);
        var continentality = Float("continentality_q", ClimatePackCodec.DecodeUnitByte);
        var upwindRelief = Float("upwindRelief_q", ClimatePackCodec.DecodeThousandths);
        var leeward = Float("leeward_q", ClimatePackCodec.DecodeThousandths);
        var monsoon = Float("monsoonBoost_q", ClimatePackCodec.DecodeMillimeters);
        var flow = Float("flowAccum_q", ClimatePackCodec.DecodeFlow);
        var driest = Float("driestRain_q", ClimatePackCodec.DecodeMillimeters);
        var wettest = Float("wettestRain_q", ClimatePackCodec.DecodeMillimeters);
        var elevation = Float("exactElevationM", ClimatePackCodec.DecodeExactFloat32);
        var summer = Vector("summerWind_q");
        var winter = Vector("winterWind_q");
        var equinox = Vector("equinoxWind_q");
        var juneTransport = Vector("transportJune_q");
        var decemberTransport = Vector("transportDecember_q");
        var equinoxTransport = Vector("transportEquinox_q");
        var juneConv = Float("juneConv_q", ClimatePackCodec.DecodeHundredths);
        var decConv = Float("decemberConv_q", ClimatePackCodec.DecodeHundredths);
        var equinoxConv = Float("equinoxConv_q", ClimatePackCodec.DecodeHundredths);

        target.SeasonalAmp = seasonalAmp;
        target.AridityIndex = aridity;
        target.Continentality = continentality;
        target.UpwindReliefIndex = upwindRelief;
        target.LeewardShadowIndex = leeward;
        target.MonsoonBoost = monsoon;
        target.FlowAccumulationTopology = flow;
        target.DriestSeasonRainMm = driest;
        target.WettestSeasonRainMm = wettest;
        target.ExactElevationMeters = elevation;
        target.SummerWind = summer;
        target.WinterWind = winter;
        target.EquinoxWind = equinox;
        target.TransportJune = juneTransport;
        target.TransportDecember = decemberTransport;
        target.TransportEquinox = equinoxTransport;
        target.JuneConvergence = juneConv;
        target.DecemberConvergence = decConv;
        target.EquinoxConvergence = equinoxConv;
    }

    private static T[] ExpectTileCount<T>(T[] values, int n, string label)
    {
        if (values.Length != n)
            throw new InvalidDataException($"RP2 pack field '{label}' has {values.Length} values, expected {n}.");
        return values;
    }
}
