# AP01 – Abschlussentscheidungen

Prüfdatum 11.12.2026. Die automatisierte Prüfung in `tests/ApiContracts` bestätigt die in `AP01_API_VERIFIED.md` aufgeführten Schnittstellen anhand aller sechs bereitgestellten DLLs. Zielplattform ist **net10.0**, Harmony 3. Keine Spiel-DLL wird veröffentlicht.

## Umsetzung
- Eigenständig geschriebener Code, MIT-Lizenz. Kein RP2-Quellcode wird übernommen.
- `mh.realisticplanetmh` ist die feste Paket-ID, `RealisticPlanetMH` der feste Installationsordner.
- Nur frische Welten: GenerateWorld eröffnet einen temporären, threadlokalen Kontext; Finalizer entfernt ihn auch bei Fehlern. Die Oberflächenregistrierung ändert Methodenargumente statt Defs.
- Die Root-Oberfläche wird über den Root-Oberflächen-Aufruf des Szenarios (Def, View-Overrides und noch nicht registrierte Oberfläche) identifiziert. Andere Ebenen bleiben unverändert.
- PlanetLayer.ExposeData speichert die Gittergröße bereits. Laden darf keine aktuellen Mod-Einstellungen auf das gespeicherte Gitter anwenden.
- Ein eng geprüfter IL-Eingriff passt ausschließlich den bereits gezogenen Siedlungsdichtewert an. Keine Def-Mutation und kein zusätzlicher Zufallsaufruf. Vanilla platziert weiterhin alle Siedlungen.
- Siedlungsziel: Vanilla-Vollplanet-Soll, begrenzt auf 2 % grundsätzlich bebaubare Felder. Dies ist ein konservativer Entwurfswert, keine durch Spieltests optimierte Balance. Pflichtsiedlungen der Fraktionen bleiben Vanilla. Bei aktivem Borders of the Rim unterbleibt die MH-Skalierung vollständig.
- Klima, Biome, Temperatur, Niederschlag, Hügel, Berge, Flüsse und Seen werden nicht gepatcht. Andere Mods können sie weiterhin verändern.

## Verfügbare Kompatibilitätsreferenzen und Grenzen
- Lokal: Borders of the Rim, Paket `NehsModsForDev.bordersoftherim`, unterstützt laut About.xml nur **1.6**. Kein 1.7-Kompatibilitätsnachweis.
- Lokal: Geological Landforms, Paket `m00nl1ght.GeologicalLandforms`, deklariert **1.7**. Metadaten allein sind kein Funktionstest.
- Lokale Spielinstallation: Version.txt **1.7.5028 rev893**. Die hochgeladene Assembly trägt **1.7.9833.26819** (Assembly-Version; nicht mit der Marketing-/Buildnummer gleichsetzen).
- Keine Originaldateien verändert. Kein Spielstart, keine Weltgenerierung, kein Save/Load-Test durchgeführt.

AP01 ist technisch zur Prüfung bereit. AP02–09 erhalten eigene nachvollziehbare Commits/PRs; erfolgreiche Builds ersetzen keine offenen Laufzeit-Abnahmen.
