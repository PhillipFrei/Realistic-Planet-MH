# Realistic Planet MH

Ein schlanker eigenständiger Mod für **RimWorld 1.7**: vollständige kleine Planeten mit den originalen Klima-, Biom-, Temperatur-, Niederschlags-, Hügel-, Berg-, Fluss- und Seenroutinen des Spiels.

**0.1.0 experimental: kompiliert und automatisiert geprüft, noch nicht im Spiel abgenommen.** Details: [Teststatus](docs/AP07_TESTSTATUS.md). Die gleichnamige Datei TEST_STATUS.md liegt in der Installations-ZIP.

## Installation und Benutzung

1. ZIP entpacken und den enthaltenen Ordner **RealisticPlanetMH** manuell in deinen gewünschten RimWorld-Modordner kopieren.
2. Harmony für **1.7** und anschließend Realistic Planet MH aktivieren. Kein RP2, Planetsmith oder anderer Planetengrößen-Mod gleichzeitig.
3. Unter Mod-Einstellungen Größe **7** verwenden; **6** und **8** sind optional. Die Weltparameterseite zeigt MH, Größe und **100 %** an; das Abdeckungsmenü bietet nur 100 %.
4. Eine **neue Welt** erstellen. Bestehende Welten behalten ihr gespeichertes Gitter. Für Spielstände aus diesem experimentellen Build den Mod vorerst aktiviert lassen.

Paket-ID: `mh.realisticplanetmh`. Installationsordner dauerhaft: `RealisticPlanetMH`. Die ZIP enthält keine Spiel-, Unity- oder Harmony-DLLs; Harmony muss separat installiert sein.

## Verhalten und Grenzen

Die Größe ändert die Auflösung und damit die Weltkarte, nicht die Vanilla-Generierungsalgorithmen. Andere aktive Mods können deren Verhalten weiterhin ändern. Zusätzliche Planetenebenen und geladene Welten werden nicht skaliert.

Die optionale Siedlungsskalierung begrenzt das Ziel anhand geeigneter freier Landfelder; Fraktionen und Platzierung bleiben Vanilla. Bei aktivem **Borders of the Rim** ist die MH-Skalierung vollständig deaktiviert. Lokales Borders wurde nur als 1.6-Fassung identifiziert: **keine bestätigte 1.7-Kompatibilität**. Geological Landforms führt 1.7, der gemeinsame Spieltest steht aber ebenfalls aus.

Bei einer nicht passenden API deaktiviert der Mod seine Patches und protokolliert den Fehler. Ein erfolgreicher Abschluss der Weltgenerierungsmethode bescheinigt nicht, dass andere Weltgenerierungsschritte fehlerfrei waren: vor dem Spielen Log prüfen.

## Entwicklung

[Privater Build](docs/BUILD.md), [API-Nachweis](docs/AP01_API_VERIFIED.md), [Kompatibilität](docs/AP06_KOMPATIBILITAET.md), [Vanilla-Grenzen](docs/AP04_VANILLA.md).

Eigenständig entwickelter Code unter MIT. Kein RP2-Code übernommen. Keine proprietären Referenzen im Repository; private Build-Eingaben ausschließlich außerhalb des Checkouts. Öffentliche CI prüft die eigenständigen Regeln und Repository-Vorgaben, nicht die privaten Spielbibliotheken.
