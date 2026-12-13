using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RealisticPlanetMH.VanillaPlus;

internal static class GeometryHooks
{
    internal const string Owner = "mh.realisticplanetmh.vanillaplus.geometry";
    private static readonly AccessTools.FieldRef<Scenario, ScenPart_PlanetLayer> SurfacePart = AccessTools.FieldRefAccess<Scenario, ScenPart_PlanetLayer>("surfaceLayer");
    private static readonly AccessTools.FieldRef<PlanetLayer, int> Subdivisions = AccessTools.FieldRefAccess<PlanetLayer, int>("subdivisions");
    private static readonly AccessTools.FieldRef<PlanetLayer, float> ViewAngle = AccessTools.FieldRefAccess<PlanetLayer, float>("viewAngle");
    [ThreadStatic] private static Generation? active;
    private sealed class Generation(GeometryRequest request)
    {
        internal readonly GeometryRequest Request = request;
        internal readonly RootGate Gate = new();
    }
    internal static void Install()
    {
        var harmony = new Harmony(Owner);
        var world = AccessTools.Method(typeof(WorldGenerator), nameof(WorldGenerator.GenerateWorld), new[] { typeof(float), typeof(string), typeof(OverallRainfall), typeof(OverallTemperature), typeof(OverallPopulation), typeof(LandmarkDensity), typeof(System.Collections.Generic.List<FactionDef>), typeof(float) });
        var settings = AccessTools.Method(typeof(WorldGrid), nameof(WorldGrid.RegisterPlanetLayer), new[] { typeof(PlanetLayerDef), typeof(PlanetLayerSettings), typeof(float?), typeof(Vector3?), typeof(Vector3?), typeof(float?) });
        var direct = AccessTools.Method(typeof(WorldGrid), nameof(WorldGrid.RegisterPlanetLayer), new[] { typeof(PlanetLayerDef), typeof(Vector3?), typeof(float), typeof(float), typeof(float), typeof(int), typeof(float), typeof(float), typeof(Vector3?) });
        if (world == null || settings == null || direct == null) throw new MissingMethodException("MH geometry API changed");
        HarmonyMethod Hook(string name) => new(typeof(GeometryHooks), name);
        try
        {
            harmony.Patch(world, prefix: Hook(nameof(WorldPrefix)), postfix: Hook(nameof(WorldPostfix)), finalizer: Hook(nameof(WorldFinalizer)));
            harmony.Patch(settings, prefix: Hook(nameof(RootPrefix)), finalizer: Hook(nameof(RootFinalizer)));
            harmony.Patch(direct, prefix: Hook(nameof(GridPrefix)));
        }
        catch { harmony.UnpatchAll(Owner); throw; }
        Log.Message("[Realistic Planet MH AP03] Geometry-only hooks registered: 3 targets. No RP2 generator.");
    }
    private static void WorldPrefix(ref float planetCoverage, out Generation? __state)
    {
        __state = null;
        if (active != null) throw new InvalidOperationException("Nested GenerateWorld during MH geometry request");
        var request = GeometryRequest.Consume();
        if (request == null) return;
        __state = new Generation(request);
        active = __state;
        planetCoverage = request.Coverage;
    }
    private static void WorldPostfix(World __result, Generation? __state)
    {
        if (__state == null) return;
        var r = __state.Request;
        var surface = __result?.grid?.Surface;
        int expected = GeometryRequest.FullTileCount(r.Grid);
        if (!__state.Gate.Applied || surface == null || Subdivisions(surface) != r.Grid ||
            Math.Abs(__result!.info.planetCoverage - r.Coverage) > 0.00001f ||
            Math.Abs(ViewAngle(surface) - r.Coverage * 180f) > 0.001f ||
            surface.TilesCount <= 0 || surface.TilesCount > expected || (r.Coverage == 1f && surface.TilesCount != expected))
            throw new InvalidOperationException("MH geometry contract failed; generated world must not be used.");
        Log.Message($"[Realistic Planet MH AP03] Grid={r.Grid}, coverage={r.Coverage:P0}, tiles={surface.TilesCount}, angle={ViewAngle(surface)}; geometry contract passed (not full world acceptance).");
    }
    private static Exception? WorldFinalizer(Exception? __exception, Generation? __state)
    {
        if (__state != null && ReferenceEquals(active, __state)) active = null;
        return __exception;
    }
    private static void RootPrefix(WorldGrid __instance, PlanetLayerDef layer, Vector3? overrideViewCenter, float? overrideViewAngle, out bool __state)
    {
        __state = false;
        if (active == null || !ReferenceEquals(__instance, Find.WorldGrid) || Find.Scenario == null) return;
        var part = SurfacePart(Find.Scenario);
        __state = active.Gate.Arm(__instance, layer, __instance.Surface == null && part != null && ReferenceEquals(part.layer, layer) && overrideViewCenter.HasValue && overrideViewAngle.HasValue);
    }
    private static Exception? RootFinalizer(Exception? __exception, bool __state)
    {
        if (__state) active?.Gate.Disarm();
        return __exception;
    }
    private static void GridPrefix(WorldGrid __instance, PlanetLayerDef def, ref int subdivisions)
    {
        if (active != null && active.Gate.Take(__instance, def)) subdivisions = active.Request.Grid;
    }
}
