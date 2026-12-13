// Direct method-level port from RP2 by Kothliim; MH native lifecycle and gates retained.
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
using Verse.Sound;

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
    private float nextPresetCheck = float.NegativeInfinity;
    private bool hasFactionPresets;
    private Vector2 leftColumnScrollPos = Vector2.zero;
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
        WorldPresetUI.Guard(() => WorldPresetUI.ApplyDefault(this));
    }
    private void ResetAll() => Reset(); // Native Reset and the MH postfix restore defaults.
    internal void ResetExtras(bool initialized)
    {
        planetName = "";
        grid = PlanetMod.Settings.Grid;
        if (!initialized) return; // First-open defaults are applied by PreOpen.
        WorldPresetUI.Guard(() => WorldPresetUI.ApplyDefault(this));
        var list = Factions(this);
        FactionPresetUI.Guard(() => {
            FactionPresetUI.State(list);
            var store = FactionPresetUI.Store();
            if (store.DefaultName is { } name) FactionPresetUI.Apply(store.Get(name), list);
        });
    }

    internal NativeWorldPreset CaptureWorldPreset(string name, string description, bool includeSeedAndName) =>
        new(name, description, DateTime.Now.Ticks, grid, (int)Rain(this), (int)Temperature(this), (int)Population(this),
            ModsConfig.BiotechActive ? pollution : null, ModsConfig.OdysseyActive ? (int)Landmarks(this) : null, includeSeedAndName, Seed(this), planetName);

    internal void ApplyWorldPreset(NativeWorldPreset preset, bool autoLoad)
    {
        var p = WorldPresetStore.Validate(preset);
        WorldPresetStore.ValidateApplication(p, ModsConfig.BiotechActive, ModsConfig.OdysseyActive, ModsConfig.IsActive("thereallemon.factioncontrol"), (int)Population(this));
        grid = p.Grid; Rain(this) = (OverallRainfall)p.Rainfall; Temperature(this) = (OverallTemperature)p.Temperature; Population(this) = (OverallPopulation)p.Population;
        if (p.Pollution is float pollutionValue) pollution = pollutionValue;
        if (p.Landmarks is int landmarkValue) Landmarks(this) = (LandmarkDensity)landmarkValue;
        if (!autoLoad && p.IncludeSeedAndName) { planetName = p.PlanetName; if (!string.IsNullOrEmpty(p.Seed)) Seed(this) = p.Seed; }
    }

    public override void DoWindowContents(Rect rect)
    {
        var font = Text.Font; var anchor = Text.Anchor; var color = GUI.color; var enabled = GUI.enabled;
        try
        {
            DrawPageTitle(rect);
            Rect mainRect = GetMainRect(rect, 0f, false);

            // Standard 2-column layout with 20f spacing
            float columnWidth = (mainRect.width - 20f) / 2f;
            Rect leftColumn = new Rect(mainRect.x, mainRect.y, columnWidth, mainRect.height);
            Rect rightColumn = new Rect(mainRect.x + columnWidth + 20f, mainRect.y, columnWidth, mainRect.height);

            // LEFT COLUMN - Parameter sliders with scrolling support
            float contentHeight = CalculateLeftColumnHeight();
            bool showScrollbar = contentHeight > leftColumn.height;
            float contentPadding = 24f;
            float viewWidth = showScrollbar ?
                leftColumn.width - 16f - contentPadding : leftColumn.width - contentPadding;

            Rect viewRect = new Rect(0f, 0f, viewWidth, contentHeight);
            Widgets.BeginScrollView(leftColumn, ref leftColumnScrollPos, viewRect, true);
            try { DrawLeftColumnContent(viewWidth); } finally { Widgets.EndScrollView(); }

            // RIGHT COLUMN - Faction selection UI
            // RimWorld 1.7 mainRect starts at y=45; reserve 20px for visible original profile label.
            rightColumn.y += 20f; rightColumn.height -= 20f;
            Rect adjustedRightColumn = new Rect(rightColumn.x, rightColumn.y, rightColumn.width - 24f, rightColumn.height);

            // Pass false for isDefaultFactionCounts since preset system handles this
            bool isDefaultFactionCounts = false;
            WorldFactionsUIUtility.DoWindowContents(adjustedRightColumn, Factions(this), isDefaultFactionCounts);
            DrawFactionPresetButtons(rightColumn);

            // Bottom button bar
            DoCustomBottomButtons(rect);
        } finally { Text.Font = font; Text.Anchor = anchor; GUI.color = color; GUI.enabled = enabled; }
    }

    private void DrawLeftColumnContent(float width)
    {
        Text.Font = GameFont.Small;
        float yPos = 0f;

        // Planet name
        Widgets.Label(new Rect(0f, yPos, 150f, 30f), "MH.RP2.PlanetName".Translate());
        Rect nameRect = new Rect(150f, yPos, width - 150f, 30f);
        planetName = Widgets.TextField(nameRect, planetName);
        yPos += 40f;

        // Planet seed
        Widgets.Label(new Rect(0f, yPos, 150f, 30f), "WorldSeed".Translate());
        Rect seedRect = new Rect(150f, yPos, width - 150f, 30f);
        Seed(this) = Widgets.TextField(seedRect, Seed(this));
        yPos += 40f;

        // Randomize row
        Widgets.Label(new Rect(0f, yPos, 150f, 30f), "MH.RP2.Randomize".Translate());
        float buttonWidth = (width - 150f - 10f) / 2f;

        Rect randomNameRect = new Rect(150f, yPos, buttonWidth, 30f);
        if (Widgets.ButtonText(randomNameRect, "MH.RP2.PlanetName".Translate(), true, false, true))
        {
            SoundDefOf.Tick_Tiny.PlayOneShotOnCamera(null);
            planetName = NameGenerator.GenerateName(RulePackDefOf.NamerWorld);
        }

        Rect randomSeedRect = new Rect(150f + buttonWidth + 10f, yPos, buttonWidth, 30f);
        if (Widgets.ButtonText(randomSeedRect, "WorldSeed".Translate(), true, false, true))
        {
            SoundDefOf.Tick_Tiny.PlayOneShotOnCamera(null);
            Seed(this) = GenText.RandomSeedString();
        }

        // Native Planet Scale
        yPos += 40f;
        Widgets.Label(new Rect(0f, yPos, 150f, 30f), "MH.RP2.PlanetScale".Translate());
        Rect scaleRect = new Rect(150f, yPos, width - 150f, 30f);

        // Dynamic center label shows current subdivision count
        string scaleLabel = grid.ToString();

        int newSubcount = Mathf.RoundToInt(
            Widgets.HorizontalSlider(scaleRect, grid, 6f, 8f, true,
                scaleLabel, null, null, 1f));
        if (newSubcount != grid)
        {
            grid = newSubcount;
        }
        TooltipHandler.TipRegion(new Rect(0f, yPos, scaleRect.xMax, scaleRect.height), "MH.RP2.PlanetScaleTip".Translate());

        // Core world parameters
        yPos += 40f;
        DoPlanetCoverage(yPos, width);

        yPos += 40f;
        DoWorldGenPresetButtons(yPos, width);

        yPos += 40f;
        DoSeaLevelSlider(yPos, width);

        yPos += 40f;
        DoVanillaRainfallSlider(yPos, width);

        yPos += 40f;
        DoTemperatureSlider(yPos, width);

        yPos += 40f;
        DoAxialTiltSlider(yPos, width);

        yPos += 40f;
        Rect populationRow = new Rect(0f, yPos, width, 30f);
        bool populationLocked = ModsConfig.IsActive("thereallemon.factioncontrol");
        if (populationLocked)
            TooltipHandler.TipRegion(populationRow, "Faction Control detected: population editing is locked; integration verification pending (AP11).");
        bool populationEnabled = GUI.enabled;
        if (populationLocked)
            GUI.enabled = false;
        DoPopulationSlider(yPos, width);
        GUI.enabled = populationEnabled;

        // Landmarks (Odyssey DLC)
        if (ModsConfig.OdysseyActive)
        {
            yPos += 40f;
            DoLandmarksSlider(yPos, width);
        }

        yPos += 40f;
        DoMountainHeightSlider(yPos, width);
        yPos += 40f;
        DoMountainFrequencySlider(yPos, width);

        // Densities. Worldbuilder's copies of these three are unpatched while RP2 is loaded.
        yPos += 40f;
        DoDensitySlider(yPos, width, "MH.RP2.RiverDensity".Translate(), "MH.RP2.RiverDensityTip".Translate(), 1f);

        yPos += 40f;
        DoDensitySlider(yPos, width, "MH.RP2.AncientRoadDensity".Translate(), "MH.RP2.AncientRoadDensityTip".Translate(), 1f);

        yPos += 40f;
        DoDensitySlider(yPos, width, "MH.RP2.FactionRoadDensity".Translate(), "MH.RP2.FactionRoadDensityTip".Translate(), 1f);

        // Geological Landforms integration
        // GL's cave system generation uses RP2's actual terrain data via translation layer
        if (ModsConfig.IsActive("m00nl1ght.geologicallandforms"))
        {
            yPos += 40f;
            DoCaveSystemsSlider(yPos, width);
        }

        // VFE Insectoids 2 integration
        if (ModsConfig.IsActive("oskarpotocki.vfe.insectoid2"))
        {
            yPos += 40f;
            DoInsectTerritoryScaleSlider(yPos, width);
        }

        // Pollution (Biotech DLC)
        if (ModsConfig.BiotechActive)
        {
            // DoPollutionSlider handles its own yPos increment and adds Pollution Tweaks controls
            yPos = DoPollutionSlider(yPos, width);
        }

        // Advanced settings button
        if (!TutorSystem.TutorialMode)
        {
            yPos += 40f;
            Widgets.Label(new Rect(0f, yPos, 150f, 30f), "MH.RP2.MiscSettings".Translate());
            if (Widgets.ButtonText(new Rect(150f, yPos, width - 150f, 30f), "Edit".Translate() + "..."))
                Find.WindowStack.Add(new Dialog_AdvancedGameConfig());
        }
    }

    private float CalculateLeftColumnHeight()
    {
        float height = 0f;

        // Base controls
        height += 40f; // Planet name
        height += 40f; // Seed
        height += 40f; // Scale
        height += 40f; // Coverage
        height += 40f; // World Presets
        height += 40f; // World Type
        height += 40f; // Axial Tilt
        height += 40f; // Rainfall
        height += 40f; // Temperature
        height += 40f; // Population, including the read-only row when Faction Control is active

        // Conditional elements
        if (ModsConfig.OdysseyActive)
        {
            height += 40f; // Landmarks
        }

        height += 80f; // Mountain height and frequency
        height += 120f; // River, Ancient Road, Faction Road densities

        if (ModsConfig.IsActive("m00nl1ght.geologicallandforms"))
        {
            height += 40f; // Cave systems
        }

        if (ModsConfig.IsActive("oskarpotocki.vfe.insectoid2"))
        {
            height += 40f; // Insect Territory Scale
        }

        if (ModsConfig.BiotechActive)
        {
            height += 40f; // Pollution
        }

        if (!TutorSystem.TutorialMode)
        {
            height += 40f; // Advanced Settings
        }

        // Add padding
        height += 75f;

        return height;
    }

    private bool HasFactionPresets()
    {
        if (Time.realtimeSinceStartup < nextPresetCheck) return hasFactionPresets;
        nextPresetCheck = Time.realtimeSinceStartup + 1f;
        try { hasFactionPresets = FactionPresetUI.Store().Profiles.Count > 0; }
        catch { hasFactionPresets = true; } // Let the explicit menu action report an unreadable store.
        return hasFactionPresets;
    }

    private void DrawFactionPresetButtons(Rect rightColumn)
    {
        var factions = Factions(this);
        var state = FactionPresetUI.State(factions);
        string? currentPresetName = state.LoadedDefNames is { } saved && saved.SequenceEqual(factions.Select(f => f.defName)) ? state.LoadedName : null;
        float buttonHeight = 28f;
        float buttonSpacing = 5f;
        float buttonY = rightColumn.y - 40f;

        // Four buttons: Save - Load - Delete - Reset/Clear (same order as Dialog_AdvancedBiomes)
        float totalWidth = rightColumn.width;
        int buttonCount = 4;
        float buttonWidth = (totalWidth - (buttonSpacing * (buttonCount - 1))) / buttonCount;

        Text.Font = GameFont.Small;

        // Save preset button
        float xPos = rightColumn.x;
        if (Widgets.ButtonText(new Rect(xPos, buttonY, buttonWidth, buttonHeight),
            "MH.RP2.SaveFactions".Translate()))
        {
            FactionPresetUI.Guard(() => FactionPresetUI.SaveMenu(factions));
        }

        // Load preset button
        xPos += buttonWidth + buttonSpacing;
        Rect loadRect = new Rect(xPos, buttonY, buttonWidth, buttonHeight);
        if (Widgets.ButtonText(loadRect, "MH.RP2.LoadFactions".Translate()))
        {
            FactionPresetUI.Guard(() => FactionPresetUI.LoadMenu(factions));
        }
        TooltipHandler.TipRegion(loadRect, "Load a faction preset. Use Reset/Clear, Set as Default, to make one load automatically.");
        xPos += buttonWidth + buttonSpacing;

        // Delete preset button
        bool hasPresets = HasFactionPresets();
        if (!hasPresets)
            GUI.color = Color.gray;
        if (Widgets.ButtonText(new Rect(xPos, buttonY, buttonWidth, buttonHeight),
            "MH.RP2.DeletePreset".Translate()))
        {
            if (hasPresets)
                FactionPresetUI.Guard(() => FactionPresetUI.DeleteMenu(factions));
        }
        GUI.color = Color.white;
        xPos += buttonWidth + buttonSpacing;

        // Reset/Clear button (FloatMenu: Reset All | Set as Default... | Clear Default)
        Rect resetClearRect = new Rect(xPos, buttonY, buttonWidth, buttonHeight);
        if (Widgets.ButtonText(resetClearRect, "MH.RP2.ResetClear".Translate()))
        {
            FactionPresetUI.Guard(() => FactionPresetUI.ResetMenu(factions));
        }
        TooltipHandler.TipRegion(resetClearRect, "Reset All: reload the default faction preset, or the built-in factions when no default is set. Set as Default: choose which preset loads automatically. Clear Default: forget the auto-load preset.");

        // Show current preset name if one is loaded
        if (!string.IsNullOrEmpty(currentPresetName))
        {
            Text.Font = GameFont.Tiny;
            GUI.color = new Color(0.8f, 0.8f, 0.8f);
            Text.Anchor = TextAnchor.UpperRight;
            Widgets.Label(new Rect(rightColumn.x, buttonY - 18f, rightColumn.width, 18f),
                "MH.RP2.CurrentPreset".Translate(currentPresetName));
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
        }
    }

    private void DoPlanetCoverage(float single, float width)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), "PlanetCoverage".Translate());
        Rect rect = new Rect(150f, single, width - 150f, 30f);

        LockedButton(rect, Coverage(this).ToStringPercent(), "AP04: only full coverage is currently validated.");

        TooltipHandler.TipRegion(new Rect(0f, single, rect.xMax, rect.height),
            "PlanetCoverageTip".Translate());
    }

    private void DoWorldGenPresetButtons(float single, float width)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), "MH.RP2.WorldPresets".Translate());
        TooltipHandler.TipRegion(new Rect(0f, single, 150f, 30f), "Native profiles can be applied. RP2 originals can be inspected and archived without applying them.");

        // Calculate button width to fill available space (matching other buttons like "RandomizeSeed")
        float availableWidth = width - 150f; // Label takes 150f
        float buttonSpacing = 5f;
        int buttonCount = 3; // Save, Load, Delete
        float buttonWidth = (availableWidth - (buttonSpacing * (buttonCount - 1))) / buttonCount;

        float x = 150f;

        if (Widgets.ButtonText(new Rect(x, single, buttonWidth, 28f), "MH.RP2.SaveFactions".Translate())) WorldPresetUI.Guard(() => WorldPresetUI.SaveMenu(this));
        x += buttonWidth + buttonSpacing;
        if (Widgets.ButtonText(new Rect(x, single, buttonWidth, 28f), "MH.RP2.LoadFactions".Translate())) WorldPresetUI.Guard(() => WorldPresetUI.LoadMenu(this));
        x += buttonWidth + buttonSpacing;
        if (Widgets.ButtonText(new Rect(x, single, buttonWidth, 28f), "MH.RP2.DeletePreset".Translate())) WorldPresetUI.Guard(() => WorldPresetUI.DeleteMenu());
    }

    private void DoVanillaRainfallSlider(float single, float width)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), "PlanetRainfall".Translate());
        Rect rect = new Rect(150f, single, width - 150f, 30f);

        string currentLabel = GetRainfallLabel(Rain(this));

        Rain(this) = (OverallRainfall)Mathf.RoundToInt(
            Widgets.HorizontalSlider(rect, (float)Rain(this), 0f,
            (float)(Enum.GetNames(typeof(OverallRainfall)).Length - 1), true,
            currentLabel, null, null, 1f));

    }

    private void DoTemperatureSlider(float single, float width)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), "PlanetTemperature".Translate());
        Rect rect = new Rect(150f, single, width - 150f, 30f);

        string currentLabel = GetTemperatureLabel(Temperature(this));

        Temperature(this) = (OverallTemperature)Mathf.RoundToInt(
            Widgets.HorizontalSlider(rect, (float)Temperature(this), 0f,
            (float)(Enum.GetNames(typeof(OverallTemperature)).Length - 1), true,
            currentLabel, null, null, 1f));

    }

    private void DoPopulationSlider(float single, float width)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), "PlanetPopulation".Translate());
        Rect rect = new Rect(150f, single, width - 150f, 30f);

        string currentLabel = GetPopulationLabel(Population(this));

        var selected = (OverallPopulation)Mathf.RoundToInt(
            Widgets.HorizontalSlider(rect, (float)Population(this), 0f,
            (float)(Enum.GetNames(typeof(OverallPopulation)).Length - 1), true,
            currentLabel, null, null, 1f));
        if (GUI.enabled) Population(this) = selected;

    }

    private void DoLandmarksSlider(float single, float width)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), "PlanetLandmarkDensity".Translate());
        Rect rect = new Rect(150f, single, width - 150f, 30f);

        string currentLabel = GetLandmarkDensityLabel(Landmarks(this));

        Landmarks(this) = (LandmarkDensity)Mathf.RoundToInt(
            Widgets.HorizontalSlider(rect, (float)Landmarks(this), 0f,
            (float)(Enum.GetNames(typeof(LandmarkDensity)).Length - 1), true,
            currentLabel, null, null, 1f));

    }

    private float DoPollutionSlider(float yPos, float width)
    {
        yPos += 40f;

        Widgets.Label(new Rect(0f, yPos, 150f, 30f), "PlanetPollution".Translate());
        Rect rect = new Rect(150f, yPos, width - 150f, 30f);

        this.pollution = Widgets.HorizontalSlider(rect, this.pollution, 0f, 1f, true,
            this.pollution.ToStringPercent(), null, null, 0.05f);

        return yPos;
    }

    private void DoDensitySlider(float single, float width, string label, string tip, float value)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), label);
        Rect rect = new Rect(150f, single, width - 150f, 30f);

        string currentLabel = value.ToStringPercent();
        LockedSlider(rect, value, 0f, 2f, currentLabel, 0.05f);

        TooltipHandler.TipRegion(new Rect(0f, single, rect.xMax, rect.height), tip);
    }

    private void DoSeaLevelSlider(float single, float width)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), "MH.RP2.SeaLevel".Translate());
        Rect rect = new Rect(150f, single, width - 150f, 30f);
        LockedSlider(rect, 1f, 0f, 4f, "MH.RP2.SeaLevel_Normal".Translate(), 1f);
        TooltipHandler.TipRegion(new Rect(0f, single, 150f, 30f), "MH.RP2.SeaLevelTip".Translate());
    }

    private void DoAxialTiltSlider(float single, float width)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), "MH.RP2.AxialTilt".Translate());
        Rect rect = new Rect(150f, single, width - 150f, 30f);
        LockedSlider(rect, 2f, 0f, 4f, "MH.RP2.AxialTilt_Normal".Translate(), 1f);
        TooltipHandler.TipRegion(new Rect(0f, single, 150f, 30f), "RP2 backend not released.");
    }

    private void DoMountainHeightSlider(float single, float width)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), "MH.RP2.MountainHeight".Translate());
        Rect rect = new Rect(150f, single, width - 150f, 30f);
        LockedSlider(rect, 1f, .5f, 1.5f, "100%", .05f);
        TooltipHandler.TipRegion(new Rect(0f, single, 150f, 30f), "MH.RP2.MountainHeightTip".Translate());
    }

    private void DoMountainFrequencySlider(float single, float width)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), "MH.RP2.MountainFrequency".Translate());
        Rect rect = new Rect(150f, single, width - 150f, 30f);
        LockedSlider(rect, 1f, 0f, 2f, "100%", .05f);
        TooltipHandler.TipRegion(new Rect(0f, single, 150f, 30f), "MH.RP2.MountainFrequencyTip".Translate());
    }

    private void DoCaveSystemsSlider(float single, float width)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), "GeologicalLandforms.WorldParams.CaveSystems".Translate());
        Rect rect = new Rect(150f, single, width - 150f, 30f);
        LockedSlider(rect, 1f, 0f, 2f, "100%", .05f);
        TooltipHandler.TipRegion(new Rect(0f, single, 150f, 30f), "RP2 backend not released.");
    }

    private void DoInsectTerritoryScaleSlider(float single, float width)
    {
        Widgets.Label(new Rect(0f, single, 150f, 30f), "VFEI_InsectTerritoryScale".Translate());
        Rect rect = new Rect(150f, single, width - 150f, 30f);
        LockedSlider(rect, 1f, 0f, 2f, "100%", .05f);
        TooltipHandler.TipRegion(new Rect(0f, single, 150f, 30f), "VFEI_InsectTerritoryScaleTip".Translate());
    }

    private string GetRainfallLabel(OverallRainfall rainfall)
    {
        // OverallRainfall has 7 values: AlmostNone, Little, LittleBitLess, Normal, LittleBitMore, High, VeryHigh
        switch (rainfall)
        {
            case OverallRainfall.AlmostNone:
                return "MH.RP2.Rainfall_VeryLow".Translate();
            case OverallRainfall.Little:
                return "MH.RP2.Rainfall_Low".Translate();
            case OverallRainfall.LittleBitLess:
                return "MH.RP2.Rainfall_SlightlyLow".Translate();
            case OverallRainfall.Normal:
                return "MH.RP2.Rainfall_Normal".Translate();
            case OverallRainfall.LittleBitMore:
                return "MH.RP2.Rainfall_SlightlyHigh".Translate();
            case OverallRainfall.High:
                return "MH.RP2.Rainfall_High".Translate();
            case OverallRainfall.VeryHigh:
                return "MH.RP2.Rainfall_VeryHigh".Translate();
            default:
                return "MH.RP2.Rainfall_Normal".Translate();
        }
    }

    private string GetTemperatureLabel(OverallTemperature temp)
    {
        // OverallTemperature has 7 values: VeryCold, Cold, LittleBitColder, Normal, LittleBitWarmer, Hot, VeryHot
        switch (temp)
        {
            case OverallTemperature.VeryCold:
                return "MH.RP2.Temperature_VeryLow".Translate();
            case OverallTemperature.Cold:
                return "MH.RP2.Temperature_Low".Translate();  // Use RP key for consistency
            case OverallTemperature.LittleBitColder:
                return "MH.RP2.Temperature_SlightlyLow".Translate();
            case OverallTemperature.Normal:
                return "MH.RP2.Temperature_Normal".Translate();  // Use RP key for consistency
            case OverallTemperature.LittleBitWarmer:
                return "MH.RP2.Temperature_SlightlyHigh".Translate();
            case OverallTemperature.Hot:
                return "MH.RP2.Temperature_High".Translate();  // Use RP key for consistency
            case OverallTemperature.VeryHot:
                return "MH.RP2.Temperature_VeryHigh".Translate();
            default:
                return "MH.RP2.Temperature_Normal".Translate();
        }
    }

    private string GetPopulationLabel(OverallPopulation pop)
    {
        // OverallPopulation has 7 values: AlmostNone, Little, LittleBitLess, Normal, LittleBitMore, High, VeryHigh
        switch (pop)
        {
            case OverallPopulation.AlmostNone:
                return "MH.RP2.Population_VeryLow".Translate();
            case OverallPopulation.Little:
                return "MH.RP2.Population_Low".Translate();  // Use RP key for consistency
            case OverallPopulation.LittleBitLess:
                return "MH.RP2.Population_SlightlyLow".Translate();
            case OverallPopulation.Normal:
                return "MH.RP2.Population_Normal".Translate();  // Use RP key for consistency
            case OverallPopulation.LittleBitMore:
                return "MH.RP2.Population_SlightlyHigh".Translate();
            case OverallPopulation.High:
                return "MH.RP2.Population_High".Translate();  // Use RP key for consistency
            case OverallPopulation.VeryHigh:
                return "MH.RP2.Population_VeryHigh".Translate();
            default:
                return "MH.RP2.Population_Normal".Translate();
        }
    }

    private string GetLandmarkDensityLabel(LandmarkDensity density)
    {
        switch (density)
        {
            case LandmarkDensity.Sparse:
                return "PlanetLandmarkDensity_Sparse".Translate();
            case LandmarkDensity.SlightlyMoreSparse:
                return "PlanetLandmarkDensity_SlightlyMoreSparse".Translate();
            case LandmarkDensity.SlightlySparse:
                return "PlanetLandmarkDensity_SlightlySparse".Translate();
            case LandmarkDensity.Normal:
                return "PlanetLandmarkDensity_Normal".Translate();
            case LandmarkDensity.SlightlyCrowded:
                return "PlanetLandmarkDensity_SlightlyCrowded".Translate();
            case LandmarkDensity.SlightlyMoreCrowded:
                return "PlanetLandmarkDensity_SlightlyMoreCrowded".Translate();
            case LandmarkDensity.Crowded:
                return "PlanetLandmarkDensity_Crowded".Translate();
            default:
                return "PlanetLandmarkDensity_Normal".Translate();
        }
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

    private void DoCustomBottomButtons(Rect rect)
    {
        // Use local variable since Page.BottomButSize is protected
        Vector2 bottomButSize = new Vector2(150f, 38f);

        float y = rect.yMax - 38f;

        // We're treating the bottom as having 6 equal button slots:
        // [Back] [AdvClimate] [ResetAll] | [Random] [FC/empty] [Generate]
        // Back and Generate are locked to corners by base.DoBottomButtons

        // Calculate available space between Back and Generate buttons
        float availableStart = rect.x + bottomButSize.x;
        float availableEnd = rect.xMax - bottomButSize.x;
        float availableWidth = availableEnd - availableStart;

        // Calculate gap size based on available space
        // We need 5 gaps: [Back]-gap-[AdvClimate]-gap-[ResetAll]-gap-[Random]-gap-[FC]-gap-[Generate]
        // Narrow windows retain native corner buttons; only shrink the four middle slots.
        float middleButtonWidth = Math.Min(bottomButSize.x, Math.Max(0f, (availableWidth - 20f) / 4f));
        float middleButtonsWidth = middleButtonWidth * 4;
        float buttonGap = (availableWidth - middleButtonsWidth) / 5f;

        // Start position for first middle button (Adv Climate slot)
        float middleStartX = availableStart + buttonGap;

        Rect advRect = new Rect(middleStartX, y, middleButtonWidth, bottomButSize.y);
        if (Widgets.ButtonText(advRect, "MH.RP2.Advanced".Translate(), true, true, true, null))
            Find.WindowStack.Add(new FloatMenu([
                new FloatMenuOption("MH.RP2.Climate".Translate(), () => Find.WindowStack.Add(new Dialog_AdvancedClimatePreview(grid))),
                new FloatMenuOption("MH.RP2.Biomes".Translate(), () => Find.WindowStack.Add(new Dialog_AdvancedBiomesPreview()))
            ]));
        float resetX = middleStartX + middleButtonWidth + buttonGap;
        Rect resetClearRect = new Rect(resetX, y, middleButtonWidth, bottomButSize.y);
        if (Widgets.ButtonText(resetClearRect, "MH.RP2.ResetClear".Translate(), true, true, true, null))
            Find.WindowStack.Add(new FloatMenu([new FloatMenuOption("MH.RP2.ResetAll".Translate(), () => { ResetAll(); SoundDefOf.Tick_Tiny.PlayOneShotOnCamera(null); }), new FloatMenuOption("MH.RP2.SetAsDefaultWorldPreset".Translate(), () => WorldPresetUI.Guard(WorldPresetUI.SetDefaultMenu)), new FloatMenuOption("MH.RP2.ClearDefaultWorldPreset".Translate(), () => WorldPresetUI.Guard(() => WorldPresetUI.Store().SetDefault(null))), new FloatMenuOption("Rename world preset...", () => WorldPresetUI.Guard(WorldPresetUI.RenameMenu))]));
        float randomX = middleStartX + (middleButtonWidth * 2) + (buttonGap * 2);
        Rect randomRect = new Rect(randomX, y, middleButtonWidth, bottomButSize.y);
        if (Widgets.ButtonText(randomRect, "MH.RP2.Random".Translate(), true, true, true, null)) RandomizeSupported();
        base.DoBottomButtons(rect, "WorldGenerate".Translate(), null, null, true, true);
    }

    private void RandomizeSupported()
    {
        Seed(this) = GenText.RandomSeedString();
        // Original WorldPresetUtility order; Custom excluded; Alpha Biomes entries only with that mod.
        (OverallRainfall rain, OverallTemperature temp, OverallPopulation pop)[] presets =
        [
            (OverallRainfall.Normal, OverallTemperature.Normal, OverallPopulation.Normal), // Vanilla
            (OverallRainfall.LittleBitLess, OverallTemperature.LittleBitWarmer, OverallPopulation.LittleBitLess), // Desert
            (OverallRainfall.LittleBitLess, OverallTemperature.Cold, OverallPopulation.LittleBitLess), // Frozen
            (OverallRainfall.LittleBitMore, OverallTemperature.Normal, OverallPopulation.Normal), // Earthlike
            (OverallRainfall.LittleBitMore, OverallTemperature.LittleBitColder, OverallPopulation.LittleBitMore), // Boreal
            (OverallRainfall.Little, OverallTemperature.VeryCold, OverallPopulation.Little), // Iceball
            (OverallRainfall.High, OverallTemperature.LittleBitWarmer, OverallPopulation.High), // Jungle
            (OverallRainfall.High, OverallTemperature.Normal, OverallPopulation.AlmostNone), // Ocean
            (OverallRainfall.High, OverallTemperature.LittleBitWarmer, OverallPopulation.Normal), // AlienDiversity
            (OverallRainfall.VeryHigh, OverallTemperature.LittleBitWarmer, OverallPopulation.LittleBitLess), // ExoticWetlands
            (OverallRainfall.LittleBitLess, OverallTemperature.LittleBitColder, OverallPopulation.LittleBitLess), // AlienBadlands
        ];
        var p = presets[Rand.Range(0, ModsConfig.IsActive("sarg.alphabiomes") ? presets.Length : 8)];
        Rain(this) = p.rain; Temperature(this) = p.temp;
        if (!ModsConfig.IsActive("thereallemon.factioncontrol"))
            Population(this) = p.pop < OverallPopulation.LittleBitLess ? OverallPopulation.LittleBitLess : p.pop;
        if (ModsConfig.BiotechActive) pollution = RandomizePollution();
    }

    private static float RandomizePollution()
    {
        return Rand.ByCurve(new SimpleCurve
        {
            {0f, 0f},
            {0.025f, 0.3f},
            {0.05f, 1f},
            {0.275f, 0.2f},
            {0.5f, 0.2f},
            {0.75f, 0.05f},
            {1f, 0f}
        });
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
