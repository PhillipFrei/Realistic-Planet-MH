using RimWorld.Planet;
using UnityEngine;
using RealisticPlanetMH.Rp2Port.Climate;
using NumericsVector3 = System.Numerics.Vector3;

namespace RealisticPlanetMH.Rp2Bridge;

/// <summary>
/// Explicit, READ-ONLY adapter from real world tiles into detached RP2 arrays.
/// No assignment to Tile, WorldGrid, Def or Vanilla static climate state.
/// Does NOT claim to derive monsoon, hydrology, daily temperatures or other RP2
/// model outputs. In particular it never marks ArraysReady=true.
/// </summary>
public static class WorldTileReader
{
    private const float ToRadians = MathF.PI / 180f;

    public static void ReadVanillaBaselines(WorldGrid grid, PlanetLayer layer, ClimateData data)
    {
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(layer);
        ArgumentNullException.ThrowIfNull(data);

        if (!ReferenceEquals(grid.Surface, layer))
            throw new InvalidOperationException("Only the root-surface world layer can be sampled.");
        int n = layer.TilesCount;
        if (n <= 0 || data.TileCount != n || layer.Tiles is null || layer.Tiles.Count != n)
            throw new InvalidOperationException("Climate arrays and surface tile counts disagree.");
        if (data.ArraysReady)
            throw new InvalidOperationException("Refusing to overwrite an already completed climate calculation.");

        // Preflight all tile values AND geometry before writing any ClimateData
        // arrays. Geometry must be queried from PlanetLayer in RimWorld 1.7.
        var longLats = new Vector2[n];
        var centers = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            var tile = layer.Tiles[i] ??
                throw new InvalidOperationException($"Missing surface tile at index {i}.");
            if (!float.IsFinite(tile.elevation) || !float.IsFinite(tile.temperature)
                || !float.IsFinite(tile.rainfall) || !float.IsFinite(tile.swampiness))
                throw new InvalidOperationException($"Nonfinite vanilla tile data at {i}.");
            Vector2 longLat = layer.LongLatOf(i);
            Vector3 center = layer.GetTileCenter(i).normalized;
            if (!float.IsFinite(longLat.x) || !float.IsFinite(longLat.y)
                || !float.IsFinite(center.x) || !float.IsFinite(center.y) || !float.IsFinite(center.z))
                throw new InvalidOperationException($"Nonfinite surface geometry at {i}.");
            longLats[i] = longLat;
            centers[i] = center;
        }

        // ClimateData.InitializeArrays() is performed by WorldGenerationState
        // before this call, so the baseline fields are guaranteed allocated.
        for (int i = 0; i < n; i++)
        {
            var tile = layer.Tiles[i];
            Vector2 longLat = longLats[i];
            Vector3 center = centers[i];

            data.Latitude[i] = MathF.Abs(longLat.y) * ToRadians;
            data.LatitudeSigned[i] = longLat.y * ToRadians;
            data.Longitude[i] = longLat.x * ToRadians;
            data.TileCenters[i] = new NumericsVector3(center.x, center.y, center.z);
            data.ElevationKm[i] = tile.elevation / 1000f;
            data.OceanMask[i] = tile.elevation <= 0f;
            data.ColumnDepth[i] = MathF.Exp(-MathF.Max(0f, data.ElevationKm[i]) / 8f);
            data.AnnualMeanTemp[i] = tile.temperature;
            data.AnnualRainfall[i] = tile.rainfall;
            data.Swampiness[i] = tile.swampiness;
            float amplitude = data.SeasonalAmp?.Length == n ? data.SeasonalAmp[i] * 0.5f : 0f;
            data.MaxSummerTemp[i] = tile.temperature + amplitude;
            data.MinWinterTemp[i] = tile.temperature - amplitude;
        }
        // Intentionally NOT setting ArraysReady: this is only a tile baseline.
    }
}
