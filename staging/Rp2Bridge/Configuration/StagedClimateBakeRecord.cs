// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/WorldGen/Climate/ClimateBakeRecord.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: use the isolated original 1.7-staged Climate/Hydrology configurations,
// and explicit source inputs instead of Find.World/Planets_GameComponent;
// retain the original 15 Scribe field names, enum/default values and Scribe_Deep
// nested config snapshots. This is still NOT in a released game assembly.
using System;
using RimWorld.Planet;
using Verse;
using RealisticPlanetMH.Rp2Port.Astronomy;
using RealisticPlanetMH.Rp2Port.Climate;

namespace RealisticPlanetMH.Rp2Bridge.Configuration;

/// <summary>
/// Real IExposable save adapter for the RP2 bake record in an unreleased project.
/// The original climate/hydrology configuration objects and defaults are retained.
/// </summary>
public sealed class StagedClimateBakeRecord : IExposable
{
    public int modelVersion;
    // Scribe_Deep can return null during LoadingVars; PostLoadInit restores defaults.
    public ClimateConfiguration? climateSettings = new();
    public HydrologyConfiguration? hydrologySettings = new();
    public SeaLevel seaLevel = SeaLevel.Normal;
    public AxialTilt axialTilt = AxialTilt.Normal;
    public int subcount = 10;
    public float coverage = 1f;
    public OverallRainfall rainfall = OverallRainfall.Normal;
    public OverallTemperature temperature = OverallTemperature.Normal;
    public float riverDensity = 1f;
    public int inputHash;
    public int bakedAtTick;
    public string source = "Generation";
    public bool earthHeightmap;
    public bool tectonicHeightmap;

    public void ExposeData()
    {
        if (climateSettings is not null) climateSettings.ForceSaveAll = true;
        if (hydrologySettings is not null) hydrologySettings.ForceSaveAll = true;

        // Source Scribe key labels and defaults exactly from RP2 ClimateBakeRecord.ExposeData.
        Scribe_Values.Look(ref modelVersion, "modelVersion", 0);
        Scribe_Deep.Look(ref climateSettings, "climateSettings");
        Scribe_Deep.Look(ref hydrologySettings, "hydrologySettings");
        Scribe_Values.Look(ref seaLevel, "seaLevel", SeaLevel.Normal);
        Scribe_Values.Look(ref axialTilt, "axialTilt", AxialTilt.Normal);
        Scribe_Values.Look(ref subcount, "subcount", 10);
        Scribe_Values.Look(ref coverage, "coverage", 1f);
        Scribe_Values.Look(ref rainfall, "rainfall", OverallRainfall.Normal);
        Scribe_Values.Look(ref temperature, "temperature", OverallTemperature.Normal);
        Scribe_Values.Look(ref riverDensity, "riverDensity", 1f);
        Scribe_Values.Look(ref inputHash, "inputHash", 0);
        Scribe_Values.Look(ref bakedAtTick, "bakedAtTick", 0);
        Scribe_Values.Look(ref source, "source", "Generation");
        Scribe_Values.Look(ref earthHeightmap, "earthHeightmap", false);
        Scribe_Values.Look(ref tectonicHeightmap, "tectonicHeightmap", false);
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            climateSettings ??= new ClimateConfiguration();
            hydrologySettings ??= new HydrologyConfiguration();
            climateSettings.ForceSaveAll = true;
            hydrologySettings.ForceSaveAll = true;
        }
    }

    /// <summary>
    /// Copy the two original configuration types in full at generation time, so
    /// subsequent changes to mod-global defaults never rewrite this world's bake.
    /// The caller is responsible for a verified geography hash and world settings.
    /// </summary>
    public void Capture(
        ClimateBakeInputs inputs,
        ClimateConfiguration climate,
        HydrologyConfiguration hydrology)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(climate);
        ArgumentNullException.ThrowIfNull(hydrology);
        if (inputs.Subcount < 1 || !float.IsFinite(inputs.Coverage)
            || inputs.Coverage <= 0f || inputs.Coverage > 1f
            || !float.IsFinite(inputs.RiverDensity) || inputs.RiverDensity < 0f)
            throw new ArgumentOutOfRangeException(nameof(inputs));
        if (!Enum.IsDefined(typeof(OverallRainfall), inputs.RainfallPreset)
            || !Enum.IsDefined(typeof(OverallTemperature), inputs.TemperaturePreset))
            throw new ArgumentOutOfRangeException(nameof(inputs), "Unknown RimWorld rainfall/temperature preset.");

        var savedClimate = new ClimateConfiguration();
        savedClimate.CopyFrom(climate);
        savedClimate.ForceSaveAll = true;
        var savedHydrology = new HydrologyConfiguration();
        savedHydrology.CopyFrom(hydrology);
        savedHydrology.ForceSaveAll = true;

        modelVersion = ClimateBakeRecord.CurrentModelVersion;
        climateSettings = savedClimate;
        hydrologySettings = savedHydrology;
        seaLevel = inputs.SeaLevel;
        axialTilt = inputs.AxialTilt;
        subcount = inputs.Subcount;
        coverage = inputs.Coverage;
        rainfall = (OverallRainfall)inputs.RainfallPreset;
        temperature = (OverallTemperature)inputs.TemperaturePreset;
        riverDensity = inputs.RiverDensity;
        inputHash = inputs.InputHash;
        bakedAtTick = inputs.BakedAtTick;
        source = inputs.Source ?? "Generation";
        earthHeightmap = inputs.EarthHeightmap;
        tectonicHeightmap = inputs.TectonicHeightmap;
    }
}
