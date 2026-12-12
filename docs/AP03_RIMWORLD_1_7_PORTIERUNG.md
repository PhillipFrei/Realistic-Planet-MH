# AP 03 – RimWorld-1.7-API-Delta für die kontrollierte RP2-Portierung

**Quellen**
- [RP2 original, fixierter Commit 4c070862](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def)
- [MH 1.7-API-Signaturprüfung](AP01_API_VERIFIED.md) auf Basis der für das Projekt hochgeladenen DLLs
- [MH Minimalbasis](https://github.com/PhillipFrei/Realistic-Planet-MH/tree/archive/mh-0.1.0-minimal)
- [Erstes portiertes Subprojekt](AP03_ERSTE_RP2_PORTIERUNG.md)

## 1. Tatsächlich nachgewiesene Zielumgebung

Das Nutzerlog vom 12.12.2026 meldete `RimWorld 1.7.5028 rev893` auf macOS Arm64 und `Realistic Planet MH 0.1.0 initialized against 1.7.9833.26819`. Die geprüfte `Assembly-CSharp` trägt den Assemblierungsnamen/-versionswert `1.7.9833.26819`; `Harmony` ist 3.0.0.0 und `HarmonyMod` 3.0.4.0. Die unterschiedliche Spiel-/Assembly-Versionsnotation **nicht** als Code-API-Inkompatibilität ausgeben, aber nach Upgrade jeweils neu testen.

Original-RP2 verwendet `net48`, `Krafs.Rimworld.Ref 1.6.*`, `Lib.Harmony 2.4.*`, `Krafs.Publicizer`, und erzeugt `1.6/Assemblies/` (Quelle: `Source/RealisticPlanets2.csproj`). Das ist **nicht** der aktuelle MH-`net10.0`-Build. Alle öffentlichen RimWorld-1.7-Schnittstellen müssen neu gebunden und Harmony-3-Patches neu getestet werden.

## 2. Konkrete Kollisionsstellen (Quellcode abgeglichen)

| Zielmethode/System | RP2-Quelle | Bereits vorhandener MH-1.7-Code | Entscheidung |
|---|---|---|---|
| `WorldGenerator.GenerateWorld(float,string,...)` | `Patch_WorldGen_GenerationScope.cs` (Flag-Finalizer) | `Source/WorldPatches.cs: GenerateWorldPatch` setzt Coverage, Scope und räumt per Finalizer auf | **Ein** GenerationScope; keine doppelte globale `generatingWithRP`-Variable |
| `WorldGrid.RegisterPlanetLayer` – Settings- und Direct-Overload | `Patch_WorldGrid_RegisterPlanetLayer.cs` ersetzt `PlanetLayerSettings.subdivisions` und Direct-`subdivisions` | `RootRegistrationPatch`/`GridPatch` bereits gegen 1.7 an zwei Overloads gebunden | **MH-1.7-Gitterpatch behalten**; RP2-EarthScale-Kilometerwerte nur in eigenem RP2-Backendzustand nach Subdivision berechnen |
| `WorldGenStep_Terrain.GenerateFresh` | `Patch_WorldGenStep_Terrain.cs`, RP2 Prefix mit `WorldGenerationOrchestrator` und `return false` bei Erfolg | MH **patcht Vanilla-Terrain überhaupt nicht** | **Erst nach Prüfung der aktuellen 1.7-Methode** einen eigenen RP2-Modus-Prefix implementieren; Vanilla-Modus nie überspringen |
| `FactionGenerator.GenerateFactionsIntoWorldLayer` | `Patch_FactionGenerator_SettlementDensity.cs` mutiert `PlanetLayerDef.settlementsPer100kTiles` global im Prefix und restauriert im Finalizer | `SettlementPatch` ändert nur den ermittelten Density-Wert per Transpiler, nicht das `Def` | **MH-Strategie bevorzugt behalten**, keine zweite RP2-Dichteänderung, Borders of the Rim weiter explizit behandeln |
| `Page_CreateWorldParams.Reset` / StitchedPages | `Patch_Page_CreateWorldParams_Reset.cs` und RP2 eigene Seite | `CoverageDefaultPatch`, `CoverageNoticePatch`, `CoverageOptionsPatch` | Nach UI-Portierung **ein** Eigentümer der Coverage-/Reset-UI; keine doppelte Patchkette |
| `BiomeDef.Worker` | `Patch_BiomeDef_Worker.cs` ersetzt Vanilla- und Odyssey-Worker | MH lässt ursprüngliche BiomeWorker unverändert | Worker-Overrides nur im **RP2-Modus** aktivieren und korrekte Wiederherstellung/Persistenz prüfen |
| Temperatur/Jahreszeiten/Pflanzen | `Patches/Climate/*`, `Patches/Gameplay/PlantSeasonPatches.cs` | MH hat keine entsprechenden Patches | Port nach vollständiger Astronomie- und Savegame-Integration; keine globale Kurven-Mutation im Vanilla-Modus |
| MMF und `MapModeFramework.dll` | `Source/MMF/` + `Source/MapModeFramework_Shim/` | MH enthält kein MMF | Original-MIT-Attribution für nozomemu und RP2-CC-BY-NC-SA-Änderungen beilegen; eigene 1.7-Rendering-/Cache-Prüfung |

## 3. Offene API-Verifikation: nicht als bestätigt ausgeben

Die bisherige 1.7-API-Prüfung bestätigte `WorldGenerator.GenerateWorld`, zwei `WorldGrid.RegisterPlanetLayer`-Overloads, `FactionGenerator.GenerateFactionsIntoWorldLayer`, `Page_CreateWorldParams.DoWindowContents` und `PlanetLayer.ExposeData`. **Noch nicht explizit bestätigt** sind `WorldGenStep_Terrain.GenerateFresh` inklusive seiner aktuellen Parameter und private Noise-Felder, RP2s `WorldGenStep_Rivers`/`Lakes`-Zugriffspunkte, `BiomeDef.Worker`-Mutation, sämtliche Temperatur-/Pflanzenmethoden und MMF-Weltkarten-Rendering-API.

Erst die erneute Metadaten-/Harmony-3-/Buildprüfung mit echten 1.7-Assemblies darf für diese Hookstellen eine funktionsfähige Portierung behaupten.

## 4. Sichere Reihenfolge

1. **AP03.1**: Reine RP2-Astronomie unabhängig von Spielbibliotheken, separate Quellen, passende Lizenz und öffentliche .NET-10-Tests – im aktuellen Draft-PR implementiert.
2. **AP03.2**: `ClimateData` und `WorldGenerationState` ohne Harmony-Registrierung/World-UI stufenweise in eigene Bibliothek portieren; benötigte API-Aufrufe inventarisieren.
3. **AP05**: vollständige ClimateOrchestrator-/Geographie-/Hydrologie-Abhängigkeiten aufbauen; vor dem RP2-Terrain-Prefix eigenständigen Build/Backend-Durchlauf erfolgreich abschließen.
4. **AP06/AP07**: RP2-Biome und Hydrologie in denselben per-Welt-Backendmodus integrieren.
5. **AP08/AP09**: Jahreszeiten-Gameplay, UI, Presets und Serialisierung pro Welt.
6. **AP10/AP11**: MMF-/Drittmod-Integrationen erst nach Quellen- und Runtime-Tests aktivieren.
7. **AP12/AP13**: feste Seeds, Save/Load, Performance, Mac-Ingame-Test; dann installierbare ZIP.

**Status:** AP03.1 ist der erste separate Quellport. Die RP2-WorldGen-/Biome-/Hydrologie-Hooks sind **noch nicht portiert und nicht freigeschaltet**.
