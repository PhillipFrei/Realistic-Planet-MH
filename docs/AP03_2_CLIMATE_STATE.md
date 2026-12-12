# AP 03.2 – ClimateData und WorldGenerationState (RimWorld-1.7-Portierung)

**Status:** Implementierte und öffentlich über .NET 10 separat testbare Datenkern-Portierung, noch **keine** 1.7-Laufzeit-/WorldComponent-/Harmony-Integration.

## Fixierte Primärquellen

- RP2-Original-Commit: [4c070862e59fb4fef1393c183a2d808ea08f1def](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def), 22.11.2026.
- [Original ClimateData.cs](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/WorldGen/Climate/ClimateData.cs) – 844 Zeilen, `WorldComponent` mit ClimatePack/Scribe-Speicherung, Gameplay-Feldern, 135 Arrayfeldern und Diagnosewerten.
- [Original WorldGenerationState.cs](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/WorldGen/WorldGenerationState.cs) – 214 Zeilen, validierter Layer-/Grid-/Noise-Kontext, Konfigurationen, ElevationData, drei Erzeugungsphasen und Initialisierung von ClimateData.
- [Lizenz- und Änderungshinweise](../third_party/RP2.Portable/NOTICE.md) – CC BY-NC-SA 4.0, Copyright (c) 2026 Kothliim.

## Umsetzung

### ClimateData

Pfad: `third_party/RP2.Portable/Climate/ClimateData.cs`.

- **Alle 135 Arrayfelder** mit ihren Originalnamen übernommen, inkl. Geografie, Temperatur, Wind-/Zirkulations-/Maritimfeldern, Niederschlag und Feuchtigkeit, Gebirgs-/Relief-Feldern, Entwässerung und optionaler Tier-2-Hydrologie. Das Quellfeld `HillinessClassification` wird als `int[]` statt RimWorld-`Hilliness[]` abgelegt; Werte werden erst vom späteren 1.7-Adapter interpretiert.
- `UnityEngine.Vector3` → `System.Numerics.Vector3`; Arrays werden bei Bedarf über einen noch zu bauenden Adapter an Unity übergeben.
- **Originalwerte der Feldinitialisierung** erhalten: `WaterBodyID=-1`, `RidgeNeighborSystemID=-1`, `UpwindNeighbor=-1`, Richtungs-/Basin-/System-IDs `-1`, Topologie-Flussakkumulation `1.0`, Tier-2-Flussakkumulation `0`; `BandThresholds` hat 6 statt `tileCount` Elemente.
- Tier-2-Arrays entstehen **nur** mit `includeTier2=true`. Nicht initialisierte Diagnose-/Coarse-Mesh-Felder bleiben null; `Cell*`-Arrays dürfen andere Größen als die vollständige Welt besitzen.
- `CopyDiagnosticsFrom` behält die Original-Semantik **flacher Referenzkopie**; neu ist ein Fail-Closed-Abgleich der Tileanzahl.
- `HasSavedWind` prüft die neun Original-Arrays; `TryDeriveAnnualWind` reproduziert die Originalgewichte 25 % Juni, 25 % Dezember, 50 % Äquinoktium inklusive Vector-Normierung und Windgeschwindigkeit.
- **Absichtliche zusätzliche Sicherheitsmaßnahmen:** Die komplette Belegung wird bei erneuter Initialisierung gelöscht, damit frühere Tier-2-/Diagnosedaten nicht aus einer anderen Welt übernommen werden. Längenprüfung über alle nicht-null-Tilearrays; readiness wird erst nach `MarkArraysReady` gesetzt. Diese Änderungen sind nicht identisch mit der Original-WorldComponent-Lebenszyklussemantik und müssen später gegen Save/Load geprüft werden.

### WorldGenerationState

Pfad: `third_party/RP2.Portable/WorldGenerationState.cs`.

- Original-Phasen-Enum: `Initializing`, `GeneratingTerrain`, `ComputingClimate`, `ApplyingData`, `Complete` mit identischer Reihenfolge.
- Die ursprünglichen Felder für Layer, Grid, ElevationNoise, ClimateData, ClimateConfig, HydroConfig, Feature-Toggles, ElevationData, SystemData sind erhalten.
- **Neue explizite Schnittstelle `IWorldGenerationReferences`:** Game-Adapter muss gültige Handles für Layer/Grid/Noise, Tileanzahl, Klima-/Hydrologie-/Feature-Einstellungen, Tier-2-Flag und den per-Welt-ClimateData-Container liefern.
- Der Konstruktor verweigert Null-/0-Tile-Zustände und initialisiert ClimateData. Er ruft weder `Find.World` noch `World.GetComponent` oder Harmony auf. Er baut **keine** Default-Konfigurationsobjekte aus RP2 nach (diese müssen mit den echten portierten Config-Klassen im Adapter bereitgestellt werden).
- `AdvanceToPhase` bleibt wie im RP2-Original ein Setzen der aktuellen Phase; echte Phasenreihenfolge ist später Aufgabe des Generators.

## Regressionsprüfungen

Testprogramm: `dotnet run --project tests/Rp2State -c Release` (GitHub Actions `checks.yml`). Der bestehende portable Astronomie-Test und die MH-0.1.0-Regelprüfungen bleiben aktiv. Prüfungen:

- alle Grund-/Terrain-/Hydrologiearrays, initiale Sentinelwerte, Tier1/Tier2, optional/lazy Felder;
- Längenfehler, Reset/Reinitialisierung, Bereitschaftsmarker und Kein-Überlauf zwischen zwei Welten;
- exakte 25/25/50-Windmittelung, Fallback bei fehlenden Winddaten, Validierung der neun Windarrays;
- Shallow-Diagnosekopie bei passender Tileanzahl und Fehler bei inkonsistenter Tileanzahl;
- Adapter-Vertrag, Nullwerte und Phasenwechsel für `WorldGenerationState`.

**Öffentliche CI:** kompilierter, isolierter `net10.0`-Code. **Nicht getestet:** der eigene RimWorld-Mod-Build mit diesen portierten Dateien, echter RimWorld-1.7-Laufzeit-/Save-/WorldGen-Test oder RP2-Ergebnisqualität.

## Noch ausstehende originale Abhängigkeiten

| Originalteil | Warum bewusst zurückgestellt | AP |
|---|---|---|
| `ClimateData : WorldComponent` | `Find.World`, `World.GetComponent<T>`, `World.components`, `FinalizeInit` erfordern echten 1.7-Adapter | AP03.3 |
| `ExposeData`, `ExposeGameplayPack`, `ExposeLegacyV1`, `ClimatePack`, `ClimateBakeRecord`, `Scribe` | Savegame-Formatversion 2 und Legacy-1-Migration dürfen nicht mit generischen .NET-Arrays verwechselt werden | AP09/AP12 |
| `DeriveGameplayFromTiles`, `RememberExactElevations`, `ApplyExactElevations` | Welt-Tiles, Höhen, Klima-Datenquelle, Unity-Koordinaten und bereits gerundete Werte | AP03.3/AP05 |
| `ClimateLatitudeDeg` | WorldSeed, ClimateGeometryHelpers sowie EarthGeography-Modus; braucht portierten Seed-Kontext | AP05 |
| `ClimateDiagnostics`, Klimarebuild und ClimateModelVersion | Deferred Diagnostics und Neuberechnung nach Laden | AP05/AP10/AP12 |
| `ClimateConfiguration`, `HydrologyConfiguration`, `FeatureConfiguration` | komplexe Originalkonfigurationen samt Default-/IExposable-Semantik | AP03.3/AP09 |
| Komplettgenerator `ClimateOrchestrator` und `WorldGenerationOrchestrator` | Komplexes Klima, Höhen- und Biomscoring; zusätzlicher 1.7-Harmony-Adapter nötig | AP05–08 |

## Sicherheit und Veröffentlichung

- Bestehender `Source/RealisticPlanetMH.csproj` und die Harmony-Patches auf Vanilla bleiben **unverändert**.
- `ClimateModeContract.Rp2BackendReleased = false` bleibt gesetzt. Kein RP2-Schalter wird freigeschaltet.
- Mod-Ordner `RealisticPlanetMH`, Paket-ID `mh.realisticplanetmh`; keine proprietären DLLs, Originalmod-Runtime-Binärdateien oder fremden MMF-Assets importiert.
- Der vollständige RP2-Port benötigt noch eine echte RimWorld-1.7-Adapter-/Savegame-Schicht; AP03.2 allein erzeugt keine neue installierbare Modversion.
