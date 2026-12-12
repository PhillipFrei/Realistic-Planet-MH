using System;
using System.Numerics;
using RealisticPlanetMH.Rp2Bridge;
using RealisticPlanetMH.Rp2Port.Climate;
using RealisticPlanetMH.Rp2Port.Generation;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.Noise;
using NumericsVector3 = System.Numerics.Vector3;

int passed = 0;
void Check(bool condition, string description)
{
    if (!condition) throw new Exception($"AP03.3 contract failed: {description}");
    passed++;
}
void Throws<T>(Action action, string description) where T : Exception
{
    try { action(); }
    catch (T) { passed++; return; }
    throw new Exception($"AP03.3 expected {typeof(T).Name}: {description}");
}

Check(!Rp2ReleaseGate.BackendAvailable, "RP2 release gate stays off");
Throws<InvalidOperationException>(Rp2ReleaseGate.RequireReleased, "no early backend release");

var world = new World();
var layer = world.grid.Surface;
layer.Tiles.Add(new Tile { elevation = 2000f, temperature = 11f, rainfall = 400f, swampiness = 0.3f });
layer.Tiles.Add(new Tile { elevation = -10f, temperature = 24f, rainfall = 1500f, swampiness = 0.1f });
layer.LatLon.Add(new UnityEngine.Vector2(10f, 60f));
layer.LatLon.Add(new UnityEngine.Vector2(-40f, -23.5f));
layer.Centers.Add(new UnityEngine.Vector3(2f, 0f, 0f));
layer.Centers.Add(new UnityEngine.Vector3(0f, 0f, 3f));

var component = new WorldClimateComponent(world);
Check(component.SchemaVersion == 1 && component.ClimateModeCode == 0 &&
      !component.UnsupportedRp2Payload, "new-world vanilla metadata");
component.SetModeForNewWorld(WorldClimateComponent.VanillaMode);
Throws<InvalidOperationException>(() => component.SetModeForNewWorld(WorldClimateComponent.Rp2Mode),
    "RP2 mode deliberately blocked");

Scribe_Values.Storage.Clear();
Scribe.mode = LoadSaveMode.Saving;
component.ExposeData();
Check((int)Scribe_Values.Storage["mhClimateSchema"] == 1 &&
      (int)Scribe_Values.Storage["mhClimateMode"] == 0 &&
      (bool)Scribe_Values.Storage["mhClimatePayloadPresent"] == false, "save metadata only");
var loaded = new WorldClimateComponent(world);
Scribe.mode = LoadSaveMode.LoadingVars;
loaded.ExposeData();
loaded.FinalizeInit(true);
Check(!loaded.UnsupportedRp2Payload && loaded.SchemaVersion == 1, "read metadata round trip");
Throws<InvalidOperationException>(() => loaded.SetModeForNewWorld(WorldClimateComponent.VanillaMode),
    "loaded world cannot silently reset its climate mode");

Scribe_Values.Storage.Clear(); // Legacy MH 0.1.0 world: no RP2 header at all.
var legacy = new WorldClimateComponent(world);
Scribe.mode = LoadSaveMode.LoadingVars;
legacy.ExposeData();
legacy.FinalizeInit(true);
Check(legacy.SchemaVersion == 0 && legacy.ClimateModeCode == 0 && 
      !legacy.UnsupportedRp2Payload, "missing header safely identifies legacy Vanilla");
Throws<InvalidOperationException>(() => legacy.SetModeForNewWorld(WorldClimateComponent.VanillaMode),
    "legacy saved world must retain its per-world mode");

Scribe_Values.Storage["mhClimateSchema"] = 1;
Scribe_Values.Storage["mhClimateMode"] = 1;
Scribe_Values.Storage["mhClimatePayloadPresent"] = true;
var unsupported = new WorldClimateComponent(world);
Scribe.mode = LoadSaveMode.LoadingVars;
unsupported.ExposeData();
Log.Errors.Clear();
unsupported.FinalizeInit(true);
Check(unsupported.UnsupportedRp2Payload && Log.Errors.Count == 1,
      "missing RP2 payload serializer must be reported");
Scribe.mode = LoadSaveMode.Saving;
Throws<InvalidOperationException>(unsupported.ExposeData,
    "cannot silently resave unsupported RP2 payload");

Scribe_Values.Storage["mhClimateSchema"] = 2;
Scribe_Values.Storage["mhClimateMode"] = 0;
Scribe_Values.Storage["mhClimatePayloadPresent"] = false;
var future = new WorldClimateComponent(world);
Scribe.mode = LoadSaveMode.LoadingVars;
future.ExposeData();
Check(future.UnsupportedRp2Payload, "future schema version fails closed");

Check(!component.HasTransientClimateData, "working climate not allocated for a vanilla metadata header");
var references = RimWorldGenerationReferences.FromWorld(
    world, component, layer, new DummyNoise(),
    new object(), new object(), new object(),
    tier2Hydrology: false);
Check(component.HasTransientClimateData, "WorldComponent owns lazily-created transient climate arrays");
var state = references.PrepareDetachedState(readVanillaBaselines: true);
Check(ReferenceEquals(state.ClimateData, component.GetOrCreateDetachedClimateData()),
    "portable state uses the same WorldComponent-owned climate arrays");
Check(state.CurrentPhase == GenerationPhase.Initializing && state.TileCount == 2,
      "portable phase state constructed from 1.7-shaped handles");
Check(ReferenceEquals(state.WorldGrid, world.grid) && ReferenceEquals(state.Layer, layer)
      && ReferenceEquals(state.VanillaElevationNoise, references.Noise),
      "world references use exact typed game handles");
Check(MathF.Abs(state.ClimateData.ElevationKm![0] - 2f) < 0.0001f &&
      MathF.Abs(state.ClimateData.ElevationKm[1] - (-0.01f)) < 0.0001f, "elevation in km");
Check(MathF.Abs(state.ClimateData.Latitude![0] - MathF.PI / 3f) < 0.0001f &&
      MathF.Abs(state.ClimateData.LatitudeSigned![1] - (-23.5f) * MathF.PI / 180f) < 0.0001f,
      "latitudes in radians and signed southern hemisphere");
Check(MathF.Abs(state.ClimateData.Longitude![0] - 10f * MathF.PI / 180f) < 0.0001f,
      "longitude in radians");
Check(state.ClimateData.OceanMask![1] && !state.ClimateData.OceanMask[0] &&
      MathF.Abs(state.ClimateData.ColumnDepth![0] - MathF.Exp(-2f / 8f)) < 0.0001f &&
      MathF.Abs(state.ClimateData.ColumnDepth[1] - 1f) < 0.0001f,
      "ocean mask and atmospheric column pressure");
Check(state.ClimateData.AnnualMeanTemp![0] == 11f &&
      state.ClimateData.AnnualRainfall![1] == 1500f &&
      state.ClimateData.Swampiness![0] == 0.3f, "vanilla climate baseline values");
Check(NumericsVector3.Distance(state.ClimateData.TileCenters![0], new NumericsVector3(1f, 0f, 0f)) < 0.0001f &&
      NumericsVector3.Distance(state.ClimateData.TileCenters[1], new NumericsVector3(0f, 0f, 1f)) < 0.0001f,
      "Unity to System.Numerics tile vectors");
Check(!state.ClimateData.ArraysReady && state.ClimateData.ExactElevationMeters is null,
      "tile baselines cannot mark full RP2 climate ready or invent exact elevations");
Check(layer.Tiles[0].temperature == 11f && layer.Tiles[1].elevation == -10f,
      "world tiles never modified");

state.AdvanceToPhase(GenerationPhase.GeneratingTerrain);
Check(state.CurrentPhase == GenerationPhase.GeneratingTerrain, "phase transitions preserved");
Throws<InvalidOperationException>(() =>
    RimWorldGenerationReferences.FromWorld(new World(), component, layer, new DummyNoise(),
        new object(), new object(), new object(), false),
    "must not bind a WorldComponent to a different world");
Throws<InvalidOperationException>(() =>
    RimWorldGenerationReferences.FromWorld(world, unsupported, layer, new DummyNoise(),
        new object(), new object(), new object(), false),
    "cannot use incomplete RP2 loaded header as live climate data");
component.FinalizeInit(true);
Check(!component.HasTransientClimateData, "new load discards transient climate arrays");
Throws<InvalidOperationException>(() =>
    new RimWorldGenerationReferences(new WorldGrid(), layer, new DummyNoise(),
        new object(), new object(), new object(), false, new ClimateData()),
    "wrong world grid rejected");

var invalidLayer = new RimWorld.SurfaceLayer();
invalidLayer.Tiles.Add(new Tile { elevation = float.NaN, temperature = 2f, rainfall = 5f });
var invalidGrid = new WorldGrid { Surface = invalidLayer };
invalidLayer.LatLon.Add(new UnityEngine.Vector2(0, 0));
invalidLayer.Centers.Add(new UnityEngine.Vector3(1, 0, 0));
Throws<InvalidOperationException>(() =>
    new RimWorldGenerationReferences(invalidGrid, invalidLayer, new DummyNoise(),
        new object(), new object(), new object(), false, new ClimateData())
        .PrepareDetachedState(readVanillaBaselines: true), "invalid tile rejected before copy");
Check(invalidLayer.Tiles[0].temperature == 2f, "failed copy does not alter original tile");

Console.WriteLine($"PASS: {passed} RP2 bridge stub-runtime contracts. " +
    "No RimWorld 1.7 DLLs loaded; no savegame serialization or in-game test performed.");

sealed class DummyNoise : ModuleBase { }
