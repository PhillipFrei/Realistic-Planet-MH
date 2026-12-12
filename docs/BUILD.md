# Reproduzierbarer privater Build

Voraussetzungen: .NET SDK 10, Python 3, rechtmäßig bereitgestellte RimWorld-1.7-DLLs und Harmony 1.7. Der API-Bericht enthält die geprüften SHA-256-Werte. Die Game-Referenzen bleiben **außerhalb** des Repositorys. `GameRefs` ist ein absoluter Pfad mit Assembly-CSharp.dll, UnityStubs.dll, Waylith.dll und 0Harmony.dll; der API-Test liest zusätzlich die beiden HarmonyMod-Dateien.

```sh
dotnet run --project tests/ApiContracts -- /absolute/private-refs
dotnet build Source -c Release -p:GameRefs=/absolute/private-refs
dotnet run --project tests/Rules -c Release
dotnet run --project tests/PatchContracts -c Release -p:GameRefs=/absolute/private-refs
# Optional: vollständige Harmony-Registrierung mit zusätzlichen lokalen Spielabhängigkeiten:
dotnet run --project tests/PatchContracts -c Release -p:GameRefs=/absolute/private-refs -- /absolute/game-runtime-directory
python3 scripts/check_policy.py
python3 scripts/package.py
```

Zusätzliche öffentliche AP03-Tests (keine Spiel-DLLs notwendig):

```sh
dotnet run --project tests/Rp2Portable -c Release
```

Dies testet ausschließlich die quarantänisierte RP2-Astronomie, **nicht** die RimWorld-1.7-Weltgenerierung.

**AP03.3: Staging-Bridge ohne Spiele-DLLs im öffentlichen CI:**

```sh
dotnet run --project tests/Rp2Bridge -c Release -p:UseGameStubs=true
```

**AP03.3: echte private 1.7-API-Referenzen (kein öffentliches GitHub-Artefakt):**

```sh
dotnet run --project tests/BridgeApiContracts -c Release -- /absoluter/privater/referenzordner
dotnet build staging/Rp2Bridge/Rp2Bridge.csproj -c Release -p:GameRefs=/absoluter/privater/referenzordner
```

Dieser private Bridge-Build ist **noch keine** Erweiterung des ausgelieferten Mods. Ein separater Releasetest muss die Einbindung, die vollständige ClimatePack-Serialisierung und die Savegame-Lebenszyklen prüfen. Die Stubs sind ausschließlich Testimplementierungen der verwendeten API-Oberfläche und kein Ersatz für die originalen Spielreferenzen.

**AP03.5: originale RP2-Konfigurations- und Scribe-Deep-Tests gegen selbstgeschriebene Stubs:**

```sh
dotnet run --project tests/Rp2ConfigScribe -c Release -p:UseGameStubs=true
```

Für den echten Spielreferenz-API-Abgleich wurde `tests/BridgeApiContracts` um `Verse.Scribe_Deep` und `Verse.IExposable` erweitert. Diesen privat vor der Laufzeitfreigabe ausführen; öffentliche CI ersetzt das nicht.

Die Registrierung prüft das Anbringen und Entfernen der Patches in einem separaten Testprozess. Sie startet kein Spiel und erzeugt keine Welt. Alle Ausgaben liegen im Checkout oder unter artifacts; kein Skript installiert den Mod automatisch.

Öffentliche GitHub Actions prüfen Quellinventar, Paket-ID, Binärausschluss und eigenständige Regeln. Sie bauen **nicht** gegen private Spiel-DLLs und sind kein Nachweis eines vollständigen Mod-Builds. Dieser erfolgt lokal nach obigen Befehlen. Keine proprietären DLLs als GitHub-Artefakt hochladen.

Die ZIP enthält ausschließlich die eigene Mod-DLL und die ausdrücklich erlaubten Begleitdateien. Ein Manifest prüft die Inhalte; daneben liegt eine SHA-256-Datei. Der Release-Kandidat ist experimentell, bis die dokumentierte Ingame-Testmatrix bestanden ist.
