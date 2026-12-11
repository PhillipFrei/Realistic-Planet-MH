# AP 01 – Referenzinventar und tatsächlicher Prüfstatus

**Aktueller Abschluss:** Die hier historisch noch offene API-Prüfung wurde inzwischen bestanden; siehe [API-Bericht](AP01_API_VERIFIED.md) und [Abschlussentscheidungen](AP01_ENTSCHEIDUNGEN.md). Die folgenden Befunde dokumentieren den vorherigen Inventarstand. Laufzeittests bleiben offen.

**Prüfstand: 11.12.2026 (aktualisiert nach Übermittlung der Harmony-1.7-Dateien).** Alle unten als vorhanden markierten Dateien wurden **ausschließlich gelesen**, nicht in den Quellverzeichnissen verändert. Der Zugriff auf freigegebene Ordner auf dem Mac ist **nicht** nachgewiesen; die folgenden Befunde stammen aus hochgeladenen Dateien und aus öffentlichen GitHub-Quellen.

## A. Geprüfte hochgeladene Referenzen

| Quelle | Tatsächlich geprüft | Ergebnis / Einschränkung |
| --- | --- | --- |
| `Archiv.zip` | `Version.txt`, `Contents/Info.plist`, DLL-/DLC-Verzeichnis | **RimWorld 1.6.4871 rev595**; Bundle-Info `CFBundleShortVersionString=1.6`. Enthält `Contents/Resources/Data/Managed/Assembly-CSharp.dll` sowie Core, Royalty und Biotech. **Kein Nachweis für 1.7.** |
| `Assembly-CSharp.dll` / `Assembly-CSharp(1).dll` (separat) | Aktuelle Dateien gelesen; PE/.NET-Format, Hash und eingebettete Versionszeichenfolge geprüft | Beide Dateien sind byteidentisch (SHA-256 `4957abfe8a95520371d3559cda67308e31442277b2a5bbe659410ea8250fdbeb`) und 15.644.672 Bytes groß. Die eingebettete Versionszeichenfolge lautet **`1.7.9833.26819`**. Damit **RimWorld-1.7-Hauptassembly nachgewiesen**, aber noch keine API-/Laufzeittests. Die Archiv-DLL ist eine andere, älter wirkende Datei (15.767.552 Bytes). |
| `Unitydlls.zip` | ZIP-Mitglieder | Enthält zahlreiche Unity-Assemblies inkl. UnityEngine-Module; zugehörige RimWorld-1.7-Version nicht verifiziert. |
| `3689625011(1).zip` | `About/About.xml`, `LICENSE.md`, Mitgliedsliste | `Realistic Planets 2.1`, Autor-Eintrag „Not Me“, `supportedVersions=1.6`, Paket-ID `koth.RealisticPlanets2`, zwei vorkompilierte Assemblies (`Realistic_Planets_2.dll`, `MapModeFramework.dll`), **kein Source-Ordner**. Enthält MIT-LICENSE; Herkunft und vollständige Weiterlizenzierung fremder Codebestandteile sind nicht abschließend verifiziert. |
| `ModsConfig.xml` | gesamter Inhalt | `1.6.4871 rev597`, derzeit nur Core, Royalty und Biotech als aktive Mods gelistet; **keine belastbare vollständige Modliste** für Kompatibilitätstests. |
| `Player(20261119-212326).log` | RP2-/Borders-WorldGen-Zeilen | RP2 Klimamodell 39, Regen-Mediane 286–401 mm; Borders of the Rim erzeugte in mehreren Durchläufen 474–494 Siedlungen in 28 Homelands. Belegt früheres Verhalten, **nicht** MH und **nicht** RimWorld 1.7. |

| `0Harmony.dll`, `HarmonyMod.dll`, `HarmonyMod.RuntimeIL.dll` (erneut hochgeladen) | PE/.NET-Format, Dateigrößen, SHA-256 und Git-Blob-SHA-1 berechnet; gegen den offiziellen GitHub-Tree `pardeike/HarmonyRimWorld` unter `1.7/Assemblies/` abgeglichen | **Alle drei Dateien stimmen bytegenau mit den offiziellen Harmony-1.7-Assemblies überein**. Siehe Abschnitt F. |
| `Waylith.dll`, `UnityStubs.dll` | Beide aktuellen Dateien als PE/.NET-Assemblies gelesen, Größen/Hashes geprüft | `Waylith.dll`: 1.823.744 Bytes (SHA-256 `d85e755ce937e2af69f638afc820d3af1863092a5d7affab69caf69d009f187c`). `UnityStubs.dll`: 1.031.168 Bytes (SHA-256 `fffc170bbd6fbba8a215fed5b5bdc03d150acd2f7e01b910e4b389dc7eb3eb01`). Der eingebettete Quell-Fingerprint `49a0a97f145b899c176d099a9e22bf5654f42706` stimmt bei `UnityStubs.dll` und `Assembly-CSharp` überein; **starkes Indiz für zusammengehörige Referenzen**, nicht jedoch ein vollständiger Paketintegritätsnachweis. |

Wichtige Trennung: Das ältere Archiv enthält eine RimWorld-1.6-App; die **separat hochgeladene** `Assembly-CSharp.dll` belegt über ihre **eigene eingebettete Versionskennung** RimWorld 1.7. Die genaue Build-Zugehörigkeit von Waylith wird später bei der API-/Build-Prüfung abgesichert.

## B. Öffentlich geprüfte Quellreferenzen

1. Originalprojekt: https://github.com/Koth-87/RP2-Public — letzter abgefragter sichtbarer Commit vom **22.11.2026**, `4c070862e59fb4fef1393c183a2d808ea08f1def`.
2. https://github.com/Koth-87/RP2-Public/blob/main/LICENSE.md — CC BY-NC-SA 4.0 mit Namensnennung und ShareAlike, nicht kommerziell.
3. https://github.com/Koth-87/RP2-Public/blob/main/About/About.xml — deklarierte RimWorld-Versionen **1.6 und 1.7**. Dies ist eine *Metadatenangabe*, kein eigener Nachweis eines funktionierenden 1.7-Builds.
4. https://github.com/Koth-87/RP2-Public/blob/main/loadFolders.xml — auch unter `v1.7` wird bei RP2 das Verzeichnis `1.6` geladen.
5. https://github.com/Koth-87/RP2-Public/blob/main/Source/Patches/WorldGen/Patch_WorldGrid_RegisterPlanetLayer.cs — RP2-Gitteränderung für PlanetLayer.
6. https://github.com/Koth-87/RP2-Public/blob/main/Source/Patches/WorldGen/Patch_FactionGenerator_SettlementDensity.cs — RP2-Ausgleich der Siedlungsdichte.
7. https://github.com/Koth-87/RP2-Public/blob/main/Source/Patches/WorldGen/Patch_WorldGenStep_Terrain.cs — RP2 ersetzt Vanilla-Terrain-Generierung.
8. https://github.com/Koth-87/RP2-Public/blob/main/Source/Patches/Biomes/Patch_BiomeDef_Worker.cs — RP2 ersetzt Vanilla-Biomarbeiter.

## C. Fehlende / nicht nachgewiesene Voraussetzungen

- **RimWorld-1.7-`Assembly-CSharp.dll` nachgewiesen** (`1.7.9833.26819`); `UnityStubs.dll` trägt den gleichen Build-Fingerprint. Die vollständige 1.7-Referenzkette ist noch über Build/API-Prüfung abzusichern.
- **Harmony-1.7-Referenzen nachgewiesen** (`0Harmony.dll`, `HarmonyMod.dll`, `HarmonyMod.RuntimeIL.dll`, exakt identisch mit offiziellem 1.7-GitHub-Verzeichnis). Weiter offen: Prüfung der exakten **RimWorld-1.7-API-Signaturen** im tatsächlichen Build.
- Tatsächlich verfügbare, versionsgebundene Assemblies/Quellen von **Borders of the Rim** und **Geological Landforms**.
- Laufzeitumgebung mit **RimWorld 1.7**, auf der komplette Welten erzeugt, gespeichert und geladen werden können.
- Entscheidung über Projektlizenz: **eigenständig entwickelter Code** vs. nachweisbar lizenzkonforme direkte RP2-Codeübernahme. Keine RP2-Codeübernahme ohne Attribution/ShareAlike.

## D. Schutzregeln

- Originale freigegebene RimWorld- und Workshop-Ordner sind nur Lesereferenzen; weder Build noch Skripte dürfen sie verändern.
- Keine Game-DLLs oder proprietären Spiel-Assets in ein öffentliches GitHub-Repository committen.
- Builds und temporäre Arbeitskopien ausschließlich außerhalb der Originalverzeichnisse.
- Auch bei erfolgreichen Build-Logs niemals „in RimWorld 1.7 getestet“ behaupten, ohne Ingame-Durchlauf.

## E. Ergänzung nach erneuter Übermittlung am 11.12.2026

Die drei aktuellen DLLs sind im Chat ausführbar lesbar. Insbesondere belegt `Assembly-CSharp(1).dll` (identisch mit `Assembly-CSharp.dll`) die RimWorld-Version **1.7.9833.26819**. `UnityStubs.dll` teilt den eingebetteten Build-Fingerprint der Spielassembly. **Die Hauptassembly und die offiziellen Harmony-1.7-Dateien sind damit nachgewiesen.** Offen bleibt die exakte API-/Build-Prüfung. Bis ein Build und Ingame-Test erfolgen, wird keine vollständige 1.7-Kompatibilität behauptet.

## F. Harmony-1.7-Dateien – Prüfung am 11.12.2026

Quelle: https://github.com/pardeike/HarmonyRimWorld/tree/master/1.7/Assemblies

Der Git-Blob-Hash wurde aus den **tatsächlich hochgeladenen Bytes** berechnet und mit dem GitHub-Tree der offiziellen 1.7-Dateien verglichen. Alle drei Matches sind **exakt** (nicht nur übereinstimmende Dateinamen oder Größen):

| Datei | Größe | Git-Blob-SHA-1 | SHA-256 |
| --- | ---: | --- | --- |
| `0Harmony.dll` | 2.027.008 B | `d0de2ac9ec04f1366b5cc213943bf11754aa9540` | `7252fbe77bc96fcfb5e6aa446a4957f4547de312d889046fe3ec7d15f7f0fcf5` |
| `HarmonyMod.dll` | 17.920 B | `67b861f9a453e02744cc3525e7d883b136565efe` | `fa9e8b667d09ad5b4adf833ed18ebd5a6524fbb9362ed8568968eec7d7cbe801` |
| `HarmonyMod.RuntimeIL.dll` | 28.160 B | `6a4d6b3123a474b97cc2693266f9f67c4a539d73` | `e26903e93404f4b2967ad33e9cc086f35faa13545ae83d64d70f486502bdc5e3` |

**Bewertung:** AP-01-Blocker „Harmony-1.7-Referenz fehlt“ ist geschlossen. Dies beweist **keinen erfolgreichen RimWorld-1.7-Mod-Build** und **keinen Ingame-Test**. Die Game-API-Signaturen müssen in der Umsetzung überprüft werden.
