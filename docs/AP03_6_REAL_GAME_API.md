# AP03.6 – privater RimWorld-1.7-API-Abgleich (abgeschlossen: API und Kompilation)

Basis: AP03.5, Commit `84181c9ddcc0a48d49ffc38b37cc79be96dbd0d7`. Die 103 manifestierten Dateien des Übergabepakets sind SHA-256-geprüft; das Quellarchiv und der entpackte Snapshot stimmen in allen 79 Dateien überein.

## Nachgewiesene Abweichungen

Die private Assembly-CSharp.dll (Assemblyversion 1.7.9833.26819, SHA-256-Präfix 4957abfe8a955203) wurde anhand ihrer PE/CLI-Metadatentabellen direkt gelesen, ohne Spielstart und ohne Ersatz-DLL.

- OverallRainfall und OverallTemperature liegen in RimWorld.Planet, nicht RimWorld. Der StagedClimateBakeRecord und der bisherige BridgeApiContracts-Prüfer nutzten den falschen Namespace.
- Die beiden Klima-Enums haben jeweils sieben Werte (0–6), Normal = 3. Die bisherigen Test-Doubles hatten nur fünf Werte, Normal = 2.
- Verse.LoadSaveMode enthält ResolvingCrossRefs = 3 und PostLoadInit = 4; der bisherige Stub modellierte PostLoadInit = 3.
- Korrekturen: Namespace im BakeRecord, Test-Doubles, Enum-Namens-/Wertprüfungen in BridgeApiContracts und Regressionstests in Rp2ConfigScribe.

Weitere direkt nachgewiesene Metadaten: WorldComponent(World), ExposeData(), FinalizeInit(bool), World.grid, WorldGrid.Surface, PlanetLayer.Tiles/TilesCount sowie int-Überladungen von LongLatOf und GetTileCenter; vier float-Tile-Felder; Scribe.mode, generisches Scribe_Values.Look mit vier Parametern, zwei generische Scribe_Deep.Look-Überladungen, IExposable.ExposeData. Der erste manuelle Abgleich wurde anschließend durch die vollständigen Mono.Cecil-Prüfprogramme gegen die Originalreferenzen bestätigt.

## Private Build-Nachweise vom 12.12.2026

- Öffentliche Toolchain, getrennt vom Entwicklungsbranch: SDK 10.0.100 Linux x64, offiziell veröffentlichter Microsoft-SHA-512 im [GitHub-Bootstrap-Run 49002826723](https://github.com/PhillipFrei/Realistic-Planet-MH/actions/runs/49002826723) geprüft. Acht heruntergeladene Artefakt-ZIPs einschließlich Manifest sowie rekonstruiertes Archiv SHA-256-geprüft. Nur öffentliches SDK und Mono.Cecil-Cache übertragen; keine Spiel-DLL.
- Privater, temporärer Linux-x64-Arbeitsbereich, Offline-NuGet-Cache, 83 bereitgestellte DLLs nach Entpacken der Unity-Zusatzreferenzen. Original-Uploads unverändert. Assembly-CSharp SHA-256: `4957abfe8a95520371d3559cda67308e31442277b2a5bbe659410ea8250fdbeb`.
- Quellkopie: 79-Dateien-Übergabestand plus GitHub-Korrekturen; geänderte C#-Dateien anhand Git-Blob-SHA-1 verglichen. Kompilierter Bridge-Quellstand `be70c61fd9eafa617b17aeec5c84986a33dae026`; nachfolgende reine Testkorrekturen bis `3e598deac74cd066a8246bdc4f3e339046c7e911` ebenfalls lokal überprüft.
- `dotnet run --project tests/ApiContracts -c Release -- <private-refs>`: Exit 0; alle geprüften Verträge erfüllt.
- `dotnet run --project tests/BridgeApiContracts -c Release -- <private-refs>`: Exit 0; 20 einzeln protokollierte PASS-Prüfungen plus Abschlussmeldung.
- Erste echte Bridge-Kompilation: 0 Fehler, 7 Nullable-Warnungen. Nullable-Verträge für optionales ConfigValue-Register, Scribe-Deep-Snapshots/BakeRecord und optionale Pack-Strings korrigiert, ohne Scribe-Verhalten zu ändern oder Warnungen zu unterdrücken. Regressionstests für fehlende Knoten und Ladephasen ergänzt.
- Bereinigter Neuaufbau nach Löschen ausschließlich temporärer bin/obj-Verzeichnisse: `dotnet build staging/Rp2Bridge/Rp2Bridge.csproj -c Release --no-restore -p:UseGameStubs=false -p:GameRefs=<private-refs> -warnaserror`: **0 Warnungen, 0 Fehler**. Restore davor ohne Netzwerkzugriff mit privatem Cache.
- PE/CLI-Metadaten der tatsächlichen erzeugten DLLs geprüft: ILOnly, kein Requires32Bit, Bridge referenziert Assembly-CSharp, UnityStubs und Rp2Portable, **keine BridgeStubs-Referenz**. Plattformneutrales managed IL ist keine Garantie für macOS-/M3-Laufzeitkompatibilität.
- SHA-256 privater Build: Rp2Bridge.dll `7c5f8de9fe6310f79bc3e243c5a6510a461448cf6742e25cf1735d7cc4bf6831`; Rp2Portable.dll `b8faf79eb1091005f505ac8095870afad9596890ac6ed26f12796feea2eff141`. Keine Spiele-DLLs oder Build-Binärdateien im öffentlichen Repo.
- Lokale portable Tests: 38 Regeln, 178 Astronomie, 50 Climate/State, 32 Bridge-Stubs, 58 SavePack, 49 Config/Scribe-Stubs = **405 bestanden**. Ältere nullable Testwarnung in Rp2State durch explizite Prüfung behoben und 50 Tests erneut erfolgreich. AP01-Testdatum dynamisch korrigiert und echter API-Test erneut erfolgreich. Git-basierter Policy-Test benötigt Git-Checkout und bleibt Aufgabe der öffentlichen CI (Übergabe-Snapshot enthält keine .git-Metadaten).

## Freigabestatus und nächste Aufgabe

AP03.6 (API-Verträge und private Kompilation) ist technisch bestanden. Pull Request #20 bleibt getrennt vom veröffentlichten Mod; keine ungeprüfte Zusammenführung/Freigabe. Die öffentliche CI prüft nur portable Quellen und Stubs. Das ursprüngliche TEST_AP03_6.sh im AP03.5-Übergabepaket enthält noch den alten Quellstand; zur Reproduktion aktuellen AP03.6-Branch benutzen.

Nicht geprüft: echte RimWorld-Ausführung, Save/Load, Scribe-Laufzeit, Mac M3, vollständiger RP2-Generator und Klima-Rebuild. Nächster Schritt ist ein getrennt installierbarer, privater Ingame-Testmod mit eigener Paket-ID, ohne Überschreiben des bisherigen MH-Mods. RP2-Release-Gates bleiben unverändert gesperrt. Kein RP2-Release.
