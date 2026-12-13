# Realistic Planet MH

**Aktueller Build 0.1.6 experimental (AP09.2a):** AP09.2b: RP2-Weltprofile direkt anzeigen und verlustfrei archivieren; native Weltprofile umbenennen. RP2-Backend weiter gesperrt. [Implementierung, Herkunft und Teststatus](docs/AP09_WORLD_PROFILES_016.md).

**Neuer Entwicklungsauftrag (AP 01–02):** Vollständiger Funktionsumfang von [Realistic Planets 2](https://github.com/Koth-87/RP2-Public), plus ein separat auswählbarer **Vanilla-Klima-/Biommodus** als Standard. Funktionsparität ist weiterhin ein **Entwicklungsziel**; RP2-Backend bleibt gesperrt.

**0.1.6 experimental: privat kompiliert und statisch geprüft, noch nicht im Spiel abgenommen.** Details: [Teststatus](docs/AP09_WORLD_PROFILES_016.md). Die gleichnamige Datei TEST_STATUS.md liegt in der Installations-ZIP.

## Installation und Benutzung

1. ZIP entpacken und den enthaltenen Ordner **RealisticPlanetMH** manuell in deinen gewünschten RimWorld-Modordner kopieren.
2. Harmony für **1.7** und anschließend Realistic Planet MH aktivieren. Kein RP2, Planetsmith oder anderer Planetengrößen-Mod gleichzeitig.
3. Unter Mod-Einstellungen Größe **7** verwenden; **6** und **8** sind optional. Die neue Weltparameterseite erlaubt pro Welt Gitter 6–8; **100 %** Abdeckung bleibt vorerst fest.
4. Eine **neue Welt** erstellen. Bestehende Welten behalten ihr gespeichertes Gitter. Für Spielstände aus diesem experimentellen Build den Mod vorerst aktiviert lassen.

Paket-ID: `mh.realisticplanetmh`. Installationsordner dauerhaft: `RealisticPlanetMH`. Die ZIP enthält keine Spiel-, Unity- oder Harmony-DLLs; Harmony muss separat installiert sein.

## Verhalten und Grenzen

Die Größe ändert die Auflösung und damit die Weltkarte, nicht die Vanilla-Generierungsalgorithmen. Andere aktive Mods können deren Verhalten weiterhin ändern. Zusätzliche Planetenebenen und geladene Welten werden nicht skaliert.

Die optionale Siedlungsskalierung begrenzt das Ziel anhand geeigneter freier Landfelder; Fraktionen und Platzierung bleiben Vanilla. Bei aktivem **Borders of the Rim** ist die MH-Skalierung vollständig deaktiviert. Lokales Borders wurde nur als 1.6-Fassung identifiziert: **keine bestätigte 1.7-Kompatibilität**. Geological Landforms führt 1.7, der gemeinsame Spieltest steht aber ebenfalls aus.

Bei einer nicht passenden API deaktiviert der Mod seine Patches und protokolliert den Fehler. Ein erfolgreicher Abschluss der Weltgenerierungsmethode bescheinigt nicht, dass andere Weltgenerierungsschritte fehlerfrei waren: vor dem Spielen Log prüfen.

## Vollausbau AP 01–02 (noch nicht spielbar)

- [Vollständiges RP2-Dateiinventar](docs/AP01_RP2_DATEIINVENTAR.md): 363 Dateien am fixierten Original-Commit.
- [Funktionsmatrix und Klimamodus-Vertrag](docs/AP01_RP2_FUNKTIONSMATRIX.md): Vanilla- und RP2-Klima klar getrennt.
- [Migrationsarchitektur](docs/AP02_MIGRATIONSARCHITEKTUR.md): keine doppelten Harmony-Patches, sichere Savegames, AP-Zuordnungen.
- [Herkunft/Lizenzen](docs/AP02_LIZENZ_HERKUNFT.md): RP2 CC BY-NC-SA 4.0; MMF-Original-MIT-Lizenz direkt geprüft; gesonderte Prüfung von Fork-Assets und Attribution vor Übernahme ausstehend.
- Sicherung der 0.1.0-Quellen: [archive/mh-0.1.0-minimal](https://github.com/PhillipFrei/Realistic-Planet-MH/tree/archive/mh-0.1.0-minimal).

Die AP02-Quelldatei `Source/ClimateModes/WorldClimateMode.cs` enthält nur den **gesperrten** Modusvertrag. Der RP2-Modus ist noch nicht verfügbar; das Einstellungsmenü zeigt ihn nicht an. RP2-UI- und Staging-Anpassungen sind separat mit CC BY-NC-SA 4.0 gekennzeichnet. `main` und der bestehende installierte Mod bleiben unverändert.

## AP 03.1 – Isolierte RP2-Quellportierung (nur Entwicklungsstand)

[Portierungsbericht](docs/AP03_ERSTE_RP2_PORTIERUNG.md): erste RP2-Astronomiebausteine (Achsneigung, Jahresmittel-Insolation, Sonnenwende und Polarnacht) unter `third_party/RP2.Portable/` mit Original-Lizenz/Attribution und öffentlichen .NET-10-Tests. Diese Bibliothek ist **nicht im aktuellen Mod integriert**, der RP2-Klimamodus bleibt gesperrt. Weder vollständiger RP2-WorldGen noch Ingame-Abnahme wird hierdurch behauptet.

## AP 03.2 – Isolierte Klima- und Welterzeugungsdaten

[Portierungsbericht AP03.2](docs/AP03_2_CLIMATE_STATE.md): RP2-`ClimateData` (135 Original-Arrayfelder, Tier1/Tier2, Windwerte und Diagnosen) und `WorldGenerationState` (Phasen/Adaptervertrag) sind als **noch nicht mit RimWorld verknüpfte** .NET-10-Quellen unter `third_party/RP2.Portable/` vorbereitet. Öffentliche Regressionstests: `tests/Rp2State`. Eine funktionsfähige RP2-Generierung, ClimatePack/Scribe-Speicherung und ein 1.7-Ingame-Test sind **nicht** Bestandteil dieses Schrittes.

## AP 03.3 – RimWorld-1.7-Anbindung im Staging

[Implementierungsbericht](docs/AP03_3_RIMWORLD_1_7_BRIDGE.md): Getrennter `staging/Rp2Bridge/`-Build mit `RimWorld.Planet.WorldComponent`, Welt-Tile-Lesebrücke und `WorldGenerationState`-Adapter. Die verwendeten Schnittstellen wurden aus der hochgeladenen **echten** 1.7-Assembly-CSharp-DLL geprüft; Stub-Tests laufen separat in GitHub CI. **Noch nicht** in die spielbare MH-0.1.0-DLL eingebunden, **kein** vollwertiger Klimapayload-/Savegame-Serializer und **kein** Ingame-Test. Das RP2-Backend bleibt gesperrt.

## AP 03.4 – RP2-Klimadaten-Format portiert (isoliert)

[Format- und Testbericht](docs/AP03_4_CLIMATE_SAVE_FORMAT.md): Original-RP2-`ClimatePack`-Quantisierung, gzip/Base64-`_z`-Felder einschließlich Legacy-Base64, die **19 originalen v2-Gameplay-Feldnamen** und ein noch nicht per Scribe angebundener `ClimateBakeRecord`-Datenkern mit Modellversion 39 und Geografie-Hash. `tests/Rp2SavePack` prüft die Portierung separat.

**Noch keine funktionierende RP2-Savegame-Unterstützung:** Die Original-`ClimateConfiguration`-/`HydrologyConfiguration`-Scribe-Deep-Serialisierung, der echte `WorldComponent`-Save/Load-Adapter und Ingame-Prüfungen sind offen. Keine dieser Quellen wird von der installierbaren MH-0.1.0-Spieleassembly geladen. Der RP2-Modus bleibt gesperrt.

## AP 03.5 – RP2-Einstellungen und Scribe-Anbindung (Staging, nicht im Spiel)

[Implementierungsbericht AP03.5](docs/AP03_5_CONFIG_SCRIBE.md): Die vollständigen originalen RP2-Konfigurationen (66 Klima- und 11 Hydrologieparameter) sind als **gamegebundene Staging-Quellen** mit `ConfigValue<T>`/`IExposable` und `Scribe_Deep` portiert. `StagedClimateSavePayload` liest die 19 originalen v2-Savefeldnamen; der vorbereitete `WorldClimateComponent` kann deren Vorhandensein feststellen, verweigert aber ausdrücklich RP2-Laufzeitfreigabe und erneutes Speichern. Tests laufen gegen eigene API-Stubs; ein echter 1.7-Ingame-Save-/Load-Test fehlt weiterhin.

## Entwicklung

[Privater Build](docs/BUILD.md), [API-Nachweis](docs/AP01_API_VERIFIED.md), [Kompatibilität](docs/AP06_KOMPATIBILITAET.md), [Vanilla-Grenzen](docs/AP04_VANILLA.md).

Bisher eigenständig entwickelter Code unter MIT. In AP01/AP02 noch kein RP2-Code übernommen; vor einer späteren vollständigen Portierung sind CC BY-NC-SA 4.0 und die gesonderte MMF-Herkunft zu berücksichtigen. Keine proprietären Referenzen im Repository; private Build-Eingaben ausschließlich außerhalb des Checkouts. Öffentliche CI prüft die eigenständigen Regeln und Repository-Vorgaben, nicht die privaten Spielbibliotheken.
