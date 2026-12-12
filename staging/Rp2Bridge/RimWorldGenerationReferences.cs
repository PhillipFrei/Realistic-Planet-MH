using RimWorld.Planet;
using Verse.Noise;
using RealisticPlanetMH.Rp2Port.Climate;
using RealisticPlanetMH.Rp2Port.Generation;

namespace RealisticPlanetMH.Rp2Bridge;

/// <summary>
/// Explicit Game -> portable-state boundary. No Find.World, global statics or
/// automatic Harmony patching. The actual RP2 configuration types must still
/// be ported and validated before the whole generator can be enabled.
/// </summary>
public sealed class RimWorldGenerationReferences : IWorldGenerationReferences
{
    public PlanetLayer SurfaceLayer { get; }
    public WorldGrid Grid { get; }
    public ModuleBase Noise { get; }

    public object Layer => SurfaceLayer;
    public object WorldGrid => Grid;
    public object VanillaElevationNoise => Noise;
    public int TileCount => SurfaceLayer.TilesCount;
    public object ClimateConfig { get; }
    public object HydroConfig { get; }
    public object Features { get; }
    public bool Tier2HydrologyEnabled { get; }
    public ClimateData ClimateData { get; }

    public RimWorldGenerationReferences(
        WorldGrid grid,
        PlanetLayer layer,
        ModuleBase elevationNoise,
        object climateConfig,
        object hydroConfig,
        object features,
        bool tier2Hydrology,
        ClimateData data)
    {
        Grid = grid ?? throw new ArgumentNullException(nameof(grid));
        SurfaceLayer = layer ?? throw new ArgumentNullException(nameof(layer));
        Noise = elevationNoise ?? throw new ArgumentNullException(nameof(elevationNoise));
        ClimateConfig = climateConfig ?? throw new ArgumentNullException(nameof(climateConfig));
        HydroConfig = hydroConfig ?? throw new ArgumentNullException(nameof(hydroConfig));
        Features = features ?? throw new ArgumentNullException(nameof(features));
        ClimateData = data ?? throw new ArgumentNullException(nameof(data));
        Tier2HydrologyEnabled = tier2Hydrology;

        if (!ReferenceEquals(grid.Surface, layer))
            throw new InvalidOperationException("Expected grid's root surface layer.");
        if (layer.TilesCount <= 0 || layer.Tiles is null || layer.Tiles.Count != layer.TilesCount)
            throw new InvalidOperationException("Surface layer has no valid tile collection.");
    }

    /// <summary>
    /// Connects the three AP03.3 layers: a real per-world WorldComponent,
    /// that world's root surface and the portable generation container.
    /// No Find.World or implicit registration is performed.
    /// </summary>
    public static RimWorldGenerationReferences FromWorld(
        World world,
        WorldClimateComponent component,
        PlanetLayer layer,
        ModuleBase elevationNoise,
        object climateConfig,
        object hydroConfig,
        object features,
        bool tier2Hydrology)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(component);
        if (!component.BelongsTo(world))
            throw new InvalidOperationException("Climate WorldComponent belongs to a different world.");
        return new RimWorldGenerationReferences(
            world.grid, layer, elevationNoise, climateConfig, hydroConfig,
            features, tier2Hydrology, component.GetOrCreateDetachedClimateData());
    }

    /// <summary>
    /// Prepares an isolated state and optionally copies existing Vanilla tile
    /// baselines. This method has NO game effect and is not reachable by the
    /// released MH 0.1.0 code. Any actual RP2 world-generation entry point
    /// must first pass Rp2ReleaseGate.RequireReleased().
    /// </summary>
    public WorldGenerationState PrepareDetachedState(bool readVanillaBaselines = false)
    {
        var state = new WorldGenerationState(this);
        if (readVanillaBaselines)
            WorldTileReader.ReadVanillaBaselines(Grid, SurfaceLayer, state.ClimateData);
        return state;
    }
}
