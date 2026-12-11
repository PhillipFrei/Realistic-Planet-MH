# AP 01 – Referenzinventar und tatsächlicher Prüfstatus

**Prüfstand: 11.12.2026.** Alle unten als vorhanden markierten Dateien wurden **ausschließlich gelesen**, nicht in den Quellverzeichnissen verändert. Der Zugriff auf freigegebene Ordner auf dem Mac ist **nicht** nachgewiesen; die folgenden Befunde stammen aus hochgeladenen Dateien und aus öffentlichen GitHub-Quellen.

## A. Geprüfte hochgeladene Referenzen

| Quelle | Tatsächlich geprüft | Ergebnis / Einschränkung |
| --- | --- | --- |
| `Archiv.zip` | `Version.txt`, `Contents/Info.plist`, DLL-/DLC-Verzeichnis | **RimWorld 1.6.4871 rev595**; Bundle-Info `CFBundleShortVersionString=1.6`. Enthält `Contents/Resources/Data/Managed/Assembly-CSharp.dll` sowie Core, Royalty und Biotech. **Kein Nachweis für 1.7.** |
| `Assembly-CSharp.dll` (separat) | Datei existiert und Hash mit Archiv-DLL verglichen | Separat 15.644.672 Bytes, Archiv-DLL 15.767.552 Bytes; **nicht identisch**. Assemblierungs-Spielversion noch nicht belegt; darf **nicht als gesicherte 1.7-Referenz** behandelt werden. |
| `Unitydlls.zip` | ZIP-Mitglieder | Enthält zahlreiche Unity-Assemblies inkl. UnityEngine-Module; zugehörige RimWorld-1.7-Version nicht verifiziert. |
| `3689625011(1).zip` | `About/About.xml`, `LICENSE.md`, Mitgliedsliste | `Realistic Planets 2.1`, Autor-Eintrag „Not Me“, `supportedVersions=1.6`, Paket-ID `koth.RealisticPlanets2`, zwei vorkompilierte Assemblies (`Realistic_Planets_2.dll`, `MapModeFramework.dll`), **kein Source-Ordner**. Enthält MIT-LICENSE; Herkunft und vollständige Weiterlizenzierung fremder Codebestandteile sind nicht abschließend verifiziert. |
| `ModsConfig.xml` | gesamter Inhalt | `1.6.4871 rev597`, derzeit nur Core, Royalty und Biotech als aktive Mods gelistet; **keine belastbare vollständige Modliste** für Kompatibilitätstests. |
| `Player(20261119-212326).log` | RP2-/Borders-WorldGen-Zeilen | RP2 Klimamodell 39, Regen-Mediane 286–401 mm; Borders of the Rim erzeugte in mehreren Durchläufen 474–494 Siedlungen in 28 Homelands. Belegt früheres Verhalten, **nicht** MH und **nicht** RimWorld 1.7. |
| `Waylith.dll`, `UnityStubs.dll` | Dateiexistenz | Vorhanden; Relevanz oder 1.7-Tauglichkeit für MH nicht nachgewiesen. |

Wichtige Trennung: Das Archiv enthält eine RimWorld-1.6-App; dass die separat vorliegende `Assembly-CSharp.dll` andere Bytes hat, beweist **keine** Version 1.7.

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

- **Verifizierte RimWorld-1.7-Assembly-CSharp.dll** und zugehörige **1.7-Unity-/Game-Referenzen**.
- Nachweis der genauen 1.7-API-Signaturen und 1.7-kompatibler Harmony-Referenzen.
- Tatsächlich verfügbare, versionsgebundene Assemblies/Quellen von **Borders of the Rim** und **Geological Landforms**.
- Laufzeitumgebung mit **RimWorld 1.7**, auf der komplette Welten erzeugt, gespeichert und geladen werden können.
- Entscheidung über Projektlizenz: **eigenständig entwickelter Code** vs. nachweisbar lizenzkonforme direkte RP2-Codeübernahme. Keine RP2-Codeübernahme ohne Attribution/ShareAlike.

## D. Schutzregeln

- Originale freigegebene RimWorld- und Workshop-Ordner sind nur Lesereferenzen; weder Build noch Skripte dürfen sie verändern.
- Keine Game-DLLs oder proprietären Spiel-Assets in ein öffentliches GitHub-Repository committen.
- Builds und temporäre Arbeitskopien ausschließlich außerhalb der Originalverzeichnisse.
- Auch bei erfolgreichen Build-Logs niemals „in RimWorld 1.7 getestet“ behaupten, ohne Ingame-Durchlauf.
