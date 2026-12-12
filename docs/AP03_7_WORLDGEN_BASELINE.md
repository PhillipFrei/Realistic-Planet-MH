# Weltgenerierung: neutraler Ausgangszustand und Kalibrierung

Anforderung: Neutralwerte sollen einen ausgewogenen Grundplaneten ergeben; Vanilla-Modus darf keine RP2-Terrain-/Klima-/Biomeingriffe ausführen. RP2-Modus darf die neuen Biome behalten, aber Normalwerte sollen nicht systematisch zu trockene oder gebirgige Welten produzieren. Null für additive Regler, 1 für neutrale Multiplikatoren; kein pauschales Nullsetzen aller Modellkonstanten.

## Befund 12.12.2026
Privater Player.log (nicht veröffentlicht), 5242–5247 und 6317–6322: `Planets.Patches.WorldGen.Patch_WorldGenStep_Terrain.Prefix`, `Planets.WorldGen.WorldGenerationOrchestrator.Execute`. RP-Modell 39 lief tatsächlich. Normal: 100% coverage, scale 7, 15356 land tiles, median 418.0 mm, mean 688.6 mm. VeryHigh: 100%, scale 7, 17338 land tiles, median 920.0 mm, mean 1619.1 mm. Unterschiedliche Landzahlen; kein kontrollierter A/B-Vergleich. Kein RPMH-ScribeTest-PASS oder -FAIL im Log, somit kein Nachweis für AP03.7. Weitere Mods liefen. Keine quantitativen Hilliness-/Biomeverteilungen oder aktiven RP2-Advanced-Settings im Log; kein Beweis für einen konkreten Schwellenwertfehler. Aktuelle Workshop-Quellen auf dem Mac nicht erreichbar.

## Original-RP2-Quellprüfung
Referenzcommit https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def ; nicht als identischer Build des installierten Mods verifiziert.
- WorldGenerationOrchestrator.SetRainfallBaseline: Normal = 1000 mm als Modelleingabe, nicht zugesicherter Ausgabe-Median; VeryHigh = 2600 mm; manuelles Override möglich.
- HillinessAnalyzer.ClassifyFromCascadingThresholds: OR-Verknüpfungen für Relief, Steilheit, Prominenz, bei Impassable auch Ruggedness; MountainFrequencyScale verändert nicht alle Schwellen; Ridge Enhancement kann unabhängig weitere Hochstufungen vornehmen. Diagnose vor/nach diesen Stufen erforderlich.
- ColdDesert und Steppe verwenden Temperatur-/Ariditäts-Gates und begünstigen Kontinentalität/Höhenlagen; ColdDesert zusätzlich Lee-Effekt. Dokumentierte Zielbedeckung 3–5% bzw. 5–7% sind Kommentare, keine erzwungenen Quoten. Tatsächliche Verteilungen noch unbekannt.

## Abnahme vor RP2-Freigabe
1. Gleicher Seed, Coverage 100%, gleiche tatsächlich unterstützte Gridgröße, Temperatur/Niederschlag Normal, dokumentierte DLCs, keine Drittmods für Baseline; Vanilla allein gegenüber Vanilla+MH (bei gleicher tatsächlicher Auflösung). Testmod getrennt; RP2 deaktivieren. Bei nicht identischer Gridgröße keine Tile-für-Tile-Gleichheit erwarten.
2. RP2 getrennt mit identischen Eingaben und neutralen Modellreglern prüfen. Settings-Snapshot, Land-/Wasser-Anteil, Histogramme Hilliness (alle fünf Kategorien), Biome pro Landtile, Temperatur-/Niederschlags-/Ariditätsquantile nach Breitengrad und Höhe, Relief/Ruggedness/Steepness/Prominence und Ridge-Promotions vor/nach Terrainanalyse erfassen. Mehrere feste Seeds/alle unterstützten Grids.
3. Erst anhand dieser Daten Kalibrierung der Terrain- und Feuchteberechnungen, dann Biome-Score-Verteilung prüfen; keine erzwungenen globalen Biomequoten und kein blindes Regen-Multiplikator-Tuning.
4. Save/Load-Abnahme AP03.7 separat durchführen. Keine Änderung der veröffentlichten Mod, keine RP2-Freigabe, keine privaten Logdateien oder Spiel-DLLs im Repo.
