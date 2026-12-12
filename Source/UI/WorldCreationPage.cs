// Layout and selected random-preset values adapted from RP2 by Kothliim.
// CC BY-NC-SA 4.0; Original: Source/UI/Pages/Page_CreateWorldParamsRP.cs,
// Source/Patches/UI/Patch_PageUtility_StitchedPages.cs, Source/Presets/WorldGen/WorldPreset.cs,
// Source/Utilities/UI/RandomWorldParameters.cs.
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def. Modified for MH/RimWorld 1.7.
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using RealisticPlanetMH.Presets;
using UnityEngine;
using Verse;

namespace RealisticPlanetMH.UI;

// Native fields remain authoritative. Only the additional name/grid and scroll state live here.
public sealed class WorldCreationPage : Page_CreateWorldParams
{
    private static readonly AccessTools.FieldRef<Page_CreateWorldParams, string> Seed = AccessTools.FieldRefAccess<Page_CreateWorldParams, string>("seedString");
    private static readonly AccessTools.FieldRef<Page_CreateWorldParams, float> Coverage = AccessTools.FieldRefAccess<Page_CreateWorldParams, float>("planetCoverage");
    private static readonly AccessTools.FieldRef<Page_CreateWorldParams, OverallRainfall> Rain = AccessTools.FieldRefAccess<Page_CreateWorldParams, OverallRainfall>("rainfall");
    private static readonly AccessTools.FieldRef<Page_CreateWorldParams, OverallTemperature> Temperature = AccessTools.FieldRefAccess<Page_CreateWorldParams, OverallTemperature>("temperature");
    private static readonly AccessTools.FieldRef<Page_CreateWorldParams, OverallPopulation> Population = AccessTools.FieldRefAccess<Page_CreateWorldParams, OverallPopulation>("population");
    private static readonly AccessTools.FieldRef<Page_CreateWorldParams, LandmarkDensity> Landmarks = AccessTools.FieldRefAccess<Page_CreateWorldParams, LandmarkDensity>("landmarkDensity");
    private static readonly AccessTools.FieldRef<Page_CreateWorldParams, List<FactionDef>> Factions = AccessTools.FieldRefAccess<Page_CreateWorldParams, List<FactionDef>>("factions");
    private bool opened;
    private Vector2 scroll;
    private string planetName = "";
    private int grid = 7;
    internal WorldCreationSnapshot Snapshot => new(grid is >= 6 and <= 8 ? grid : 7, planetName);
    public override string PageTitle => "CreateWorld".Translate();
    public override void PreOpen()
    {
        base.PreOpen(); // Native Reset and the existing profile default postfix run only once.
        if (opened) return;
        opened = true;
        grid = PlanetMod.Settings.Grid;
    }
    private void ResetAll() => Reset(); // Native Reset and the MH postfix restore defaults.
    internal void ResetExtras(bool initialized)
    {
        planetName = "";
        grid = PlanetMod.Settings.Grid;
        if (!initialized) return; // First-open default is applied by the existing PreOpen postfix.
        var list = Factions(this);
        FactionPresetUI.Guard(() => {
            FactionPresetUI.State(list);
            var store = FactionPresetUI.Store();
            if (store.DefaultName is { } name) FactionPresetUI.Apply(store.Get(name), list);
        });
    }
    public override void DoWindowContents(Rect rect)
    {
        var font = Text.Font; var anchor = Text.Anchor; var color = GUI.color; var enabled = GUI.enabled;
        try {
            DrawPageTitle(rect);
            var main = GetMainRect(rect, 0f, false);
            float w = (main.width - 20f) / 2f;
            var left = new Rect(main.x, main.y, w, main.height);
            var right = new Rect(left.xMax + 20f, main.y, w, main.height);
            bool caves = ModsConfig.IsActive("m00nl1ght.geologicallandforms");
            bool insects = ModsConfig.IsActive("oskarpotocki.vfe.insectoid2");
            float height = 40f * (16 + (ModsConfig.OdysseyActive ? 1 : 0) + (caves ? 1 : 0) + (insects ? 1 : 0) + (ModsConfig.BiotechActive ? 1 : 0) + (!TutorSystem.TutorialMode ? 1 : 0)) + 15f;
            float viewWidth = left.width - 24f - (height > left.height ? 16f : 0f);
            Widgets.BeginScrollView(left, ref scroll, new Rect(0, 0, viewWidth, height), true);
            try { DrawLeft(viewWidth, caves, insects); } finally { Widgets.EndScrollView(); }
            DrawRight(right);
            DrawBottom(rect);
        } finally { Text.Font = font; Text.Anchor = anchor; GUI.color = color; GUI.enabled = enabled; }
    }
    private void DrawLeft(float width, bool caves, bool insects)
    {
        Text.Font = GameFont.Small; Text.Anchor = TextAnchor.UpperLeft;
        float y = 0f, labelWidth = Math.Min(150f, width * .46f);
        Rect Row(string label) {
            Widgets.Label(new Rect(0, y, labelWidth, 30f), label);
            var r = new Rect(labelWidth, y, width - labelWidth, 30f); y += 40f; return r;
        }
        planetName = Widgets.TextField(Row("Planet name"), planetName);
        Seed(this) = Widgets.TextField(Row("WorldSeed".Translate()), Seed(this));
        var random = Row("Randomize"); float half = (random.width - 10f) / 2f;
        if (Widgets.ButtonText(new Rect(random.x, random.y, half, 30f), "Planet name")) planetName = NameGenerator.GenerateName(RulePackDefOf.NamerWorld);
        if (Widgets.ButtonText(new Rect(random.x + half + 10f, random.y, half, 30f), "WorldSeed".Translate())) Seed(this) = GenText.RandomSeedString();
        grid = Mathf.RoundToInt(Widgets.HorizontalSlider(Row("Planet scale"), grid, 6f, 8f, true, grid.ToString(), null, null, 1f));
        LockedButton(Row("PlanetCoverage".Translate()), Coverage(this).ToStringPercent(), "AP04: only full coverage is currently validated.");
        var presets = Row("Presets"); float third = (presets.width - 10f) / 3f;
        for (int i = 0; i < 3; i++) LockedButton(new Rect(presets.x + i * (third + 5f), presets.y, third, 28f), new[] { "Save", "Load", "Delete" }[i], "World presets: AP09.2b pending.");
        LockedSlider(Row("Sea level"), 1f, 0f, 4f, "Vanilla", 1f);
        Rain(this) = (OverallRainfall)EnumSlider(Row("PlanetRainfall".Translate()), (int)Rain(this));
        Temperature(this) = (OverallTemperature)EnumSlider(Row("PlanetTemperature".Translate()), (int)Temperature(this));
        LockedSlider(Row("Axial tilt"), 2f, 0f, 4f, "Normal (22.5°)", 1f);
        Population(this) = (OverallPopulation)EnumSlider(Row("PlanetPopulation".Translate()), (int)Population(this));
        if (ModsConfig.OdysseyActive) Landmarks(this) = (LandmarkDensity)EnumSlider(Row("PlanetLandmarkDensity".Translate()), (int)Landmarks(this), true);
        LockedSlider(Row("Mountain height"), 1f, .5f, 1.5f, "100%", .05f);
        foreach (var label in new[] { "Mountain frequency", "River density", "Ancient road density", "Faction road density" }) LockedSlider(Row(label), 1f, 0f, 2f, "100%", .05f);
        if (caves) LockedSlider(Row("Cave systems"), 1f, 0f, 2f, "100%", .05f);
        if (insects) LockedSlider(Row("Insect territories"), 1f, 0f, 2f, "100%", .05f);
        if (ModsConfig.BiotechActive) pollution = Widgets.HorizontalSlider(Row("PlanetPollution".Translate()), pollution, 0f, 1f, true, pollution.ToStringPercent(), null, null, .05f);
        if (!TutorSystem.TutorialMode) LockedButton(Row("Misc. settings"), "Edit".Translate() + "...", "AP09.3: not available yet.");
    }
    private static int EnumSlider(Rect r, int value, bool landmarks = false)
    {
        string[] labels = landmarks ? ["Very sparse", "Sparse", "Slightly sparse", "Normal", "Slightly crowded", "Crowded", "Very crowded"] : ["Very low", "Low", "Slightly low", "Normal", "Slightly high", "High", "Very high"];
        value = Math.Clamp(value, 0, 6);
        string label = labels[value];
        return Mathf.RoundToInt(Widgets.HorizontalSlider(r, value, 0f, 6f, true, label, null, null, 1f));
    }
    private static void LockedButton(Rect r, string label, string reason)
    {
        bool enabled = GUI.enabled; try { GUI.enabled = false; Widgets.ButtonText(r, label); } finally { GUI.enabled = enabled; }
        TooltipHandler.TipRegion(r, reason);
    }
    private static void LockedSlider(Rect r, float value, float min, float max, string label, float step)
    {
        bool enabled = GUI.enabled; try { GUI.enabled = false; Widgets.HorizontalSlider(r, value, min, max, true, label, null, null, step); } finally { GUI.enabled = enabled; }
        TooltipHandler.TipRegion(r, "RP2 backend not released. This control is not applied.");
    }
    private void DrawRight(Rect right)
    {
        var factions = Factions(this);
        WorldFactionsUIUtility.DoWindowContents(new Rect(right.x, right.y, right.width - 24f, right.height), factions, false);
        Text.Font = GameFont.Small; Text.Anchor = TextAnchor.UpperLeft;
        float w = (right.width - 15f) / 4f, y = right.y - 40f;
        string[] labels = ["Save", "Load", "Delete", "Reset/Clear"];
        Action[] actions = [() => FactionPresetUI.SaveMenu(factions), () => FactionPresetUI.LoadMenu(factions), () => FactionPresetUI.DeleteMenu(factions), () => FactionPresetUI.ResetMenu(factions)];
        for (int i = 0; i < labels.Length; i++) if (Widgets.ButtonText(new Rect(right.x + i * (w + 5f), y, w, 28f), labels[i])) FactionPresetUI.Guard(actions[i]);
        var state = FactionPresetUI.State(factions);
        if (state.LoadedName is { } name && state.LoadedDefNames is { } saved && saved.SequenceEqual(factions.Select(f => f.defName))) {
            // Native 1.7 GetMainRect starts at y=45: the original name line would clip at -13.
            // Preserve header geometry and expose the name on the Load button instead.
            TooltipHandler.TipRegion(new Rect(right.x + w + 5f, y, w, 28f), "Loaded: " + name);
        }
    }
    private void DrawBottom(Rect rect)
    {
        float available = rect.width - 2f * BottomButSize.x;
        float w = Math.Min(150f, Math.Max(0f, (available - 20f) / 4f));
        float gap = Math.Max(0f, (available - 4f * w) / 5f);
        Rect Slot(int i) => new(rect.x + BottomButSize.x + gap + i * (w + gap), rect.yMax - 38f, w, 38f);
        LockedButton(Slot(0), "Advanced", "Climate and Biomes: AP09.3/09.4 pending.");
        if (Widgets.ButtonText(Slot(1), "Reset/Clear")) Find.WindowStack.Add(new FloatMenu([new FloatMenuOption("Reset All", ResetAll), new FloatMenuOption("Set as Default", null), new FloatMenuOption("Clear Default", null)]));
        if (Widgets.ButtonText(Slot(2), "Random planet")) RandomizeSupported();
        base.DoBottomButtons(rect, "WorldGenerate".Translate(), null, null, true, true);
    }
    private void RandomizeSupported()
    {
        // RP2 built-in presets projected to the three native enum fields, uniformly selected.
        (int rain, int temp, int pop)[] presets = [(3,3,3),(2,4,2),(2,1,2),(4,3,3),(4,2,4),(1,0,1),(5,4,5),(5,3,0),(5,4,3),(6,4,2),(2,2,2)];
        var p = presets[Rand.Range(0, presets.Length)];
        Seed(this) = GenText.RandomSeedString(); Rain(this) = (OverallRainfall)p.rain; Temperature(this) = (OverallTemperature)p.temp; Population(this) = (OverallPopulation)Math.Max(2, p.pop);
        if (ModsConfig.BiotechActive) pollution = Rand.ByCurve(new SimpleCurve { {0f,0f}, {.025f,.3f}, {.05f,1f}, {.275f,.2f}, {.5f,.2f}, {.75f,.05f}, {1f,0f} });
    }
}

public sealed record WorldCreationSnapshot(int Grid, string Name);

[HarmonyPatch(typeof(PageUtility), nameof(PageUtility.StitchedPages))]
public static class WorldCreationPagePatch
{
    private static readonly AccessTools.FieldRef<Page_CreateWorldParams, bool> Initialized = AccessTools.FieldRefAccess<Page_CreateWorldParams, bool>("initialized");
    [HarmonyPriority(Priority.High)]
    [HarmonyBefore("ferny.ProgressionStorytellers")]
    public static void Prefix(ref IEnumerable<Page> pages)
    {
        if (pages == null || TutorSystem.TutorialMode) return;
        // Only new exact native pages in the stitched chain; never replace foreign subclasses.
        var list = pages.ToList();
        for (int i = 0; i < list.Count; i++) if (list[i] is Page_CreateWorldParams old && old.GetType() == typeof(Page_CreateWorldParams) && !Initialized(old)) {
            list[i] = new WorldCreationPage { nextAct = old.nextAct };
        }
        pages = list;
    }
}

// The verified 1.7 async callback owns exactly one GenerateWorld call. Scope on its thread,
// not on the GUI thread or a global pending request. Finally restore even on failure.
[HarmonyPatch(typeof(Page_CreateWorldParams), "<CanDoNext>b__20_0")]
public static class WorldCreationGenerationPatch
{
    [ThreadStatic] private static WorldCreationSnapshot? current;
    public static WorldCreationSnapshot? Current => current;
    public static void Prefix(Page_CreateWorldParams __instance, out WorldCreationSnapshot? __state)
    {
        __state = current;
        current = (__instance as WorldCreationPage)?.Snapshot;
    }
    public static Exception? Finalizer(Exception? __exception, WorldCreationSnapshot? __state)
    {
        current = __state; return __exception;
    }
}
