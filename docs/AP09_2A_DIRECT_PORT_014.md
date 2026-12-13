# AP09.2a – RP2-Direktport 0.1.4 experimental

Basis MH `3ee9ee7b5c78bf8c5e44f33d0b886a40469033e8` (0.1.3, PR #23), RP2 `4c070862e59fb4fef1393c183a2d808ea08f1def`. Originaldatei `Source/UI/Pages/Page_CreateWorldParamsRP.cs` (Git-Blob `ce253b99c820e11f35f8553bd3cfdc10e48d57f9`), `Source/Presets/WorldGen/WorldPreset.cs`, `Source/Utilities/UI/RandomWorldParameters.cs`, `Languages/English/Keyed/LanguageData.xml`, `Source/Core/Controller.cs`. Referenz: Übergabe und UMSETZUNGSPLAN_AP09.md vom 12.12.2026. **Experimenteller Testbuild, keine Ingame-Abnahme und kein freigegebener RP2-Generator.**

## Direkte Übernahme und notwendige Abweichungen

| Original | MH 0.1.4 | Nachweis/Grenze |
|---|---|---|
| DoWindowContents, DrawLeftColumnContent, CalculateLeftColumnHeight | Original-Zeichenmethoden und Reihenfolge, 150px Labels, 40px Schritt, Original-Scroll/Padding | 1.7-Build; Worldbuilder-Vorschau, Zusatzintegrationen und Sparse-Settlement-Warnung noch nicht portiert |
| DrawFactionPresetButtons | Original-Buttons, sichtbares Loaded-Label 18px oberhalb, Tiny, rechtsbündig und hellgrau; vorhandene MH-Menüs und Profilspeicher | Rechte Spalte konstant 20px tiefer, damit Label nicht bei y=-13 clippt; tatsächliche Darstellung offen |
| Native Slider und Label-Helfer | Original Enum-Switches, Widgets-Aufrufe und Schrittweiten mit Harmony-Feldadaptern | Keine publicized Assembly nötig; kein globaler SurfaceDef-Schreibzugriff |
| Übersetzung | Aus Original-Englisch übernommene Schlüssel/Texte in MH.RP2-Namensraum; native Texte bleiben RimWorld-Übersetzungen | Englisch-Fallback; weitere Sprachdateien/echte deutsche UI später prüfen |
| Randomize und WorldPresetUtility | Original Reihenfolge, acht Standardprofile, drei Alpha-Biomes-Profile nur bei aktiver Mod, kein Custom; originaler Pollution-Curve und Mindestpopulation | Nur native freigegebene Felder; Coverage, SeaLevel, AxialTilt und andere gesperrte Werte bleiben unverändert; Faction-Control-Population nicht randomisiert |
| DoCustomBottomButtons | Originale sechs Slots und native Eckbuttons, Reset-Sound | Mittlere Slots bei schmalerem Fenster verkleinert; Advanced und Weltprofil-Default nicht freigegeben |
| Controller Patchregistrierung | Einzelne Harmony-Klassen, Fehler mit Klassenname | Anders als RP2 zwingend atomarer Rollback aller MH-Patches bei einem Fehler; keine Teilweltgenerierung |
| Name und Gitter | 0.1.3-Snapshot und Thread-Scope/Finalizer beibehalten, Name im GenerateWorld-Postfix | Nur Grid 6–8, Coverage 100%; kein Eingriff in native CanDoNext |

Die Fraktionsprofilanzeige erscheint nur bei einer noch exakt passenden Auswahl. Der Delete-Button fragt den bestehenden Store höchstens einmal pro Sekunde ab; Menüaktionen melden Lesefehler. Die Mod-Erkennung für Faction Control sperrt die Populationsbearbeitung, behauptet aber keine funktionsfähige Integration (AP11). Unfertige Klima-, Biome-, Weltprofil- und Integrationsfunktionen bleiben gesperrt. Kein RP2-Backend aus dem Staging eingebunden. Die übrigen Originalmethoden (Profile, Einstellungen, CanDoNext-Zusätze, Kompatibilitätsmodule) werden in den entsprechenden nachfolgenden APs direkt portiert, nicht als abgeschlossen gewertet.

## Prüfnachweis und Abnahme

- Privater .NET 10.0.100 Build mit echten bereitgestellten 1.7-Referenzen und `-warnaserror`: 0 Fehler, 0 Warnungen.
- 32 Fraktionsprofiltests und 166 IL-/Patch-Vertragstests bestanden; erweitertes echtes API-/Lifecycle-Audit PASS. Keine Welt im Arbeitscontainer erzeugt.
- Vollständige externe Harmony-Registrierung weiterhin nicht freigegeben: `com.rlabrecque.steamworks.net.dll` fehlt; mögliche weitere transitive Referenzen offen. Keine selbstgebauten Ersatz-DLLs.
- Öffentliches GitHub CI prüft portable/stub/regeln und Policy, nicht den echten Game-DLL-Build. Kein Upload proprietärer Referenzen.
- Mac-Abnahme: alte MH-Version sichern, RP2 deaktivieren, 0.1.4 in neuen Wegwerfwelten testen. Screenshot oben und unten mit identischer Skalierung, sichtbare geladene Profilbeschriftung, Seed-/Name-Buttons, Random, Reset, Zurück/Weiter, Fraktionsprofile, gesperrte Optionen, Gitter 6/7/8 und Weltname im Spiel/Save; Player.log prüfen. Weitere Mods separat. AP03.7 Scribe-Test bleibt separat offen.

## Lizenz und Arbeitsweise

Direkt übernommene/angepasste RP2-Teile (Kothliim, Originalcommit oben) unter CC BY-NC-SA 4.0, siehe RP2-LICENSE.md. Eigener MH-Code unter MIT. Originalquellen, Assets und Game-DLLs bleiben unverändert; ausschließlich isolierte Arbeitskopien. `main` bleibt bis zur Abnahme unverändert. Nächste Schritte: `UMSETZUNGSPLAN_RP2_DIREKTPORT.md`.
