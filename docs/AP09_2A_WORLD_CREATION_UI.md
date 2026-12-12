# AP09.2a – RP2-Hauptseite, experimenteller Build 0.1.3

Basis MH `8a2ee594caa63e26e197f0c9b194fdff1d178f59`; Original RP2 `4c070862e59fb4fef1393c183a2d808ea08f1def`. Plan A1–A3 der Übergabe vom 12.12.2026. **Implementierung zur Mac-Abnahme, keine abgeschlossene visuelle oder funktionale RP2-Parität.**

## Architektur und API

Die echte Assembly-CSharp 1.7 bestätigt eine nicht versiegelte `Page_CreateWorldParams` mit öffentlichem Konstruktor, virtuellen PreOpen/PostOpen/DoWindowContents/PageTitle, protected virtual CanDoNext; Reset ist öffentlich, ResetFactionCounts privat. Die nativen Felder sind privat (pollution öffentlich). PreOpen ruft Reset nur vor initialized auf. Reset ersetzt die Fraktionsliste und speichert initialFactions. `Page.GetMainRect` beginnt bei y=45; StandardSize 1020×764; BottomButSize 150×38. StitchedPages akzeptiert IEnumerable<Page>, verbindet prev/next selbst. `CanDoNext` plant den privaten Callback `<CanDoNext>b__20_0`, dessen IL genau einmal GenerateWorld mit den nativen Feldern aufruft und danach Game.World setzt. WorldInfo.name ist öffentlich und in ExposeData nativ gespeichert.

`Source/UI/WorldCreationPage.cs` ersetzt nur frische exakte Vanilla-Seiten in StitchedPages, nicht fremde Subklassen oder Tutorialseiten; nextAct bleibt erhalten. Keine zusätzliche WindowStack-Ersetzung: direkt erstellte native/third-party Seiten bleiben im bisherigen Fallback und werden beim ersten PreOpen protokolliert. Alte Render-Transpiler betreffen nur den Basismethodenpfad; die neue Seite ruft diesen nicht auf. Fremde Base-Aufrufe erhalten weiterhin die bisherige Abdeckungs-/Profil-Fallback-Integration. Kein Eingriff in native CanDoNext, DoNext, GameComponent-Initialisierung oder zweite Weltgenerierung. Progression-Storytellers-Reihenfolge als HarmonyBefore wie RP2, jedoch noch nicht im Spiel getestet.

Nativer Seed, Klima, Population, LandmarkDensity und Pollution bleiben authoritative Page-Felder. Name/Gitter und linke Scrollposition leben pro Page. Native Reset-Postfix setzt Zusatzfelder zurück; initialer Fraktionsdefault wird nur beim ersten PreOpen angewendet, späterer Reset stellt ihn bewusst wieder her. Snapshot des Namens/Gitters wird am Beginn des echten asynchronen Callbacks auf dessen Thread gebunden und per Finalizer zurückgesetzt. Der bestehende GenerateWorld-Hook verwendet das Gitter; der Name wird nach der nativen Generation, vor Game.World-Zuweisung, in WorldInfo gesetzt; leer/Whitespace lässt nativen Namen unverändert. Kein Eingriff in Defs. Während einzelner Generatorstufen bleibt der native automatisch erzeugte Name sichtbar; weitergehender Namensvertrag in AP04. Gitter 6–8, 100 % Coverage und bestehende Grid-/Settlement-Guards unverändert. RP2-Gate bleibt geschlossen.

## Akzeptanzmatrix (statisch, nicht Ingame)

| Originalfunktion | Implementierung | API/Build | Backend | Mac-Abnahme / Grenze |
|---|---|---|---|---|
| DrawLeftColumnContent / DoWindowContents | 20px Spaltenabstand, 24px Padding, 150px Labels (adaptiv), 30px Zeilen/40px Schritt, native ScrollView, unabhängige rechte Liste | Kompiliert; native Rect-API geprüft | native Felder | Vergleich 22.21.04/08 offen |
| Name, Seed, getrennte Randomize-Buttons | pro Page, NameGenerator, GenText | Signaturen/Build | Name nach GenerateWorld, Seed nativ | manuell/automatisch, Save/Load offen |
| Scale, Coverage | 6–8 pro Page, Coverage fest 100% | GenerationContext, bestehende Grid-Tests | tatsächlich verwendet, Weltvertrag im Log | 5–11/variable Coverage erst AP04 |
| Rainfall, Temperature, Population, Landmarks, Pollution | 7 native Enum-Werte, Normal=3; Odyssey/Biotech-gated; 5%-Pollution-Schritte | echte API | native Generation | DLC-/Fremdmod-Test offen |
| WorldGen presets | Save/Load/Delete sichtbar gesperrt | kompiliert | kein Apply | AP09.2b |
| Sea level, Axial tilt, Mountains, Densities, Caves, Insects | Originalreihenfolge und neutrale, gesperrte Werte; GL/VFEI-ID-bedingte sichtbare Platzhalter | kompiliert | keine Wirkung | AP04/05/07/08/11; keine Drittmod-API behauptet |
| Faction preset header | y=5 nativ (right.y-40), vier 28px Buttons, 5px Abstand; native Liste 24px schmaler | native renderer, 32 portable Tests | alte Profile unverändert; geschützte/unsichtbare initiale Fraktionen nicht entfernbar per Profil; Loaded-Anzeige nur bei passender Auswahl | Loaded-Name als Tooltip, da originale y=-13-Zeile clippt; Szenario-/Modtests offen |
| Footer | native Zurück/Generieren, Advanced gesperrt, Reset/Clear, Random planet, freier Integrationsslot | native helper geprüft | Reset/Random nur freigegebene Felder; RP2-Preset-Auswahl projiziert auf native Klima/Population und original gewichtete Pollution | keine Worldbuilder-Vorschau, Settings-/Biome-Dialoge und Integrationsmenüs erst spätere APs |
| Navigation/Reset/Async | native Lifecycle, genau ein callback-Hook, Scoped Finalizer | 156 IL-/Patch-Verträge | kein globaler wartender Draft | tatsächliche Registrierung, Back/Next, Doppelklick, Abbruch und fremde Pages offen |

## Testnachweis

- Übergabemanifest: 146 Dateien SHA-256 und Größe bestätigt; sieben SDK-Artefakte rekonstruiert, Original-SHA256 bestätigt. SDK .NET 10.0.100.
- Unveränderte 0.1.2-Baseline: 0 Fehler/0 Warnungen, 29 Profil- und 149 IL-Checks bestanden.
- 0.1.3 private Kompilation mit echten mitgelieferten Assembly-CSharp/Waylith/UnityStubs/Harmony: 0 Fehler/0 Warnungen bei `-warnaserror`; erweitertes Mono.Cecil API-Audit PASS; 32 Profiltests und 156 IL-/Patch-Checks PASS. Keine Welt im Container generiert.
- Externer vollständiger Harmony PatchAll weiterhin blockiert durch fehlendes `com.rlabrecque.steamworks.net.dll` beim bestehenden GenerateWorld-Ziel; nicht als Erfolg ausgeben. Keine Stubs dafür verwendet.
- Public GitHub-CI prüft Policy, portable und Stub-Regressionstests; kein Upload proprietärer DLLs. Mac-Runtime/Screenshot-Freigabe ist Voraussetzung für AP09.2a-Abnahme. AP03.7 realer Scribe-Roundtrip weiterhin offen.

## Mac-Test (neue Wegwerfwelten)

1. RP2 deaktivieren; MH-Ordner sichern und durch 0.1.3 ersetzen. Harmony + Core/DLCs zuerst, weitere Mods separat. Kein Scribe-Testmod parallel. Keine wertvollen Spielstände verändern.
2. Welt erstellen: beide Scrollpositionen gegen Sollbilder 22.21.04 und 22.21.08 bei gleicher Skalierung vergleichen. Faction-Buttons auf Titelhöhe, Liste/Scrollbar und Footer prüfen; gesperrte Werte dürfen sich nicht ändern.
3. Namen eingeben, Seed unabhängig randomisieren, Gitter 6/7/8 testen; Fraktionsprofil speichern/laden, Auswahl ändern (Loaded-Tooltip verschwindet), Reset/Clear, Default, neue Page und Zurück/Weiter. Native Regen-/Temperatur-/Population-/Pollution-Regler prüfen. Generierung und Logvertrag prüfen; Weltname im Spiel und später im Save prüfen.
4. Separat mit Geological Landforms und weiteren Mods; mögliche inkompatible Page-/Renderer-Hooks, kleine UI-Größen und Tutorialpfad prüfen. Player.log, Screenshots oben/unten, verwendete Einstellungen sichern. Keine Behauptung vollständiger Parität vor diesem Nachweis.

## Herkunft / Lizenz

`Source/UI/WorldCreationPage.cs` ist eine modifizierte Layout-/Verhaltensanpassung aus Kothliims RP2 (Copyright 2026), [fixierter Original-Commit](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def), Originalpfade `Source/UI/Pages/Page_CreateWorldParamsRP.cs`, `Source/Patches/UI/Patch_PageUtility_StitchedPages.cs`, `Source/Presets/WorldGen/WorldPreset.cs`, `Source/Utilities/UI/RandomWorldParameters.cs`. Anpassung: eigene native Feldadapter, per-Page-Zustand, scoped Grid/Name, deaktivierte nicht verfügbare Optionen, keine RP2-Generatorhooks. Abgeleitete UI-Anteile unter [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/legalcode), bestehender eigenständiger MH-Code weiter MIT. Keine Originalassets/Spiel-DLLs übernommen. Quellen im [Entwicklungsbranch](https://github.com/PhillipFrei/Realistic-Planet-MH/tree/ap09-2/rp2-world-creation-ui); RP2-Lizenz in Mod-ZIP.
