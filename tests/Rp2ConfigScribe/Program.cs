using System;
using System.IO;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using RealisticPlanetMH.Rp2Bridge;
using RealisticPlanetMH.Rp2Bridge.Configuration;
using RealisticPlanetMH.Rp2Port.Astronomy;
using RealisticPlanetMH.Rp2Port.Climate;
using RimWorld;
using RimWorld.Planet;
using Verse;

int checks = 0;
void Check([DoesNotReturnIf(false)] bool ok, string description)
{
    if (!ok) throw new Exception($"AP03.5: {description}");
    checks++;
}
void Throws<T>(Action action, string description) where T : Exception
{
    try { action(); }
    catch (T) { checks++; return; }
    throw new Exception($"AP03.5 expected {typeof(T).Name}: {description}");
}
void Near(float actual, float expected, float tolerance, string description) =>
    Check(MathF.Abs(actual - expected) <= tolerance, description + $": {actual} vs {expected}");

var climate = new ClimateConfiguration();
var hydro = new HydrologyConfiguration();
Check(typeof(ClimateConfiguration).GetFields().Count(f =>
      f.FieldType.IsGenericType && f.FieldType.GetGenericTypeDefinition() == typeof(ConfigValue<>)) == 66,
    "all 66 upstream climate parameters present");
Check(typeof(HydrologyConfiguration).GetFields().Count(f =>
      f.FieldType.IsGenericType && f.FieldType.GetGenericTypeDefinition() == typeof(ConfigValue<>)) == 11,
    "all 11 upstream hydrology parameters present");
Check(climate.manualPolarTemp.CurrentValue == -29.5f && climate.manualEquatorialTemp.CurrentValue == 31f &&
      climate.circHeatWarmHpaPerC.CurrentValue == 2.5f && climate.twoLayerMoisture.CurrentValue,
      "original climate numeric and two-layer defaults");
Check(hydro.referenceRainfallMm.CurrentValue == 1000f && hydro.LakeMutatorsEnabled.CurrentValue &&
      !hydro.LakeConversionEnabled.CurrentValue && hydro.minRiverLengthTiles.CurrentValue == 5,
      "original hydrology defaults");
Near(climate.EffectiveMaritimeFadeKm, 3000f, .001f, "effective coastal fading default");

climate.grpOceanReach.CurrentValue = 0.5f;
climate.manualPolarTemp.CurrentValue = -35f;
Check(climate.HasModifications() && climate.EffectiveMaritimeFadeKm == 1500f,
    "climate parameters affect model calculations");
var climateCopy = new ClimateConfiguration();
climateCopy.CopyFrom(climate);
climate.manualPolarTemp.CurrentValue = -20f;
Check(climateCopy.manualPolarTemp.CurrentValue == -35f &&
      climateCopy.grpOceanReach.CurrentValue == .5f, "climate CopyFrom is deep by value");
climateCopy.ResetToDefaults();
Check(climateCopy.manualPolarTemp.CurrentValue == -29.5f &&
      climateCopy.grpOceanReach.CurrentValue == 1f, "public climate settings reset");
climate.circHeatWarmHpaPerC.CurrentValue = 1f;
climate.ResetToDefaults();
Check(climate.circHeatWarmHpaPerC.CurrentValue == 1f,
    "reset public controls preserves debug model constants");
climate.ResetModelConstants();
Check(climate.circHeatWarmHpaPerC.CurrentValue == 2.5f,
    "reset model constants returns original debug defaults");
climate.useEarthHeightmap.CurrentValue = true;
climate.ResetModelConstants();
Check(climate.useEarthHeightmap.CurrentValue,
    "reset model constants preserves original Earth-heightmap toggle");

hydro.referenceRainfallMm.CurrentValue = 2000f;
hydro.LakeConversionEnabled.CurrentValue = true;
var hydroCopy = new HydrologyConfiguration();
hydroCopy.CopyFrom(hydro);
hydro.referenceRainfallMm.CurrentValue = 1000f;
Check(hydroCopy.referenceRainfallMm.CurrentValue == 2000f &&
      hydroCopy.LakeConversionEnabled.CurrentValue, "hydrology CopyFrom copies feature flags too");
hydroCopy.ResetFeatureToggles();
Check(!hydroCopy.LakeConversionEnabled.CurrentValue &&
      hydroCopy.referenceRainfallMm.CurrentValue == 2000f,
      "reset features preserves numeric hydrology");
hydroCopy.ResetToDefaults();
Check(hydroCopy.referenceRainfallMm.CurrentValue == 1000f &&
      !hydroCopy.LakeConversionEnabled.CurrentValue, "hydrology numeric reset");
Check(!hydroCopy.HasModifications(), "hydrology back to defaults");

// Original RP2 7d75fba migration: old hillinessBias becomes mountainousness.
Scribe_Values.Storage.Clear();
Scribe_Values.Storage["hillinessBias"] = 0.25f;
Scribe.mode = LoadSaveMode.LoadingVars;
var legacyClimate = new ClimateConfiguration();
legacyClimate.ExposeData();
Near(legacyClimate.mountainousness.CurrentValue, 1.25f, 0.0001f,
    "legacy hilliness bias migrated to modern mountainousness");
Near(legacyClimate.hillinessBias.CurrentValue, 0f, 0f,
    "legacy hilliness bias cleared after migration");
Scribe_Values.Storage.Clear();

Check((int)OverallRainfall.Normal == 3 && (int)OverallTemperature.Normal == 3 &&
      Enum.GetValues<OverallRainfall>().Length == 7 && Enum.GetValues<OverallTemperature>().Length == 7,
      "RimWorld 1.7 climate preset numeric contract");
Check((int)LoadSaveMode.ResolvingCrossRefs == 3 && (int)LoadSaveMode.PostLoadInit == 4,
      "RimWorld 1.7 Scribe mode numeric contract");
var bakeRecord = new StagedClimateBakeRecord();
var inputs = new ClimateBakeInputs(SeaLevel.EarthLike, AxialTilt.High, 7,
    1f, (int)OverallRainfall.Normal, (int)OverallTemperature.Normal,
    1.25f, 1234567, 480, "Generation", EarthHeightmap: true);
bakeRecord.Capture(inputs, climate, hydro);
Check(bakeRecord.modelVersion == 39 && bakeRecord.seaLevel == SeaLevel.EarthLike &&
      bakeRecord.axialTilt == AxialTilt.High && bakeRecord.riverDensity == 1.25f,
      "original 15 bake-bakeRecord fields captured");
Check(bakeRecord.climateSettings is not null && bakeRecord.hydrologySettings is not null &&
      bakeRecord.climateSettings.ForceSaveAll && bakeRecord.hydrologySettings.ForceSaveAll,
      "bake bakeRecord forces complete config snapshots");
float snap = bakeRecord.climateSettings.circHeatWarmHpaPerC.CurrentValue;
climate.circHeatWarmHpaPerC.CurrentValue = 0.25f;
Check(bakeRecord.climateSettings.circHeatWarmHpaPerC.CurrentValue == snap,
      "bakeRecord snapshot is independent of later settings changes");
Throws<ArgumentOutOfRangeException>(() =>
    bakeRecord.Capture(inputs with { Coverage = 0f }, climate, hydro),
    "invalid world coverage rejected");

var data = new ClimateData();
data.InitializeArrays(2);
data.SeasonalAmp[0] = 23.45f;
data.Continentality[1] = 0.3f;
data.SummerWind[0] = new System.Numerics.Vector3(2f, -3f, 1f);
data.ExactElevationMeters = new[] { 105.5f, -35.25f };
data.MarkArraysReady();
var payload = new StagedClimateSavePayload();
payload.Capture(data, bakeRecord, -29.5f, 31f, 1050f);
Check(payload.SavedFieldCount > 0 && payload.climateFormat == 2,
      "v2 payload captured as original packed fields");

Scribe_Values.Storage.Clear();
Scribe_Values.Calls.Clear();
Scribe.mode = LoadSaveMode.Saving;
payload.ExposeData();
Check((int)Scribe_Values.Storage["climateFormat"] == 2 &&
      (float)Scribe_Values.Storage["poleMean"] == -29.5f &&
      (float)Scribe_Values.Storage["baseRain"] == 1050f,
      "original climate scalar keys persisted");
Check(Scribe_Values.Storage.ContainsKey("seasonalAmp_q_z") &&
      Scribe_Values.Storage.ContainsKey("summerWind_q_z") &&
      Scribe_Values.Storage.ContainsKey("bakeRecord/modelVersion"),
      "v2 gzip arrays and nested bake bakeRecord keys persisted");
Check(Scribe_Values.Storage.ContainsKey("bakeRecord/climateSettings/grpOceanReach") &&
      Scribe_Values.Storage.ContainsKey("bakeRecord/hydrologySettings/LakeConversionEnabled"),
      "full typed nested settings snapshots stored");
Check(Scribe_Values.Calls.Count(x => x.Key.StartsWith("bakeRecord/climateSettings/") &&
      x.ForceSave) == 66, "ForceSaveAll on all 66 climate entries");
Check(Scribe_Values.Calls.Count(x => x.Key.StartsWith("bakeRecord/hydrologySettings/") &&
      x.ForceSave) == 11, "ForceSaveAll on all 11 hydrology entries");

var restored = new StagedClimateSavePayload();
Scribe.mode = LoadSaveMode.LoadingVars;
restored.ExposeData();
Scribe.mode = LoadSaveMode.PostLoadInit;
restored.ExposeData(); // Real RimWorld Scribe lifecycle restores ForceSaveAll here.
Check(restored.bakeRecord is not null &&
      restored.bakeRecord.climateSettings is not null && restored.bakeRecord.hydrologySettings is not null &&
      restored.bakeRecord.climateSettings.manualPolarTemp.CurrentValue == -29.5f &&
      restored.bakeRecord.hydrologySettings.LakeConversionEnabled.CurrentValue,
      "Scribe_Deep nested climate/hydrology config roundtrip");
Check(restored.bakeRecord.climateSettings.ForceSaveAll &&
      restored.bakeRecord.hydrologySettings.ForceSaveAll,
      "post-load bake bakeRecord remains configured for full snapshots");
var decoded = restored.DecodeDetached(2);
Near(decoded.SeasonalAmp[0], 23.45f, .01f, "v2 seasonal amplitude saved and loaded");
Near(decoded.Continentality[1], .3f, .01f, "v2 continentality saved and loaded");
Near(decoded.SummerWind[0].Y, -3f, .01f, "wind coordinates saved and loaded");
Near(decoded.ExactElevationMeters[0], 105.5f, 0f, "exact elevation saved and loaded");
Check(!decoded.ArraysReady, "decoded arrays not treated as computed playable climate");
Throws<InvalidDataException>(() => restored.DecodeDetached(3),
    "tile-count mismatch fails closed");

Scribe_Values.Storage["seasonalAmp_q_z"] = "%%%%";
var damaged = new StagedClimateSavePayload();
Scribe.mode = LoadSaveMode.LoadingVars;
damaged.ExposeData();
Throws<InvalidDataException>(() => damaged.DecodeDetached(2),
    "corrupt packed payload never becomes playable climate");
Scribe_Values.Storage["seasonalAmp_q_z"] = (string)Scribe_Values.Storage["seasonalAmp_q_z"]; 
// Reset data for further tests by re-saving known-good payload.
Scribe_Values.Storage.Clear();
Scribe.mode = LoadSaveMode.Saving;
payload.ExposeData();

// A missing deep Scribe node may temporarily deserialize as null. Preserve
// the original default recovery at PostLoadInit, rather than suppressing null warnings.
var knownGoodStorage = Scribe_Values.Storage.ToArray();
foreach (string key in Scribe_Values.Storage.Keys.Where(k =>
    k.StartsWith("bakeRecord/climateSettings/", StringComparison.Ordinal) ||
    k.StartsWith("bakeRecord/hydrologySettings/", StringComparison.Ordinal)).ToArray())
    Scribe_Values.Storage.Remove(key);
var missingSnapshots = new StagedClimateSavePayload();
Scribe.mode = LoadSaveMode.LoadingVars;
missingSnapshots.ExposeData();
Check(missingSnapshots.bakeRecord is not null &&
      missingSnapshots.bakeRecord.climateSettings is null && missingSnapshots.bakeRecord.hydrologySettings is null,
      "absent deep settings are represented as null during LoadingVars");
Scribe.mode = LoadSaveMode.PostLoadInit;
missingSnapshots.ExposeData();
Check(missingSnapshots.bakeRecord?.climateSettings is { ForceSaveAll: true } &&
      missingSnapshots.bakeRecord.hydrologySettings is { ForceSaveAll: true },
      "PostLoadInit restores missing deep settings with ForceSaveAll");
foreach (string key in Scribe_Values.Storage.Keys.Where(k =>
    k.StartsWith("bakeRecord/", StringComparison.Ordinal)).ToArray())
    Scribe_Values.Storage.Remove(key);
var missingRecord = new StagedClimateSavePayload();
Scribe.mode = LoadSaveMode.LoadingVars;
missingRecord.ExposeData();
Check(missingRecord.bakeRecord is null, "absent bake record stays null");
Throws<InvalidDataException>(() => missingRecord.DecodeDetached(2),
    "missing bake record cannot be decoded as playable climate");
Scribe.mode = LoadSaveMode.Saving;
Throws<InvalidOperationException>(missingRecord.ExposeData,
    "missing bake record cannot be saved as verified RP2 data");
Scribe_Values.Storage.Clear();
foreach (var entry in knownGoodStorage) Scribe_Values.Storage.Add(entry.Key, entry.Value);

var world = new World();
Scribe_Values.Storage["mhClimateSchema"] = 1;
Scribe_Values.Storage["mhClimateMode"] = 1;
Scribe_Values.Storage["mhClimatePayloadPresent"] = true;
var stagingWorld = new WorldClimateComponent(world);
Scribe.mode = LoadSaveMode.LoadingVars;
stagingWorld.ExposeData();
Scribe.mode = LoadSaveMode.PostLoadInit;
stagingWorld.ExposeData(); // Real RimWorld Scribe lifecycle, never activates backend.
Log.Errors.Clear();
stagingWorld.FinalizeInit(true);
Check(stagingWorld.StagedLoadedPackFields > 0 && stagingWorld.UnsupportedRp2Payload,
      "WorldComponent can inspect original v2 keys but cannot activate them");
Check(Log.Errors.Count == 1, "unreleased RP2 save logs error when loaded");
Scribe.mode = LoadSaveMode.Saving;
Throws<InvalidOperationException>(stagingWorld.ExposeData,
    "WorldComponent still blocks RP2 resave until runtime validation");
Throws<InvalidOperationException>(() =>
    stagingWorld.SetModeForNewWorld(WorldClimateComponent.VanillaMode),
    "RP2-loaded world cannot be silently converted to Vanilla");

Scribe_Values.Storage.Clear();
var legacy = new StagedClimateSavePayload();
Scribe.mode = LoadSaveMode.LoadingVars;
legacy.ExposeData();
Throws<InvalidDataException>(() => legacy.DecodeDetached(2),
    "v1 or missing-climate packs cannot be read as valid v2 data");
Check(!Rp2ReleaseGate.BackendAvailable, "RP2 feature gate remains off");

Console.WriteLine($"PASS: {checks} AP03.5 Scribe/config/save-boundary stub checks. " +
    "No real RimWorld 1.7 Save/Load or in-game test performed.");
