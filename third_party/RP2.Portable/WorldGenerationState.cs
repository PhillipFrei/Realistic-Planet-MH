// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/WorldGen/WorldGenerationState.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: replace live RimWorld/Verse/Unity handles with an explicit bridge,
// retain validated initialization, original data/phase fields and phase semantics.
// The bridge is NOT yet implemented in the game mod; no Harmony hooks are installed.
using System;
using System.Collections.Generic;
using RealisticPlanetMH.Rp2Port.Climate;

namespace RealisticPlanetMH.Rp2Port.Generation;

/// <summary>
/// The future RimWorld-1.7 adapter owns the real PlanetLayer, WorldGrid, Unity
/// noise, config snapshots and per-world ClimateData lifetime. Expose opaque handles
/// here so this data assembly cannot accidentally call Verse or mutate Vanilla.
/// </summary>
public interface IWorldGenerationReferences
{
    object Layer { get; }
    object WorldGrid { get; }
    object VanillaElevationNoise { get; }
    int TileCount { get; }
    object ClimateConfig { get; }
    object HydroConfig { get; }
    object Features { get; }
    bool Tier2HydrologyEnabled { get; }
    ClimateData ClimateData { get; }
}

/// <summary>
/// RP2's validated three-phase generation state, decoupled from Find.World and
/// WorldComponent registration. A later adapter must supply matching references.
/// </summary>
public sealed class WorldGenerationState
{
    public readonly object Layer;
    public readonly object WorldGrid;
    public readonly int TileCount;
    public readonly object VanillaElevationNoise;
    public readonly float[] ElevationData;
    public readonly ClimateData ClimateData;
    public readonly object ClimateConfig;
    public readonly object HydroConfig;
    public readonly object Features;
    public readonly Dictionary<string, object> SystemData;
    public GenerationPhase CurrentPhase { get; private set; }

    public WorldGenerationState(IWorldGenerationReferences references)
    {
        ArgumentNullException.ThrowIfNull(references);
        Layer = references.Layer ?? throw new ArgumentNullException(nameof(references.Layer));
        WorldGrid = references.WorldGrid ?? throw new InvalidOperationException("WorldGrid is unavailable.");
        VanillaElevationNoise = references.VanillaElevationNoise
            ?? throw new ArgumentNullException(nameof(references.VanillaElevationNoise));
        TileCount = references.TileCount;
        if (TileCount <= 0)
            throw new InvalidOperationException($"Invalid tile count: {TileCount}.");

        ClimateConfig = references.ClimateConfig
            ?? throw new InvalidOperationException("Climate config adapter has not supplied a snapshot.");
        HydroConfig = references.HydroConfig
            ?? throw new InvalidOperationException("Hydrology config adapter has not supplied a snapshot.");
        Features = references.Features
            ?? throw new InvalidOperationException("Feature config adapter has not supplied a snapshot.");
        ClimateData = references.ClimateData
            ?? throw new InvalidOperationException("ClimateData component/adapter is unavailable.");

        ElevationData = new float[TileCount];
        SystemData = new Dictionary<string, object>();
        ClimateData.InitializeArrays(TileCount, references.Tier2HydrologyEnabled);
        CurrentPhase = GenerationPhase.Initializing;
    }

    /// <summary>
    /// Exactly as in original RP2: phase is set by the orchestrator at phase
    /// boundaries. Validation of order is a future orchestration responsibility.
    /// </summary>
    public void AdvanceToPhase(GenerationPhase phase) => CurrentPhase = phase;
}

/// <summary>Original RP2 phases/ordinals preserved for later orchestrator use.</summary>
public enum GenerationPhase
{
    Initializing = 0,
    GeneratingTerrain = 1,
    ComputingClimate = 2,
    ApplyingData = 3,
    Complete = 4
}
