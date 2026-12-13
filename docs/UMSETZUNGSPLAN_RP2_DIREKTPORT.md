# Realistic Planet MH – Fortschreibung des Entwicklungsplans nach AP09.2a / 0.1.4

**13.12.2026 · RimWorld 1.7 · Apple M3**

Grundlage: `UEBERGABE.md` und `UMSETZUNGSPLAN_AP09.md` vom 12.12.2026, 39 Original-Funktionsgruppen aus AP01, RP2-Commit `4c070862e59fb4fef1393c183a2d808ea08f1def`, MH-Basis 0.1.3 `3ee9ee7b5c78bf8c5e44f33d0b886a40469033e8`. Die bisherige AP-Nummerierung bleibt bestehen. Dieser Plan ergänzt, ersetzt aber nicht die ausführlichen Einzelanforderungen der Übergabe.

## Verbindlicher Direktport-Standard

1. Originaldatei und Abhängigkeiten inventarisieren, Quellpfad und Commit festhalten. Zusammenhängende Klassen/Methoden einschließlich Übersetzungen, Wertebereichen, Default- und Resetlogik zuerst kopieren. Keine Neuimplementierung, wenn das Original verwendbar ist.
2. Änderungen ausschließlich für echte 1.7-API-Abweichungen, getrennte Vanilla/RP2-Modi, bestehende MH-Profile, per-Welt-Scope, Sicherheitsmechanismen oder belegte Fehler. Keine eigenmächtige optische Vereinfachung. Jede Abweichung in der Akzeptanzmatrix dokumentieren.
3. Originale Codebereiche unter CC BY-NC-SA 4.0 mit Namensnennung und Änderungsvermerk; eigenständiger MH-Code MIT. MMF- und weitere Fremdassets gesondert prüfen. Keine proprietären Referenz-DLLs auf GitHub, keine Änderungen an den lokalen Referenzordnern.
4. Jede Eingabe bis zum tatsächlichen Backend-Leser verfolgen. Fehlende Funktionen sichtbar gesperrt, statt wirkungslos aktiv; RP2-Freigabe erst nach vollständiger Abnahme. Keine neuen dauerhaften globalen Def-Mutationen; native Vanilla-Generierung erhalten.

## Reihenfolge und Abnahmepunkte

| AP | Original direkt übernehmen / Ergebnis | Pflichtnachweis vor Abnahme |
|---|---|---|
| AP09.2a (0.1.4) | Hauptdialog, Originalmethoden, Profilkopf, Texte, Random, Patchregistrierung. | Mac-Vergleich der zwei Hauptseiten-Screenshots, native Navigation/Generierung, Player.log; keine vollständige Abnahme allein durch Kompilation. |
| AP03.7 (parallel) | Vorhandene Staging-Scribe-Bridge und Originalserialisierung fortsetzen. | Zwei echte PASS LOAD, A/B-Roundtrip, 19 Packs/15 Bakefelder/77 Settings, XML und keine Scribe-Fehler. |
| AP09.2b + AP04 | Original WorldGenPreset/Manager/Save-Dialog, Defaults, Seed/Name optional, read-only Import, unabhängige Fraktionsprofile; Original Coverage-Auswahl 5–100%, Grid 5–11 nur nach Prüfung. | Preset-Roundtrips, Validierung und Kollisionen, per-Welt-Snapshot, Teilabdeckung/Winkel/Tilezahl, M3-Speicher/Performance, native Vanilla-Vergleichswelten. Bis dahin 6–8/100%. |
| AP09.3 | Original Advanced Climate (Temperature/Rainfall/Moisture/Hydrology), Misc., PlanetsSettings mit Main/Features/Integrations/Profiles/MMF, ConfigValue aus Staging. | Tab-/Scroll-/Default-/Reset-UI, vollständige Regler-Matrix Feld/Range/Default/Backend/Save. Nicht angeschlossene Regler gesperrt. |
| AP05.1 | RP2-Geographie und elf Klimastufen: Temperatur, Meere/Maritime, Winddruck/Zirkulation, Monsun, Feuchte, Niederschlag/Regenschatten/Aridität. | Originalalgorithmen mit 1.7-Tile-/Layeradaptern, deterministische finite Daten, kontrollierte Vergleichsseeds. |
| AP07.1 + AP05.2 + AP06.1 (iterativ) | Original Terrain-/Gebirge-/SeaLevel-Berechnung und Biome-Scoring, sechs Zusatzbiome (Cold desert, Oasis, Permafrost, Prairie, Savanna, Steppe). | Diagnose Höhen/Hilliness, Land/Wasser, Klimaquantile und Biom-Scores; Ursachen von zu vielen Bergen bzw. Cold Desert/Steppe beheben. Keine festen Quoten, neutrale Vanilla-Baseline. |
| AP09.4 + AP06.2 | Original Advanced Biomes und Def-/Worker-Editor, Profile/Presets/Reset, Suche, Modgruppen, Frequenzregler, optionale Zusatzbiome. | Tatsächliche Auswahlwirkung, kein Def-Verlust; Profile, DLC-/Mod-Biome, sichere Fehler bei ungültiger Auswahl; visuelle Abnahme der zwei Biome-Screenshots. |
| AP07.2 | Original Hydrologie Tier1/2, Flüsse, Seen, Straßen, Odyssey-Mutatoren, Höhlen, Insekten, optional ETOPO. | Gültige Netze, kontrollierte Reglerwirkung, No-DLC-Pfade und 1.7-API. |
| AP08 | Original Astronomie, Achsneigung, Jahres-/Tageszeiten, Pflanzenwachstum; vorhandene portable Mathematik nutzen. | Echte Gameplay-Wirkung, keine doppelte Saison-/Temperatur-Patchwirkung, Save/Load. |
| AP10 | Original MMF/Kartenmodi, Tile-Info, Legenden, Cache, Exports und Debug. | Originaldarstellung, fehlende Klima-Daten N/A, Performance und Lizenz. |
| AP11 | Originalintegrationen für DLCs und Mods: Geological Landforms, Borders, FactionControl, Worldbuilder, World Tech Level, Pollution Tweaks, VFE Insectoids, Mod-Biome etc. | Tatsächlich geladene Mod-/API-Versionen, Hook-Eigentümerschaft, fehlende DLCs/Mods und Nutzer-Modliste; keine fingierte Integration. |
| AP12.1 | Original Save/Cache/Migration/Rebuild, per-Welt-Generator/Schema, alte MH-Saves, RP2-Import soweit nachgewiesen. | Echte Spielstände und Reload ohne Datenverlust; RP2-Kompatibilität nicht behaupten ohne Test. |
| AP12.2 | Vollständiger Abgleich aller 39 Funktionsgruppen und Unterfunktionen; Assets/Übersetzungen, Performance, zwei getrennte Modi. | Alle erforderlichen UI-, Generator-, Save-, Profil-, DLC-/Mod- und M3-Tests; erst danach RP2-Modus freigeben. |

## Klimakalibrierung und Testverfahren

Vanilla-only und Vanilla+MH bei exakt gleichem Seed, tatsächlichem Grid, Coverage, DLCs und Normalwerten vergleichen. RP2-Original und MH-RP2-Staging gesondert mit kontrollierten Eingaben. Land-/Wasser, fünf Hilliness-Kategorien, Temperatur/Niederschlag/Aridität nach Höhe und Breite, Score-Verteilungen und Gates der Zusatzbiome messen. Der alte Log (RainfallBaseline 1000, Landmedian 418 mm) ist Diagnosehinweis, kein verbindlicher Zielwert. Mehrere feste Seeds und freigegebene Gitter; keine Quotentricks.

Je Teilpaket: isolierter GitHub-Branch oder Fortsetzung des offenen Draft-PRs; Quell-Diff und Lizenzherkunft; private echte API-/IL-Prüfung, Build mit -warnaserror, portable/stub-Regressionen in öffentlichem CI; Mac-Tests in neuen Welten, danach Merge/Freigabe. Version, About, Assembly und Changelog synchronisieren. Installations-ZIP mit unverändertem Root `RealisticPlanetMH`, Package-ID `mh.realisticplanetmh`, nur eigene Mod-DLL/erlaubte Assets/Dokumente, CRC/SHA-Manifest. Quell-ZIP gesondert. Keine automatische Installation, keine Referenzdateiänderung. Bei einem fehlgeschlagenen Test erst denselben AP korrigieren, nicht ungeprüft weiter freischalten.

**Nächster konkreter Entwicklungsschritt nach 0.1.4:** AP09.2a Mac-Abnahme und ggf. Korrektur; dann AP09.2b Original-Weltprofilverwaltung inkl. AP04-Vertrag. AP03.7 kann mit separater Testmod parallel abgeschlossen werden. Für vollständigen externen Harmony-Registrierungstest zunächst echte Steamworks- und ggf. weitere transitive 1.7-DLLs bereitstellen, nicht stubben. Keine feste Zeit- oder Versionszusage für spätere Pakete.
