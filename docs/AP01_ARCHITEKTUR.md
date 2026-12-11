# AP 01 – Architektur von Realistic Planet MH

**Status:** API-Prüfung abgeschlossen; siehe AP01_API_VERIFIED.md und AP01_ENTSCHEIDUNGEN.md. Historischer Entwurf unten; Runtime-Tests weiterhin offen.  
**Zielspiel:** RimWorld 1.7  
**Mod-Ordner:** `RealisticPlanetMH` (bei allen Releases unverändert)  
**Paket-ID (geplant):** `mh.realisticplanetmh` (neue Identität, nicht `Koth.RealisticPlanets2`)

## 1. Ziel / Nichtziele

Ein vollständig generierter, kleiner Planet soll sich hinsichtlich Klima, Temperatur, Niederschlag, Biomwahl, Hügeln, Bergen, Flüssen und Seen **genau wie Vanilla-RimWorld** verhalten.

| Bereich | Ziel |
| --- | --- |
| Planetabdeckung | Standard 100 %, vollständige Kugel |
| Gitter-Unterteilungen | Standard 7, optional 6 und 8 |
| WorldGen-Klima | unveränderte Vanilla-Routine |
| Biome/Mod-Biome | reguläre `BiomeDef.Worker`-Bewertung der jeweils aktiven Mods |
| Hügel/Gebirge | unveränderte Vanilla-Klassifikation |
| Flüsse/Seen | unveränderte Vanilla-Generierung |
| Siedlungen | kleine Welt darf nicht aufgrund der Tilezahl zu wenige Siedlungen erzeugen |
| Kompatibilitätsziele | Borders of the Rim, Geological Landforms |
| DLC | Core ohne zusätzliche Pflicht-DLCs; Royalty, Biotech testpflichtig; Odyssey optional nach Verfügbarkeit |

**Keine Ziele:** RP2-Klimasimulation reparieren, neue Biome einführen, neue Hydrologie erfinden, Map Mode Framework forkieren, neue Berg- oder Klimakarten-Modi entwickeln.

## 2. Begründung aus RP2-Quellcode (nur Lesereferenz)

1. `Source/Patches/WorldGen/Patch_WorldGenStep_Terrain.cs` ersetzt `WorldGenStep_Terrain.GenerateFresh` und führt bei Erfolg **nicht** die Vanilla-Routine aus (`return false`). Das wird **nicht** übernommen.
2. `Source/Patches/Biomes/Patch_BiomeDef_Worker.cs` ersetzt die Worker von 12 Vanilla- und 5 Odyssey-Biomen. Auch das wird **nicht** übernommen; es würde Vanilla-Biomverteilung widersprechen.
3. `Source/Patches/WorldGen/Patch_WorldGrid_RegisterPlanetLayer.cs` greift gezielt in die Gitter-Unterteilungen der Oberflächenebene ein. Die *Funktion* ist als Konzept relevant; eventuelle neue Umsetzung muss unabhängig erfolgen und gegen 1.7-Signaturen geprüft werden.
4. `Source/Patches/WorldGen/Patch_FactionGenerator_SettlementDensity.cs` skaliert `settlementsPer100kTiles` für kleine Planeten. Die *Problemstellung* ist relevant, aber Implementierung und Grenzwerte müssen neu geprüft werden.
5. `Source/Patches/WorldGen/Patch_FeatureWorker_MountainRange.cs`, `Patch_WorldGenStep_Rivers.cs`, `Patch_WorldGenStep_Lakes.cs` verändern Vanilla-Gelände und Hydrologie. Werden **nicht** übernommen.
6. RP2s große eigene Weltparameterseite (`Source/UI/Pages/Page_CreateWorldParamsRP.cs`) wird **nicht** übernommen. Die UI von MH bleibt minimal.

Referenzrepository (Stand: letzter dort sichtbarer Commit 22.11.2026): https://github.com/Koth-87/RP2-Public

## 3. Entwurf der Minimalarchitektur

### Komponente A – Größenwahl und Weltparameter

- Auswahl 6, 7, 8; Standard 7.
- 100 % Abdeckung vor Start der Generierung setzen oder durch echte auswählbare Vanilla-Option erreichen; API-Punkt erst nach 1.7-Referenzprüfung festlegen.
- Nur die **Oberflächen-Gitterunterteilungen** beeinflussen, nicht unterirdische/andere PlanetLayer.
- Keine dauerhafte Mutation gemeinsamer statischer `Def`-Werte; sicherer Scope, Restore/Finalizer auch bei Fehlern.
- Den gewählten Wert für Save/Load dokumentieren und beim Laden mit dem Weltgitter abgleichen.

Gitterformel aus RP2s Weltparameterseite (volle Kugel): `Tiles = 10 * 3^n + 2`:
- 6 = **7.292**
- 7 = **21.872**
- 8 = **65.612**

Diese Zahlen sind ein Gitter-Konsistenztest, **kein** Nachweis für erfolgreiches 1.7-Gameplay.

### Komponente B – Vanilla-WorldGen unverändert

- **Kein** Harmony Prefix auf `WorldGenStep_Terrain.GenerateFresh`, das Vanilla überspringt.
- **Kein** Ersatz von `BiomeDef.Worker`.
- **Kein** RP2-Rainfall-/Temperature-/Mountain-/River-/Lake-Patch.
- Möglichst keinerlei Änderung der Vanilla-Klimadaten je Tile.
- Zusätzliche Biome anderer aktiver Mods bleiben deren eigenes Verhalten; Kompatibilität in Tests prüfen.

### Komponente C – Settlement-Scaling

- Standardmäßig von Vanilla-Populations- und Fraktionsregeln ausgehen.
- Für kleine Welten gegebenenfalls das pro 100.000 Tiles definierte Siedlungssoll nur während der Erzeugung proportional ausgleichen.
- RP2 verwendet konzeptionell `3^(10-n)` mit Deckelung auf 27. Bei Größe 8 entspricht das 9, bei 7 entspricht es 27, bei 6 wäre ein ungekappter Ausgleich 81. Die pauschale RP2-Kappung auf 27 reicht für 6 daher ggf. nicht.
- Keine garantierte Siedlungszahl behaupten: Terrain, Küsten, platzierbare Tileanzahl, Bevölkerungsregler, DLCs und andere Mods beeinflussen das Ergebnis.
- Defensive Begrenzung auf verfügbare, tatsächlich besiedelbare Landfelder und vollständiges Restore nach WorldGen.
- Borders of the Rim darf seine Gruppierung vornehmen; doppelte Siedlungserzeugung oder konkurrierende Def-Änderungen in Integrationstests ausschließen.

### Komponente D – Bootstrapping, Fehlerbehandlung, Logs

- Eindeutige Paket-ID, klar deklarierte Abhängigkeiten und inkompatible Weltgeneratoren.
- Nur tatsächlich verwendete Harmony-Patches; 1.7-Methodensignaturen via Reflexion/Buildprüfung verifizieren.
- Debug-Log: Versionsinfo, Unterteilungszahl, Abdeckung, Gesamt-/Landtiles, Faction- und Settlement-Anzahlen, Laufzeit, unerwartete Fallbacks.
- Keine optionalen Debug-Telemetriedaten und keine versteckten Änderungen an WorldGen-Parametern.

## 4. Kompatibilitätsstrategie

| Kombination | Erwartung / Prüfung |
| --- | --- |
| Nur Core + Harmony + MH | Pflicht-Baseline für 1.7 |
| + Royalty + Biotech | Pflicht |
| + Borders of the Rim | Pflicht: Territorien, Hauptstädte, Siedlungsanzahl |
| + Geological Landforms | Pflicht: keine unerwarteten Überschreibungen der WorldGen- und Cave-Logik |
| + Borders + Geological | Pflicht: kombinierter Integrationstest |
| + RP2 / Planetsmith | Nicht gemeinsam aktivieren; als inkompatibel dokumentieren |
| + Odyssey | Optionaler Test nach Beschaffung legitimer 1.7-Referenzen |

**Hinweis:** Bis ein Lauf im Spiel bestätigt ist, sind dies Ziele und keine nachgewiesenen Kompatibilitätszusagen.

## 5. Qualitätssicherung / Testmatrix

Automatisierbare Tests:
- Build gegen **verifizierte** 1.7-Referenzen (keine 1.6-Assemblies als angebliche 1.7-Referenzen).
- Keine Harmony-Patches, die Vanilla Terrain-/BiomeWorker-/Hydrologie-Funktionen ersetzen.
- Unterteilungszahlen: 6/7/8, korrekte Zahl Weltfelder und genau die gewählte 100-%-Abdeckung.
- Fehlerpfade: Parameter-Restore nach Exception, mehrfache Weltgenerierung im selben Prozess, Save/Load.
- Siedlungs-Dichte-Logik: keine Division durch null, keine negativen Werte, kein globaler Def-State-Leak.

Laufzeittests:
- Mindestens 10 feste Seeds auf Größe 7, 100 % Abdeckung und denselben Klima-/Bevölkerungsparametern.
- Baseline ohne MH mit **demselben Gitter** als Vergleich, soweit reproduzierbar; sonst ausdrücklich nur Plausibilitätsvergleich.
- Biom-/Hilliness-Anteile, Wasseranteil, Siedlungen pro Fraktion, Hauptstadt-Positionen, Logfehler, Ladefähigkeit dokumentieren.
- Größe 6 und 8 als Smoke-Test; eine Welt je Größe speichern und wieder laden.
- Ein Build gilt nicht als Ingame-Funktionstest.

## 6. Bauprozess / Veröffentlichungen

- GitHub-Quellcode und Workflow für reproduzierbare Kompilierung.
- **Keine** urheberrechtlich geschützten RimWorld-/Unity-DLLs ohne entsprechende Rechte im öffentlichen Repository veröffentlichen.
- Referenzen bevorzugt über ein rechtmäßig verfügbares kompatibles Referenzpaket; andernfalls vom Nutzer bereitgestellte DLLs nur in einer nichtöffentlichen Buildumgebung nutzen.
- Die Windows-kompatible verwaltete Mod-DLL bleibt auf Apple M3 verwendbar, **wenn** RimWorld/Harmony-API und Runtime kompatibel sind; praktische Mac-Tests bleiben nötig.
- Installations-ZIP mit Ordner `RealisticPlanetMH/`, `About/About.xml`, Assemblies, Lizenz, Changelog.

## 7. Offene Architektur-Blocker

1. **RimWorld-1.7-Hauptassembly:** inzwischen nachgewiesen (`Assembly-CSharp.dll`, eingebettete Version `1.7.9833.26819`); `UnityStubs.dll` trägt den gleichen Build-Fingerprint. Vollständige Referenzkettenprüfung im Build bleibt offen; siehe `AP01_REFERENZEN.md`.
2. **1.7 API-Signaturen:** `WorldGrid.RegisterPlanetLayer`, `WorldGenStep_Terrain`, WorldCreation-/Faction-Patches und geänderte Felder müssen konkret geprüft werden.
3. **1.7-UI für Abdeckung und Größe:** minimalsten passenden Hook wählen, bevor Code geschrieben wird.
4. **Kompatibilitäts-Referenzen:** Borders of the Rim und Geological Landforms als tatsächliche aktuelle Versionen verfügbar machen/prüfen.
5. **Lizenz:** clean-room ohne RP2-Code bevorzugt; falls trotzdem RP2-Implementierung kopiert wird, CC BY-NC-SA 4.0 mit Attribution und ShareAlike einhalten; endgültige Projektlizenz vor AP 02 entscheiden.

**AP 01 ist dokumentiert. Sowohl die RimWorld-1.7-Hauptassembly als auch sämtliche offiziellen Harmony-1.7-Assemblies wurden geprüft und nachgewiesen. Offene Aufgabe bleibt die genaue Prüfung der 1.7-API-Signaturen und anschließend ein Build-/Runtime-Test. Ein funktionsfähiger Build ist noch nicht nachgewiesen.**
