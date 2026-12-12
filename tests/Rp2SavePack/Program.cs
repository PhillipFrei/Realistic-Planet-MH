using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RealisticPlanetMH.Rp2Port.Astronomy;
using RealisticPlanetMH.Rp2Port.Climate;

int checks = 0;
void Check(bool ok, string description)
{
    if (!ok) throw new Exception($"AP03.4 failure: {description}");
    checks++;
}
void Throws<T>(Action action, string description) where T : Exception
{
    try { action(); }
    catch (T) { checks++; return; }
    throw new Exception($"AP03.4 expected {typeof(T).Name}: {description}");
}
void Near(float actual, float expected, float tolerance, string description) =>
    Check(MathF.Abs(actual - expected) <= tolerance, description + $": {actual} vs {expected}");

var signed = new[] { -327.68f, -2.5f, 0f, 1.25f, 327.67f, 400f };
byte[] hundredths = ClimatePackCodec.EncodeHundredths(signed);
Check(hundredths.Length == signed.Length * 2, "signed UInt16 storage length");
Check(hundredths[0] == 0x00 && hundredths[1] == 0x80 &&
      hundredths[2] == 0x06 && hundredths[3] == 0xFF,
      "negative signed hundredths little-endian golden bytes");
float[] signedAgain = ClimatePackCodec.DecodeHundredths(hundredths);
Near(signedAgain[1], -2.5f, 0.0001f, "signed negative hundredths");
Near(signedAgain[3], 1.25f, 0.0001f, "signed positive hundredths");
Near(signedAgain[5], 327.67f, 0.0001f, "signed saturation high");
Check(ClimatePackCodec.DecodeHundredths(ClimatePackCodec.EncodeHundredths(new[] {-400f}))[0] == -327.68f,
    "signed saturation low");
Check(ClimatePackCodec.EncodeThousandths(new[] { 1f }).SequenceEqual(new byte[] { 0xE8, 0x03 }),
    "unsigned thousandths golden bytes 1000 -> E8 03");
Near(ClimatePackCodec.DecodeThousandths(ClimatePackCodec.EncodeThousandths(new[] { 1.234f }))[0],
    1.234f, 0.0001f, "unsigned thousandths scale");
Check(ClimatePackCodec.DecodeMillimeters(ClimatePackCodec.EncodeMillimeters(new[] { -3f, 100000f }))
      .SequenceEqual(new[] {0f, 65535f}), "millimeter clamp 0..65535");
byte[] unity = ClimatePackCodec.EncodeUnitByte(new[] { 0f, 1f, 0.5f, -1f, 2f });
Check(unity.SequenceEqual(new byte[] {0, 255, 128, 0, 255}), "unit byte saturation and ties to even");
Near(ClimatePackCodec.DecodeUnitByte(new byte[] { 128 })[0], 128f / 255f, 0.00001f, "unit byte decode");
Check(ClimatePackCodec.EncodeFlow(new[] { 0f }).SequenceEqual(new byte[] { 0, 0 }),
    "flow=0 packed=0");
Near(ClimatePackCodec.DecodeFlow(ClimatePackCodec.EncodeFlow(new[] { 1f }))[0], 1f, 0.00001f,
    "flow=1 logarithmic exact midpoint");
Check(ClimatePackCodec.EncodeFlow(new[] { 1e30f }).SequenceEqual(new byte[] {255,255}),
    "flow saturation maximum");
var wind = new[] { new Vector3(1f, -2f, 0.25f), new Vector3(-400f, 400f, 0f) };
var packedWind = ClimatePackCodec.EncodeVector3Hundredths(wind);
Check(packedWind.Take(6).SequenceEqual(new byte[] {100, 0, 56, 255, 25, 0}),
    "wind vector little-endian golden bytes");
var wind2 = ClimatePackCodec.DecodeVector3Hundredths(packedWind);
Check(wind2.Length == 2 && Vector3.Distance(wind2[0], wind[0]) < 0.001f,
    "vector3 centis roundtrip");
Near(wind2[1].X, -327.68f, 0.0001f, "wind negative saturation");
Near(wind2[1].Y, 327.67f, 0.0001f, "wind positive saturation");
byte[] elevations = ClimatePackCodec.EncodeExactFloat32(new[] { 0f, 12.5f, -1.5f });
Check(elevations.Take(4).SequenceEqual(new byte[] {0,0,0,0}) &&
      elevations.Skip(4).Take(4).SequenceEqual(new byte[] {0,0,72,65}),
      "exact elevation IEEE754 little-endian golden bytes");
Check(ClimatePackCodec.DecodeExactFloat32(elevations).SequenceEqual(new[] {0f,12.5f,-1.5f}),
    "exact elevations bitwise roundtrip");
Throws<InvalidDataException>(() => ClimatePackCodec.DecodeHundredths(new byte[] {1}), "odd short bytes");
Throws<InvalidDataException>(() => ClimatePackCodec.DecodeVector3Hundredths(new byte[5]), "truncated vector");
Throws<InvalidDataException>(() => ClimatePackCodec.DecodeExactFloat32(new byte[5]), "truncated float");
Throws<ArgumentOutOfRangeException>(() => ClimatePackCodec.EncodeHundredths(new[] { float.NaN }), "reject NaN");
Throws<ArgumentOutOfRangeException>(() => ClimatePackCodec.EncodeUnitByte(new[] { float.PositiveInfinity }), "reject infinity");
Throws<ArgumentOutOfRangeException>(() => ClimatePackCodec.EncodeVector3Hundredths(new[] { new Vector3(float.NaN, 0, 0) }),
    "reject invalid vector");

var store = new Dictionary<string, string>(StringComparer.Ordinal);
ClimatePackEnvelope.Write(store, "wind_q", packedWind);
Check(store.ContainsKey("wind_q_z") && !store.ContainsKey("wind_q"), "exact original suffix _z");
Check(ClimatePackEnvelope.Read(store, "wind_q")!.SequenceEqual(packedWind), "gzip/base64 roundtrip");
store.Clear();
store["wind_q"] = Convert.ToBase64String(packedWind);
Check(ClimatePackEnvelope.Read(store, "wind_q")!.SequenceEqual(packedWind), "legacy Base64 fallback");
store["wind_q_z"] = "%%%%";
Throws<InvalidDataException>(() => ClimatePackEnvelope.Read(store, "wind_q"), "corrupt compressed field fails closed");
store.Clear();
Check(ClimatePackEnvelope.Read(store, "wind_q") is null, "absent optional pack returns null");
ClimatePackEnvelope.Write(store, "wind_q", Array.Empty<byte>());
Check(ClimatePackEnvelope.Read(store, "wind_q")!.Length == 0, "empty field roundtrip");
ClimatePackEnvelope.Write(store, "wind_q", null);
Check(!store.ContainsKey("wind_q_z"), "null optional is not a fake payload");
Throws<ArgumentException>(() => ClimatePackEnvelope.Write(store, "bad_z", new byte[1]), "invalid save key");
ClimatePackEnvelope.Write(store, "bomb", new byte[ClimatePackEnvelope.MaximumDecompressedBytes]);
Check(ClimatePackEnvelope.Read(store, "bomb")!.Length == ClimatePackEnvelope.MaximumDecompressedBytes,
    "upper bound exactly accepted");
var overLimitBytes = new byte[ClimatePackEnvelope.MaximumDecompressedBytes + 1];
using (var output = new MemoryStream())
{
    using (var gz = new System.IO.Compression.GZipStream(output,
        System.IO.Compression.CompressionLevel.Optimal, leaveOpen:true)) gz.Write(overLimitBytes);
    store["bomb_z"] = Convert.ToBase64String(output.ToArray());
}
Throws<InvalidDataException>(() => ClimatePackEnvelope.Read(store, "bomb"), "gzip expansion above limit rejected");

Check(ClimateGameplayPack.FormatVersion == 2 && ClimateGameplayPack.Labels.Count == 19 &&
      ClimateGameplayPack.Labels.Distinct().Count() == 19, "19 exact RP2 format-v2 field labels");
var climate = new ClimateData();
climate.InitializeArrays(2);
climate.SeasonalAmp![0] = 23.45f;
climate.AridityIndex![1] = 0.234f;
climate.Continentality![0] = 0.5f;
climate.MonsoonBoost![0] = 140f;
climate.FlowAccumulationTopology![0] = 100f;
climate.SummerWind![0] = new Vector3(1.25f, -1f, 0f);
climate.JuneConvergence = new[] { 2.5f, -1.75f };
climate.ExactElevationMeters = new[] { 217.25f, -12.75f };
var gameplay = ClimateGameplayPack.Encode(climate);
Check(gameplay.Count == 14 && gameplay.Keys.All(k => k.EndsWith("_z")),
      "all initialized v2 fields saved; absent diagnostic vectors remain null");
var loadedClimate = new ClimateData();
loadedClimate.InitializeArrays(2);
ClimateGameplayPack.DecodeInto(loadedClimate, gameplay);
Near(loadedClimate.SeasonalAmp![0], 23.45f, .01f, "v2 seasonal amplitude");
Near(loadedClimate.AridityIndex![1], .234f, .001f, "v2 aridity");
Near(loadedClimate.MonsoonBoost![0], 140f, 1f, "v2 monsoon");
Near(loadedClimate.FlowAccumulationTopology![0], 100f, 1f, "log-encoded hydrology");
Near(loadedClimate.SummerWind![0].X, 1.25f, 0.01f, "v2 wind vector");
Near(loadedClimate.ExactElevationMeters![0], 217.25f, 0f, "exact elevation as original float32");
Check(!loadedClimate.ArraysReady, "reading pack does not claim full climate rebuild");
Check(loadedClimate.HasSavedWind() == false, "missing transport/convergence arrays require rebuild");
var badPack = new Dictionary<string, string>(gameplay);
ClimatePackEnvelope.Write(badPack, "equinoxConv_q", ClimatePackCodec.EncodeHundredths(new[] { 1f }));
var oldSeasonal = loadedClimate.SeasonalAmp;
Throws<InvalidDataException>(() => ClimateGameplayPack.DecodeInto(loadedClimate, badPack),
    "malformed late save field rejected");
Check(ReferenceEquals(oldSeasonal, loadedClimate.SeasonalAmp),
    "failed multi-field load does not partially mutate an existing climate");
Throws<InvalidDataException>(() => ClimateGameplayPack.DecodeInto(loadedClimate,
    new Dictionary<string, string>()), "missing entire pack must not be interpreted as valid");

var tiles = new[] { new GeographyHashTile(100.5f, ClimateWaterBiome.Ocean),
                    new GeographyHashTile(-2f, ClimateWaterBiome.Lake),
                    new GeographyHashTile(0f, ClimateWaterBiome.Other) };
Check(ClimateGeographyHash.Compute(tiles) == 549160862, "original FNV hash for rounded elevation");
Check(ClimateGeographyHash.Compute(tiles, new[] {100.5f, -2f, 0f}) == -537667260,
    "original FNV bitwise exact-elevation hash");
Throws<ArgumentException>(() => ClimateGeographyHash.Compute(tiles, new[] {1f}),
    "reject wrong-size exact elevation array");
var climateInput = new Dictionary<string, string> { ["circHeatWarmHpaPerC"] = "2.5", ["grpMonsoon"] = "1" };
var hydroInput = new Dictionary<string, string> { ["referenceRainfallMm"] = "1000" };
var bakeRecord = new ClimateBakeRecord();
bakeRecord.Capture(new ClimateBakeInputs(SeaLevel.EarthLike, AxialTilt.High, 7, 1f, 2, 1,
    1.5f, 549160862, 1200, "Generation", EarthHeightmap: true),
    climateInput, hydroInput);
Check(bakeRecord.ModelVersion == 39 && bakeRecord.Subcount == 7 &&
      bakeRecord.SeaLevel == SeaLevel.EarthLike && bakeRecord.AxialTilt == AxialTilt.High,
      "bake inputs and original model version");
Check(bakeRecord.InputHash == 549160862 && bakeRecord.BakedAtTick == 1200 &&
      bakeRecord.Coverage == 1f && bakeRecord.RiverDensity == 1.5f && bakeRecord.EarthHeightmap,
      "bake bakeRecord scalar capture");
climateInput["grpMonsoon"] = "0";
Check(bakeRecord.ClimateSettings["grpMonsoon"] == "1", "original deep-copy settings semantics");
Throws<ArgumentOutOfRangeException>(() =>
    bakeRecord.Capture(new ClimateBakeInputs(SeaLevel.Normal, AxialTilt.Normal, 7, 0f, 0, 0, 1f, 0, 0),
        climateInput, hydroInput), "invalid coverage cannot replace existing baked bakeRecord");
Check(bakeRecord.Coverage == 1f, "failed bakeRecord capture remains unchanged");
Check(ClimateBakeRecord.CurrentModelVersion == 39, "RP2 model current pinned to 39");

Console.WriteLine($"PASS: {checks} AP03.4 climate-pack/bakeRecord codec checks. No actual RimWorld Scribe or Ingame tests.");
