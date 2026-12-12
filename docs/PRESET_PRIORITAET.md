# Priorität: Welt- und Fraktionsvorlagen vor dem RP2-Klimabackend

Nutzeranforderung vom 12.12.2026: Bei Neue Kolonie > Welt erstellen müssen die aus RP2 bekannten Fraktions- und Planetenpresets wieder verfügbar sein, insbesondere eigene Hightech-/Lowtech-Fraktionslisten. AP01-Funktionsmatrix ordnet diese bisher AP09 zu. Vorschlag zur vorgezogenen Umsetzung: gemeinsamer, von der Klimapipeline unabhängiger UI-/Preset-Teil von AP09. Keine Behauptung, dass dieser schon implementiert ist.

## Umfang und Abnahme
- Fraktionsvorlagen: benennen, speichern, laden, überschreiben (Bestätigung), umbenennen, löschen, optional als Standard setzen. Exakte Reihenfolge und Mehrfachvorkommen der gewählten FactionDefs erhalten; fehlende Defs aus deaktivierten Mods sichtbar melden; nicht unbemerkt alte Listen überschreiben.
- Planeten-/Weltgenerierungsvorlagen: die in MH tatsächlich verfügbaren Parameter aufnehmen (Auflösung, Abdeckung, Klima-/Generatorwahl, Vanilla-Niederschlag/-Temperatur, Population, Landmarken, Verschmutzung, weitere freigegebene Regler); Seed/Name optional; nicht freigegebene RP2-Parameter nicht anwenden. Schema versionieren; Reset; unabhängige Fraktionsvorlagen.
- Altprofile: Original-RP2-Formate prüfen; Import aus RealisticPlanets_FactionPresets und RealisticPlanets_WorldGenPresets nach Möglichkeit nur lesend, ohne Originaldaten zu verändern. Inkompatible Felder und fehlende Mods melden. Eigene MH-Speicherorte.
- Buttons auf der echten RimWorld-1.7-Weltparameterseite; alle Vanilla-Bedienelemente erhalten; keine Aktivierung des RP2-Terrain-Generators. Prüfen gegen die bereitgestellten 1.7-DLLs, portable Dateiformat-/Roundtrip-Tests und echter UI-Test auf M3.

## Originalreferenzen
Fixierter RP2-Commit 4c070862e59fb4fef1393c183a2d808ea08f1def:
- Source/Presets/Factions/FactionSetupPreset.cs, FactionPresetManager.cs
- Source/Presets/WorldGen/WorldGenPreset.cs, WorldGenPresetManager.cs
- Source/UI/Pages/Page_CreateWorldParamsRP.cs (DrawFactionPresetButtons, DoWorldGenPresetButtons, Default-Profile)
- Source/Utilities/Serialization/XmlPresetStore.cs

MH 0.1.0: Source/WorldPatches.cs enthält bisher minimale Weltparameter-UI; AP03.7-Scribe-Testmod hat keine Preset-UI. Neuer privater Log: zwei PASS NEW, noch keine PASS LOAD. Scribe-Abnahme bleibt separat offen; der Weltgenerator-Kalibrierungsauftrag bleibt bestehen. Kein Release, kein Generatorcode geändert, kein Zugriff auf live Mac-Profilordner.
