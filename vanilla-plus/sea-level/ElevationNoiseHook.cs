using System;
using System.Reflection;
using HarmonyLib;
using RimWorld.Planet;
using Verse.Noise;
namespace RealisticPlanetMH.VanillaPlus;

// Binding is checked before registration. No static game-field writes.
internal static class ElevationNoiseHook
{
    private static AccessTools.FieldRef<WorldGenStep_Terrain, ModuleBase>? noise;
    internal static MethodInfo Bind()
    {
        var type = typeof(WorldGenStep_Terrain);
        var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        var setup = type.GetMethod("SetupElevationNoise", flags, null, new[] { typeof(PlanetLayer) }, null);
        var field = type.GetField("noiseElevation", flags);
        if (setup == null || !setup.IsPrivate || setup.ReturnType != typeof(void) ||
            field == null || !field.IsPrivate || field.IsInitOnly || field.FieldType != typeof(ModuleBase))
            throw new MissingMemberException("MH local elevation API changed");
        noise = AccessTools.FieldRefAccess<WorldGenStep_Terrain, ModuleBase>(field);
        return setup;
    }
    internal static void Postfix(WorldGenStep_Terrain __instance, PlanetLayer __0) =>
        GeometryHooks.ApplyElevation(__instance, __0);
    internal static void Apply(WorldGenStep_Terrain terrain, ElevationTransform transform)
    {
        if (transform.IsIdentity) return;
        var access = noise ?? throw new InvalidOperationException("MH elevation binding missing");
        ref ModuleBase local = ref access(terrain);
        var original = local ?? throw new InvalidOperationException("Native elevation noise missing");
        local = new ScaleBias(transform.Scale, transform.Bias, original);
    }
}
