# AP06 – Kompatibilitätsprüfung (statisch)

Stand: 11.12.2026. **Keine bestätigte Ingame-Kompatibilität.**

| Referenz | Befund | Konsequenz |
| --- | --- | --- |
| Borders of the Rim, Workshop 3780770870 | Paket nehsmodsfordev.bordersoftherim; About.xml deklariert nur 1.6; DLL SHA-256 f56a25ff5aa8f217bda5a241914d5cfbdc5549d5e93a91553426a0babc060496 | MH erkennt das Paket und verzichtet vollständig auf eigene Siedlungsskalierung. Integration auf 1.7 bleibt blockiert bis eine dafür geeignete Fassung vorliegt. |
| Geological Landforms, Workshop 2773943594 | Paket m00nl1ght.GeologicalLandforms; About.xml und loadFolders.xml führen 1.7; Lunar-Komponenten unter 1.7 vorhanden | Keine MH-Patches auf Landformen, Biome oder Kartengenerierung. Gemeinsamer Spieltest weiterhin offen. |
| Realistic Planets 2 | Paket koth.realisticplanets2 | Als inkompatibel deklariert; bei aktivem Paket werden alle MH-Patches deaktiviert. |
| Andere Größen-/Weltgeneratoren einschließlich Planetsmith | Nicht versionsgebunden verifiziert | Nicht gemeinsam verwenden; keine pauschale Kompatibilitätszusage oder erfundene Paket-ID. |

Die Bibliotheken wurden ausschließlich gelesen. Keine fremden Assemblies werden veröffentlicht oder in der ZIP mitgeliefert. Die Paket-Erkennung ist keine Prüfung der intern gewählten Borders-Einstellungen: MH überlässt bei aktivem Borders immer die Dichte diesem Mod.

## Siedlungsgrenze

Vanillas bereits gezogener Zufallswert wird skaliert, ohne weitere Zufallszahlen zu verbrauchen. Das Soll orientiert sich am vollständigen Vanilla-Gitter (590492 Tiles) und wird auf vorhandene Siedlungen plus eine zusätzliche Siedlung pro 50 aktuell grundsätzlich geeigneten freien Tiles begrenzt. Der Bevölkerungsregler wird berücksichtigt. Vanilla behält Pflichtsiedlungen, Fraktionsauswahl und Platzierungsprüfung.

Das ist keine Garantie für konfliktfreie Plätze: fraktionsspezifische Temperaturregeln und nachträglich belegte Nachbarfelder können die tatsächlich verfügbaren Plätze weiter reduzieren. Extreme Seeds und Fraktionsmengen sind Laufzeittestfälle. Auf Welten ohne geeignete Felder erzeugt MH keine zusätzlichen Siedlungen; Vanilla-Pflichtsiedlungen bleiben unverändert.
