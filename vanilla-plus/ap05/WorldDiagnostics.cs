using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace RealisticPlanetMH.VanillaPlus;

internal static class WorldDiagnostics
{
    internal const string Marker = "[MH AP05 WORLD] ";
    // Only called after native GenerateWorld returns. Diagnostics never decide a world result.
    internal static void Capture(World? world, int grid, string mode, long started)
    {
        try
        {
            var timer = Stopwatch.StartNew();
            if (world?.grid?.Surface is not PlanetLayer surface) throw new InvalidOperationException("Missing surface");
            if (grid < 0) grid = (int)(AccessTools.Field(typeof(PlanetLayer), "subdivisions")?.GetValue(surface) ?? throw new MissingFieldException("PlanetLayer.subdivisions"));
            using var metrics = new WorldMetrics();
            var neighbors = new List<PlanetTile>(8);
            var ids = new List<int>(8);
            int n = surface.TilesCount;
            for (int i = 0; i < n; i++)
            {
                var tile = surface[i];
                neighbors.Clear(); ids.Clear(); surface.GetTileNeighbors(i, neighbors);
                foreach (var neighbor in neighbors) ids.Add(surface.PlanetTileForID(neighbor.tileId).Equals(neighbor) ? neighbor.tileId : -1);
                ids.Sort();
                var landTile = tile as SurfaceTile;
                metrics.Add(i, tile.tile.tileId, tile.PrimaryBiome?.defName ?? "<missing>", tile.hilliness.ToString(), tile.WaterCovered,
                    tile.elevation, tile.temperature, tile.rainfall, tile.swampiness, landTile?.potentialRoads?.Count > 0, landTile?.potentialRivers?.Count > 0, ids, n);
            }
            var info = world.info;
            // Read declared worker classes, not the lazy Worker getter; actual substitutions are also audited via patch inventory.
            var workers = DefDatabase<BiomeDef>.AllDefsListForReading.OrderBy(x => x.defName, StringComparer.Ordinal)
                .Select(x => new { biome = x.defName, worker = x.workerClass?.FullName, assembly = x.workerClass?.Assembly.GetName().Name }).ToArray();
            var patches = Harmony.GetAllPatchedMethods().Where(m => m.DeclaringType?.Namespace?.StartsWith("RimWorld.Planet", StringComparison.Ordinal) == true || m.DeclaringType == typeof(BiomeDef))
                .OrderBy(m => m.ToString(), StringComparer.Ordinal).Select(m => new { method = m.DeclaringType!.FullName + ":" + m, owners = Harmony.GetPatchInfo(m)?.Owners.OrderBy(x => x, StringComparer.Ordinal).ToArray() }).ToArray();
            var oldAssemblies = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetName().Name).Where(x => x is "RealisticPlanets2" or "MapModeFramework").ToArray();
            var data = new { schema = 1, mode, seed = info.seedString, grid, coverage = info.planetCoverage, angle = surface.ViewAngle, layers = world.grid.PlanetLayers.Count,
                rainfall = info.overallRainfall.ToString(), temperature = info.overallTemperature.ToString(), population = info.overallPopulation.ToString(), landmarks = info.landmarkDensity.ToString(), pollution = info.pollution,
                factions = info.factions?.Select(f => f.defName).ToArray(), scenario = Find.Scenario?.name, gameAssembly = typeof(World).Assembly.GetName().Version?.ToString(),
                mods = LoadedModManager.RunningModsListForReading.Select(m => m.PackageId).ToArray(), workers, patches, oldAssemblies, metrics = metrics.Report(),
                generationMs = started == 0 ? (double?)null : Stopwatch.GetElapsedTime(started).TotalMilliseconds - timer.Elapsed.TotalMilliseconds,
                diagnosticMs = timer.Elapsed.TotalMilliseconds, managedBytes = GC.GetTotalMemory(false) };
            Log.Message(Marker + JsonSerializer.Serialize(data));
        }
        catch (Exception e) { try { Log.Warning("[MH AP05 DIAGNOSTIC FAILED] " + e.GetType().Name + ": " + e.Message); } catch { } }
    }
    internal static void Failure(Exception? error)
    {
        if (error == null) return;
        try { Log.Warning("[MH AP05 GENERATION FAILED] " + error.GetType().Name + ": " + error.Message); } catch { }
    }
}
