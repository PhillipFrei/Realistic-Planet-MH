# AP 03.5 – Vollständige RP2-Konfigurationen und gesperrte Scribe-Bridge

**Stand:** 12.12.2026 · gestapelter Entwicklungsbranch `ap03-5/config-scribe-bridge`.

## Primärquellen (unveränderter Original-Commit)

Upstream: [Koth-87/RP2-Public @ 4c070862](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def).

- [`Source/Core/Configuration/ConfigValue.cs`](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/Core/Configuration/ConfigValue.cs)
- [`ClimateConfiguration.cs`](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/Core/Configuration/ClimateConfiguration.cs)
- [`HydrologyConfiguration.cs`](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/Core/Configuration/HydrologyConfiguration.cs)
- [`ClimateBakeRecord.cs`](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/WorldGen/Climate/ClimateBakeRecord.cs)
- [`ClimateData.ExposeData` und `ExposeGameplayPack`](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/WorldGen/Climate/ClimateData.cs)

Lizenzen: der importierte Originalquellcode ist **CC BY-NC-SA 4.0**, Copyright 2026 Kothliim. Herkunft und Anpassungen sind pro Datei markiert. Bestehende eigenständige MH-Dateien bleiben MIT; keine Änderungen an lokalen Originaldateien.

## 1. Vollständige Parameter und echtes ConfigValue<T>

Der neue Quellpfad `staging/Rp2Bridge/Configuration/` enthält:

| Modul | Originalbestand | Portierungsänderung |
|---|---|---|
| `ConfigValue.cs` | `ConfigValue<T>`, `IConfigValue`, Registrierung, Defaults, `IsDebugOnly`/`IsFeatureToggle`, Reset, `CopyValueFrom`, `Scribe_Values.Look(..., forceSave)` | Nur Namespace/Provenienz; originale Logik erhalten |
| `ClimateConfiguration.cs` | **66** ConfigValue-Felder mit sämtlichen originalen Namen/Defaults; effektive Modellparameter, Reset/Copy, `ForceSaveAll`, Legacy-`hillinessBias`-Migration | Nur Namespace/Provenienz; `IExposable` und `UnityEngine.Mathf` verbleiben absichtlich in gamegebundener Staging-Bridge |
| `HydrologyConfiguration.cs` | **11** ConfigValue-Felder mit originalen Defaults und Featureflags; `ForceSaveAll`, `ResetToDefaults`, `ResetFeatureToggles`, `CopyFrom` | Nur Namespace/Provenienz; `IExposable` bleibt |

Die Einstellungen sind **nicht** auf eine generische Map reduziert. Insbesondere müssen die aktuellen Werte (auch Debug-/nicht sichtbare Modellkonstanten) pro Welt erhalten bleiben, statt beim Laden globale Benutzer-Defaults neu zu lesen.

## 2. RP2 BakeRecord via Scribe_Deep

`Configuration/StagedClimateBakeRecord.cs` ist ein separater `IExposable`-Adapter für die **15 originalen RP2-Savefelder** einschließlich `modelVersion=39`, `seaLevel`, `axialTilt`, `subcount`, `coverage`, `rainfall`, `temperature`, `inputHash`, `bakedAtTick`, `source` und beider Höhenmodell-Flags.

Die Original-API-Aufrufe bleiben ausdrücklich:
```csharp
Scribe_Deep.Look(ref climateSettings, "climateSettings");
Scribe_Deep.Look(ref hydrologySettings, "hydrologySettings");
```

Die Snapshot-Erstellung verwendet `ClimateConfiguration.CopyFrom` und `HydrologyConfiguration.CopyFrom`; beide Objekte setzen `ForceSaveAll = true`. Die 15 Savefield-Namen einschließlich Original-Enums und Defaults entsprechen RP2. Die Eingaben (`ClimateBakeInputs`) kommen jedoch aus einem **expliziten, extern geprüften World-Kontext**, nicht aus einem ungesicherten `Find.World`-Global. Alte `hillinessBias`-Werte werden gemäß Original beim Lesen in `mountainousness` überführt.

## 3. Gameplay-Pack via Scribe_Values, WorldComponent angebunden

`StagedClimateSavePayload : IExposable` verbindet [AP03.4](AP03_4_CLIMATE_SAVE_FORMAT.md) mit den **19 originalen v2-Savekeys** und dem `bakeRecord`-Deep-Node. Die Felder `climateFormat`, `poleMean`, `equatorMean`, `baseRain` bleiben im Originalformat.

- Beim Schreiben wird `ClimateGameplayPack.Encode` verwendet; die Daten müssen zuvor in einem gültigen, komplett vorbereiteten `ClimateData`-Container liegen. `StagedClimateBakeRecord` muss Modellversion 39 tragen.
- Beim Lesen werden Stringwerte mittels `Scribe_Values.Look` für `label_z` (GZip+Base64) und bei Bedarf `label` (Legacy-Base64) gesammelt.
- `DecodeDetached(tileCount)` rekonstruiert **nur einen isolierten Datencontainer** und führt niemals automatisch `ApplyExactElevations`, `ClimateDiagnostics` oder `MarkArraysReady` aus. Beschädigte, unvollständige oder fremde Payloads lösen Fehler aus.
- `WorldClimateComponent.ExposeData()` kann bei **geladenem** `climateMode=RP2` und `climatePayloadPresent` den Staging-Payload **lesen**, hält den Spielstand aber weiterhin für *nicht unterstützt* und verweigert das erneute Speichern. Es ist kein freigeschalteter Weltgenerator und keine automatisierte Savegame-Migration.

**Wichtig:** Das ist eine **technische Save-Schnittstelle**, kein erfolgreicher RimWorld-1.7-Savegame-Test. Ein kompletter RP2-v1-WorldComponent-Save wird nicht emuliert. Das neue MH-`WorldClimateComponent` besitzt eigene Header und wird nicht automatisch als Original-RP2-`ClimateData` aufgelöst.

## 4. Tests und Build

Öffentliche CI, ausschließlich selbstgeschriebene Teststubs:
```sh
dotnet run --project tests/Rp2ConfigScribe -c Release -p:UseGameStubs=true
```

Dabei werden die Originalfeldanzahlen und -Defaults, Effektregeln, Copy/Reset, alte Hilliness-Einstellungen, alle `ForceSaveAll`-Aufrufe, der geschachtelte `Scribe_Deep`-Konfigurations-Roundtrip, komprimierte Klimaarrays, Tile-Count/Fehlerfälle und die WorldComponent-Save-Sperre geprüft. Die anderen AP03-Tests werden unverändert mit ausgeführt.

**Privater, noch ausstehender Real-DLL-Build:**
```sh
dotnet build staging/Rp2Bridge/Rp2Bridge.csproj -c Release -p:GameRefs=/absicherter/pfad/zu/1.7-DLLs
```

Im Arbeitscontainer waren die hochgeladenen Referenzen `Assembly-CSharp.dll`, `Waylith.dll`, `UnityStubs.dll` lesbar, jedoch stand hier **kein .NET-10-SDK** zur lokalen Kompilierung bereit. Die öffentliche GitHub-CI-Buildprüfung kann keine echte private Spiel-API-/Laufzeitprüfung ersetzen.

## 5. Ausstehende Freigaben

1. **Echter RimWorld-1.7-Build** der gesamten Staging-Bridge mit privaten Spielreferenzen; Scribe-Deep-Methodensignaturen mit der aktuellen 1.7-DLL gegenprüfen.
2. **Ingame Save/Load** im Mac-M3-RimWorld 1.7, vollständige Klima-/Hydrologieparameter, Diagnose-Neuberechnung, Format-v1-Kompatibilität/Fehlerfälle.
3. Der vollständige RP2-`ClimateOrchestrator` und `WorldGenerationOrchestrator` sind noch nicht portiert; gültige RP2-Klimadaten lassen sich im Spiel noch nicht berechnen.
4. Save-Kontext und ursprüngliche Weltzugehörigkeit auch beim Spielstandwechsel, Wiederladen und bei DLC-/Modkombinationen prüfen.

**Unverändert:** `Source/RealisticPlanetMH.csproj`, die bisherigen Harmony-Patches, `Rp2BackendReleased=false`, `Rp2ReleaseGate.BackendAvailable=false`, Mod-Ordner `RealisticPlanetMH`, Paket-ID `mh.realisticplanetmh`. AP03.5 erstellt **keine** neue installationsfertige ZIP.
