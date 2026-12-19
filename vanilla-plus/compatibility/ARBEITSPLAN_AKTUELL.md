# 0.2.12 – AP11

[Funktionsvergleich und Prüfstand](AP11_0212.md). AP12 im Spiel offen.

# 0.2.11 – AP10 Höhlensysteme

[Implementierung und offene Ingame-Prüfung](AP10_0211.md). Als Nächstes AP11 Menü und Presets, danach AP12 Gesamtprüfung.

# 0.2.10 – AP09 Achsenneigung bei der Welterstellung

Die fünf RP2-Stufen 0°, 11,25°, 22,5°, 33,75° und 45° steuern den breitengradabhängigen Jahresmittelwert über die bestehende RP2-Formel AxialAnnualInsolation. Normale Neigung überspringt den Temperaturzusatz. Der vorhandene Terrain-Hook umschließt noiseTemperatureOffset nur während der Erzeugung der Oberfläche und stellt das Original im Finalizer wieder her. Keine zusätzlichen Laufzeit-Hooks für Sonne, Tageslänge oder saisonale Schwankungen. Diese Einschränkung entspricht dem Ziel, nach der Welterstellung möglichst wenig einzugreifen. Bestehende Welten werden nicht neu berechnet. Optionales axialTilt in Schema 3 und RP2, fehlende Werte laden neutral.

Privater Build über build-0210-private.sh mit Referenzordner. 1027 neue Tests und 94 statische Prüfungen bestanden. Ingame-Vergleich mit gleicher Saat und Extremwerten bei AP12 offen. Nächster Schritt AP10 Höhlensysteme und Geological Landforms.

# 0.2.9 – AP07 und AP08 umgesetzt

[Details und Prüfstand](AP07_AP08_029.md). AP09 Achsenneigung folgt. Ingame-Abnahme gesammelt am Ende.

## Vorheriger Stand 0.2.8 – AP06 abgeschlossen

Ab 0.2.8 beschränkt sich MH auf Welterstellung und Profile. Das pausierte Flackern ist zurückgestellt. Sämtliche SOS2- und Zoomversuche einschließlich Einstellungsfenster sind aus der DLL entfernt. Historische Skripte bleiben reproduzierbar. Das neue Skript prepare_028.py baut unmittelbar auf der geprüften 0.2.4-Basis auf. Privater Build mit bash vanilla-plus/compatibility/build-028-private.sh und privatem Referenzordner. Die alte pausedOrbitFence-Einstellung wird ignoriert. Keine Migration und keine Änderung an Spielständen nötig.

Beibehalten sind Geometrie, Meeresspiegel, Gebirgshöhe und -häufigkeit, RP2-Menü und Presets. 94 statische Prüfungen, portable Tests und ZIP-Prüfung lokal bestanden. Ingame offen. ZIP SHA-256 0807e53a408e123c61733b9e5abe974b724b94e4404a6989aa77641179729589.

Als Nächstes AP07 Flussdichte, AP08 Straßen, AP09 Achsenneigung, AP10 Höhlensysteme, AP11 Menü und Presets, AP12 Gesamtprüfung. Frühere AP01-Pläne sind überholt.

---

## Historischer Arbeitsplan

# Aktueller Arbeitsplan – Realistic Planet MH 0.2.4 (Vanilla+)
Stand: 17.12.2026. Dieser Plan hat Vorrang vor früheren AP-Nummerierungen und der korrigierten Übergabe, soweit er Prioritäten oder Umfang neu festlegt. Die technischen Befunde und Referenzen behalten ihre Gültigkeit. Ausgangsbasis: vanilla-plus/0.2.4 (530b9811e7ce5af7e63a9d47c299bd70c1d0bc70); Arbeitsbranch: vanilla-plus/ap08-09-compatibility.

## AP01 – Flackern des Planeten (hoch)
- Reproduzierbar untersuchen: Weltraumhintergrund beim Zoomen im pausierten Spiel; Vergleich mit laufendem Spiel und Weltkarte, ohne MH sowie MH mit Sea-Level Vanilla/Low.
- Bisherige IL-Analyse und Diagnose siehe AP08_AP09_STATUS.md (historische Nummern). SOS2-Hintergrunddarstellung, Tick-/Render-Zusammenspiel und Waylith prüfen; genaue Ursache belegen.
- Nur einen nachweislich MH-bedingten Fehler gezielt in MH beheben. SOS2, Waylith und andere Fremdmods nicht ändern; keine globale Unterdrückung von Patches oder Fehlern.
- Abnahme: reproduzierbarer Vergleich vor/nach Änderung, kein Flackern im betroffenen Fall, keine Regression der nativen Weltgenerierung.

## AP02 – Alte Presets und Warnhinweise (hoch)
- Vorhandene RP2-Profile weiterhin laden, native Weltgenerierung bleiben lassen.
- Den konkreten Warnhinweis beim erfolgreichen Laden identifizieren. Die 0.2.4-Pflichtfraktions-Ergänzung ist ein möglicher, noch nicht bestätigter Auslöser.
- Unnötige Meldungen bei Erfolg entfernen; echte Ladefehler, unauflösbare Defs und unmögliche/überschrittene Fraktionsgrenzen weiterhin verständlich melden.
- Originalprofile unverändert lassen; Profilreihenfolge und Duplikate erhalten; Reset, Laden, erneutes Laden und alte/neue Formate prüfen.

## AP03 – Ursprüngliches RP2-Welterstellungsmenü (hoch)
- RP2-Menü anhand der vorhandenen Originalreferenz einschließlich Anordnung und Bedienung wiederherstellen.
- Native RimWorld-Weltgenerierung, aktuelle Geometrie, Meeresspiegel und Preset-Funktionen beibehalten; kein vollständiges RP2-Klimasystem oder RP2-Generator reaktivieren.
- Nicht implementierte Regler dürfen keine funktionierende Wirkung vortäuschen. Lizenz- und Attributionshinweise der RP2-Referenz beibehalten.
- Abnahme: Menüvergleich, Bedienung und Erzeugung einer reproduzierbaren nativen Testwelt.

## AP04 – Funktions- und Kompatibilitätsprüfung
- AP01–AP03 regressionsprüfen; insbesondere alte Presets, Menü, native Weltgenerierung, SOS2 und Waylith.
- Neutralen Meeresspiegel und höhere Stufen anhand identischer Seeds und kontrollierter Einstellungen testen; keine ungemessenen Quoten versprechen.
- Gegen aktuelle echte RimWorld-1.7-/Waylith-Referenzen privat bauen, GitHub-Tests, Paketprüfung, ARM64-Ingame-Abnahme. Modordner RealisticPlanetMH und Package-ID mh.realisticplanetmh beibehalten.
- Vollständige installationsfertige ZIP erst nach verifiziertem Build; ungeprüfte Laufzeitfälle ausdrücklich nennen.

## Zurückgestellt / eingeschränkt
- Weltkartensymbole und untere Leiste: nur weiterverfolgen, wenn Fehler erneut auftritt.
- Alte RP2-Spielstände: nur konkrete MH-bedingte Fehler; keine pauschale Migration oder Def-Reparatur.
- Gebirgshöhe/-häufigkeit, Fluss-/Straßendichte: später nur bei erneutem Wunsch.
- Langfristige Versionsstabilität: bei Bedarf, kein eigener großer Umbau.
- Vollständiges RP2-Klimasystem: zurückgestellt.
- Fremdmodfehler und fehlende Definitionen: nicht bearbeiten, sofern MH nicht verantwortlich ist.

Die früheren AP08/AP09-Analyseergebnisse bleiben als Evidenz erhalten, nicht als zusätzliche Arbeitsaufträge. Die lokalen Spiel- und Modordner bleiben reine Lesequellen.

## Sammelstand 0.2.5 – 17.12.2026
Auf Nutzerwunsch werden alle Ingame-Tests erst am Ende (AP04) gemeinsam durchgeführt. AP01: freiwilliger, standardmäßig deaktivierter, exakt versionsgebundener Versuchsansatz im MH-Code; kein Beleg eines MH-bedingten Fehlers, keine Änderung von SOS2-/Waylith-Dateien. AP02: direkter RP2-Load ohne Erfolgsmeldungen und kollisionssichere Default-Kopien. AP03: RP2-Menü weiter an Original angepasst, native Generierung unverändert; echte optische/Bedienungs-Abnahme offen. AP04: privater Build und technische Prüfungen bestanden; Ingame-Abnahme aller Pakete offen. Details und Testreihenfolge: [AP01_AP04_025.md](AP01_AP04_025.md).
