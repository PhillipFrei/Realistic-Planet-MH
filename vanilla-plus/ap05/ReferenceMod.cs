using System;
using System.Diagnostics;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace RealisticPlanetMH.VanillaPlus;

// Separate reference instrument. Never load together with the actual MH mod.
public sealed class ReferenceMod : Mod
{
    public ReferenceMod(ModContentPack content) : base(content)
    {
        var harmony = new Harmony("mh.realisticplanetmh.reference");
        var target = AccessTools.Method(typeof(WorldGenerator), nameof(WorldGenerator.GenerateWorld), new[] { typeof(float), typeof(string), typeof(OverallRainfall), typeof(OverallTemperature), typeof(OverallPopulation), typeof(LandmarkDensity), typeof(List<FactionDef>), typeof(float) });
        if (target == null) throw new MissingMethodException("Reference GenerateWorld");
        HarmonyMethod Hook(string name) => new(typeof(ReferenceMod), name);
        try { harmony.Patch(target, prefix: Hook(nameof(Begin)), postfix: Hook(nameof(End)), finalizer: Hook(nameof(Fail))); }
        catch { harmony.UnpatchAll("mh.realisticplanetmh.reference"); throw; }
    }
    private static void Begin(out long __state) => __state = Stopwatch.GetTimestamp();
    private static void End(World __result, long __state) => WorldDiagnostics.Capture(__result, -1, "reference", __state);
    private static Exception? Fail(Exception? __exception) { WorldDiagnostics.Failure(__exception); return __exception; }
}
