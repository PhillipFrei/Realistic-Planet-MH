# AP09.1 – Fraktionsprofile (0.1.1 experimental)

## Installation und Abnahme
Dieses Paket ist eine Testversion des bisherigen MH-Mods (Ordner RealisticPlanetMH, Paket-ID mh.realisticplanetmh). Keine zweite Kopie des Hauptmods parallel installieren. Vor dem Austausch bisherige Version und Modliste sichern. Harmony für 1.7 muss aktiv sein, Realistic Planets 2 und der separate Scribe-Testmod müssen deaktiviert sein. Ausschließlich neue entbehrliche Testwelten verwenden.

1. Spiel beenden, ZIP entpacken, bisherigen Modordner durch den enthaltenen Ordner RealisticPlanetMH ersetzen. Keine Referenz- oder Workshop-Dateien ändern.
2. Spiel starten. Log muss MH 0.1.1 initialized melden; keine MH API/patch mismatch Meldung.
3. Neue Kolonie > Welt erstellen. Unter der Fraktionsliste auf „MH – Faction profiles / Fraktionsprofile“ klicken.
4. Fraktionen in der vorhandenen RimWorld-Liste konfigurieren. „Aktuelle Fraktionen speichern“ wählen, z.B. Hightech eingeben. Andere Zusammenstellung als Lowtech speichern.
5. Hightech laden; Reihenfolge und Anzahl (auch mehrere gleiche Fraktionen) prüfen. Lowtech laden. Vanilla-Schaltfläche Fraktionen zurücksetzen prüfen. Ein Profil umbenennen, nach Bestätigung überschreiben und löschen. Einen Standard setzen; zurück zum Hauptmenü und neue Welterstellung öffnen; erneut nach Spielneustart prüfen. Rückkehr auf dieselbe Seite darf den Standard nicht erneut laden.
6. „RP2-Profile importieren“ wählen, falls Originalprofile existieren. Einzelnes Profil importieren; Namenskonflikte benötigen anderen Namen. Laden prüfen. Fehlende/überlimitierte Fraktionen müssen das Laden vollständig verhindern; bisherige Auswahl bleibt erhalten.
7. Testwelt erzeugen und Player.log sichern. Screenshot der Weltparameterseite sowie Rückmeldung zu den Profilen und ggf. Fehlern hochladen. AP03.7-Scribe-Test bleibt getrennt.

MH speichert ausschließlich in Config/RealisticPlanetMH/FactionPresets.xml. RP2-Import liest Config/RealisticPlanets_FactionPresets/*.xml. Originale bleiben unverändert. Die unabhängig implementierte XML-Verwaltung benötigt kein globales Scribe und keine RP2-Bibliothek. RP2-Feldnamen/Dateipfad wurden anhand FactionSetupPreset.cs, FactionPresetManager.cs und XmlPresetStore.cs, Commit 4c070862e59fb4fef1393c183a2d808ea08f1def geprüft. Importiert werden Name und Fraktionsliste; alte Beschreibung/Datum werden nicht übernommen. Es werden keine vorgefertigten Hightech-/Lowtech-Listen behauptet: der Nutzer speichert eigene Zusammenstellungen.

## Privater Testnachweis
SDK 10.0.100, echte bereitgestellte Assembly-CSharp.dll / UnityStubs.dll / Waylith.dll / 0Harmony.dll. Build -warnaserror: 0 Fehler, 0 Warnungen. 22 portable Tests (Profilpersistenz, Duplikate, Reihenfolge, Default, Namenskonflikte, RP2-XML-Import, Originaldatei-Hash, fehlende Defs, Limits, DTD-Schutz). 149 IL-/Patch-Vertragstests ohne vollständige Harmony-Registrierung bestanden, einschließlich genau eines Wrapper-Aufrufs und Erhalt des Coverage-Patches. Vollständiges PatchAll im externen Linux-Testprozess durch fehlende com.rlabrecque.steamworks.net.dll blockiert; kein Nachweis der realen Registrierung oder UI-Laufzeit. Quellstand 897ef444e208de31c2b7ec4cecfb2ef4ad7254e1, sämtliche kompilierten Dateien Git-Blob-geprüft. DLL SHA-256: 749ea4c5b110a3887d7844ae23d91d490bd6580d5f026cd1af4c011b5d74168a. Keine Spiel-DLL veröffentlicht.

Die UI reserviert 36 Pixel unter der bestehenden nativen Fraktionsauswahl und verwendet diese weiterhin unverändert. Sprachbeschriftungen derzeit zweisprachig Deutsch/Englisch; vollständige Lokalisierung später. Keine Klima-/Terrainänderung, keine Planetenprofile, kein RP2-Backend, kein stabiler Release. AP09.1 technisch kompiliert und getestet; Ingame-Abnahme offen.
