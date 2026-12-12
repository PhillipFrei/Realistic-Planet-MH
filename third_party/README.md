# Quellcode-Herkunft / Portierungsvorbereitung

In AP 02 werden **keine RP2-Quelldateien, MMF-Dateien, Defs, Texturen oder DLLs unkontrolliert kopiert**.

- Eigenständiger, bereits funktionierender MH-Code liegt unter `Source/` (MIT-Lizenz, bestehende Copyright-Hinweise bewahren).
- RP2-Referenz: [Koth-87/RP2-Public](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def); Lizenz CC BY-NC-SA 4.0, Copyright Kothliim 2026.
- RP2s `Source/MMF/` ist laut RP2-Metadaten ein **Fork** eines ursprünglich fremden Frameworks. Ursprüngliche MIT-Lizenz/Autor [nozomemu/MapModeFramework](https://github.com/nozomemu/MapModeFramework/blob/7fcbf7bf9a6ebbe28fecfa0211bae2bab8bbe70d/LICENSE) ist verifiziert (Copyright 2024 nozomemu); beim späteren Kopieren sowohl MIT-Text/Attribution als auch RP2-CC-BY-NC-SA-4.0-Hinweise bewahren, weitere Asset-/Contributor-Rechte separat prüfen.
- Geplante spätere Quell-Staging-Zone: `third_party/RP2/`, **nicht Teil der bestehenden `Source/*.csproj`-Kompilierung**, bis ein überprüfter 1.7-Port vorliegt.
- Eigene Anpassungen an RP2: getrennt versionieren, ursprünglichen Dateipfad/Commit pro Datei erhalten; CC BY-NC-SA 4.0 und Änderungskennzeichnung sicherstellen.
- `1.6/Assemblies/*.dll` und proprietäre Spielreferenzen niemals öffentlich importieren. Aus `1.6/Defs` nur von der Lizenz tatsächlich erfasste XML-Inhalte getrennt und nach einer 1.7-Def-Prüfung übernehmen.
- Der installierbare Mod-Ordner muss `RealisticPlanetMH`, die Paket-ID `mh.realisticplanetmh` heißen. Keine gleichzeitige Aktivierung mit `koth.RealisticPlanets2`.

Die Entscheidung, ob der Port als zusammengeführte CC-BY-NC-SA-4.0-Veröffentlichung oder als getrennte Komponenten mit gesonderten Notices ausgeliefert wird, ist **vor der ersten tatsächlichen RP2-Codeübernahme** abzuschließen. Bis dahin bleibt die vorhandene MH-0.1.0-Basis unter ihrer MIT-Lizenz.

## AP 03.1 – Erster kontrollierter RP2-Import

Unter `third_party/RP2.Portable/` liegt nun **ein kleiner adaptierter Teil** der ursprünglichen RP2-Astronomie (Achsneigung, Jahresmittel-Insolation und Sonnenwenden), als separates `net10.0`-Projekt mit eigenem `LICENSE.md`/ `NOTICE.md`. **Diese Dateien sind CC BY-NC-SA 4.0, nicht Teil der MIT-lizenzierten MH-Originalquellen.**

Das bisherige `Source/RealisticPlanetMH.csproj` referenziert die Bibliothek nicht. CI prüft die Quellherkunft, das gesperrte RP2-Release-Gate und die isolierten Mathematiktests. Die ursprüngliche MMF-Fork-Implementierung, die komplette RP2-Klimapipeline und RP2-Assets sind weiterhin **nicht** importiert.

## AP 03.3 – Private Game-Boundary

`staging/Rp2Bridge/` enthält den neu geschriebenen **RimWorld-1.7-Spieladapter** für den CC-BY-NC-SA-4.0-RP2-Datenkern. Der Adapter ist **nicht** Teil von `Source/RealisticPlanetMH.csproj` und wird deshalb derzeit nicht ausgeliefert. Er liest Original-Tiles nur, bindet `WorldComponent`-Metadaten und portable Daten an dieselbe Welt und hält das RP2-Backend auf `false`. Ein Saveheader persistiert **keine** Klima-Arrays. Build und Fake-World-Tests stehen in [AP03.3](../docs/AP03_3_RIMWORLD_1_7_BRIDGE.md). Keine Urheberrechtshinweise der RP2-Kernquellen entfernt.

