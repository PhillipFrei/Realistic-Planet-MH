# AP03.6 – privater RimWorld-1.7-API-Abgleich (Zwischenstand)

Basis: AP03.5, Commit `84181c9ddcc0a48d49ffc38b37cc79be96dbd0d7`. Die 103 manifestierten Dateien des Übergabepakets sind SHA-256-geprüft; das Quellarchiv und der entpackte Snapshot stimmen in allen 79 Dateien überein.

## Nachgewiesene Abweichungen

Die private Assembly-CSharp.dll (Assemblyversion 1.7.9833.26819, SHA-256-Präfix 4957abfe8a955203) wurde anhand ihrer PE/CLI-Metadatentabellen direkt gelesen, ohne Spielstart und ohne Ersatz-DLL.

- OverallRainfall und OverallTemperature liegen in RimWorld.Planet, nicht RimWorld. Der StagedClimateBakeRecord und der bisherige BridgeApiContracts-Prüfer nutzten den falschen Namespace.
- Die beiden Klima-Enums haben jeweils sieben Werte (0–6), Normal = 3. Die bisherigen Test-Doubles hatten nur fünf Werte, Normal = 2.
- Verse.LoadSaveMode enthält ResolvingCrossRefs = 3 und PostLoadInit = 4; der bisherige Stub modellierte PostLoadInit = 3.
- Korrekturen: Namespace im BakeRecord, Test-Doubles, Enum-Namens-/Wertprüfungen in BridgeApiContracts und Regressionstests in Rp2ConfigScribe.

Weitere direkt nachgewiesene Metadaten: WorldComponent(World), ExposeData(), FinalizeInit(bool), World.grid, WorldGrid.Surface, PlanetLayer.Tiles/TilesCount sowie int-Überladungen von LongLatOf und GetTileCenter; vier float-Tile-Felder; Scribe.mode, generisches Scribe_Values.Look mit vier Parametern, zwei generische Scribe_Deep.Look-Überladungen, IExposable.ExposeData. Dies ist ein manueller/statischer Metadatenabgleich, nicht die Ausführung der vollständigen Mono.Cecil-Prüfprogramme.

## Offene Freigabekriterien

- Der Chat-Arbeitscontainer enthält kein .NET-10-SDK bzw. keinen C#-Compiler. Vollständige ApiContracts/BridgeApiContracts und die echte Staging-Kompilation sind nicht ausgeführt. Kein behaupteter Compiler-Erfolg.
- Der öffentliche GitHub-Workflow testet ausschließlich portable Projekte und Test-Doubles. Proprietäre Game-DLLs bleiben privat.
- Für den nächsten privaten Lauf aktuellen Branch auschecken, GameRefs aus dem Übergabepaket in temporärem Verzeichnis bereitstellen und die in docs/BUILD.md beschriebenen API-/Buildbefehle ausführen. Das ursprüngliche TEST_AP03_6.sh aus dem Übergabepaket verwendet den alten AP03.5-Snapshot; für die Korrekturen muss die temporäre Quellkopie den AP03.6-Branch enthalten.
- Kein Ingame-/Save-/Load-Test, keine RP2-Freigabe, keine Änderung an der ausgelieferten MH-Assembly oder den Referenzdateien.
