# AP 03.3 – Herkunft und Nutzung des RimWorld-1.7-Adapters

**Status: Staging-Quellen, nicht ausgeliefert.**

- Der Spieladapter in diesem Ordner wurde für **Realistic Planet MH** neu implementiert. Er greift auf das bereits separat portierte Datenmodul `third_party/RP2.Portable/` zu.
- Original-Datenmodell und wissenschaftliche Algorithmen stammen aus **Realistic Planets 2** von **Kothliim** (2026), fixierter [Upstream-Commit](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def); Lizenz **CC BY-NC-SA 4.0**, siehe [originale Lizenz](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/LICENSE.md) sowie `third_party/RP2.Portable/LICENSE.md` und `NOTICE.md`.
- Die neue Bridge enthält **keinen kopierten proprietären RimWorld-/Unity-Quellcode**. `tests/BridgeStubs` besteht ausschließlich aus selbstgeschriebenen minimalen API-Testdoubles (keine extrahierten Spielimplementierungen).
- Für die spätere gemeinsame Distribution mit dem RP2-Datenmodell sind die **CC-BY-NC-SA-4.0-Bedingungen** inklusive Namensnennung und Änderungsvermerk einzuhalten. Der eigenständige MH-0.1.0-Code im bisherigen Hauptmod behält seine eigenen MIT-Hinweise.
- **Veränderte RP2-Module**: siehe `third_party/RP2.Portable/NOTICE.md`; `staging/Rp2Bridge` implementiert lediglich neue API-Adapter, einen unveröffentlichten WorldComponent, Datenleser, Zustandsverweise und eine Release-Sperre.
- Die ursprünglichen Autoren haben diese neue Portierung nicht bestätigt oder unterstützt.

## AP 03.5 – Übernommene RP2-Konfigurationen und Save-Adapter

Der zusätzliche Unterordner `Configuration/` enthält **direkt portierten RP2-Quellcode** mit Originalpfad und Commit-Hinweis pro Datei. Es gelten **CC BY-NC-SA 4.0** und die ursprüngliche Autorennennung Kothliim, 2026:

- `Configuration/ConfigValue.cs` ← Original `Source/Core/Configuration/ConfigValue.cs` (Wert-Registry, `Look`, Kopie/Reset).
- `Configuration/ClimateConfiguration.cs` ← Original `Source/Core/Configuration/ClimateConfiguration.cs` (66 Werte, Defaults und Legacy-Hilliness-Migration).
- `Configuration/HydrologyConfiguration.cs` ← Original `Source/Core/Configuration/HydrologyConfiguration.cs` (11 Werte und getrennte Feature-Resetregeln).
- `Configuration/StagedClimateBakeRecord.cs` ← Original `Source/WorldGen/Climate/ClimateBakeRecord.cs` (15 originale Savekeys, `Scribe_Deep`, expliziter World-Kontext statt `Find.World`).
- `StagedClimateSavePayload.cs` ← Original `Source/WorldGen/Climate/ClimateData.cs`, `ExposeGameplayPack` und `ClimatePack` (originale v2-Keynamen/Gzip, abgegrenzt vom Gameplay-/WorldGen-Scope).

**Unverändert gesperrt:** RP2-WorldComponent-Save, RP2-Terrain-Patches, Abspielen geladener RP2-Klimadaten, Ingame-/Savegame-Migration. Bisher nur Staging und Stub-Tests; alle Version-1.7-Game-API-Bindings erfordern weiterhin private Build- und Laufzeitprüfung.

**Auslieferungsgrenze:** `Source/RealisticPlanetMH.csproj` referenziert diesen Adapter nicht. Er darf nicht mit dem bestehenden MH-Mod oder als offizielle RP2-kompatible Modversion ausgeliefert werden, bevor `ClimatePack`-Serialisierung, 1.7-Private-Builds, Ingame-/SaveLoad-Prüfungen und die abschließende Lizenzprüfung abgeschlossen sind.
