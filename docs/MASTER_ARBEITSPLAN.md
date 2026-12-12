# Realistic Planet MH – verbindlicher Gesamtarbeitsplan (Revision 2)
Stand: 12.12.2026. Ziel: vollständige Funktionsparität mit dem referenzierten Realistic Planets 2.1, angepasst an RimWorld 1.7 / Waylith / Harmony 3 / Apple M3, plus bisherige MH-Funktionen. Keine stillschweigende Streichung einer Originalfunktion. Dieses Dokument ersetzt die bisherige **Reihenfolge**, nicht die technischen Verträge der AP01-Funktionsmatrix. AP-Nummern bleiben für Git-Historie erhalten; neue Unterpakete gliedern die Arbeit.

## Quellen und gesicherter Ausgangsstand
- Original-Workshop-Upload: `RP2_1.6_Workshop_3689625011.zip` innerhalb AP03.5-Übergabepaket, 414 ZIP-Einträge einschließlich macOS-Metadaten, CRC fehlerfrei; About, 1.6-Assemblies, Defs, Texturen, Sprachen. Kein aktueller Live-Zugriff auf Mac/Workshop oder dort gespeicherte Presets.
- Originalsource: https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def ; Zugriff auf ausgewählte Quelldateien bestätigt; vollständiger Originalsource nicht als separates lokales Archiv vorhanden. Diese Referenz ist nicht als identischer Build des Workshop-Mods nachgewiesen.
- [AP01-Funktionsmatrix](AP01_RP2_FUNKTIONSMATRIX.md) (39 Gruppen), [AP02-Migrationsarchitektur](AP02_MIGRATIONSARCHITEKTUR.md), [AP03.6](AP03_6_REAL_GAME_API.md), [Preset-Priorisierung](PRESET_PRIORITAET.md), [Generator-Baseline](AP03_7_WORLDGEN_BASELINE.md).
- AP01/02 dokumentiert; AP03.1–03.6 portabler Datenkern, Scribe-Bridge und echte private DLL-Kompilation abgeschlossen (0 Fehler / 0 Warnungen, 405 portable/Stub-Checks zum damaligen Stand).
- AP03.7: privater Scribe-Testmod kompiliert; zwei PASS NEW im Mac-Log, noch kein echter Save/Load-Nachweis. MH 0.1.0 bleibt separate bisherige Basis. Kein vollständiger RP2-Generator freigegeben.

## Ausführungsreihenfolge und Abnahme

| Reihenfolge | AP | Ergebnis / Arbeit | Verbindliche Abnahme |
|---|---|---|---|
| 1 | AP03.7 | Scribe-Runtime: zwei Save/Load-Zyklen mit Testmod; XML-Prüfung aller 19 Packs, 15 BakeRecord-Felder und 77 Settings | PASS LOAD zweimal, gespeicherte XML-Werte vollständig, kein Scribe-Fehler; M3 |
| 2 | AP09.1 | Fraktionsprofile zuerst: Auswahl, exakte Anzahl/Reihenfolge/Duplikate, eigene Hightech-/Lowtech-Listen, Speichern/Laden/Überschreiben/Umbenennen/Löschen/Reset/Standard; lesender RP2-Altprofilimport | Reale Weltparameterseite, Neustart-Roundtrip, fehlende Mods/Defs melden, alte Profile unverändert; kein Klima-Hook |
| 3 | AP09.2 | Planeten-/Weltprofile: Name/Seed optional, Generatorwahl, verfügbare Weltparameter, Standardprofile, Reset, Import; versioniertes Schema; unabhängige Fraktionsauswahl | Vollständiger Roundtrip der verfügbaren Werte, ungültige/unbekannte Werte melden; RP2-Felder erst anwenden wenn freigegeben |
| 4 | AP09.3 | Welt-Erstellungs-UI und Einstellungen: Originalfunktionen und Vanilla-Optionen, Name/Seed/Zufall, Pollution/Tech-Level, Main/Features/Integrations/Profiles/MMF, Biome-Editor/-Profile in AP06/09.4 ergänzen. Unfertige Funktionen sichtbar als nicht verfügbar statt wirkungsloser Regler. | UI auf 1.7/M3 ohne abgeschnittene/überlappende Elemente; alle aktiven Regler ändern tatsächlich die vorgesehenen Parameter |
| 5 | AP04 | Vanilla-Basis: Gitter 6/7/8 (7292/21872/65612), Weltabdeckung einschließlich 100% Standard, Küsten/Meeresspiegel und Straßen-/Flussdichte als separat getestete Optionen, Standardwerte ohne RP2-Eingriffe; Baseline-Diagnose | Gleiche Seeds und Eingaben, tatsächliche Gittergröße dokumentieren; native Klimaroutine und Biome bei neutralen Einstellungen unverändert. Mehrere Seeds und Auflösungen. |
| 6 | AP05.1 | RP2-Geographie und vollständige 11-stufige Klimapipeline portieren: Temperatur/Polarkälte, maritime Effekte, Meeresströmungen, Druck/Wind/Zirkulation, Monsun, Feuchtetransport, Regenschatten, Niederschlag und Aridität. Private Staging-Integration statt Freigabe. | Determinismus, finite Werte, keine negativen Niederschläge, aussagekräftige Zwischenstatistiken, gültige Tile-Indizes, echte DLL-Kompilation |
| 7 | AP07.1 | Berg-/Hügelanalyse und Kalibrierung gemeinsam mit AP05.2: Relief/Ruggedness/Prominenz/Steilheit, Ridge-Enhancement, Küsten, Meeresspiegel; Normalregler neutral (additiv 0, multiplikativ 1 bzw. dokumentierter Modellstandard) | Histogramme vor/nach Stufen, mehrere Seeds und Grids; monotone Reglereffekte und plausibler Gebirgsanteil; keine pauschalen Biomequoten |
| 8 | AP05.2 / AP06.1 | Klima- und Biome-Kalibrierung: Niederschlag/Aridität nach Breite, Höhe, Kontinentalität; 6 RP2-Biome mit Pflanzen/Defs/Texturen, originale und Odyssey-Biome, Score-Gates und Mod-Biome | Normalwerte erzeugen ausgewogene Welten, Cold Desert/Steppe nicht systematisch dominant; Score-Diagnose; mehrere Seeds, Vergleich gegen Vanilla und Originalreferenz, konkrete Zielbereiche vor Freigabe festlegen |
| 9 | AP06.2 / AP09.4 | Biome-Editor, Gewichte, einzelne Biome-/Gesamtprofile, Reset/Standard/Import, kompatible zusätzliche Biome optional auch in Vanilla, Alpha/MVB/Medieval etc. | Jede Einstellung hat getestete Wirkung; deaktivierte Zusatzbiome werden nicht erzeugt; fehlende Defs robust behandelt |
| 10 | AP07.2 | Hydrologie: Flüsse, Seen, Tier 1/2, Flussnetz/Dichten, Straßen, Odyssey-Mutatoren/Höhlen/Insektenterritorien; Höhenanalyse/ETOPO optional | Keine ungültigen Abfluss-/Flussverbindungen; neutrale Vanilla-Optionen unverändert; ohne Odyssey/ETOPO kein Fehler |
| 11 | AP08 | Achsneigung/Astronomie ins Spiel integrieren; Jahreszeiten, Tagesgang, lokale Temperaturpatches, Pflanzenruhe/Wachstum | Jahres- und Tagesverlauf plausibel; keine doppelten Patches; vorhandener portabler Astronomiekern wiederverwenden |
| 12 | AP10 | Welt-/Tile-Infos, alle kompatiblen Original-MMF-Kartenmodi, Legend/UI/Cache, Debug-Tools und CSV-Exporte; fehlende Klimadaten N/A; Texturen/Sprache | Karte, Legende, Wechsel, Cache, Save/Load; MMF-Fork-Lizenz/Attribution und Performance prüfen |
| 13 | AP11 | Fraktions-/Siedlungsdichte, Planetengröße-Skalierung und Tech-/Pollution-Integrationen; Core/DLCs inkl. Royalty, Biotech, Odyssey sofern vorhanden, Geological Landforms, Borders, Mod-Biome und weitere nach Originalinventar/Nutzer-Modliste | Ein Hook-Besitzer, kein Doppelpatch, fehlende DLCs/Mods unproblematisch, Siedlungszahlen je Fraktion nachvollziehbar |
| 14 | AP12.1 | Speicher-/Cache-/Savegame-Migration, per-Welt-Generator/Parameter/Modellversion, RP2-Diagnose-Rebuild, alte MH-Saves, RP2-Import nur soweit nachgewiesen, optionale ETOPO-Dateien | Kein stiller Generatorwechsel, keine Datenkorruption, fehlende/inkompatible Daten klar melden; mehrere reale Save/Load-Tests und Mac M3 |
| 15 | AP12.2 | Vollständigkeitsprüfung, Lokalisierung, Assets, Lizenz, Performance, Regression, Installations-ZIP und Freigabe | Alle 39 Matrixzeilen einzeln mit Belegen abnehmen, zusätzliche Originaldateien/Funktionen inventarisieren, keine offenen kritischen Fehler, echte Spieltests, keine proprietären DLLs in ZIP; erst dann RP2 freigeben |

AP03.7 kann parallel zum unabhängigen AP09.1 stattfinden; fehlende Ingame-Abnahme blockiert nicht den Beginn der Preset-Arbeiten, wohl aber abhängige Runtime-Freigaben. AP05.2/AP07.1/AP06.1 sind iterativ, keine voneinander isolierten blind kalibrierten Regler. AP09.3 zeigt zunächst nur tatsächlich implementierte Funktionen.

## Vollständigkeits-Zuordnung (39 ursprüngliche Funktionsgruppen)
Die IDs entsprechen der Reihenfolge der 39 Zeilen der AP01-Matrix. Ein Gruppenstatus gilt nicht für alle enthaltenen Unterfunktionen; jede Originaldatei bzw. relevante Funktion muss abschließend zugeordnet werden.

| ID | Funktionsgruppe | Neuer AP |
|---|---|---|
| 01 | Weltgenerierungs-UI | 09.3 |
| 02 | Planetengröße/Gitter | 04 |
| 03 | Planetabdeckung | 04 |
| 04 | Meeresspiegel/Küsten | 04, 07.1 |
| 05 | Weltname/Seed/Zufall | 09.2, 09.3 |
| 06 | Fraktions-/Siedlungsdichte | 11 |
| 07 | Straßen-/Flussdichte | 04, 07.2 |
| 08 | Gebirge/Hügel | 07.1 |
| 09 | Odyssey-Mutatoren/Höhlen | 07.2, 11 |
| 10 | Pollution/Tech-Level | 09.3, 11 |
| 11 | Klimapipeline (11 Ebenen) | 05.1 |
| 12 | Temperaturkurve/Polarkälte | 05.1, 05.2 |
| 13 | Maritime Temperatur | 05.1 |
| 14 | Meeresströmungen | 05.1 |
| 15 | Winddruck/Zirkulation | 05.1 |
| 16 | Monsun/Saisonwinde | 05.1, 10 |
| 17 | Feuchtigkeitstransport | 05.1 |
| 18 | Regenschatten/Orographie | 05.1, 07.1, 10 |
| 19 | Niederschlag/Aridität | 05.2 |
| 20 | Achsneigung/Jahreszeiten | 08 |
| 21 | Tagesgang/Temperaturpatches | 08 |
| 22 | Pflanzenruhe/Wachstum | 08 |
| 23 | 6 neue RP2-Biome | 06.1 |
| 24 | Vanilla-/Odyssey-Biomscoring | 06.1 |
| 25 | Biome-Editor | 06.2, 09.4 |
| 26 | Biome-Gewichte/Profile | 06.2, 09.4 |
| 27 | Mod-Biome-Kompatibilität | 06.2, 11 |
| 28 | Seen/Flussnetz | 07.2 |
| 29 | Hydrologie Tier 1/2 | 07.2 |
| 30 | Höhenanalyse/ETOPO | 07.2, 12.1 |
| 31 | Weltpresets | 09.2 |
| 32 | Biome-/Fraktionspresets | 09.1, 09.4 |
| 33 | Modoptionen | 09.3 |
| 34 | Welt-/Tile-Infos | 10 |
| 35 | MMF, Kartenmodi, Cache | 10 |
| 36 | Diagnose/Exports | 04, 05.2, 10, 12.2 |
| 37 | DLC- und Drittmod-Integrationen | 11 |
| 38 | Sprachen/Textures/Defs | 06, 09, 10, 12.2 |
| 39 | Savegame/Cache-Migration | 03.7, 12.1 |

## Freigaberegeln
- Vanilla ist Standard, ursprüngliche Klimaroutine und Biome bleiben bei neutralen Einstellungen unangetastet. RP2 ist getrennte Auswahl; seine Normalwerte müssen ebenfalls ausgewogene Welten liefern, nicht zwingend dieselben Vanilla-Biome. Keine künstliche Quotenerzwingung.
- Vor jedem AP Originalsource/Assets und echte 1.7-API prüfen, vorhandenen MH-Code wiederverwenden, Änderungen auf GitHub in getrennten Branches/PRs. Keine Schreibzugriffe auf Nutzer-Referenzordner. Referenz-DLLs privat.
- Jede Teillieferung: dokumentierte Tests (portable, echte DLLs und soweit nötig Ingame), Version, bekannte Einschränkungen, Installations-ZIP nur wenn tatsächlich installierbar; kein Austausch der bestehenden Mod ohne Zustimmung. Separate Testpakete klar benennen.
- Funktionsparität ist erst nach vollständiger Datei-/Feature-Gegenprüfung nachgewiesen, nicht schon mit dieser Planung. Lizenz CC BY-NC-SA 4.0, MMF und Drittassets separat prüfen. Fehlende Originalfunktionen explizit nachtragen, keine verdeckte Streichung.
- Nächste Implementierung: AP09.1; AP03.7-Save/Load-Abnahme noch offen. Keine automatische Aufhebung der RP2-Release-Gates.
