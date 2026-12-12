# AP 03.1 – Erste überprüfbare RP2-Quellportierung (.NET 10)

**Stand:** erster isolierter Astronomie-Baustein. **Nicht** als RP2-Weltgenerator oder 1.7-Ingame-Test freigegeben.

## Versions- und Quellnachweis

- RP2-Quelle fixiert: `Koth-87/RP2-Public` Commit `4c070862e59fb4fef1393c183a2d808ea08f1def` (22.11.2026).
- 1.7-Zielreferenzen für den bestehenden MH-Mod: `Assembly-CSharp` 1.7.9833.26819, `0Harmony` 3.0.0.0, Ziel `.NET 10`; Signaturen in [AP01_API_VERIFIED](AP01_API_VERIFIED.md) geprüft.
- Nutzerlog vom 12.12.2026 meldete **RimWorld 1.7.5028 rev893** und erfolgreiches Initialisieren von MH 0.1.0; dies ist **kein** Nachweis für RP2-Backend-Funktion.
- Primärquelle: [RP2-Astronomie](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/WorldGen/Astronomy).

## Tatsächliche Portierung

| Umgesetzte Methode/Daten | Original | Änderung | Spielintegration |
|---|---|---|---|
| `AxialTilt` (5 Werte) | `AxialTilt.cs` | Namespace isoliert; .NET 10 | keine |
| `AxialTiltDegrees.GetTiltDegrees` | Teil von `AxialTiltCurves.cs` | Reiner enum→Grad-Lookup ohne Verse.SimpleCurve | keine |
| `AxialAnnualInsolation.TemperatureOffset` | `AxialAnnualInsolation.cs` | `UnityEngine.Mathf` → `System.MathF`; gleiche Legendre-Formel | keine |
| `SolarSolsticeGeometry.GetSolsticeInsolation` | Teil von `SolarGeometry.cs` | `Math`/ `MathF` statt Unity; alle Original-Ausgabegrößen | keine |
| `SolarSolsticeGeometry.DiurnalAltitudeSpanFactor` | Teil von `SolarGeometry.cs` | `System.MathF` statt Unity | keine |

### Kompiliergrenze

`third_party/RP2.Portable/Rp2Portable.csproj` ist ein eigenes `net10.0`-Projekt **ohne** RimWorld-, Unity- oder Harmony-Referenzen. Weder `Source/RealisticPlanetMH.csproj` noch das Installationspaket referenzieren dieses Modul. Der bisherige `ClimateModeContract` hat `Rp2BackendReleased=false`.

Dies ist **bewusst noch keine Anbindung an die WorldGen-Patches**: Ohne vollständig portierte ClimateOrchestrator- und Persistenzmodule darf die reine Mathematik keine Vanilla-Tilewerte verändern.

### Öffentliche Tests

`dotnet run --project tests/Rp2Portable -c Release` prüft:
- exakte fünf Tilt-Werte 0°, 11,25°, 22,5°, 33,75°, 45° sowie Normal-Fallback;
- 0-Korrektur beim Referenztilt 22,5°, Nord-/Süd-Symmetrie und endliche Jahresmittelwerte;
- polare und äquatoriale Temperaturtrend-Eigenschaften;
- Sonnenwende-/Taglänge-Berechnung, Polarnacht und Sonnenstandspanne;
- die GitHub-Actions-Pipeline führt die Tests aus.

Dies ist **kein** Beleg für richtige Gesamt-Klimadaten, Kartenaufbau, Pflanzenruhe oder Kompatibilität im Spiel.

## Lizenz und Originaldateischutz

`third_party/RP2.Portable/LICENSE.md` reproduziert die **CC BY-NC-SA 4.0** des Autors Kothliim. Jede portierte Datei hat Quellpfad und Commit als Attribution; `NOTICE.md` dokumentiert jede Modifikation. Die bestehende MH-MIT-Basis verbleibt getrennt. Es wurden weder Original-RP2-Binärdateien noch geschützte RimWorld-/Unity-DLLs in das öffentliche Repository aufgenommen.

## Nächste verbindliche Abhängigkeiten

1. **AP03.2 – 1.7-Kompatibilitäts-Adapter:** Quellabhängigkeiten von `ClimateOrchestrator`, `ClimateData`, `WorldGenerationOrchestrator` und der aktuellen 1.7-Terrain-Methode tabellarisch auflösen. RP2s `net48/Krafs.Rimworld.Ref 1.6.*` kann nicht blind weiterverwendet werden.
2. **AP05 – RP2-Backend:** den umfassenden Klima-/Hydrologie-Code in getrenntem Build isolieren und erst nach vollständigem, privaten 1.7-API-Test über einen **einzigen** bedingten Harmony-Dispatcher aktivieren.
3. **AP08 – Jahreszeiten:** restliche `SolarGeometry`/SimpleCurve/GenDate-/PlantSeason-Integration separat portieren; Save/Load und Spielrhythmus 60 Tage prüfen.
4. **AP09/AP12 – Modusserialisierung:** bei Weltgenerierung festgelegten Modus und Schema-Version sicher im Save speichern; alte MH-Welten auf Vanilla belassen; keine nachträgliche Klimamodusänderung.

**Keine Freigabe/ZIP:** Erst nach funktionsfähigem Gesamtport und praktischen Ingame-Tests eine installationsfertige ZIP erstellen.
