# AP04 – Vanilla-Grenzen

MH patcht WorldGenerator.GenerateWorld (Abdeckung und temporärer Kontext), beide RegisterPlanetLayer-Überladungen (nur Root-Oberfläche) und Weltparameter-UI (Standard und eindeutiger Titel). AP05 ergänzt allein den Siedlungsdichtewert.

Keine Patches auf Terrain, BiomeDef.Worker, Temperatur, Niederschlag, Hilliness, Bergketten, Rivers oder Lakes. Keine zusätzlichen Defs, keine XML-Patches, keine Klima-/Geländewerte pro Tile. Der reguläre Generator führt diese Schritte weiterhin aus.

Die Aussage betrifft die Algorithmen, **nicht** identische Weltkarten: eine andere Auflösung verändert Tilepositionen und dadurch die Ergebnisse. Andere Mods können Vanilla weiterhin verändern.

Gitterzahlen 7292 / 21872 / 65612 sind Formel- und Laufzeit-Sollwerte. Die eigenständigen Tests bestätigen die Formel und Kontextbereinigung, nicht tatsächlich generierte Welten. Die Vanilla-Speicherung der Unterteilungen wurde statisch geprüft; Save/Load bleibt ein offener Ingame-Test.
