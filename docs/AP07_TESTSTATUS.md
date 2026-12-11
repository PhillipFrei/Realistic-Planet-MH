# AP07–09 – Tatsächlicher Prüf- und Auslieferungsstand

Prüfdatum: **11.12.2026**. Version **0.1.0 experimental**. Kein freigegebener stabiler Release.

## Erfolgreich ausgeführt

| Prüfung | Ergebnis |
| --- | --- |
| API-Metadaten und IL der sechs hochgeladenen Referenzen | Bestanden; SHA-256 und Signaturen in AP01_API_VERIFIED.md |
| Mod-Build mit .NET SDK 10.0.100, Release | 0 Fehler, 0 Warnungen |
| Eigenständige Regeln und Kontext | 30 Prüfungen bestanden: Größen, ungültige Werte, Siedlungsgrenze, Bevölkerungsfaktor, verschachtelte Fehler, Thread-Isolation, wiederholte Generierung |
| IL-/Patch-Verträge gegen echte Referenzen einschließlich Harmony-Registrierung | 149 Prüfungen bestanden: Originalanweisungen erhalten, gezielte Dichteänderung, geänderte/mehrdeutige API abgewiesen, Größenänderung nur im Kontext, Fehlerbereinigung, UI nur 100 %, alle sieben Patch-Ziele registriert und entfernt |
| Lokale Runtime-Abhängigkeiten für Registrierung | Hauptassembly bytegleich mit Upload; zusätzliche Bibliotheken ausschließlich lesend aufgelöst |
| Originalordner | Keine Schreiboperationen auf RimWorld-/Workshop-/Logordner; keine Installation oder Änderung der aktiven Modliste |

Die Registrierung lief in einem eigenständigen Konsolenprozess. **Das war kein RimWorld-Spielstart, keine Weltgenerierung und kein Ingame-Test.** Der anfängliche Registrierungstest mit nur den sechs DLLs scheiterte an der fehlenden Steamworks-Abhängigkeit; mit den zusätzlichen lokalen Spielbibliotheken bestand er.

## Offene Laufzeit-Abnahme

Es wurde keine isolierte interaktive Ingame-Testumgebung eingerichtet. Die aktive Installation und ihre Konfiguration wurden zum Schutz der Originalordner nicht verändert. Deshalb wurden die folgenden Tests **nicht durchgeführt**; dies ist keine Behauptung, sie seien grundsätzlich unmöglich:

- Core + Harmony + MH: Spielstart, neue Welt und spielbare Kolonie.
- Zehn feste Seeds: MH-01 bis MH-10, Größe 7, 100 %, alle Klima-/Bevölkerungsregler normal; vollständige Logs auf Fehler prüfen.
- Größen 6 und 8; erwartete Tilezahlen 7292 / 21872 / 65612.
- Je Größe speichern, Spiel neu starten, laden; danach Einstellungen ändern und bestehende Welt erneut laden.
- Mehrere Welten im selben Spielprozess, abgebrochene/fehlgeschlagene Generierung.
- Wenig Land, extreme Klimaregler, viele Fraktionen: Anzahl/Platzierungsfehler und Pflichtsiedlungen prüfen.
- Royalty + Biotech; Geological Landforms; geeignete **1.7-Fassung** von Borders; beide zusammen. Lokales Borders deklariert nur 1.6.
- Klima-/Biom-/Hilliness-/Wasseranteile und Laufzeiten protokollieren. Vergleich mit Vanilla bei demselben Gitter, sonst nur Plausibilitätsvergleich.

## Abnahmestatus je Arbeitspaket

- AP01: Schnittstellen geprüft, Architekturentscheidungen dokumentiert; PR zur Prüfung bereit.
- AP02: Minimalmod gebaut; Spielstart-Abnahme offen.
- AP03: Gitter und Abdeckung implementiert; echte Welt- und Save/Load-Abnahme offen.
- AP04: Patch-Umfang geprüft; Vanilla-Algorithmen unangetastet. Kartenvergleich offen.
- AP05: Begrenzte Dichte implementiert und Logik geprüft; Balance im Spiel offen.
- AP06: defensive Kompatibilitätsregeln und Referenzinventar; Ingame-Kompatibilität offen.
- AP07: automatisierte Tests bestanden; Ingame-Testmatrix offen.
- AP08: öffentlicher Workflow für quelloffene Prüfungen eingerichtet; vollständiger Referenzbuild nur privat. GitHub-Laufergebnis separat im PR/Chat ausweisen.
- AP09: experimentelle Installations-ZIP mit Integritätsprüfung; kein stabiler Release und kein Workshop-Upload.
