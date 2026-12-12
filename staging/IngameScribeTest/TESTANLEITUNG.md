# Realistic Planet MH – privater Scribe-Test 0.1.0 (AP03.7)

**Nur Testmod für RimWorld 1.7. Kein RP2-Release. Keine bestehenden Spielstände laden.**

## Installation auf dem Mac

1. ZIP entpacken und den gesamten Ordner `RealisticPlanetMH_ScribeTest` in den lokalen RimWorld-Modordner kopieren. Bei Steam liegt dieser normalerweise unter `~/Library/Application Support/Steam/steamapps/common/RimWorld/Mods/`. Wenn deine Installation abweicht, verwende den bereits genutzten lokalen Mods-Ordner.
2. Unter Mods den Eintrag **Realistic Planet MH - Scribe Test 0.1.0** aktivieren. Vorher die normale Modliste sichern. Für den isolierten Test nur Core, optional die DLCs, und den Testmod aktiv lassen; insbesondere Realistic Planet MH und Realistic Planets 2 vorübergehend deaktivieren (nicht löschen). Spiel neu starten.
3. Neue beliebige Vanilla-Testwelt erstellen und eine Kolonie starten. Kein vorhandenes Savegame verwenden.
4. Manuell als `RPMH_Scribe_Test_A` speichern. Zum Hauptmenü zurückkehren, A laden. Danach als `RPMH_Scribe_Test_B` speichern, zum Hauptmenü zurückkehren und B laden.
5. RimWorld vollständig beenden. Den Player.log aus `~/Library/Application Support/Ludeon Studios/RimWorld by Ludeon Studios/Logs/Player.log` sowie beide Testspielstände (A und B, .rws, normalerweise im benachbarten Saves-Ordner) in den Chat hochladen. Bei Fehlern den vollständigen Log sichern, bevor das Spiel erneut gestartet wird.

## Erwartete Meldungen

Suchbegriff: `[RPMH-ScribeTest 0.1.0]`

- PASS NEW: synthetischer Datensatz vorbereitet.
- PASS WRITE CALLBACK: Scribe-Schreibcallback ausgeführt, noch kein Nachweis einer vollständigen Speicherdatei.
- PASS LOAD: save #...; 19 packs, 15 bake fields, 77 settings, detached decode and release gate verified.
- Zwei PASS LOAD nach den beiden manuellen Ladezyklen erwartet. Automatische Speicherungen können den Zähler erhöhen.
- FAIL INIT/LOAD, FAIL PRE-SAVE, Scribe-Fehler, fehlende PASS-Meldungen oder SKIP für die neu erstellte Testwelt sind zu untersuchen. Nicht einfach als bestanden werten.

Der Test prüft synthetische Daten für zwei Tiles, nicht das reale Weltklima. Er speichert 19 v2-Packs, 15 BakeRecord-Felder und 66 Klima-/11 Hydrologiewerte in einem separaten Diagnose-WorldComponent; einzelne Konfigurationswerte sind bewusst verändert. Der eigentliche WorldClimateComponent bleibt im Vanilla-Modus. Kein Harmony-Patch, keine Änderung von Biomen oder Tiles, keine RP2-Freigabe. Die Prüfung aller 77 Werte belegt allein noch nicht, dass auch unveränderte Standardwerte explizit in XML stehen; dies wird anhand der Testspielstände separat geprüft.

## Nach dem Test

Testmod deaktivieren und normale Modliste wiederherstellen, bevor reguläre Spielstände geladen werden. Testspielstände getrennt behalten oder nach Auswertung löschen. Keine DLL aus diesem Paket in den Hauptmod kopieren.

## Herkunft und Lizenz

Adaptierte RP2-Bestandteile: Kothliim (2026), Realistic Planets 2, Commit 4c070862e59fb4fef1393c183a2d808ea08f1def, CC BY-NC-SA 4.0. Siehe beigelegte LICENSE- und NOTICE-Dateien. Keine Unterstützung oder Freigabe durch den Originalautor behauptet.

Quellen: https://github.com/PhillipFrei/Realistic-Planet-MH/tree/ap03-7/ingame-scribe-test

Privater Build gegen Original-RimWorld-1.7-Referenzen mit .NET SDK 10.0.100 und -warnaserror: 0 Fehler, 0 Warnungen. Zwei simulierte Stub-Roundtrips des Diagnosecodes bestanden. Echter Ingame-Scribe-/macOS-M3-Test steht aus.
