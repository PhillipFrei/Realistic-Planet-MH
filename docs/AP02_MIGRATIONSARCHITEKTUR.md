# AP 02 – Architektur der schrittweisen RP2-Portierung

**Ziel:** Die vollständige Funktionsparität mit RP2 unter RimWorld 1.7 vorbereiten, ohne einen funktionslosen RP2-Generator freizuschalten oder die bereits laufende MH-Basis zu beschädigen.

## 1. Nachweis der Basissicherung

- Bestehendes MH 0.1.0: Commit `e62dd5f49aff89f30db2fb06c9563ae05d0e8959` auf `ap07-09/tests-release`.
- Archivbranch: [`archive/mh-0.1.0-minimal`](https://github.com/PhillipFrei/Realistic-Planet-MH/tree/archive/mh-0.1.0-minimal), identischer Ausgangs-Commit.
- Neuer Arbeitsbranch: `feature/ap01-ap02-full-rp2`, vom Basiskommmit abgeleitet.
- **`main` und Original-Mod-Ordner werden dabei nicht verändert.** Das Archiv ist ein Git-Branch, **kein** eigenständiges Binär-/ZIP-Backup. Die lokale installierte Version des Nutzers bleibt unberührt.
- Die verwendeten RimWorld- und Harmony-DLLs bleiben private Referenzen und werden nicht ins öffentliche Repository kopiert.

## 2. Eigentümerschaft von Weltgenerierung und Harmony-Patches

| Schnittstelle / Laufzeitbereich | MH 0.1.0 | Original-RP2 | Zielbild |
|---|---|---|---|
| `WorldGenerator.GenerateWorld` | `GenerateWorldPatch`: 100 % Abdeckung, Context, Result-Contract | Generierungs-Scope, eigene Parametrisierung | **Ein** Scope / eine kontrollierte Initialisierung |
| `WorldGrid.RegisterPlanetLayer` | `RootRegistrationPatch` + `GridPatch` | `Patch_WorldGrid_RegisterPlanetLayer` | **Ein** Patch-Besitzer, nur Root-Surface skalieren |
| `Page_CreateWorldParams` / StitchedPages | Minimaler Coverage-Transpiler und Titel | große RP2-Seite und Reset-/StitchedPage-Patches | UI-Dispatcher, keine zwei konkurrierenden Oberflächen |
| `WorldGenStep_Terrain.GenerateFresh` | **kein** MH-Patch (Vanilla läuft) | RP2-Terrain-Prefix (ersetzt Vanilla-Generator) | Prefix **nur** wenn aktiver Modus RP2 und Backend freigegeben |
| `BiomeDef.Worker` | nicht ersetzt | RP2 überschreibt Vanilla/teils Odyssey-Worker | Vanilla-Modus: Originalworker, RP2-Modus: gesonderter kontrollierter Scoring-Pfad; kein Worker-Zustandsleck |
| `WorldGenStep_Rivers` / `Lakes` | Vanilla | RP2-Hydrologie | Modusabhängige Aktivierung nach geprüften Klimadaten |
| `FactionGenerator.GenerateFactionsIntoWorldLayer` | `SettlementPatch` | RP2-Dichtepatch | **Ein** Skaler; Borders of the Rim darf nicht stillschweigend übersteuert werden |
| Temperatur/Jahreszeiten/Pflanzen | Vanilla | RP2 Temperature-/PlantSeason-Patches | Nur nach belegtem Savegame-/Modellvertrag |
| Weltlayer/MMF | nicht enthalten | `Source/MMF` + Shim `MapModeFramework.dll` | zunächst eigene isolierte Portierungsstufe; MMF-Anbieter und Lizenz separat klären |

**Wichtig:** Das Attribut `HarmonyPatch` kann vorhandene Patches schon beim Start registrieren. Die eigentliche Umschaltung muss im Patch-Lebenszyklus und an den richtigen Eintrittspunkten erfolgen, nicht bloß über eine Mod-Einstellung ohne Synchronisation. Zum Weltgenerierungsstart wird der **konkret gewählte Modus** pro Welt eingefroren.

## 3. Modusmodell – in AP 02 vorbereitet, nicht aktiviert

- `Source/ClimateModes/WorldClimateMode.cs` enthält `Vanilla` und `RealisticPlanets2`, Default `Vanilla`.
- `ClimateModeContract.Rp2BackendReleased = false` ist **absichtlich fest deaktiviert**.
- Die existierenden Mod-Einstellungen und Generator-Patches bleiben daher im Verhalten unverändert. Es gibt noch **keine RP2-Schaltfläche** und keine behauptete Funktionsparität.
- `tests/Rules` prüft per separatem Testprogramm die Nichtaktivierbarkeit des RP2-Backends und den sicheren Vanilla-Default.
- Die spätere Änderung des Release-Gates ist nur zulässig, wenn AP03–AP08 erfolgreich implementiert und geprüft wurden. Pro Welt gespeicherte Mode-IDs und Schema-Migration werden in AP09/AP12 implementiert.

### Geplante Backend- und Daten-Grenzen

1. **World settings / Auswahl:** gemeinsame Weltparameter, `WorldClimateMode`, Version der Parametrisierung; werden vor dem WorldGen-Scope fixiert.
2. **Vanilla backend:** benutzt Vanilla-WorldGen und Vanilla-BiomeWorker ohne Eingriff in RP2-Klimadaten. Gemeinsam nutzbare Optionen bleiben möglich.
3. **RP2 backend:** RP2-WorldGenerationOrchestrator sowie Climate-, Geography-, Hydrology- und Biome-Module, zuerst getrennt auf 1.7 portiert.
4. **Shared result adapter:** Map Mode/Tile-Info/Presets können Datenherkunft unterscheiden. Nicht berechnete RP2-Klimafelder werden als *not available* dargestellt, nicht erfunden.
5. **Compatibility layer:** DLC-/Mod-Hooks; RP2-Inkompatibilitäten und MMF-Savekompatibilität gesondert behandelt.

## 4. Staging- und Lizenzstrategie

**AP 02 importiert zunächst keine fremden RP2-Quelldateien.** Der gesamte Upstream wurde auf einen Commit fixiert und im [Dateiinventar](AP01_RP2_DATEIINVENTAR.md) nachvollziehbar erfasst. Dies ist eine bewusste Trennung, da eine ungeprüfte Übernahme aus einem `net48`-/`Rimworld.Ref 1.6.*`-Projekt in ein laufendes `net10.0`-/RimWorld-1.7-Projekt die Basiskompilierung gefährden würde.

Spätere getrennte Staging-Zone: `third_party/RP2/` nur für vollständig geklärte, lizenzkonform übernommene Source-/Assets und Metadaten. Das automatische Kompilieren aller RP2-Quelldateien in das bestehende `Source/RealisticPlanetMH.csproj` bleibt **verboten**, bis die Portierung explizit aktiviert wurde. `1.6/Assemblies/*.dll` sind **keine** 1.7-Buildinputs.

[RP2-Lizenz](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/LICENSE.md): **CC BY-NC-SA 4.0**, Copyright 2026 Kothliim. Der bestehende eigenständige MH-Code trägt MIT. Ein zusammengesetztes Release aus übernommenem RP2-Code muss Lizenzen und beide Herkunftsvermerke transparent erhalten. Das eingebaute Map Mode Framework ist ein **Fork**. Die ursprüngliche MIT-Lizenz mit Copyright 2024 nozomemu wurde inzwischen [direkt verifiziert](https://github.com/nozomemu/MapModeFramework/blob/7fcbf7bf9a6ebbe28fecfa0211bae2bab8bbe70d/LICENSE); die zusätzlichen RP2-Fork-Änderungen erfordern zusätzlich CC-BY-NC-SA-4.0-Hinweise. Einzelfallprüfung weiterer Assets/Beiträge bleibt nötig. Siehe [Lizenz- und Herkunftsdokumentation](AP02_LIZENZ_HERKUNFT.md).

## 5. Migration der bestehenden MH-Welt

- **Kein** unkontrolliertes Upgrade von MH-0.1.0-Spielständen zum RP2-Modus.
- Schon generierte Vanilla-Welten behalten ihre Tile- und Klimadaten.
- Neues Versionierungsfeld je Welt für `WorldClimateMode` erst mit explizitem Scribe-/Save/Load-Test einführen.
- Fehlende Moduskennung in älteren MH-0.1.0-Spielständen wird erst nach Rückwärtskompatibilitätstest als Vanilla interpretiert; keine globale Einstellung darf die gespeicherte Welt überschreiben.
- Bei belastbaren Fehlern **fail closed**: RP2-Modus zurückweisen statt still Vanilla zu aktivieren oder halbe RP2-Daten zu speichern.

## 6. Prüf- und Release-Gates

| Gate | Pflicht |
|---|---|
| AP02 Source | Keine RP2-Harmony-Patches aktiv, `Rp2BackendReleased=false`, bestehende 0.1.0-Weltgenerierung unverändert |
| AP02 Repository | Archivzweig, getrennte Migration, feste Upstream-Quelle, keine Binär-/Private-DLLs |
| AP02 Build | Portable Contract-Tests; privat kompilieren, wenn die verifizierten RimWorld-1.7-Referenzen in der Buildumgebung verfügbar sind |
| AP03 | Echte 1.7-/Harmony3-Signatur- und Portierungsanalyse |
| AP05/06 | Funktionierende RP2-Terrain- und Biome-Backends, Vanilla unverändert |
| AP07/08 | RP2-Hydrologie, Jahreszeiten, Gameplay-Hooks mit Savegame-Tests |
| AP09–11 | Ganze GUI, Presets, MMF und Drittmod-Integrationen |
| AP12/13 | Seeds, Performance, Save/Load, Mac-Test, fertig gepackte ZIP |

**Stand:** AP02-Sicherung und Code-Gating erstellt; vollständige RP2-Codeübernahme/Release-Lizenz, echte 1.7-Build-/Ingame-Tests sind **noch offen**.
