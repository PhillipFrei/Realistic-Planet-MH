# Realistic Planet MH 0.2.0 experimental – vollständiger RP2-Erstbuild

Datum: 13.12.2026. **Testversion für neue Wegwerfwelten, keine Freigabe für bestehende Spielstände.**

## Herkunft und Umfang

- MH-Fallback 0.1.6: `296af415a36813c55d17851e2e232b6204f68dd1` (unverändert).
- RP2: Kothliim, https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def ; CC BY-NC-SA 4.0, siehe LICENSE.md. MMF-Original: nozomemu, MIT, https://github.com/nozomemu/MapModeFramework/blob/7fcbf7bf9a6ebbe28fecfa0211bae2bab8bbe70d/LICENSE ; MIT-Text beiliegend. Weitere Fremdasset-/Contributor-Herkunft vor öffentlichem Release prüfen.
- Originalarchiv: 363 Dateien gegen Git-Blob-Inventar abgeglichen. In GitHub 361 Originaldateien (228 C#) mit exakten Blob-SHAs; zwei alte 1.6-DLLs ausgeschlossen. Originaltexte, Texturen, Defs und XML-Patches unverändert, XML syntaktisch geparst. Keine alten oder fremden Spiel-DLLs im Installationspaket.
- 215 Original-C#-Dateien byteidentisch, 13 geändert (Mod-/Harmony-ID, isolierte RP2-Profil-/Exportpfade, Startup-Patchdiagnose), ein neues AccessChecks.cs. Originale Projektdateien im Upstream-Baum erhalten. Private .NET-10-Projekte werden reproduzierbar in einer Arbeitskopie erzeugt. Originale Assemblienamen und Namespaces bleiben für Typweiterleitung/Kompatibilität erhalten. Package-ID mh.realisticplanetmh; Mod-Ordner RealisticPlanetMH; alte Workshop-ID entfernt; Ladeordner 1.7. Kein gleichzeitiges Laden von RP2, altem MH oder eigenständigem MMF.
- Private, kopierte 1.7-Assembly-CSharp (1.7.9833.26819, .NET 10) per Cecil für den Compiler publicized, analog zu RP2s Krafs.Publicizer. Originalspiel-DLLs nicht geändert. Assembly-CSharp referenziert UnityStubs und Waylith. Scope des neuen IgnoresAccessChecksTo-Attributs nur Assembly-CSharp. Laufzeitwirksamkeit im Spiel noch nicht nachgewiesen. Die publicized Referenz niemals installieren.

## Nachweis

.NET SDK 10.0.100, Linux x64; privater Build mit bereitgestellten 1.7-DLLs, -warnaserror: Hauptprojekt 0 Fehler/0 Warnungen, MMF-Shim 0 Fehler/0 Warnungen. Cecil-Audit gegen nicht publicized Originalreferenzen: 269 Typ-, 683 Memberreferenzen auflösbar, 22 nicht öffentliche Spielmember, 45 Harmony-Patchklassen, 45 auflösbare Type-Forwarder, 0 nicht auflösbare direkte Referenzen. Statische Prüfung ist kein Laufzeittest; reflektionsbasierte Harmony-Ziele, Patch-Prepare, Initialisierung, XML-Def-Bindings und Generatorwirkung sind im Spiel zu prüfen. Die ARM64-Steamworks-Datei wurde für die Kompilation/Metadatenanalyse genutzt, nicht als ausführbare x64-Laufzeit. Keine externe vollständige Harmony-Registrierung. Keine öffentliche Übertragung der Spielreferenzen.

## Test auf Apple M3

1. RimWorld schließen. Altes RealisticPlanetMH-Verzeichnis (0.1.6) sichern. Den Ordner vollständig ersetzen, nicht zusammenführen. Original RP2 und standalone Map Mode Framework deaktivieren. Test zunächst nur mit Harmony, Core, DLCs nach Wunsch und MH, keine anderen Weltgeneratoren. Bestehende Spielstände nicht öffnen oder überschreiben.
2. Spiel starten, Modname und Version prüfen. Player.log nach `[Realistic Planet MH 0.2.0]` durchsuchen. Erwartet: Patchklassen-Zusammenfassung mit `failed=0`; `skipped` kann abhängig von DLCs/Mods normal sein. Zusätzliche Fehler im Log ebenfalls prüfen; selbst `failed=0` allein genügt nicht zur Abnahme.
3. Neue Wegwerfwelt erstellen: alle Hauptdialoge und Advanced Climate/Biomes/Einzelbiomeditor, Profile und Misc. prüfen. Zunächst kleine volle Welt (Grid 7) und festen Seed nutzen. Welt generieren, Karte ansehen, Kolonie beginnen, neuen Testsave speichern und erneut laden. Player.log, Screenshots und ggf. Testsave für nächste Analyse bereitstellen. Keine neuen Modkombinationen im ersten Lauf.
4. Vorhandene Original-RP2-Profile und alte MH-Profile nicht automatisch übernehmen. Der Erstbuild verwendet getrennte Ordner RealisticPlanetMH_RP2_*. Originale Profile werden weder geändert noch migriert. Profilimport, Vanilla/RP2-Umschalter, per-Welt-Scope und Altspielstandmigration sind Phase 0.3.x. Der Erstbuild nutzt RP2s Originalgenerator und dessen globale Einstellungen; kein MH-Vanilla-Modus.

## Nächste Abnahme

0.2.x: tatsächliche Laufzeitfehler beheben, Originalfunktionalität und 39 Funktionsgruppen mit kontrollierten Seeds und DLC-/Mod-Matrix prüfen. Originale optionale Integrationen können von RP2-Package-ID abhängen; gesondert testen. 0.3.x: MH-Features/Migration erst nach Originalabnahme. Altes MH und main bleiben unverändert.

Quellcode/Portskripte: https://github.com/PhillipFrei/Realistic-Planet-MH/tree/rp2-full-port/rw1.7/full-port ; originaler Quellbaum upstream/RP2. Vollständiges Quell-ZIP enthält beide Originalprojekte, Originalressourcen und Erzeugungsskripte. Private Buildreferenzen und SDK müssen gesondert bereitgestellt werden.
