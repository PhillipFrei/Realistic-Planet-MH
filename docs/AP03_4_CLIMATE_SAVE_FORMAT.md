# AP 03.4 – RP2 ClimatePack und ClimateBakeRecord: kompaktes v2-Speicherformat

**Stand:** 12.12.2026 · isolierte .NET-10-Codecs, *kein* eingebundenes RimWorld-WorldComponent-Save/Load.

## Primärquellen (fixierter RP2-Upstream)

- [ClimatePack.cs](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/WorldGen/Climate/ClimatePack.cs) (RP2-Quantisierung)
- [BinaryDataExposeUtility.cs](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/Utilities/Serialization/BinaryDataExposeUtility.cs) (gzip/Base64 + Legacy-Fallback)
- [ClimateData.cs](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/WorldGen/Climate/ClimateData.cs), insbesondere `ExposeGameplayPack()`
- [ClimateBakeRecord.cs](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/WorldGen/Climate/ClimateBakeRecord.cs)
- [ClimateModelVersion.cs](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/WorldGen/Climate/ClimateModelVersion.cs): `Current = 39`
- Lizenz: **CC BY-NC-SA 4.0**, Copyright (c) 2026 Kothliim. Änderungen dokumentiert in [NOTICE](../third_party/RP2.Portable/NOTICE.md).

## 1. Tatsächlich portierte Formate

| RP2-Kodierung | Speicherlayout | Umsetzung |
|---|---|---|
| `LookHundredths` | `Int16` ×100, ±327,68, 2 Byte pro Tile | `ClimatePackCodec.Encode/DecodeHundredths` |
| `LookThousandths` | `UInt16` ×1000, 0–65,535, 2 Byte | `Encode/DecodeThousandths` |
| `LookMillimeters` | `UInt16` ×1, 0–65535 mm, 2 Byte | `Encode/DecodeMillimeters` |
| `LookUnitByte` | `Byte` ×255, 0–1 | `Encode/DecodeUnitByte` |
| `LookFlow` | `UInt16` = round(log₂(1+max(flow,0)) ×2048), Rückweg `2^(raw/2048)-1` | `Encode/DecodeFlow` |
| `LookVector3Hundredths` | 3 × `Int16` pro Wind-/Transportvektor | `Encode/DecodeVector3Hundredths` |
| `ExactElevationMeters` | IEEE754 `float32` ×4 Byte | `Encode/DecodeExactFloat32` |
| Komprimierung | `label_z` = Base64(GZip(rawBytes)); alter `label` = Base64(rawBytes) | `ClimatePackEnvelope` |

**Bewusste Abweichungen:** Die Byte-Reihenfolge ist explizit little-endian statt implizitem `Buffer.BlockCopy` des Host-Prozessors (x86/Apple M3 kompatibel); beschädigte Kompressionsdaten, nicht-finite Werte und unzulässige Arraygrößen verursachen **eine Exception** statt stillschweigender Null-Werte. Decompressed-Limit 6 MB pro Einzelfeld, maximal 1 Mio. Vektoren / Werte. Dieses Limit ist eine neue MH-Schutzmaßnahme und vor der Unterstützung größerer RP2-Planeten zu überprüfen.

## 2. Vollständige v2-Gameplay-Feldliste (genau 19)

| RP2-Key | Feld und Kodierung |
|---|---|
| `seasonalAmp_q` | `SeasonalAmp` · signed /100 |
| `aridity_q` | `AridityIndex` · unsigned /1000 |
| `continentality_q` | `Continentality` · unit byte |
| `upwindRelief_q` | `UpwindReliefIndex` · unsigned /1000 |
| `leeward_q` | `LeewardShadowIndex` · unsigned /1000 |
| `monsoonBoost_q` | `MonsoonBoost` · unsigned mm |
| `flowAccum_q` | `FlowAccumulationTopology` · logarithmischer Flow |
| `driestRain_q` | `DriestSeasonRainMm` · unsigned mm |
| `wettestRain_q` | `WettestSeasonRainMm` · unsigned mm |
| `exactElevationM` | `ExactElevationMeters` · float32 |
| `summerWind_q`, `winterWind_q`, `equinoxWind_q` | Saisonwindvektoren · 3 × signed /100 |
| `transportJune_q`, `transportDecember_q`, `transportEquinox_q` | 3 Transportvektorfelder · signed /100 |
| `juneConv_q`, `decemberConv_q`, `equinoxConv_q` | 3 Konvergenzfelder · signed /100 |

Quelle ist das **Original-`ClimateData.ExposeGameplayPack`**, nicht ein angenommenes Speicherformat. Ein Feld, das im Original `null` sein darf, bleibt hier abwesend; ein vorhandenes Feld mit falscher Tileanzahl wird abgewiesen. `DecodeInto` validiert zunächst **alle** Eingabefelder und ändert die Zielarrays nur nach erfolgreicher Gesamtprüfung. Die über `ClimatePack` nicht gespeicherten Diagnosearrays werden später gemäß Originalmodell neu berechnet.

## 3. ClimateBakeRecord – erhaltener Kern, offene Konfiguration

`ClimateBakeRecord.cs` enthält die Originalmodell-Version `39`, die fünf `SeaLevel`-Enumwerte sowie die Datenpunkte `modelVersion`, `climateSettings`, `hydrologySettings`, `seaLevel`, `axialTilt`, `subcount`, `coverage`, `rainfall`, `temperature`, `riverDensity`, `inputHash`, `bakedAtTick`, `source`, `earthHeightmap` und `tectonicHeightmap`. Der RP2-Geografiehash verwendet original **FNV-1a** über je Elevation (float-Bitpattern der exakten Höhe oder gerundeter Tile-Wert) und Ocean-/Lake-/Other-Klassifikation.

Derzeit liegen `ClimateSettings` und `HydrologySettings` **nur als getrennt geklonte opaque Key/Value-Snapshots** vor. Der Port ist damit ein **Datenkern**, noch kein originales `IExposable`-Objekt: `ClimateConfiguration.CopyFrom`, `HydrologyConfiguration.CopyFrom`, `ForceSaveAll`, `Scribe_Deep` sowie tatsächliche RimWorld-Enummapping-/`Find.World`-Logik fehlen. Es wird kein vollständiges RP2-Bake-Record-Save behauptet.

## 4. Automatisierte Tests

`dotnet run --project tests/Rp2SavePack -c Release` prüft Little-Endian-Goldenwerte, Vorzeichen/Sättigung/Rundung, Winde/Flow, gzip/Base64 + unkomprimiertes Fallback, begrenzte Dekompression, beschädigte Bytes, alle 19 Keys, Roundtrip und Transaktionsfehler sowie Geografie-Hash und unveränderliche Snapshots.

Öffentliche GitHub-Actions-Pipeline führt zusätzlich weiterhin alle `tests/Rules`, `tests/Rp2Portable`, `tests/Rp2State` und `tests/Rp2Bridge -p:UseGameStubs=true` aus. **Keine** privaten RimWorld-/Unity-/Harmony-DLLs werden in GitHub eingebracht.

## 5. Integrationsschritte vor Freigabe

1. **Port der echten RP2-Konfigurationen** einschließlich ConfigValue-Typen und Scribe-Deep-Serialisierung; nicht durch eine abgespeckte neue XML-Struktur ersetzen.
2. **Staging-`WorldClimateComponent`** so erweitern, dass alle v2-Daten sowie `PoleMean`, `EquatorMean`, `BaseRain`, `ClimateBakeRecord` und `formatVersion` gemäß Original-Savekeys zusammen gespeichert und nach echter Ingame-Ladeprüfung rekonstruiert werden.
3. **Legacy-v1**: vollständige `ClimateData.ExposeLegacyV1`-Kompatibilität, sofern alte RP2-Welten unterstützt werden sollen; sonst explizite Migrationsbeschränkung.
4. `FinalizeInit`, `ApplyExactElevations`, `DeriveGameplayFromTiles`, Neuaufbau der Diagnose-/Winddaten, Modellversionsabgleich und Save-Load-Roundtrips für Seeds verschiedener Weltgrößen.
5. Privater `net10`-Build gegen die vorhandenen echten 1.7-Referenzen und anschließend Mac-M3-Ingame-Test; erst nach verifizierter Laufzeit die Veröffentlichung der RP2-Option.

**Bis dahin bleiben `Rp2BackendReleased = false` und `Rp2ReleaseGate.BackendAvailable = false`. Der installierbare MH-0.1.0-Mod ist unverändert.**
