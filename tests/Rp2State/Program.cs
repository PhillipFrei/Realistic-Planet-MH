using System;
using System.Linq;
using System.Numerics;
using RealisticPlanetMH.Rp2Port.Climate;
using RealisticPlanetMH.Rp2Port.Generation;

int checks = 0;
void Check(bool ok, string description)
{
    if (!ok) throw new Exception($"AP03.2 regression failed: {description}");
    checks++;
}
void Throws<T>(Action action, string description) where T : Exception
{
    try { action(); }
    catch (T) { checks++; return; }
    throw new Exception($"AP03.2 expected {typeof(T).Name}: {description}");
}

Check(typeof(ClimateData).GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public)
          .Count(f => f.FieldType.IsArray) == 135, "all 135 original RP2 array fields preserved");
var data = new ClimateData();
Throws<ArgumentOutOfRangeException>(() => data.InitializeArrays(0), "reject empty world");
Throws<ArgumentOutOfRangeException>(() => data.InitializeArrays(-1), "reject negative world");
data.InitializeArrays(5);
Check(data.TileCount == 5 && !data.Tier2HydrologyEnabled, "Tier1 initial state");
Check(data.Latitude?.Length == 5 && data.Longitude?.Length == 5 &&
      data.ElevationKm?.Length == 5 && data.ColumnDepth?.Length == 5,
      "geography arrays");
Check(data.TileCenters?.Length == 5 && data.WindDirection?.Length == 5 &&
      data.RidgeNormal?.Length == 5, "vector arrays");
Check(data.HillinessClassification?.Length == 5 && data.BandThresholds?.Length == 6,
      "hilliness adapter array and six elevation bands");
Check(data.WaterBodyID!.All(v => v == -1), "waterbody sentinel");
Check(data.RidgeNeighborSystemID!.All(v => v == -1) &&
      data.UpwindNeighbor!.All(v => v == -1), "ridge/upwind sentinel");
Check(data.FlowDirectionTopology!.All(v => v == -1) &&
      data.InitialBasinID!.All(v => v == -1) &&
      data.MergedBasinIDTopology!.All(v => v == -1) &&
      data.RiverSystemIDTopology!.All(v => v == -1) &&
      data.SpillDirectionTopology!.All(v => v == -1) &&
      data.MergedLakeIDTopology!.All(v => v == -1), "Tier1 hydrology sentinels");
Check(data.FlowAccumulationTopology!.All(v => v == 1f), "Tier1 initial flow = 1");
Check(data.DrainageTypeClassification!.All(v => v == DrainageType.ExorheicOcean),
      "drainage default exorheic");
Check(data.FlowDirectionHydrology is null && data.FlowAccumulationHydrology is null &&
      data.RiverPresence is null, "Tier2 arrays absent in Tier1");
Check(data.PrecipitableWaterMm is null && data.CellAnnual is null &&
      data.ExactElevationMeters is null, "large diagnostic arrays remain lazy");
Check(data.ValidateArrayLengths().Count == 0, "valid initialized lengths");
Check(!data.HasSavedWind(), "initial arrays do not claim restored winds");
Check(!data.ArraysReady, "initialization is not a completed climate calculation");
data.MarkArraysReady();
Check(data.ArraysReady, "explicit readiness transition");
data.SeasonalAmp = new float[4];
Check(data.ValidateArrayLengths().Any(s => s.Contains("SeasonalAmp")), "detect mismatched gameplay array");
Throws<InvalidOperationException>(() => data.MarkArraysReady(), "cannot mark mismatched arrays ready");
data.SeasonalAmp = new float[5];
data.BandThresholds = new float[7];
Check(data.ValidateArrayLengths().Any(s => s.Contains("BandThresholds")), "six terrain bands contract");
data.BandThresholds = new float[6];
data.CellAnnual = new float[2];
Check(data.ValidateArrayLengths().Count == 0, "coarse mesh arrays need not match tile count");

data.InitializeArrays(7, includeTier2: true);
Check(data.TileCount == 7 && data.Tier2HydrologyEnabled && !data.ArraysReady,
      "Tier2 reinitialize with reset of state");
Check(data.CellAnnual is null, "lazy diagnostics from prior world cleared");
Check(data.FlowDirectionHydrology!.All(v => v == -1) &&
      data.SpillDirectionHydrology!.All(v => v == -1) &&
      data.MergedLakeIDHydrology!.All(v => v == -1), "Tier2 flow sentinels");
Check(data.FlowAccumulationHydrology!.All(v => v == 0f) &&
      data.RiverPresence!.All(v => v == 0f) &&
      data.WaterBodyType!.All(v => v == 0), "Tier2 zero defaults");
Check(data.ValidateArrayLengths().Count == 0, "valid Tier2 dimensions");
if (data.FlowDirectionHydrology is null)
    throw new Exception("AP03.2 regression failed: missing Tier2 flow direction array");
data.FlowDirectionHydrology[0] = 4;
data.InitializeArrays(2, includeTier2: false);
Check(data.FlowDirectionHydrology is null && data.RiverPresence is null &&
      data.TileCount == 2, "Tier2 arrays do not leak across world generation");

data.InitializeArrays(1);
data.SummerWind![0] = new Vector3(4, 0, 0);
data.WinterWind![0] = new Vector3(0, 2, 0);
data.EquinoxWind![0] = new Vector3(0, 0, 4);
data.TransportJune = new Vector3[1];
data.TransportDecember = new Vector3[1];
data.TransportEquinox = new Vector3[1];
data.JuneConvergence = new float[] { 4f };
data.DecemberConvergence = new float[] { 2f };
data.EquinoxConvergence = new float[] { 8f };
Check(data.HasSavedWind(), "nine restored wind arrays");
Check(data.TryDeriveAnnualWind(), "wind derivation succeeds");
Check(MathF.Abs(data.WindSpeed![0] - 3.5f) < 0.0001f,
      "0.25/0.25/0.5 wind magnitude average");
Check(MathF.Abs(data.ConvergenceIndex![0] - 5.5f) < 0.0001f,
      "0.25/0.25/0.5 convergence average");
var wantedDirection = Vector3.Normalize(new Vector3(1f, 0.5f, 2f));
Check(Vector3.Distance(data.WindDirection![0], wantedDirection) < 0.0001f,
      "weighted wind normalized vector");
data.WinterWind = null;
Check(!data.TryDeriveAnnualWind() && !data.HasSavedWind(), "missing wind fails closed");

var sameSize = new ClimateData();
sameSize.InitializeArrays(1);
sameSize.CopyDiagnosticsFrom(data);
Check(ReferenceEquals(sameSize.SummerWind, data.SummerWind), "RP2 original shallow-copy semantics");
var otherSize = new ClimateData();
otherSize.InitializeArrays(2);
Throws<ArgumentException>(() => otherSize.CopyDiagnosticsFrom(data), "different grid cannot receive diagnostics");

data.ClearAllArrays();
Check(data.Latitude is null && data.FlowAccumulationTopology is null &&
      data.TileCount == 0 && !data.ArraysReady, "clear all arrays resets state");
Check(data.ValidateArrayLengths().Contains("TileCount"), "cleared state cannot validate");

var refs = new FakeReferences();
var state = new WorldGenerationState(refs);
Check(state.TileCount == 3 && state.CurrentPhase == GenerationPhase.Initializing, "generation initializes");
Check(state.ElevationData.Length == 3 && state.SystemData.Count == 0, "working data initialized");
Check(state.ClimateData.TileCount == 3 && state.ClimateData.Tier2HydrologyEnabled,
      "generation config initializes own Tier2 climate arrays");
Check(ReferenceEquals(state.Layer, refs.Layer) && ReferenceEquals(state.WorldGrid, refs.WorldGrid)
      && ReferenceEquals(state.ClimateConfig, refs.ClimateConfig), "opaque adapter refs unchanged");
foreach (var phase in new[] {
    GenerationPhase.GeneratingTerrain, GenerationPhase.ComputingClimate,
    GenerationPhase.ApplyingData, GenerationPhase.Complete
})
    state.AdvanceToPhase(phase);
Check(state.CurrentPhase == GenerationPhase.Complete, "original phase transition semantics");
Throws<ArgumentNullException>(() => new WorldGenerationState(null!), "bridge required");
Throws<InvalidOperationException>(() => new WorldGenerationState(new FakeReferences { TileCount = 0 }),
    "invalid world tile count");
Throws<ArgumentNullException>(() => new WorldGenerationState(new FakeReferences { Layer = null! }),
    "planet layer required");
Throws<InvalidOperationException>(() => new WorldGenerationState(new FakeReferences { WorldGrid = null! }),
    "world grid required");
Throws<ArgumentNullException>(() => new WorldGenerationState(new FakeReferences { VanillaElevationNoise = null! }),
    "elevation-noise input required");
Throws<InvalidOperationException>(() => new WorldGenerationState(new FakeReferences { ClimateConfig = null! }),
    "climate snapshot required");
Throws<InvalidOperationException>(() => new WorldGenerationState(new FakeReferences { ClimateData = null! }),
    "climate data component required");

Console.WriteLine($"PASS: {checks} AP03.2 climate/state tests. No game runtime, savegame serialization or Harmony patches tested.");

sealed class FakeReferences : IWorldGenerationReferences
{
    public object Layer { get; set; } = new object();
    public object WorldGrid { get; set; } = new object();
    public object VanillaElevationNoise { get; set; } = new object();
    public int TileCount { get; set; } = 3;
    public object ClimateConfig { get; set; } = new object();
    public object HydroConfig { get; set; } = new object();
    public object Features { get; set; } = new object();
    public bool Tier2HydrologyEnabled { get; set; } = true;
    public ClimateData ClimateData { get; set; } = new ClimateData();
}
