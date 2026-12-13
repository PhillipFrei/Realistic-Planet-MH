# AP01 – Verbindlicher Funktionsumfang 0.2.2 (Vanilla+)

Datum: 2026-12-13. Status: AP01 Spezifikation beschlossen; AP02–AP07 offen. Keine neue lauffähige Version aus diesem Dokument ableiten.

## Ausgangspunkt und Ziel

Basis MH 0.2.1: 44cc05c59999acbe06c3adc89d085d86d11cf060 (rp2-full-port/rw1.7). RP2 Original: 4c070862e59fb4fef1393c183a2d808ea08f1def. Frühere MH-Gittertechnik: 296af415a36813c55d17851e2e232b6204f68dd1. Neuer Branch vanilla-plus/0.2.2. main und RP2-Entwicklungszweig unverändert halten. Mod-Ordner RealisticPlanetMH, Package-ID mh.realisticplanetmh. Lizenz und Originalattribution beibehalten.

Benutzerziel: normale RimWorld-Planeten mit einstellbarer Planetengröße, bis 100% Abdeckung und komfortabler Profilverwaltung. Nicht das RP2-Klimamodell auf Vanilla kalibrieren. Die Spieltests zeigen stark trockene Verteilungen unter RP2; im neuen Log bei Seed paprika, Grid 7, 100%, Regen/Temperatur Normal: Regenmedian 366 mm, AI-Median 0.44, 30.09% Nicht-Ozean-Tiles RP_ColdDesert/Desert/ExtremeDesert, 19.02% TemperateForest/BorealForest/TropicalRainforest. Vergleich mit mehr Regen UND höherer Temperatur ist kein isolierter A/B-Test. Gebirgsanteile wurden bislang nicht gemessen. Keine feste Vanilla-Biomquote aus diesen Messungen ableiten.

## AP01.1 Funktionsvertrag

MUSS: native RimWorld-1.7-Algorithmen für Elevation, Wasser/Land, Hilliness, Temperatur, Niederschlag, Swampiness, Biomwahl, Flüsse, Seen, Straßen, Siedlungen, Mutatoren, Jahreszeiten und Pflanzenverhalten. Andere aktive Mods dürfen ihre eigenen Änderungen weiterhin anwenden. MH darf keine RP2-Biome zusätzlich in den Vanilla-Kandidatenpool einbringen und keine Vanilla-/DLC-/Fremdmod-Def-Eigenschaften verändern. Keine Anpassung der Regen- oder Gebirgsverteilung, keine künstlichen Quoten, keine Siedlungsdichteskalierung im Vanilla-Standardmodus.

MUSS: vorhandene Welterstellungsoberfläche, Seed, Planetenname, native Temperatur-/Regen-/Bevölkerungs-/Landmark-/Pollution-Regler (DLC-/Mod-Bedingungen beachten), Fraktionsauswahl, Fraktions- und Weltprofile, direkte Lesbarkeit alter RP2-Profile. Einstellungen auf neue Welt beschränken; keine globalen Def-Änderungen. RP2-Klima-/Hydrologie-/Biom-/SeaLevel-/Mountain-/Astronomie-Regler nicht wirksam; klar inaktiv kennzeichnen, keine scheinbar funktionierenden Regler. RP2-Profile weiterhin lesbar; native Felder bewusst übernehmen, RP2-spezifische Daten verlustfrei erhalten, explizit anzeigen, was ignoriert wird. Biomprofile lesbar/archivierbar, nicht auf Vanilla anwenden. Alte Profile nur lesen, ausschließlich in MH-Verzeichnisse schreiben; keine automatische Migration oder Überschreibung. Native MH-Profile mit Generator-Kennung und Schema-Version; Auto-Defaults dürfen keine RP2-Generierung aktivieren. Vorhandene 0.2.1-Profile und Legacy-Priorität erhalten.

SOLL: Kartenmodi, die ohne RP2-Daten und ohne Veränderungen an der Welt funktionieren, erhalten. Abhängige Kartenmodi klar sperren. Kein optionaler RP2-Generator im freigegebenen 0.2.2-Build. Originalcode als Referenz und für spätere isolierte Integration behalten.

## AP01.2 Sicherheitsgrenze

AP02 muss sämtliche RP2-Patchklassen, Kompatibilitätsmodule, StaticConstructorOnStartup, Mod-/Game-/WorldComponents, Def-Initialisierung, XML-Defs und XML-Patches auditieren. Explizite Allowlist für notwendige UI/Grid/Profile/Name/Diagnose-Patches, nicht nur Terrain-Prefix umgehen. RP2-Biome, Pflanzen und biomebezogene Fremdmod-XML-Patches nicht in Vanilla+-Paket laden, sofern nicht nachweislich neutral; originaler Quellbaum bleibt erhalten. Keine Umleitung von BiomeDef.Worker, BiomeWorker-Scoring, GL-Noise-Adaptern oder RP2-Runtime-Override-Zuständen. Keine implizite Fallback-Generierung mit gemischten Algorithmen. Bei fehlgeschlagenem Gittervertrag neue Welt klar als fehlgeschlagen kennzeichnen und nicht als erfolgreich freigeben. Zustand bei Fehler/Abbruch/erneuter Generierung aufräumen. Vorhandene RP2/MH-Spielstände nicht als kompatibel behaupten; keine Altspielstände überschreiben. Nur neue Testwelten bis Migration separat abgenommen ist.

## AP01.3 Geometrievertrag

Zielpalette Grid 5–11; vollständige Abdeckung je freigegebener Stufe; Teilabdeckung soll unabhängig einstellbar bleiben. Standard: 100% Abdeckung und native Standard-Gitterauflösung (aus echten 1.7-Referenzen bestätigen, nicht aus alten Annahmen). Erwartete Vollgitterzahl 10*3^n+2: 5=2432, 6=7292, 7=21872, 8=65612, 9=196832, 10=590492, 11=1771472. Die Formel ist ein Prüfvertrag, kein bereits getesteter Spielnachweis. Frühere MH-PlanetRules akzeptieren nur bis 10; frühere UI erlaubte 6–8; frühere Prefixe erzwangen coverage=1 und viewAngle=180. AP03 muss diese Beschränkungen für die neue unabhängige Abdeckung prüfen/anpassen, nur Root-Surface im aktiven New-World-Scope verändern, keine Save-Rekonstruktion/zusätzliche PlanetLayer umskalieren. Physische Kugelradiusänderung ist nicht Ziel; Größe bezeichnet Gitterauflösung. Native ViewAngle/Geometrie für Teilabdeckung nicht durch pauschale 180 Grad ersetzen. Große Stufen 9–11 erst nach Leistungs-/Stabilitätsnachweis freigeben, Stufe 11 besonders prüfen. Keine Freigabe ungeprüfter Stufen. Ziel nicht exakte Biomquoten über Auflösungen hinweg.

## AP01.4 Abnahmekriterien (AP05/AP07)

T01 Baseline: identische RW-Version, DLCs, Modliste (außer MH), Szenario, Seed, native Gitterauflösung, Abdeckung, alle nativen Regler und Faktionen. Native 100%-Referenz ggf. ausschließlich mit geprüftem Geometrie-only-Testinstrument erzeugen, falls Standard-UI dies nicht anbietet. Erst dann Vergleich. Per Tile Elevation/Hilliness/Temperatur/Rainfall/Swampiness/Biome vergleichen; identische Werte bei identischer Geometrie als Ziel, Abweichungen erklären und unbeabsichtigte MH-Abweichungen blockieren. Keine RP2-Orchestrator-Ausführung und keine RP2-Worker im Vanilla+-Lauf.

T02 Größen/Abdeckung: für jede freizugebende Grid-Stufe 100%; mindestens drei feste Seeds für statistische Vergleiche (z.B. paprika, MH-Grid-02, MH-Grid-03), Teilabdeckung zusätzlich auf repräsentativen kleinen/nativen Gittern. Prüfe Tile-Zahl, Coverage, Nachbarschaften, gültige Tile-IDs, Schichten, Koordinaten, Klima/Reliefwerte, Wasser-/Landanteile und Biom-/Hilliness-Histogramme. Unterschiede durch Auflösung sind zulässig; systematische Artefakte untersuchen, keine künstlichen Schwellen als Beweis. Messung Laufzeit/Speicher und Warnung/Grenze. Nicht jede Zielstufe ist automatisch Releaseumfang.

T03 Profile: Original RP2 und MH-Dateien in separaten Testkopien; Laden, Namenskollision, MH-Speichern, Überschreiben, Löschen, Original-SHA unverändert, Auto-Default, RP2-Felder sichtbar inaktiv, wiederholte Generierung ohne Leckage. Native Werte tatsächlich an WorldGenerator übergeben. Test echte Scribe-Roundtrips auf Mac, nicht nur synthetische XML.

T04 Spiel: neue Welt, Startgebiet, Fraktionsbasen, Straßen/Flüsse, Kartenansicht, Kolonie, Save/Reload, zweite Welt mit anderer Größe, Abbruch und Wiederholung; Core/Harmony minimal, DLCs, danach reale Modliste insbesondere Geological Landforms und Worldbuilder. Diagnose muss echte Mod- und Patchowner-Ausgaben, Gitter, Hilliness und Biomhistogramme, Klimaquantile und Fehler/Abbruch enthalten, ohne RNG oder Weltwerte zu verändern. Aktueller Log auf ARM64: 42 registriert, 3 übersprungen, 0 fehlgeschlagen unter 0.2.1; das belegt keine Vanilla-Isolation.

T05 Build: gegen echte 1.7-DLLs privat kompilieren, statische Referenz-/Patchverträge und Allowlist-/XML-Audit, GitHub-CI portable Tests. Keine Spiel-DLLs veröffentlichen. Kompilation/CI und tatsächliche Spielabnahme getrennt ausweisen. Installations-ZIP mit stabilem Mod-Ordner und Version; kein grüner Release-Status ohne tatsächliche Abnahme.

## AP01.5 Weiteres Vorgehen

AP02: Generatorentkopplung, Allowlist und Paketfilter, Vanilla-Def-/Worker-Vertrag. AP03: Gitter- und Coverage-Scope. AP04: UI und Profilverträge. AP05: automatisierte Prüfung, Diagnose und Testmatrix. AP06: private Kompilation, GitHub-CI und Test-ZIP. AP07: Mac-Spielabnahme. Erst nach AP07 optionalen RP2-Modus separat planen.

Quellen: Source/WorldPatches.cs und Source/PlanetRules.cs (MH 0.1.6); upstream/RP2/Source/Patches/WorldGen/Patch_WorldGenStep_Terrain.cs, Patch_WorldGrid_RegisterPlanetLayer.cs; upstream/RP2/Source/Patches/Biomes/Patch_BiomeDef_Worker.cs; full-port/STATUS_021.md; Benutzer-Player.log vom 13.12.2026 (21:00–21:10; nur Befunde, keine privaten Logdateien ins Repository). Originaldateien bleiben schreibgeschützt.
