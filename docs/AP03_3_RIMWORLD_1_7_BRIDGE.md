# AP 03.3 – RimWorld-1.7-Bridge: WorldComponent, Tile-Daten und Save-Metadaten

**Stand:** 12.12.2026. **Spielseitiger Adapter im Staging erstellt**, öffentliche Tests mit selbstgeschriebenen Stubs möglich. **Nicht** im spielbaren MH-0.1.0-Build verknüpft; keine installierbare RP2-Version.

## 1. Primärquellen und Versionsgrundlage

- [RP2 Original `ClimateData.cs`](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/WorldGen/Climate/ClimateData.cs) und [`WorldGenerationState.cs`](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/WorldGen/WorldGenerationState.cs), Upstream-Commit `4c070862e59fb4fef1393c183a2d808ea08f1def` (22.11.2026).
- Die bereits hochgeladene `Assembly-CSharp.dll` wurde **im Arbeitscontainer direkt gelesen**. Dateigröße **15.644.672 Bytes**, SHA-256 `4957abfe8a95520371d3559cda67308e31442277b2a5bbe659410ea8250fdbeb`, Assembly-Version **1.7.9833.26819**. Harmony-3- und Unity-/Waylith-Referenzen im Chat vorhanden.
- Nutzerlog vom 12.12.2026: Spiel **1.7.5028 rev893** und MH 0.1.0 initialisiert. Diese beiden unterschiedlichen Versionskennungen sind auf unterschiedliche Ebenen zurückzuführen und nicht eigenständig ein Kompatibilitätsnachweis.

## 2. Im tatsächlichen DLL-Metadatenbestand geprüfte 1.7-Schnittstellen

| API | Echte RimWorld-1.7-Signatur | Entscheidung |
|---|---|---|
| `WorldComponent` | `RimWorld.Planet.WorldComponent`; öffentlicher `.ctor(RimWorld.Planet.World)`; `ExposeData()`; `FinalizeInit(bool)` | Die **1.7-Klasse liegt nicht unter `Verse`** wie in alten Modbeispielen; Staging-Komponente leitet von der korrekten Basisklasse ab. |
| `WorldGrid.Surface` | Property gibt `RimWorld.SurfaceLayer` zurück (abgeleitet von `RimWorld.Planet.PlanetLayer`) | Strikte Referenzkontrolle auf die Root-Surface. |
| `PlanetLayer` | `Tiles`, `TilesCount`, `LongLatOf(int)` → `UnityEngine.Vector2`, `GetTileCenter(int)` → `UnityEngine.Vector3` | **Koordinaten mit `layer` und Tileindex lesen**, nicht über `WorldGrid` mit einem `int`-Argument. |
| `WorldGrid` | `LongLatOf(RimWorld.Planet.PlanetTile)`, `GetTileCenter(PlanetTile)` | Direkte `grid.LongLatOf(int)`-Aufrufe wären unter 1.7 falsch und wurden im Bridge-Code entfernt. |
| `Tile` | Öffentliche `elevation`, `temperature`, `rainfall`, `swampiness` | Nur lesen; echte Welt-Tiles niemals überschreiben. |
| `World.grid` | Feld vom Typ `RimWorld.Planet.WorldGrid` | Per-Welt-Referenz statt `Find.World`-Global. |
| `Scribe_Values` | `Look<T>(ref T, string, T, bool)` (letztes Argument optional) und `Scribe.mode` / `LoadSaveMode` | Nur Schema-/Modus-/Payload-Flag, **keine ClimatePack-Array-Serialisierung**. |
| `Verse.Noise.ModuleBase` | Typ in `Assembly-CSharp` vorhanden | Referenzcontainer kann Vanilla-ElevationNoise empfangen; echte Noise-Generierung noch nicht portiert. |

Der gesonderte [`tests/BridgeApiContracts`-Prüfer](../tests/BridgeApiContracts/Program.cs) kann diese Verträge mit Mono.Cecil nochmals reproduzierbar an einem privaten lokalen 1.7-DLL-Paket kontrollieren; **nicht** Teil der öffentlichen CI, da dort keine proprietären Spiel-DLLs vorliegen.

## 3. Implementierte Komponenten

| Datei | Aufgabe und Grenze |
|---|---|
| `staging/Rp2Bridge/WorldClimateComponent.cs` | Echte Unterklasse von `RimWorld.Planet.WorldComponent`. Persistiert derzeit nur `mhClimateSchema`, `mhClimateMode` und `mhClimatePayloadPresent`; fehlende Keys werden als Vanilla-Legacy erkannt. RP2-/unbekannte Formate werden beim Laden protokolliert und beim Speichern **abgewiesen**, bis ein vollständiger Serializer existiert. |
| `staging/Rp2Bridge/WorldTileReader.cs` | Befüllt `ClimateData` aus existierenden Tiles: Geografie in Bogenmaß, Höhe in km, Meer-Maske, Luftsäulendruck, Basis-Temperatur/-Niederschlag/-Sumpfigkeit sowie `System.Numerics.Vector3`. Zweifache Vorprüfung der Tile- und Geometriedaten verhindert Teilkopien bei invaliden Feldern. Kein neuer RP2-Wert wird berechnet; `ArraysReady` bleibt **false**. |
| `staging/Rp2Bridge/RimWorldGenerationReferences.cs` | Validierter `IWorldGenerationReferences`-Adapter für Layer/Grid/ElevationNoise/Konfigurations-Snapshots. `FromWorld` bindet exakt das `ClimateData`, das vom passenden `WorldClimateComponent` der **gleichen** Welt gehalten wird. Bei falscher Welt/Root-Surface wird abgebrochen. |
| `staging/Rp2Bridge/Rp2ReleaseGate.cs` | `BackendAvailable=false`; RP2-Backend darf nicht mit dem unvollständigen Klimapaket aktiviert werden. |
| `staging/Rp2Bridge/Rp2Bridge.csproj` | Eigenständige `net10.0`-Assembly, verweist auf `RP2.Portable`, lädt echte Spielreferenzen nur vom privaten Pfad `GameRefs` oder selbstgeschriebene Teststubs via `UseGameStubs=true`. |

### Was absichtlich NICHT umgesetzt wurde

- **Kein `ClimatePack`, `ClimateBakeRecord`, `BinaryDataExposeUtility` oder vollständiges `ExposeData` für Klimadaten**. Es besteht noch **keine** Savegame-Kompatibilität mit RP2-Welten. Das Metadatenheader allein ist keine echte Klimadaten-Persistenz.
- Keine Registrierung von Harmony-Patches, keine Aktivierung eines Klima-Backends und kein automatisches Schreiben von Tile-Werten.
- Kein Verknüpfen der Bridge in `Source/RealisticPlanetMH.csproj`, keine Änderung an den bestehenden MH-0.1.0-Mod-Patches oder Einstellungen.
- `Find.World`-freie Adapter und expliziter Weltbezug; echte 1.7-Laufzeit-/DLC-/Mac-Tests sind noch ausstehend.

## 4. Prüfungen und Buildbefehle

**Öffentliche GitHub CI, ohne private Spiel-DLLs:**
```sh
python3 scripts/check_policy.py
dotnet run --project tests/Rp2Bridge -c Release -p:UseGameStubs=true
```

Der zweite Befehl kompiliert die echte Staging-Bridge gegen **handgeschriebene Stubs** und prüft Metadaten-Roundtrip, veraltete und unbekannte Formate, fehlende Payload, Klima-Release-Sperre, korrekten Weltbezug, read-only Tile-Snapshot, korrekte Einheiten und Generator-Phasen. Diese Tests sind **nicht** gleichbedeutend mit einem Game-Build.

**Privater RimWorld-1.7-Build – erforderlich für die echte API-Abnahme:**
```sh
dotnet run --project tests/BridgeApiContracts -c Release -- /absoluter/pfad/zu/1.7-referenzen
dotnet build staging/Rp2Bridge/Rp2Bridge.csproj -c Release -p:GameRefs=/absoluter/pfad/zu/1.7-referenzen
```

`GameRefs` enthält `Assembly-CSharp.dll`, `UnityStubs.dll`, `Waylith.dll`. Diese müssen dieselbe 1.7-Version betreffen. Alle Build-Ausgaben in der Projektkopie, **keine** Originalordner verändern. GitHub CI kann private Referenzen nicht legal aus dem öffentlichen Repo beziehen.

### Abnahmegrenzen

| Ebene | Stand |
|---|---|
| Direkter 1.7-Metadatenabgleich der zentralen Schnittstellen anhand hochgeladener DLL | **Erfolgt** |
| Staging-`WorldComponent`-, Tile- und Generatoradapter erstellt | **Erfolgt** |
| Öffentliche Stub-Tests und Source-Policy | CI-Prüfung je Branch-Commit |
| Vollständiger Build **gegen echte Spiel-DLLs** | **Ausstehend**, kein .NET-10-SDK in dieser Arbeitscontainerumgebung |
| RP2-Klimadaten tatsächlich speichern und laden (`ClimatePack`) | **Nicht umgesetzt**, eigenständiger Folgeschritt |
| Laufzeittest RimWorld 1.7 / Savegame / Mac M3 | **Ausstehend** |

## 5. Fortsetzung

**AP 03.4 / AP09 Save-Schema:** `ClimatePack`-Quantisierung, `ClimateBakeRecord`, Legacy-V1-/V2-Migration und exakte Höhen/Seasons/Tilewind-Felder portieren; Save/Load- und Data-Integrity-Tests erst nach verfügbarer privater 1.7-Laufzeit durchführen.

**AP 05:** `ClimateOrchestrator` und `WorldGenerationOrchestrator` mit diesem geprüften Adapter verbinden; RP2 bleibt bis zum kompletten Runtime-Abnahmetest gesperrt.

Quelle: Original-RP2-Quellcode (fixierter Commit), die in dieser Unterhaltung bereitgestellten 1.7-DLLs, zugehöriges Nutzer-Player.log und GitHub-Projektdateien.
