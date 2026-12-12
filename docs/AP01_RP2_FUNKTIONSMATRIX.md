# AP 01 – RP2-Funktionsmatrix und Vollausbau-Abnahmekriterien

Quelle: [RP2-Quellcode (fixierter Commit)](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def); [MH-Sicherungsbranch](https://github.com/PhillipFrei/Realistic-Planet-MH/tree/archive/mh-0.1.0-minimal). Alle **39** Funktionsgruppen wurden anhand der öffentlichen Repository-Struktur und wesentlicher Quelltexte zugeordnet. Vollständiges Dateiinventar: `AP01_RP2_DATEIINVENTAR.md`.

## Technischer Vertrag für beide Klimamodi

- **Vanilla (Default):** die normale RimWorld-1.7-`WorldGenStep_Terrain`-Routine und Vanilla-`BiomeDef.Worker` bleiben unberührt. Keine RP2-Regenschatten-/Monsun-/Ariditätswerte in Vanilla-Tiles schreiben. Klimaabhängige RP2-Regler ausgeblendet oder ausdrücklich nicht anwendbar.
- **RP2 (nach AP05/06):** eigener RP2-Terrain-/Klima-Orchestrator inklusive RP2-Biomscoring, sofern aktiviert und gegen RimWorld 1.7 getestet.
- **Geteilte Systeme:** Planetengröße, Weltabdeckung, allgemeine Fraktions- und Siedlungsregeln, Presets, kompatible MMF-Kartenansichten und Debug-Werkzeuge.
- **Zusätzliche RP2-Biome in Vanilla:** eigene kompatible Worker erforderlich; **standardmäßig deaktiviert**, bis deren Biomauswahl validiert ist.
- **Zusätzliche RP2-Hydrologie in Vanilla:** Vanilla-Flüsse und Seen bleiben Standard. Optionen nur nach geprüfter Unabhängigkeit von RP2-Klimadaten einschalten.
- **Gameplay-Jahreszeiten:** nur dort unabhängig vom Weltgen-Modus anbieten, wo Daten/Seriellisierung validiert sind.
- **Savegames:** Klimamodus, Parameter und Modellversion pro Welt speichern, niemals nachträglich ungefragt wechseln. Nur einen aktiven Besitzer für jeden Harmony-Originalmethodenhook.

## Funktionsgruppen

| RP2-Funktion | Originalquelle | MH 0.1.0 | Zielmodus | AP | Abnahme |
|---|---|---|---|---|---|
| Weltgenerierungs-UI | Source/UI/Pages/Page_CreateWorldParamsRP.cs | Minimal-MH-UI | beide | 09 | Alle Regler und Vanilla-Optionen nutzbar |
| Planetengröße/Gitter | Source/Patches/WorldGen/Patch_WorldGrid_RegisterPlanetLayer.cs | 6/7/8 umgesetzt | beide | 04 | Tilezahlen 7292/21872/65612 |
| Planetabdeckung | Source/Core/Planets_GameComponent.cs | 100 % fest | beide | 04 | 100 % Standard und Optionen geprüft |
| Meeresspiegel/Küsten | Source/WorldGen/Geography/SeaLevel.cs | fehlt | beide; unterschiedliche Algorithmen | 04/07 | Kontinente und Küsten geprüft |
| Weltname/Seed/Zufall | Source/Utilities/UI/RandomWorldParameters.cs | Vanilla-Standard | beide | 09 | Seed-Reproduzierbarkeit |
| Fraktions-/Siedlungsdichte | Source/Patches/WorldGen/Patch_FactionGenerator_SettlementDensity.cs | MH-Skalierung | beide | 11 | Siedlungszahlen je Fraktion |
| Straßen-/Flussdichte | Source/Patches/WorldGen/Patch_WorldGen_Densities.cs | fehlt | beide | 04/07 | Reglereffekt und Wiederherstellung |
| Gebirge/Hügel | Source/WorldGen/TerrainAnalysis/* | Vanilla | beide; Modus-spezifisch | 07 | Gebirgs-/Hügelverteilung |
| Odyssey-Mutatoren/Höhlen | Source/Patches/WorldGen/Patch_WorldGenStep_Mutators.cs | fehlt | beide, Odyssey optional | 07/11 | Kein Fehler ohne Odyssey |
| Pollution/Tech-Level | Source/Compatibility/PollutionTweaks_Compat.cs | Vanilla | beide | 09/11 | Drittmod-Kompatibilität |
| Klimapipeline (11 Ebenen) | Source/WorldGen/Climate/ClimateOrchestrator.cs | fehlt | RP2 | 05 | Nur im RP2-Modus Terrain-Override |
| Temperaturkurve/Polarkälte | Source/WorldGen/Climate/Layers/TemperatureLayer.cs | Vanilla | RP2-Regler | 05 | Breitenprofil und Max-/Min-Werte |
| Maritime Temperatur | Source/WorldGen/Climate/Layers/MaritimeLayer.cs | fehlt | RP2 | 05 | Küsten-/Meereseinfluss |
| Meeresströmungen | Source/Core/Configuration/ClimateConfiguration.cs | fehlt | RP2 | 05 | Warme/kalte Strömungsanomalien |
| Winddruck/Zirkulation | Source/WorldGen/Climate/Circulation/CirculationLayer.cs | fehlt | RP2 | 05 | Deterministische Windwerte |
| Monsun/Saisonwinde | Source/WorldGen/Climate/Circulation/CirculationLayer.cs | fehlt | RP2 | 05 | Monsoon-Kartenmodus |
| Feuchtigkeitstransport | Source/WorldGen/Climate/Moisture/* | fehlt | RP2 | 05 | Keine NaN- oder negativen Werte |
| Regenschatten/Orographie | Source/MMF/WorldLayers/WorldLayer_RainShadow.cs | fehlt | RP2 | 05 | Luv-/Lee-Effekte |
| Niederschlag/Aridität | Source/WorldGen/Climate/Climate.cs | Vanilla | RP2-Regler | 05 | Klimastatistik pro Seed |
| Achsneigung/Jahreszeiten | Source/WorldGen/Astronomy/* | fehlt | primär RP2, ggf. separates Feature | 08 | Jahresgang/Pole testen |
| Tagesgang/Temperaturpatches | Source/Patches/Climate/* | fehlt | nur bei aktiviertem Zusatzmodell | 08 | Kein doppelter Harmony-Patch |
| Pflanzenruhe/Wachstum | Source/Patches/Gameplay/PlantSeasonPatches.cs | fehlt | modellabhängig | 08 | Wachstumszeiten plausibel |
| 6 neue RP2-Biome | 1.6/Defs/BiomeDefs/*; Source/Biomes/Custom/* | fehlt | beide nur mit passendem Worker | 06 | 6 Biome samt Assets/Plants |
| Vanilla-/Odyssey-Biomscoring | Source/Biomes/Vanilla/*; Source/Biomes/Odyssey/* | Vanilla | RP2-Worker nur im RP2-Modus | 06 | Keine Worker-Änderung im Vanilla-Modus |
| Biome-Editor | Source/UI/Dialogs/Dialog_BiomeEditor*.cs | fehlt | beide, wirksame Regler je Modus | 06/09 | Worker/Def-Editor getestet |
| Biome-Gewichte/Profile | Source/Core/Configuration/BiomeConfiguration.cs | fehlt | beide, kompatible Werte | 06/09 | Preset-Roundtrip |
| Mod-Biome-Kompatibilität | Source/Biomes/Compat/*; Source/Compatibility/*Biome* | Vanilla-Pass-through | beide | 06/11 | Alpha/MVB/Medieval |
| Seen/Flussnetz | Source/WorldGen/Hydrology/* | Vanilla | Vanilla standard, RP2 optional | 07 | Abfluss und Flussverbindungen |
| Hydrologie Tier 1/2 | Source/Core/Configuration/HydrologyConfiguration.cs | fehlt | primär RP2 | 07 | Tier-Toggles und Odyssey-Gates |
| Höhenanalyse/ETOPO | Source/WorldGen/Geography/EarthHeightmap.cs | fehlt | separate Datenquelle | 07/12 | Import nur wenn Datei verfügbar |
| Weltpresets | Source/Presets/WorldGen/* | fehlt | beide | 09 | Klimamodus und Schema versionieren |
| Biome-/Fraktionspresets | Source/Presets/Biomes/*; Source/Presets/Factions/* | fehlt | beide | 09 | Laden, Speichern, Reset |
| Modoptionen | Source/Core/PlanetsSettings.cs | 2 Minimalregler | beide | 09 | Main/Features/Integrations/Profiles/MMF |
| Welt-/Tile-Infos | Source/Patches/UI/PlanetInfoPanelPatch.cs | fehlt | beide | 10 | Fehlende Daten als N/A |
| MMF, Kartenmodi, Cache | Source/MMF/*; Source/MapModeFramework_Shim/* | fehlt | beide, RP2-spezifisch bedingt | 10 | Rendering/Save/Load/Attribution |
| Diagnose/Exports | Source/DebugTools/* | wenig Logging | beide | 10/12 | CSV-Daten und Debug-UI |
| DLC- und Drittmod-Integrationen | Source/Compatibility/* | Borders-Erkennung | beide | 11 | RimWorld1.7, GL, Borders, Mods |
| Sprachen/Textures/Defs | Languages/*; Textures/*; 1.6/Defs/* | MH-Minimalassets | beide | 09/10 | Lizenz, Keys, Texturen |
| Savegame/Cache-Migration | Source/Patches/Gameplay/SaveGameLoadPatch.cs | Vanilla-Gitter | beide | 12 | Per-World-Modus und Save/Load |

## Besondere Risiken / Unsicherheiten

1. **Aktuelle RP2-GUI:** `Source/Core/PlanetsSettings.cs` führt Main, Features, Integrations, Profiles/Presets und MMF. Eine ältere RP2-Anleitung erwähnt außerdem Lighting, aber im geprüften aktuellen Settings-Code existiert kein Lighting-Tab; deshalb **nicht** als aktuelle Funktion behaupten.
2. **Upstream-1.7:** `About.xml` nennt zwar 1.7, aber `Source/RealisticPlanets2.csproj` baut gegen `net48` und `Krafs.Rimworld.Ref 1.6.*`. Vollständige Portierung auf das aktuelle RimWorld-1.7-/Waylith-/Harmony-3-System ist offen.
3. **MMF-Fork-Lizenz:** `Source/MMF/` enthält einen Fork fremden Codes. Lizenz und ursprüngliche Autorenschaft gesondert überprüfen, bevor Dateien importiert werden. RP2-Gesamtprojekt: CC BY-NC-SA 4.0 mit Namensnennung und ShareAlike.
4. **Odyssey und externe Höhenkartendatei:** optional, nicht ungeprüft voraussetzen.
5. **Konkurrierende Patches:** MH-`WorldGenerator`, `WorldGrid`, `FactionGenerator` und UI dürfen nicht parallel mit äquivalenten RP2-Implementierungen denselben Zustand verändern.
6. **Versionsangaben:** Nutzerlog meldet RimWorld 1.7.5028 rev893, hochgeladene `Assembly-CSharp` enthält Kennung 1.7.9833.26819. Diese unterschiedlichen Kennungen sind vor dem Build separat zu prüfen.

## Status AP 01

- [x] Alle Originaldateien in einem festen Git-Tree inventarisiert.
- [x] 39 Funktionsgruppen, Zuordnung AP04–AP12 und Klima-Modusstrategie dokumentiert.
- [x] Bestehende MH-0.1.0-Implementierung abgegrenzt.
- [x] Ursprüngliche MMF-Quellen-Attribution und MIT-Lizenzdatei durch Originalrepo belegt; Einzelprüfung weiterer Fork-Assets verbleibt bei AP02.
- [ ] Gegen tatsächliche Spiel-DLLs verifizierte Portierungs-Signaturtests (AP03).
