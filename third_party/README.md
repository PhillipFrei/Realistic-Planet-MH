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
