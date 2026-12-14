# 0.2.3 AP06 – Installationspakete, experimentelle Vanilla+ Meeresspiegelversion

Stand 14.12.2026. Basis AP05 5f896cc0fc5d95acbf30549265038ea947ef6cc7. AP01–AP06 auf Implementierungs-/Prüfebene abgeschlossen; AP07 Spielabnahme und empirische Kalibrierung offen. Keine weiteren Generatoränderungen in AP06.

## Nachweise
- Frische .NET 10.0.100 Builds der Haupt- und Referenz-DLL gegen bereitgestellte echte 1.7-Referenzen, je 0 Fehler/0 Warnungen. Game Assembly-CSharp SHA256 4957abfe8a95520371d3559cda67308e31442277b2a5bbe659410ea8250fdbeb. Alle Referenzen nur gelesen.
- AP05 GitHub-CI (49386099346,49386099221) erfolgreich, vollständige Repository-Prepare-Kette und 481 portable Prüfungen. Direkter lokaler Download von GitHub im privaten Buildcontainer wegen DNS/Netzwerkzugriff nicht möglich. Lokaler privater Build verwendet den vorhandenen ausgelieferten 0.2.2-Quellcodeexport, gepinnte AP03-Eingabe-SHA256s, identische AP03-Overlay-Anker und blobverifizierte ElevationScope/NoiseHook, AP04-/AP05-Overlays. 18 Hauptquellen und csproj bytegleich zur lokalen AP05-Rekonstruktion, Haupt-DLL SHA256 identisch mit AP05. Die gesamte GitHub-Prepare-Kette wurde lokal nicht ausgeführt; die Komponenten des privaten Buildpfads vollständig separat ausgeführt.
- Lokal erneut 481 portable Prüfungen erfolgreich (273 Modul/Geometrie, 59 bisherige Profil-/Geometrie-Regressionen mit Schema-3-Erwartung, 87 neue Profile, 43 Diagnosen, 19 Vergleichstests). Tests und Skripte aus exakten Git-Blobs. Vollständiger 56-Punkte statischer API-/IL-Audit aus dem vorbereiteten 0.2.2-Audit plus unveränderter AP02-Erweiterung, 14 UI-/Profil- und 11 Diagnose-IL-Prüfungen erfolgreich (81 insgesamt). Alle 81 nach dem Entpacken der tatsächlichen Installations-ZIPs wiederholt bestanden.
- Sechs erlaubte Hauptmoddateien, vier Referenzmoddateien; CRC, bytegleiche DLL-Payloads, Package-IDs, Abhängigkeit Harmony, loadFolders, Version und 66 benutzte Übersetzungsschlüssel aus beiden gepinnten XML-Dateien geprüft; vier negative Paketprüfungen erfolgreich. Keine Spiel-DLLs, RP2/MMF-Generatoren, zusätzlichen Biome oder Defs enthalten.
- Keine RimWorld-Ausführung, keine Mac-Laufzeitregistrierung, kein Save/Reload, keine echten Profil-/Ozeanmessungen. Kein direkter Zugriff auf die laufende Mac-Installation. Nichtneutraler Meeresspiegel kann native Klima-/Höhen-/Biomresultate verändern; empirische Kalibrierung offen. Earth-like ~71% ist Ziel, kein belegtes Resultat. Kein Release für bestehende Spielstände.

## Auslieferungsnachweise
- RealisticPlanetMH-0.2.3-experimental-RW1.7.zip SHA256 3659f1dd765090728e7e330b423a1d58523d90efe8d4a8211424c8d5f9faab61. Ordner RealisticPlanetMH, Package-ID mh.realisticplanetmh.
- MHVanillaReference-0.2.3-RW1.7.zip SHA256 c3e0be5cc972ef3629ca9adf26df8416cffa59cc73db5d8d46c1752a5d19380f. Ordner MHVanillaReference, Package-ID mh.realisticplanetmh.reference. Separate Schema-1-Beobachtung wie 0.2.2, keine Generierungsänderung. Neuer Build mit unveränderten Quellen.
- Haupt-DLL SHA256 3875b8665c95af290104e5a4e3daf0083fbecb61a9c347a44f7c4b11d7d34970.
- Referenz-DLL SHA256 a5b98bd181824338f065ffb2a69e5fb8cf11f66bd6698f7082128ebd22dc4bb6.
- RP2-UI/Übersetzungen Kothliim CC BY-NC-SA 4.0, MH-MIT-Hinweis und ursprüngliche Lizenz enthalten. Private Referenzen und Logs nicht veröffentlicht.

## Reproduzieren
Repository: bash vanilla-plus/sea-level/build-ap05-private.sh /path/to/private-read-only-refs. Erst nach bestandenen Prüfungen python3 vanilla-plus/sea-level/package.py /tmp/.../main/output/RealisticPlanetMH.dll /tmp/.../reference/output/MHVanillaReference.dll /tmp/.../main /tmp/new-package-dir. Ausgabe in frischem Arbeitsverzeichnis, nicht im Referenzverzeichnis. Beide ZIPs getrennt entpacken und alle drei Audits wiederholen. Paketprüfung allein ist kein IL-Audit. Paket-Skript Blob 2df8b5d493515a2ec84e18f2c969e675a37307c8. Separater ausgelieferter Source-Export enthält tatsächlich kompilierte vorbereitete Quellen und Audit-/Testquellen, mit lokalem Buildprotokoll. Kein vollständiger historischer Repository-Export.

## AP07 Einstieg
RimWorld schließen, alten RealisticPlanetMH-Modordner außerhalb des aktiven Mods-Ordners sichern und vollständig ersetzen. Originale Config/Presets unverändert lassen. Nur Harmony, Core, identische DLCs und MH, keine anderen Weltgeneratoren, RP2, alten MH, MMF oder Referenzmod gleichzeitig. Neue Testwelten, keine alten Saves. 
1. Baseline 0.2.2, paprika, Grid 7, 100%, Reset Vanilla defaults (ignore presets), Regen/Temperatur/übrige native Regler neutral. Player.log mit abgeschlossener [MH AP05 WORLD] Schema-1-Messung sichern.
2. 0.2.3, exakt dieselben Einstellungen, Sea level Vanilla, [MH AP05 WORLD] Schema 2 sichern. Erwartetes Vollgitter 21872. Neutralvergleich nach AP05. 
3. 0.2.3 Low mit identischen sonstigen Einstellungen, danach Slightly high, Earth-like und Very high. Player.logs separat benennen oder einen vollständigen gemeinsamen Log mit genau einer Messung pro Stufe sichern. Screenshots hilfreich. Erste Priorität: Low vs Vanilla.
4. Hyperion/alte Presets laden ohne Originale zu überschreiben; Reset, Random, erneute Neutralwelt, neue Saves und weitere Größen erst nach Basistest. Vollständige Messmatrix AP05_STATUS_023.md. Keine ungeprüfte Ozeanquote oder Größenfreigabe. Referenzinstrument optional separat bei tatsächlich gleicher nativer Geometrie, nie zusammen mit MH. 
