# AP 01 – Vollständiges RP2-Dateiinventar

**Original:** [Koth-87/RP2-Public](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def)  
**Fixierter Commit:** `4c070862e59fb4fef1393c183a2d808ea08f1def` vom 22.11.2026  
**Abruf:** GitHub-Git-Tree, `recursive=1`, nicht abgeschnitten (`truncated=false`).  
**Gesamt:** **363 Dateien**, davon **230 unter `Source/`**.  

**Achtung:** Vollständigkeit bezieht sich auf den tatsächlich geprüften öffentlichen Git-Tree dieses Commits. Sie beweist weder einen 1.7-Build noch, dass jedes RP2-Feature funktioniert oder fremder Code automatisch weiterlizenziert werden darf. Die Dateien werden hier **nur referenziert**, nicht in MH kopiert.

## Gruppenübersicht

| Verzeichnisgruppe | Dateien | Funktion |
|---|---:|---|
| `.gitattributes` | 1 | Untergruppe / Quelldatei |
| `.gitignore` | 1 | Untergruppe / Quelldatei |
| `1.6` | 13 | 1.6-Assembly/Defs/XML-Patches (nicht als 1.7-Binärdateien portieren) |
| `About` | 4 | Metadaten und Bildassets |
| `Languages` | 17 | Sprachdateien |
| `LICENSE.md` | 1 | Upstream-Lizenz |
| `loadFolders.xml` | 1 | Versionspfade |
| `Source/API/RealisticPlanetsAPI.cs` | 1 | Öffentliche API |
| `Source/Biomes/Compat` | 5 | Biomeworker, neue Biome, Mod-Biome |
| `Source/Biomes/Core` | 7 | Biomeworker, neue Biome, Mod-Biome |
| `Source/Biomes/Custom` | 6 | Biomeworker, neue Biome, Mod-Biome |
| `Source/Biomes/Odyssey` | 5 | Biomeworker, neue Biome, Mod-Biome |
| `Source/Biomes/Vanilla` | 12 | Biomeworker, neue Biome, Mod-Biome |
| `Source/Compatibility/AlphaBiomes_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/AtmosphereOverhaulCompat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/BiomeCompatWorkerRedirect.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/CelestialLightingCompat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/DLC_Biotech_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/DLC_Odyssey_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/DynamicAtmosphereCompat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/DynamicPlanetsCompat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/FactionChooseBiomes_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/FactionControl_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/FernyMods` | 2 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/GeologicalLandforms` | 3 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/GeologicalLandforms_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/ICompatibilityModule.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/MedievalOverhaul_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/ModCompatibilityRegistry.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/MVBOasis_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/MyLittlePlanet_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/PlanetaryLightingWeatherCompat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/PollutionTweaks_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/RealisticAxialTilt_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/VanillaFishingExpanded_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/VanillaLandmarksExpanded_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/VFEInsectoids_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Compatibility/WorldTechLevel_Compat.cs` | 1 | DLC- und Drittmod-Integrationen |
| `Source/Core/Configuration` | 9 | Einstellungen, Persistenz, Initialisierung |
| `Source/Core/Controller.cs` | 1 | Einstellungen, Persistenz, Initialisierung |
| `Source/Core/Planets_GameComponent.cs` | 1 | Einstellungen, Persistenz, Initialisierung |
| `Source/Core/Planets_Initializer.cs` | 1 | Einstellungen, Persistenz, Initialisierung |
| `Source/Core/PlanetsSettings.cs` | 1 | Einstellungen, Persistenz, Initialisierung |
| `Source/DebugTools/DebugActionBase.cs` | 1 | Entwicklerwerkzeuge und Klima-Exporte |
| `Source/DebugTools/Exports` | 5 | Entwicklerwerkzeuge und Klima-Exporte |
| `Source/DebugTools/ExportWriter.cs` | 1 | Entwicklerwerkzeuge und Klima-Exporte |
| `Source/DebugTools/Tools` | 2 | Entwicklerwerkzeuge und Klima-Exporte |
| `Source/MapModeFramework_Shim/MapModeFramework_Shim.csproj` | 1 | Binärkompatibilität für MMF-Nutzer |
| `Source/MapModeFramework_Shim/TypeForwarders.cs` | 1 | Binärkompatibilität für MMF-Nutzer |
| `Source/MMF/Cache` | 2 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/Core.cs` | 1 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/MapModeComponent.cs` | 1 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/MapModes` | 7 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/MapModeUI.cs` | 1 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/Materials.cs` | 1 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/ModCompatibility.cs` | 1 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/Patches_MMF_SaveCompat.cs` | 1 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/Patches.cs` | 1 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/Resources.cs` | 1 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/Settings.cs` | 1 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/TaskHandler.cs` | 1 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/TileUtilities.cs` | 1 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/MMF/WorldLayers` | 11 | Gebündeltes Map Mode Framework; eigene Lizenzprüfung nötig |
| `Source/Patches/Biomes` | 1 | Harmony für Klima, WorldGen, Spielregeln und UI |
| `Source/Patches/Climate` | 2 | Harmony für Klima, WorldGen, Spielregeln und UI |
| `Source/Patches/Gameplay` | 2 | Harmony für Klima, WorldGen, Spielregeln und UI |
| `Source/Patches/UI` | 4 | Harmony für Klima, WorldGen, Spielregeln und UI |
| `Source/Patches/WorldGen` | 9 | Harmony für Klima, WorldGen, Spielregeln und UI |
| `Source/Presets/Biomes` | 6 | Welt-, Fraktions- und Biomeprofile |
| `Source/Presets/Factions` | 2 | Welt-, Fraktions- und Biomeprofile |
| `Source/Presets/WorldGen` | 3 | Welt-, Fraktions- und Biomeprofile |
| `Source/RealisticPlanets2.csproj` | 1 | Upstream-Build-Konfiguration |
| `Source/UI/Dialogs` | 9 | Weltgenerierungsseite und erweiterte Dialoge |
| `Source/UI/Pages` | 1 | Weltgenerierungsseite und erweiterte Dialoge |
| `Source/Utilities/Logging` | 1 | Helfer, Serialisierung, RNG |
| `Source/Utilities/PresetFileNames.cs` | 1 | Helfer, Serialisierung, RNG |
| `Source/Utilities/Random` | 2 | Helfer, Serialisierung, RNG |
| `Source/Utilities/Serialization` | 2 | Helfer, Serialisierung, RNG |
| `Source/Utilities/Text` | 1 | Helfer, Serialisierung, RNG |
| `Source/Utilities/UI` | 1 | Helfer, Serialisierung, RNG |
| `Source/Utilities/WorldGen` | 2 | Helfer, Serialisierung, RNG |
| `Source/WorldGen/Astronomy` | 4 | Klima, Gelände, Hydrologie, Astronomie |
| `Source/WorldGen/Climate` | 24 | Klima, Gelände, Hydrologie, Astronomie |
| `Source/WorldGen/Constants` | 1 | Klima, Gelände, Hydrologie, Astronomie |
| `Source/WorldGen/Geography` | 3 | Klima, Gelände, Hydrologie, Astronomie |
| `Source/WorldGen/Hydrology` | 14 | Klima, Gelände, Hydrologie, Astronomie |
| `Source/WorldGen/RiverDefOf.cs` | 1 | Klima, Gelände, Hydrologie, Astronomie |
| `Source/WorldGen/Solvers` | 1 | Klima, Gelände, Hydrologie, Astronomie |
| `Source/WorldGen/TerrainAnalysis` | 11 | Klima, Gelände, Hydrologie, Astronomie |
| `Source/WorldGen/WorldGenerationOrchestrator.cs` | 1 | Klima, Gelände, Hydrologie, Astronomie |
| `Source/WorldGen/WorldGenerationState.cs` | 1 | Klima, Gelände, Hydrologie, Astronomie |
| `Textures` | 95 | Biom-/Kartenmodus-/UI-Assets |

## Exakte Dateipfade des Referenzcommits

### .gitattributes (1)

- `.gitattributes`

### .gitignore (1)

- `.gitignore`

### 1.6 (13)

- `1.6/Assemblies/MapModeFramework.dll`
- `1.6/Assemblies/RealisticPlanets2.dll`
- `1.6/Defs/BiomeDefs/RP_ColdDesert.xml`
- `1.6/Defs/BiomeDefs/RP_Oasis.xml`
- `1.6/Defs/BiomeDefs/RP_Permafrost.xml`
- `1.6/Defs/BiomeDefs/RP_Prairie.xml`
- `1.6/Defs/BiomeDefs/RP_Savanna.xml`
- `1.6/Defs/BiomeDefs/RP_Steppe.xml`
- `1.6/Defs/MapModeDefs/MapModeDefs.xml`
- `1.6/Defs/Things_Plants.xml`
- `1.6/Patches/MMF/PlanetLayerPatches.xml`
- `1.6/Patches/ReGrowth2_BiomesKit.xml`
- `1.6/Patches/WMBP_BiomesKit.xml`

### About (4)

- `About/About.xml`
- `About/ModIcon.png`
- `About/Preview.png`
- `About/PublishedFileId.txt`

### Languages (17)

- `Languages/ChineseSimplified/DefInjected/BiomeDef/Biomes.xml`
- `Languages/ChineseSimplified/DefInjected/MapModeFramework.MapModeDef/MapModeDefs.xml`
- `Languages/ChineseSimplified/DefInjected/ThingDef/Things_Plants.xml`
- `Languages/ChineseSimplified/Keyed/LanguageData.xml`
- `Languages/ChineseTraditional/DefInjected/BiomeDef/Biomes.xml`
- `Languages/ChineseTraditional/DefInjected/MapModeFramework.MapModeDef/MapModeDefs.xml`
- `Languages/ChineseTraditional/DefInjected/ThingDef/Things_Plants.xml`
- `Languages/ChineseTraditional/Keyed/LanguageData.xml`
- `Languages/English/Keyed/LanguageData.xml`
- `Languages/Russian/DefInjected/BiomeDef/Biomes.xml`
- `Languages/Russian/DefInjected/MapModeFramework.MapModeDef/MapModeDefs.xml`
- `Languages/Russian/DefInjected/ThingDef/Things_Plants.xml`
- `Languages/Russian/Keyed/LanguageData.xml`
- `Languages/Spanish/DefInjected/BiomeDef/Biomes.xml`
- `Languages/Spanish/DefInjected/MapModeFramework.MapModeDef/MapModeDefs.xml`
- `Languages/Spanish/DefInjected/ThingDef/Things_Plants.xml`
- `Languages/Spanish/Keyed/LanguageData.xml`

### LICENSE.md (1)

- `LICENSE.md`

### loadFolders.xml (1)

- `loadFolders.xml`

### Source/API/RealisticPlanetsAPI.cs (1)

- `Source/API/RealisticPlanetsAPI.cs`

### Source/Biomes/Compat (5)

- `Source/Biomes/Compat/MedievalOverhaul_DarkForest.cs`
- `Source/Biomes/Compat/MoreVanillaBiomes_DesertOasis.cs`
- `Source/Biomes/Compat/MoreVanillaBiomes_IceFloes.cs`
- `Source/Biomes/Compat/MoreVanillaBiomes_Marsh.cs`
- `Source/Biomes/Compat/MoreVanillaBiomes_Sandbar.cs`

### Source/Biomes/Core (7)

- `Source/Biomes/Core/BiomeConditionRegistry.cs`
- `Source/Biomes/Core/BiomeContentHelper.cs`
- `Source/Biomes/Core/BiomeSelector.cs`
- `Source/Biomes/Core/BiomeWorkerBase.cs`
- `Source/Biomes/Core/BiomeWorkerManager.cs`
- `Source/Biomes/Core/ForeignPeaks.cs`
- `Source/Biomes/Core/GenericRP2Worker.cs`

### Source/Biomes/Custom (6)

- `Source/Biomes/Custom/ColdDesert.cs`
- `Source/Biomes/Custom/Oasis.cs`
- `Source/Biomes/Custom/Permafrost.cs`
- `Source/Biomes/Custom/Prairie.cs`
- `Source/Biomes/Custom/Savanna.cs`
- `Source/Biomes/Custom/Steppe.cs`

### Source/Biomes/Odyssey (5)

- `Source/Biomes/Odyssey/GlacialPlain.cs`
- `Source/Biomes/Odyssey/Glowforest.cs`
- `Source/Biomes/Odyssey/Grasslands.cs`
- `Source/Biomes/Odyssey/LavaField.cs`
- `Source/Biomes/Odyssey/Scarlands.cs`

### Source/Biomes/Vanilla (12)

- `Source/Biomes/Vanilla/AridShrubland.cs`
- `Source/Biomes/Vanilla/BorealForest.cs`
- `Source/Biomes/Vanilla/ColdBog.cs`
- `Source/Biomes/Vanilla/Desert.cs`
- `Source/Biomes/Vanilla/ExtremeDesert.cs`
- `Source/Biomes/Vanilla/IceSheet.cs`
- `Source/Biomes/Vanilla/SeaIce.cs`
- `Source/Biomes/Vanilla/TemperateForest.cs`
- `Source/Biomes/Vanilla/TemperateSwamp.cs`
- `Source/Biomes/Vanilla/TropicalRainforest.cs`
- `Source/Biomes/Vanilla/TropicalSwamp.cs`
- `Source/Biomes/Vanilla/Tundra.cs`

### Source/Compatibility/AlphaBiomes_Compat.cs (1)

- `Source/Compatibility/AlphaBiomes_Compat.cs`

### Source/Compatibility/AtmosphereOverhaulCompat.cs (1)

- `Source/Compatibility/AtmosphereOverhaulCompat.cs`

### Source/Compatibility/BiomeCompatWorkerRedirect.cs (1)

- `Source/Compatibility/BiomeCompatWorkerRedirect.cs`

### Source/Compatibility/CelestialLightingCompat.cs (1)

- `Source/Compatibility/CelestialLightingCompat.cs`

### Source/Compatibility/DLC_Biotech_Compat.cs (1)

- `Source/Compatibility/DLC_Biotech_Compat.cs`

### Source/Compatibility/DLC_Odyssey_Compat.cs (1)

- `Source/Compatibility/DLC_Odyssey_Compat.cs`

### Source/Compatibility/DynamicAtmosphereCompat.cs (1)

- `Source/Compatibility/DynamicAtmosphereCompat.cs`

### Source/Compatibility/DynamicPlanetsCompat.cs (1)

- `Source/Compatibility/DynamicPlanetsCompat.cs`

### Source/Compatibility/FactionChooseBiomes_Compat.cs (1)

- `Source/Compatibility/FactionChooseBiomes_Compat.cs`

### Source/Compatibility/FactionControl_Compat.cs (1)

- `Source/Compatibility/FactionControl_Compat.cs`

### Source/Compatibility/FernyMods (2)

- `Source/Compatibility/FernyMods/Worldbuilder_Compat.cs`
- `Source/Compatibility/FernyMods/Worldbuilder_PresetData.cs`

### Source/Compatibility/GeologicalLandforms (3)

- `Source/Compatibility/GeologicalLandforms/NoiseAdapters.cs`
- `Source/Compatibility/GeologicalLandforms/Patch_GL_BiomeTransitions.cs`
- `Source/Compatibility/GeologicalLandforms/Patch_GL_Performance.cs`

### Source/Compatibility/GeologicalLandforms_Compat.cs (1)

- `Source/Compatibility/GeologicalLandforms_Compat.cs`

### Source/Compatibility/ICompatibilityModule.cs (1)

- `Source/Compatibility/ICompatibilityModule.cs`

### Source/Compatibility/MedievalOverhaul_Compat.cs (1)

- `Source/Compatibility/MedievalOverhaul_Compat.cs`

### Source/Compatibility/ModCompatibilityRegistry.cs (1)

- `Source/Compatibility/ModCompatibilityRegistry.cs`

### Source/Compatibility/MVBOasis_Compat.cs (1)

- `Source/Compatibility/MVBOasis_Compat.cs`

### Source/Compatibility/MyLittlePlanet_Compat.cs (1)

- `Source/Compatibility/MyLittlePlanet_Compat.cs`

### Source/Compatibility/PlanetaryLightingWeatherCompat.cs (1)

- `Source/Compatibility/PlanetaryLightingWeatherCompat.cs`

### Source/Compatibility/PollutionTweaks_Compat.cs (1)

- `Source/Compatibility/PollutionTweaks_Compat.cs`

### Source/Compatibility/RealisticAxialTilt_Compat.cs (1)

- `Source/Compatibility/RealisticAxialTilt_Compat.cs`

### Source/Compatibility/VanillaFishingExpanded_Compat.cs (1)

- `Source/Compatibility/VanillaFishingExpanded_Compat.cs`

### Source/Compatibility/VanillaLandmarksExpanded_Compat.cs (1)

- `Source/Compatibility/VanillaLandmarksExpanded_Compat.cs`

### Source/Compatibility/VFEInsectoids_Compat.cs (1)

- `Source/Compatibility/VFEInsectoids_Compat.cs`

### Source/Compatibility/WorldTechLevel_Compat.cs (1)

- `Source/Compatibility/WorldTechLevel_Compat.cs`

### Source/Core/Configuration (9)

- `Source/Core/Configuration/BiomeConfiguration.cs`
- `Source/Core/Configuration/BiomeMetadata.cs`
- `Source/Core/Configuration/ClimateConfiguration.cs`
- `Source/Core/Configuration/ConfigValue.cs`
- `Source/Core/Configuration/FeatureConfiguration.cs`
- `Source/Core/Configuration/HydrologyConfiguration.cs`
- `Source/Core/Configuration/IntegrationConfiguration.cs`
- `Source/Core/Configuration/MMFConfiguration.cs`
- `Source/Core/Configuration/ProfileManagerConfiguration.cs`

### Source/Core/Controller.cs (1)

- `Source/Core/Controller.cs`

### Source/Core/Planets_GameComponent.cs (1)

- `Source/Core/Planets_GameComponent.cs`

### Source/Core/Planets_Initializer.cs (1)

- `Source/Core/Planets_Initializer.cs`

### Source/Core/PlanetsSettings.cs (1)

- `Source/Core/PlanetsSettings.cs`

### Source/DebugTools/DebugActionBase.cs (1)

- `Source/DebugTools/DebugActionBase.cs`

### Source/DebugTools/Exports (5)

- `Source/DebugTools/Exports/BiomeSelectionExport.cs`
- `Source/DebugTools/Exports/CirculationInputsExport.cs`
- `Source/DebugTools/Exports/DrainageSummaryExport.cs`
- `Source/DebugTools/Exports/MoistureVsDistanceExport.cs`
- `Source/DebugTools/Exports/RawDataExports.cs`

### Source/DebugTools/ExportWriter.cs (1)

- `Source/DebugTools/ExportWriter.cs`

### Source/DebugTools/Tools (2)

- `Source/DebugTools/Tools/BakeRoundTripCheck.cs`
- `Source/DebugTools/Tools/TileInspector.cs`

### Source/MapModeFramework_Shim/MapModeFramework_Shim.csproj (1)

- `Source/MapModeFramework_Shim/MapModeFramework_Shim.csproj`

### Source/MapModeFramework_Shim/TypeForwarders.cs (1)

- `Source/MapModeFramework_Shim/TypeForwarders.cs`

### Source/MMF/Cache (2)

- `Source/MMF/Cache/EdgesCache.cs`
- `Source/MMF/Cache/RegionCache.cs`

### Source/MMF/Core.cs (1)

- `Source/MMF/Core.cs`

### Source/MMF/MapModeComponent.cs (1)

- `Source/MMF/MapModeComponent.cs`

### Source/MMF/MapModes (7)

- `Source/MMF/MapModes/MapMode_Dropdown.cs`
- `Source/MMF/MapModes/MapMode_GrowingPeriod.cs`
- `Source/MMF/MapModes/MapMode_Terrain.cs`
- `Source/MMF/MapModes/MapMode.cs`
- `Source/MMF/MapModes/Regions/MapMode_Features.cs`
- `Source/MMF/MapModes/Regions/MapMode_Region.cs`
- `Source/MMF/MapModes/Regions/Region.cs`

### Source/MMF/MapModeUI.cs (1)

- `Source/MMF/MapModeUI.cs`

### Source/MMF/Materials.cs (1)

- `Source/MMF/Materials.cs`

### Source/MMF/ModCompatibility.cs (1)

- `Source/MMF/ModCompatibility.cs`

### Source/MMF/Patches_MMF_SaveCompat.cs (1)

- `Source/MMF/Patches_MMF_SaveCompat.cs`

### Source/MMF/Patches.cs (1)

- `Source/MMF/Patches.cs`

### Source/MMF/Resources.cs (1)

- `Source/MMF/Resources.cs`

### Source/MMF/Settings.cs (1)

- `Source/MMF/Settings.cs`

### Source/MMF/TaskHandler.cs (1)

- `Source/MMF/TaskHandler.cs`

### Source/MMF/TileUtilities.cs (1)

- `Source/MMF/TileUtilities.cs`

### Source/MMF/WorldLayers (11)

- `Source/MMF/WorldLayers/WorldLayer_MapMode.cs`
- `Source/MMF/WorldLayers/WorldLayer_MonsoonWind.cs`
- `Source/MMF/WorldLayers/WorldLayer_OrographicUplift.cs`
- `Source/MMF/WorldLayers/WorldLayer_RainShadow.cs`
- `Source/MMF/WorldLayers/WorldLayer_Region.cs`
- `Source/MMF/WorldLayers/WorldLayer_RidgeNormal.cs`
- `Source/MMF/WorldLayers/WorldLayer_Ridges.cs`
- `Source/MMF/WorldLayers/WorldLayer_Selection.cs`
- `Source/MMF/WorldLayers/WorldLayer_Terrain.cs`
- `Source/MMF/WorldLayers/WorldLayer_WindDirection.cs`
- `Source/MMF/WorldLayers/WorldRegenHandler.cs`

### Source/Patches/Biomes (1)

- `Source/Patches/Biomes/Patch_BiomeDef_Worker.cs`

### Source/Patches/Climate (2)

- `Source/Patches/Climate/DiurnalSwing.cs`
- `Source/Patches/Climate/TemperaturePatches.cs`

### Source/Patches/Gameplay (2)

- `Source/Patches/Gameplay/PlantSeasonPatches.cs`
- `Source/Patches/Gameplay/SaveGameLoadPatch.cs`

### Source/Patches/UI (4)

- `Source/Patches/UI/Patch_Page_CreateWorldParams_Reset.cs`
- `Source/Patches/UI/Patch_PageUtility_StitchedPages.cs`
- `Source/Patches/UI/PlanetInfoPanelPatch.cs`
- `Source/Patches/UI/TileInfoPanelPatch.cs`

### Source/Patches/WorldGen (9)

- `Source/Patches/WorldGen/Patch_FactionGenerator_SettlementDensity.cs`
- `Source/Patches/WorldGen/Patch_FeatureWorker_MountainRange.cs`
- `Source/Patches/WorldGen/Patch_WorldGen_Densities.cs`
- `Source/Patches/WorldGen/Patch_WorldGen_GenerationScope.cs`
- `Source/Patches/WorldGen/Patch_WorldGenStep_Lakes.cs`
- `Source/Patches/WorldGen/Patch_WorldGenStep_Mutators.cs`
- `Source/Patches/WorldGen/Patch_WorldGenStep_Rivers.cs`
- `Source/Patches/WorldGen/Patch_WorldGenStep_Terrain.cs`
- `Source/Patches/WorldGen/Patch_WorldGrid_RegisterPlanetLayer.cs`

### Source/Presets/Biomes (6)

- `Source/Presets/Biomes/BiomePreset.cs`
- `Source/Presets/Biomes/BiomePresetManager.cs`
- `Source/Presets/Biomes/BiomeProfile.cs`
- `Source/Presets/Biomes/BiomeProfileManager.cs`
- `Source/Presets/Biomes/PerBiomePreset.cs`
- `Source/Presets/Biomes/PerBiomePresetManager.cs`

### Source/Presets/Factions (2)

- `Source/Presets/Factions/FactionPresetManager.cs`
- `Source/Presets/Factions/FactionSetupPreset.cs`

### Source/Presets/WorldGen (3)

- `Source/Presets/WorldGen/WorldGenPreset.cs`
- `Source/Presets/WorldGen/WorldGenPresetManager.cs`
- `Source/Presets/WorldGen/WorldPreset.cs`

### Source/RealisticPlanets2.csproj (1)

- `Source/RealisticPlanets2.csproj`

### Source/UI/Dialogs (9)

- `Source/UI/Dialogs/Dialog_AdvancedBiomes.cs`
- `Source/UI/Dialogs/Dialog_AdvancedClimate.cs`
- `Source/UI/Dialogs/Dialog_BiomeEditor.cs`
- `Source/UI/Dialogs/Dialog_BiomeEditor.DefTab.cs`
- `Source/UI/Dialogs/Dialog_BiomeEditor.WorkerTab.cs`
- `Source/UI/Dialogs/Dialog_RenamePreset.cs`
- `Source/UI/Dialogs/Dialog_SaveWorldGenPreset.cs`
- `Source/UI/Dialogs/IntegerInputDialog.cs`
- `Source/UI/Dialogs/SaveFactionPresetDialog.cs`

### Source/UI/Pages (1)

- `Source/UI/Pages/Page_CreateWorldParamsRP.cs`

### Source/Utilities/Logging (1)

- `Source/Utilities/Logging/RPLog.cs`

### Source/Utilities/PresetFileNames.cs (1)

- `Source/Utilities/PresetFileNames.cs`

### Source/Utilities/Random (2)

- `Source/Utilities/Random/DeterministicRng.cs`
- `Source/Utilities/Random/PlacementNoiseHelper.cs`

### Source/Utilities/Serialization (2)

- `Source/Utilities/Serialization/BinaryDataExposeUtility.cs`
- `Source/Utilities/Serialization/XmlPresetStore.cs`

### Source/Utilities/Text (1)

- `Source/Utilities/Text/WorldInfoStrings.cs`

### Source/Utilities/UI (1)

- `Source/Utilities/UI/RandomWorldParameters.cs`

### Source/Utilities/WorldGen (2)

- `Source/Utilities/WorldGen/ClimateGeometryHelpers.cs`
- `Source/Utilities/WorldGen/SpatialTileIndex.cs`

### Source/WorldGen/Astronomy (4)

- `Source/WorldGen/Astronomy/AxialAnnualInsolation.cs`
- `Source/WorldGen/Astronomy/AxialTilt.cs`
- `Source/WorldGen/Astronomy/AxialTiltCurves.cs`
- `Source/WorldGen/Astronomy/SolarGeometry.cs`

### Source/WorldGen/Climate (24)

- `Source/WorldGen/Climate/BakeQuantizer.cs`
- `Source/WorldGen/Climate/Circulation/CirculationLayer.cs`
- `Source/WorldGen/Climate/Climate.cs`
- `Source/WorldGen/Climate/ClimateBakeRecord.cs`
- `Source/WorldGen/Climate/ClimateData.cs`
- `Source/WorldGen/Climate/ClimateDiagnostics.cs`
- `Source/WorldGen/Climate/ClimateModelVersion.cs`
- `Source/WorldGen/Climate/ClimateOrchestrator.cs`
- `Source/WorldGen/Climate/ClimatePack.cs`
- `Source/WorldGen/Climate/ClimateReferenceData.cs`
- `Source/WorldGen/Climate/ClimateSample.cs`
- `Source/WorldGen/Climate/ClimateUtility.cs`
- `Source/WorldGen/Climate/DailyRange.cs`
- `Source/WorldGen/Climate/IClimateLayer.cs`
- `Source/WorldGen/Climate/Layers/GeographyLayer.cs`
- `Source/WorldGen/Climate/Layers/HydrologyLayer.cs`
- `Source/WorldGen/Climate/Layers/MaritimeLayer.cs`
- `Source/WorldGen/Climate/Layers/SeasonalityLayer.cs`
- `Source/WorldGen/Climate/Layers/TemperatureLayer.cs`
- `Source/WorldGen/Climate/Mesh/CoarseMesh.cs`
- `Source/WorldGen/Climate/Moisture/MoistureBudgetLayer.cs`
- `Source/WorldGen/Climate/Moisture/MoistureMath.cs`
- `Source/WorldGen/Climate/Moisture/PotentialEvaporation.cs`
- `Source/WorldGen/Climate/Moisture/UpperMoistureLayer.cs`

### Source/WorldGen/Constants (1)

- `Source/WorldGen/Constants/EarthScaleConstants.cs`

### Source/WorldGen/Geography (3)

- `Source/WorldGen/Geography/EarthHeightmap.cs`
- `Source/WorldGen/Geography/SeaLevel.cs`
- `Source/WorldGen/Geography/WaterBodies.cs`

### Source/WorldGen/Hydrology (14)

- `Source/WorldGen/Hydrology/Core/HydrologySimulator.cs`
- `Source/WorldGen/Hydrology/Core/IHydrologyEngine.cs`
- `Source/WorldGen/Hydrology/Logic/ChunkMerger.cs`
- `Source/WorldGen/Hydrology/Logic/FlowAccumulator.cs`
- `Source/WorldGen/Hydrology/Logic/SimpleMinHeap.cs`
- `Source/WorldGen/Hydrology/Logic/SpillAnalyzer.cs`
- `Source/WorldGen/Hydrology/Models/ClimateEvaporationInput.cs`
- `Source/WorldGen/Hydrology/Models/ClimateFlowInput.cs`
- `Source/WorldGen/Hydrology/Models/IEvaporationInput.cs`
- `Source/WorldGen/Hydrology/Models/IFlowInput.cs`
- `Source/WorldGen/Hydrology/Models/SpillChunk.cs`
- `Source/WorldGen/Hydrology/Models/SpillInput.cs`
- `Source/WorldGen/Hydrology/Models/TopologyEvaporationInput.cs`
- `Source/WorldGen/Hydrology/Models/UniformFlowInput.cs`

### Source/WorldGen/RiverDefOf.cs (1)

- `Source/WorldGen/RiverDefOf.cs`

### Source/WorldGen/Solvers (1)

- `Source/WorldGen/Solvers/SteadyTransportSolver.cs`

### Source/WorldGen/TerrainAnalysis (11)

- `Source/WorldGen/TerrainAnalysis/BasinAggregator.cs`
- `Source/WorldGen/TerrainAnalysis/ElevationSmoother.cs`
- `Source/WorldGen/TerrainAnalysis/ElevationStratifier.cs`
- `Source/WorldGen/TerrainAnalysis/FillAndSpillSimulator.cs`
- `Source/WorldGen/TerrainAnalysis/HillinessAnalyzer.cs`
- `Source/WorldGen/TerrainAnalysis/ProminenceAnalyzer.cs`
- `Source/WorldGen/TerrainAnalysis/RidgeOrientationCalculator.cs`
- `Source/WorldGen/TerrainAnalysis/TerrainAnalysisBase.cs`
- `Source/WorldGen/TerrainAnalysis/TerrainAnalysisOrchestrator.cs`
- `Source/WorldGen/TerrainAnalysis/TerrainValidator.cs`
- `Source/WorldGen/TerrainAnalysis/WatershedRidgeDetector.cs`

### Source/WorldGen/WorldGenerationOrchestrator.cs (1)

- `Source/WorldGen/WorldGenerationOrchestrator.cs`

### Source/WorldGen/WorldGenerationState.cs (1)

- `Source/WorldGen/WorldGenerationState.cs`

### Textures (95)

- `Textures/ColdDesert.png`
- `Textures/Oasis.png`
- `Textures/Permafrost.png`
- `Textures/Prairie.png`
- `Textures/Savanna.png`
- `Textures/Steppe.png`
- `Textures/TreeAcacia/TreeAcaciaA.png`
- `Textures/TreeAcacia/TreeAcaciaB.png`
- `Textures/UI/Dropdown.png`
- `Textures/UI/DropdownExpanded.png`
- `Textures/UI/MapModes/AnimalCommonality.png`
- `Textures/UI/MapModes/Biome.png`
- `Textures/UI/MapModes/Default.png`
- `Textures/UI/MapModes/Elevation.png`
- `Textures/UI/MapModes/Features.png`
- `Textures/UI/MapModes/GrowingPeriod.png`
- `Textures/UI/MapModes/PlantCommonality.png`
- `Textures/UI/MapModes/Rainfall.png`
- `Textures/UI/MapModes/RockTypes.png`
- `Textures/UI/MapModes/Snowfall.png`
- `Textures/UI/MapModes/Temperature.png`
- `Textures/UI/SwitchLeft.png`
- `Textures/UI/SwitchRight.png`
- `Textures/WorldMaterials/BiomesKit/Grasslands/Hills/Impassable_Snowy.png`
- `Textures/WorldMaterials/BiomesKit/Grasslands/Hills/Impassable_VerySnowy.png`
- `Textures/WorldMaterials/BiomesKit/Grasslands/Hills/Mountains_Snowy.png`
- `Textures/WorldMaterials/BiomesKit/Grasslands/Hills/Mountains_VerySnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Forest/Forest_Dense.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Forest/Forest_Sparse.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Forest/Forest.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Hills/Impassable_SemiSnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Hills/Impassable_Snowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Hills/Impassable_VerySnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Hills/Impassable.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Hills/LargeHills.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Hills/Mountains_SemiSnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Hills/Mountains_Snowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Hills/Mountains_VerySnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Hills/Mountains.png`
- `Textures/WorldMaterials/BiomesKit/RP_ColdDesert/Hills/SmallHills.png`
- `Textures/WorldMaterials/BiomesKit/RP_Oasis/Forest/Forest_Dense.png`
- `Textures/WorldMaterials/BiomesKit/RP_Oasis/Forest/Forest_Sparse.png`
- `Textures/WorldMaterials/BiomesKit/RP_Oasis/Forest/Forest.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Forest/Forest_Dense.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Forest/Forest_Sparse.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Forest/Forest.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Hills/Impassable_SemiSnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Hills/Impassable_Snowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Hills/Impassable_VerySnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Hills/Impassable.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Hills/LargeHills.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Hills/Mountains_SemiSnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Hills/Mountains_Snowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Hills/Mountains_VerySnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Hills/Mountains.png`
- `Textures/WorldMaterials/BiomesKit/RP_Permafrost/Hills/SmallHills.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Forest/Forest_Dense.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Forest/Forest_Sparse.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Forest/Forest.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Hills/Impassable_SemiSnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Hills/Impassable_Snowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Hills/Impassable_VerySnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Hills/Impassable.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Hills/LargeHills.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Hills/Mountains_SemiSnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Hills/Mountains_Snowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Hills/Mountains_VerySnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Hills/Mountains.png`
- `Textures/WorldMaterials/BiomesKit/RP_Prairie/Hills/SmallHills.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Forest/Forest_Dense.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Forest/Forest_Sparse.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Forest/Forest.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Hills/Impassable_SemiSnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Hills/Impassable_Snowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Hills/Impassable_VerySnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Hills/Impassable.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Hills/LargeHills.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Hills/Mountains_SemiSnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Hills/Mountains_Snowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Hills/Mountains_VerySnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Hills/Mountains.png`
- `Textures/WorldMaterials/BiomesKit/RP_Savanna/Hills/SmallHills.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Forest/Forest_Dense.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Forest/Forest_Sparse.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Forest/Forest.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Hills/Impassable_SemiSnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Hills/Impassable_Snowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Hills/Impassable_VerySnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Hills/Impassable.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Hills/LargeHills.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Hills/Mountains_SemiSnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Hills/Mountains_Snowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Hills/Mountains_VerySnowy.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Hills/Mountains.png`
- `Textures/WorldMaterials/BiomesKit/RP_Steppe/Hills/SmallHills.png`


## Abgleich MH 0.1.0

Aktuelle MH-0.1.0-Quellen: `Source/PlanetMod.cs`, `Source/WorldPatches.cs`, `Source/SettlementPatch.cs`, `Source/PlanetRules.cs`, `Source/GenerationContext.cs`. Diese implementieren lediglich Planetengröße, vollständige Abdeckung, minimale Einstellungen und optionale Siedlungsskalierung. Für die Funktions- und Moduszuordnung siehe `AP01_RP2_FUNKTIONSMATRIX.md`.

## Lizenz-/Veröffentlichungsgrenze

- RP2: `LICENSE.md` ist **CC BY-NC-SA 4.0**. Herkunftsnachweis/Änderungskennzeichnung vor Aufnahme einzelner Dateien.
- MMF-Quellen sind Teil eines vom RP2-Autor selbst als Fork bezeichneten Frameworks; die Rechte an den ursprünglichen MMF-Anteilen müssen gesondert nachvollzogen und die Original-Autoren in der Attribution berücksichtigt werden.
- `1.6/Assemblies` und weitere DLLs werden **nicht** übernommen. 1.7-Quellportierung und private Referenzassemblies sind eigenständige Schritte.
