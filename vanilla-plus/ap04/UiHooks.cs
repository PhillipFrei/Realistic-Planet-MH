using HarmonyLib;
using RimWorld;
using Verse;
using RealisticPlanetMH.UI;
namespace RealisticPlanetMH.VanillaPlus;

internal static class UiHooks
{
    internal const string Owner = "mh.realisticplanetmh.vanillaplus.ui";
    internal static void Install()
    {
        var h = new Harmony(Owner);
        try
        {
            foreach (var t in new[] {typeof(WorldCreationPagePatch),typeof(WorldCreationGenerationPatch),typeof(PageResetPatch)})
                if (h.CreateClassProcessor(t).Patch() is not { Count: 1 }) throw new InvalidOperationException("MH UI hook failed: " + t.Name);
        }
        catch { h.UnpatchAll(Owner); new Harmony(GeometryHooks.Owner).UnpatchAll(GeometryHooks.Owner); throw; }
        Log.Message("[Realistic Planet MH AP04] 3 UI hooks registered; Vanilla+ only.");
    }
}
[HarmonyPatch(typeof(Page_CreateWorldParams), nameof(Page_CreateWorldParams.Reset))]
internal static class PageResetPatch
{
    public static void Postfix(Page_CreateWorldParams __instance, bool ___initialized)
    {
        if (__instance is WorldCreationPage page) page.ResetExtras(___initialized);
    }
}
