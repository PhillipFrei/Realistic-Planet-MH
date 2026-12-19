# AP11a – Revisionsaudit RP2 → MH (0.2.12)

Stand: 19.12.2026. **Bestandsaufnahme, kein neuer Funktionspatch.** Dieser Audit ergänzt AP11_0212.md und AP12_0212.md; bereits erledigte Arbeitspakete werden nicht wiederholt.

## Quellen und Prüfgrenze

- [RP2 Original, festgeschriebener Commit](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def).
- [MH Vergleichsstand](https://github.com/PhillipFrei/Realistic-Planet-MH/tree/47a612b5cfd06161b5efc67a1b81f07d215009d1), [PR #24](https://github.com/PhillipFrei/Realistic-Planet-MH/pull/24), [AP11](https://github.com/PhillipFrei/Realistic-Planet-MH/blob/47a612b5cfd06161b5efc67a1b81f07d215009d1/vanilla-plus/compatibility/AP11_0212.md), [AP12](https://github.com/PhillipFrei/Realistic-Planet-MH/blob/47a612b5cfd06161b5efc67a1b81f07d215009d1/vanilla-plus/compatibility/AP12_0212.md).
- Archivierter RP2-Quellbaum aus früherer Übergabe: 228/228 C#-Dateien anhand Git-Blob-SHA1 mit Originalcommit verglichen; keine fehlenden, abweichenden oder zusätzlichen Dateien im verglichenen C#-Baum. Vollständiges Inventar unten.
- Lokaler 0.2.12-Build: ZIP-SHA256 `52d8c977ab9b5cbd8503690e8a7114f4753993697c91abacec7f95ea00002a42`, entsprechend AP12. Lokale Build-Eingaben prepare_0212.py und DensityHooks0212.cs inhaltsgleich mit GitHub-Blobs.
- Lokale RimWorld-Referenz Assembly-CSharp.dll: SHA256 `2eb731476ccc7ead289d97a797345d3a45d5fe1b8c878c0b4ee8f9ce53f0fc37`, identisch mit installierter Referenz. Native 1.7-IL für Straßen-/Ancient-Sites-Dichte kontrolliert.
- Vollständige Quelleninventarisierung und gezielter Vergleich der für MH relevanten Methoden; **keine zeilenweise Verifikation aller 228 RP2-Dateien und kein vollständiger In-Game-Verhaltensnachweis**. AP12 dokumentiert 600 kombinierte Preset-Prüfungen an der ZIP-DLL; diese Tests werden hier nicht als neu ausgeführt ausgegeben. Kein neuer Spieltest, kein neuer Build, keine Änderung der lokalen Spielinstallation.

## Entscheidungsmatrix

| Funktion | Original RP2 | MH 0.2.12 / Unterschied | Entscheidung |
|---|---|---|---|
| Weltgröße / Grid | Patch_WorldGrid_RegisterPlanetLayer | GeometryHooks, lokaler Generierungsscope statt globaler RP2-Konfiguration; Slider 5–11, Standard 10 | Behalten; Native 1.7-Schichtregistrierung |
| Abdeckung | Page_CreateWorldParamsRP, WorldGenPreset | MH 5–100%; frischer Standard 100%, RP2-Presetstandard 30% | Abweichung dokumentieren; nicht still ändern |
| Meeresspiegel | Patch_WorldGenStep_Terrain; feste ElevationRange-Grenzen, Max. 9000 | ElevationNoiseHook/ElevationScope an native 1.7-Grundwerte (Max. 5000, Min. −500) angepasst; Normal = Identität | Adapter behalten; Wasseranteile im Spiel testen |
| Gebirgshöhe | WorldGenerationOrchestrator.ExecutePhase1_TerrainGeneration: positive Höhen skalieren | Mountains.Relief skaliert wieder alle positiven Höhen, nicht nur Bergmaske | Originalmathematik bereits zurückgeholt |
| Gebirgshäufigkeit | HillinessAnalyzer hängt an RP2-Terrain-/ClimateData und Analyseschritten | MountainMath.Range verändert natives Hilliness-Noise, keine identische RP2-Verteilung | Bewusster Adapter; Zielwirkung testen |
| Flussdichte | Patch_WorldGenStep_Rivers; RP2 hydrologische Flussdaten, eigene Zeichnung, temporäre RiverDef-Schwellen | DensityHooks: native AccumulateFlow-Skalierung und Skip bei Null | Behalten, nicht unabhängige RP2-Hydrologie suggerieren |
| Straßendichte / Endpunkte | Patch_WorldGen_Densities: Kandidatenschwelle 0,05 / max(0,001, Faktor), zusätzliche Knoten × Faktor | DensityHooks mit derselben Mathematik im Scope GenerateRoadEndpoints; native IL bestätigt Anker | Bereits erledigt; keine erneute Straßenimplementierung |
| Ancients / Straßenknoten | Patch_WorldGen_Densities: ancientSitesPer100kTiles skalieren | Natives Sample der FloatRange vor GenMath.RoundRandom skalieren, kein persistenter Feldwechsel | Originalintention erreicht, native Rundung; Null erzeugt keine neuen Sites in dieser Methode |
| Achsneigung | AxialAnnualInsolation / AxialTilt, weitere Jahreszeiten-, Tageslicht-, Temperatur- und Pflanzenpatches | Jahresmittel der Einstrahlung als Noise-Adapter, 22,5° = Identität; keine vollständige Saisonsimulation | Formel beibehalten, Laufzeitpatches zurückgestellt |
| Höhlen GL | GeologicalLandforms_Compat: Null → Schwelle 1, sonst 0,4 − 0,7 × Dichte | CaveIntegration, genaue GL-1.8.1-MVID-Prüfung, temporärer Scope mit Wiederherstellung; 100% unverändert | Formel vorhanden; Integration mit lokalem GL in Spieltest prüfen |
| Insektengebiete | VFEInsectoids_Compat | Nur in passender Modumgebung sichtbarer, inaktiver UI-Eintrag; nicht im aktiven lokalen Modset | Kein weiterer Adapter ohne Bedarf |
| Biome / Wetter / erweitertes Klima | Eigene BiomeWorker, Klima, Ozeanströmungen, Feuchte, Erd-Höhenkarte, Hydrologie | Native Vanilla+-Generierung, ältere Biome-Daten archiviert / nur lesbar, Advanced Climate deaktiviert | Nicht automatisch portieren |
| MMF / Weltkartenlayer | Eigene Render-/MapMode-Komponenten, WorldRegen und Save-Kompatibilität | Kein MMF-Backend im Vanilla+-Projekt | Ausgeschlossen; keine erneuten SOS2-Flackerfixes |
| Faction-/Worldgen-Presets | WorldGenPreset, FactionSetupPreset, Manager; enthalten auch verschachtelte Klimadaten | LegacyProfiles importiert unterstützte Parameter und Fraktionen, ergänzt erforderliche Fraktionen, bewahrt Rohdaten, eigene Ablage | Behalten und Anwendbarkeit getrennt von erfolgreichem Lesen darstellen |
| Preset-Feldmigration | climateConfig.mountainHeight, mountainousness, ältere hillinessBias; weitere Klima-/Hydrologiefelder | Unterstützte Werte werden projiziert; historische mountains/insectTerritoryScale und Backendfelder nicht als aktive Einstellungen übernommen | Grenzen explizit dokumentieren; kein Verlust der archivierten Originaldaten behauptet |
| UI / native Wizard | Page_CreateWorldParamsRP, Presetdialoge, Advanced Climate/Biomes | RP2-orientierte Hauptseite, native Folgeseiten, inaktive Backendfunktionen nicht freigeschaltet | Layout erhalten; nur konkrete fehlende Bedienfunktion korrigieren |
| Zufall | Randomize: u. a. Coverage, Gebirgshöhe/-häufigkeit, GL-Höhlen sowie klassische native Werte | RandomizeSupported beschränkt sich aktuell auf Seed, Regen, Temperatur, Population, Meeresspiegel und ggf. Pollution | Kleine echte funktionale Lücke: unterstützte RP2-Zufallsregeln übernehmen, keine inaktiven Werte würfeln |
| Preset mit gesperrtem Regler | Werte können je nach Mod/DLC nicht anwendbar sein | ApplyWorldPreset kann nicht-neutrale Werte speichern, während Availability-Guard Anwendung unterbindet | Statische potenzielle UI-Lücke: erhaltenen, aber momentan nicht wirksamen Wert klar kennzeichnen; keine Warnung bei vollständig angewandtem Profil |
| Mod-Kompatibilität | Zahlreiche spezielle RP2-Backend-Integrationen | Native DLC-/FactionControl-/GL-Grenzen; keine pauschale Übernahme der RP2-Module | Nur konkrete MH-bedingte Fehler nach reproduzierbarem Test beheben |
| SettlementDensity / MountainRange-Namen | Patch_FactionGenerator_SettlementDensity, Patch_FeatureWorker_MountainRange | Kein gleichwertiger RP2-Adapter bestätigt | Nur bei tatsächlichem Problem (z. B. Grid-Skalierung / Namensverteilung) erneut prüfen |

**Straßenhinweis:** Die Formel steuert Endpunktauswahl und Zusatzknoten, nicht unmittelbar die Gesamtlänge aller Straßen. Fremde Mods können zusätzliche Quellen haben. Die Funktion ist mathematisch zurückgeführt, aber noch nicht im laufenden Spiel abgenommen.

## Verbindliche Strategie für die weitere Arbeit

1. Originalformel/Originalfunktion zunächst identifizieren; isoliert übernehmen, wenn diese ohne RP2-Backend und globale Seiteneffekte in 1.7 funktioniert.
2. Wenn nicht isolierbar: native Methode verwenden, kleinstmöglichen, auf Welterstellung begrenzten Adapter einsetzen und die verbleibende Verhaltensabweichung benennen.
3. Bestehende native Generierung, Preset-/Save-Lesbarkeit und lokale Mod-Kompatibilität haben Vorrang. Kein automatisches Nachladen des RP2-Klimasystems, der eigenen Biome oder des MMF.
4. Eine neue Option nur dann als tatsächlich aktiv ausweisen, wenn sie angewendet wird. Alte, nicht anwendbare Werte ggf. archivieren/kennzeichnen, nicht pauschal ablehnen.
5. Keine Runtime-Rendering-/Kamera-Patches zur Behandlung des akzeptierten SOS2-Flackerns; kein erneuter Umbau funktionierender Straßen- und Terrainadapter.

## Empfohlene nächste Schritte

- **AP11d-Nachprüfung (klein):** Original-Randomize für tatsächlich unterstützte Regler wiederherstellen. Preset-Anwendbarkeit bei geblockten nicht-neutralen Reglern als unaufdringlichen Zustand kenntlich machen; keine neue Erfolgsmeldung. Wertbereiche und Defaultabweichung getrennt prüfen. Vor Umsetzung keine Änderung der Funktionsgrenzen.
- **AP12 In-Game-Abnahme:** fester Seed, gleiche Abdeckung und Grid, je Regler Minimum/Neutral/Maximum; Meer-/Landanteile, Höhen-/Hilliness-Verteilung, Flüsse und Straßen vergleichen. Alte Profile laden (inkl. Fraktionen, gespeicherte aber inaktive Werte); native Folgeseiten, Neu-/Alt-Spielstand und orbitaler Pause/Zoom nur als Regression prüfen (Flackern bleibt akzeptiert).
- Lokale Modkonfiguration enthält u. a. Biotech, Save Our Ship 2, Geological Landforms, More Vanilla Biomes, Camera+ und Borders of the Rim; keine Odyssey-/VFE-Insectoids-/FactionControl-Aktivierung in der gelesenen Konfiguration. Diese Liste ist kein Nachweis eines laufenden Spiels.
- AP11b/c sind im Vergleichsstand bereits bearbeitet. Keine Duplikation; AP12 hat einen technischen Vorlauf, die In-Game-Abnahme ist offen.

## Vollständiges C#-Quelleninventar (Originalcommit)

Alle 228 Pfade mit originalem Git-Blob-Hash. Die Zuordnung ist eine **Datei-/Funktionsbereichs-Klassifikation für Portierungsentscheidungen**, kein Beweis, dass jede einzelne Zeile getestet oder kopiert wurde. Mischdateien können sowohl übernommene als auch ausgeschlossene Teile enthalten; die Entscheidungsmatrix oben ist für die konkrete Funktion maßgeblich.

- A – Originalformel/Logik bereits übernommen (teilweise in 1.7-Adapter): 5 Dateien
- B – Funktionsziel in 1.7-Adapter, nicht vollständige Originalimplementierung: 6 Dateien
- C – Profil-/UI-Funktion mit Kompatibilitäts- oder Archivgrenzen: 31 Dateien
- D – Bewusst zurückgestellt; RP2-Backend oder Laufzeit-Eingriff: 128 Dateien
- E – Separates Kompatibilitäts-/Bedarfs-Thema; keine pauschale Übernahme: 37 Dateien
- F – RP2-Infrastruktur; keine eigenständige Portierung vorgesehen: 21 Dateien

### A – Originalformel/Logik bereits übernommen (teilweise in 1.7-Adapter)

| RP2 Pfad | Original Git-Blob-SHA1 |
|---|---|
| `Source/Compatibility/GeologicalLandforms_Compat.cs` | `0d8fc65312de6678eebe08c2d7e7cd59c6381b47` |
| `Source/Patches/WorldGen/Patch_WorldGen_Densities.cs` | `0c0333e1dc2d1fd6bb42cf60f23216e7b6331675` |
| `Source/Patches/WorldGen/Patch_WorldGrid_RegisterPlanetLayer.cs` | `c3122940c96bec4f5e978ea9e1d2a549119043d0` |
| `Source/WorldGen/Astronomy/AxialAnnualInsolation.cs` | `97dc9a9b1fb03978d7a7ad2b19447b058d185369` |
| `Source/WorldGen/Astronomy/AxialTilt.cs` | `7585695ba460c218edf05e01f21a66e073c75ad2` |

### B – Funktionsziel in 1.7-Adapter, nicht vollständige Originalimplementierung

| RP2 Pfad | Original Git-Blob-SHA1 |
|---|---|
| `Source/Patches/WorldGen/Patch_WorldGenStep_Rivers.cs` | `2054afe776c7395987793fe1998ec0ece339a458` |
| `Source/Patches/WorldGen/Patch_WorldGenStep_Terrain.cs` | `e8e70c94a763b2072831b991ccb078498a30d280` |
| `Source/Patches/WorldGen/Patch_WorldGen_GenerationScope.cs` | `713012720dcbf96c6a0e37b51505b5cc751a6aa5` |
| `Source/WorldGen/Geography/SeaLevel.cs` | `0ae215c1f57014671b1650ba3095511425c03355` |
| `Source/WorldGen/TerrainAnalysis/HillinessAnalyzer.cs` | `6d966ee918d3dfbc867ee0b4d92e735e397be2c1` |
| `Source/WorldGen/WorldGenerationOrchestrator.cs` | `f1a4d111c4dd89b288b07f31dd1701e55a7fa334` |

### C – Profil-/UI-Funktion mit Kompatibilitäts- oder Archivgrenzen

| RP2 Pfad | Original Git-Blob-SHA1 |
|---|---|
| `Source/Core/Configuration/BiomeConfiguration.cs` | `e248ebefa7afb1e2523e1715c9fb9a5954568e0b` |
| `Source/Core/Configuration/BiomeMetadata.cs` | `ed37fcb75e61bc2a4c2a0ffbd6d5444984537277` |
| `Source/Core/Configuration/ProfileManagerConfiguration.cs` | `b8354e7560073425ac58bc3ece0643e3b6901951` |
| `Source/Patches/UI/Patch_PageUtility_StitchedPages.cs` | `e6de58479d52eaa508883760f1e00ffc1b49aec1` |
| `Source/Patches/UI/Patch_Page_CreateWorldParams_Reset.cs` | `14676de2d40761ef621a283259d0a584dc9c5ac6` |
| `Source/Patches/UI/PlanetInfoPanelPatch.cs` | `87b47e29478a63dc7edb29fa95188ae292a852f1` |
| `Source/Patches/UI/TileInfoPanelPatch.cs` | `b493c0a0dd7db87ce81bc4f1327a7267ec9a8698` |
| `Source/Presets/Biomes/BiomePreset.cs` | `25506ba6f90cf611ad4081a000ef75d22ffa8a03` |
| `Source/Presets/Biomes/BiomePresetManager.cs` | `c5f4fc1dda74b56680ef9a3c0b7980a873298fa9` |
| `Source/Presets/Biomes/BiomeProfile.cs` | `920a9060f81bc5b4a53bbed51d90a9c4bff0f288` |
| `Source/Presets/Biomes/BiomeProfileManager.cs` | `5fe3d66fb0f53d1fc28350f028eef4a8e41abe5f` |
| `Source/Presets/Biomes/PerBiomePreset.cs` | `47efd24df92ca9a5373bcdb147a55fd7baa00f20` |
| `Source/Presets/Biomes/PerBiomePresetManager.cs` | `834db15208874f9066eb2e46eb30c1a8569f1627` |
| `Source/Presets/Factions/FactionPresetManager.cs` | `ed5392fc328e94e1df307d21cca6dc735190db00` |
| `Source/Presets/Factions/FactionSetupPreset.cs` | `08978db9ab3da583bdcadaff12ffeedaa857d9f3` |
| `Source/Presets/WorldGen/WorldGenPreset.cs` | `44749e8f870843cbdf7c057f22341a293fad3287` |
| `Source/Presets/WorldGen/WorldGenPresetManager.cs` | `0eca1ae28ab9349d39b3168d6d90230a9a868cd7` |
| `Source/Presets/WorldGen/WorldPreset.cs` | `e774f6e47a2b1328dffbcdbd13392b7eabc3779a` |
| `Source/UI/Dialogs/Dialog_AdvancedBiomes.cs` | `936b61f7cafc2fc3ff3f0c7d1c991d28ef35abd3` |
| `Source/UI/Dialogs/Dialog_AdvancedClimate.cs` | `927fe00adca9846f407af70fdea89f64933d2683` |
| `Source/UI/Dialogs/Dialog_BiomeEditor.DefTab.cs` | `a511a042ccf21051e7101a718a65d9287f9bb5fe` |
| `Source/UI/Dialogs/Dialog_BiomeEditor.WorkerTab.cs` | `5a36d5410c64d27f62642e848869a1b3bef1fa06` |
| `Source/UI/Dialogs/Dialog_BiomeEditor.cs` | `2612a6805933b07836c8a862f0b4e18442cc3774` |
| `Source/UI/Dialogs/Dialog_RenamePreset.cs` | `b4f14b6e2bcafd89572f65032d899116d8e0dbfd` |
| `Source/UI/Dialogs/Dialog_SaveWorldGenPreset.cs` | `7177cc315018bc661c3c9e1b1ae0e33057ff3c1e` |
| `Source/UI/Dialogs/IntegerInputDialog.cs` | `fae89a8001a1df1c426ca4a6151d019793868e7f` |
| `Source/UI/Dialogs/SaveFactionPresetDialog.cs` | `4c545d8df0ad60a388f307176a7590f071e05681` |
| `Source/UI/Pages/Page_CreateWorldParamsRP.cs` | `ce253b99c820e11f35f8553bd3cfdc10e48d57f9` |
| `Source/Utilities/PresetFileNames.cs` | `137aae7050f2ca2756179683b42c55ddd236283f` |
| `Source/Utilities/Serialization/XmlPresetStore.cs` | `e60811625822d9804f3dd72cb23f3dd74f82e399` |
| `Source/Utilities/UI/RandomWorldParameters.cs` | `2e1b4d5a3e0e6db303b8ed8b0395b7a9fa01092a` |

### D – Bewusst zurückgestellt; RP2-Backend oder Laufzeit-Eingriff

| RP2 Pfad | Original Git-Blob-SHA1 |
|---|---|
| `Source/Biomes/Core/BiomeConditionRegistry.cs` | `bd76e6ef3b7a849d5ce550dc40c3083ac4e97beb` |
| `Source/Biomes/Core/BiomeContentHelper.cs` | `4351d009dfd3fe4450f25c21c6e023e2294d71a8` |
| `Source/Biomes/Core/BiomeSelector.cs` | `76d680090f40e7b28ae7b02f7a8495fe592cfff6` |
| `Source/Biomes/Core/BiomeWorkerBase.cs` | `fccbe0f9260682ec95a677d6812db4a8d4516c43` |
| `Source/Biomes/Core/BiomeWorkerManager.cs` | `c604ed0543b8b41be9bba81ba0b2c0c3d2097442` |
| `Source/Biomes/Core/ForeignPeaks.cs` | `f5260c1ce99d9f3eb45b143e4c0750d84fcc3522` |
| `Source/Biomes/Core/GenericRP2Worker.cs` | `76930bfb855e559a1a1a84fdc9cc77b25335cf44` |
| `Source/Biomes/Custom/ColdDesert.cs` | `0b23fd8904fb7d3ae47877110b8c46bdfc1dd2ec` |
| `Source/Biomes/Custom/Oasis.cs` | `fdbeea7642a756c6056f19cc794f7cf4bcb1cdd6` |
| `Source/Biomes/Custom/Permafrost.cs` | `12f62eacbce98aa003d9b418bfcf54355a2aad04` |
| `Source/Biomes/Custom/Prairie.cs` | `75672c0385c0c3d7b566592aef2ec8aab7ffaa01` |
| `Source/Biomes/Custom/Savanna.cs` | `dff16244271278648c078d20bfddcd4f0e4df44f` |
| `Source/Biomes/Custom/Steppe.cs` | `aa52000af8db5e37446feaaf11703005afba3af4` |
| `Source/Biomes/Odyssey/GlacialPlain.cs` | `dbd0f4abbf0e9f285076743c5b93376f8fd873a2` |
| `Source/Biomes/Odyssey/Glowforest.cs` | `8411dcf98fd6c520a4f6567e7aca881090a694b2` |
| `Source/Biomes/Odyssey/Grasslands.cs` | `0a8fa355ddb2d0d4b24b9003aeff0b1df93fecc9` |
| `Source/Biomes/Odyssey/LavaField.cs` | `2612eeb820a43ef4fd987c9adb9c5a3209236b67` |
| `Source/Biomes/Odyssey/Scarlands.cs` | `49bacfd773494c22d2b6b979f5d35857eb9a0456` |
| `Source/Biomes/Vanilla/AridShrubland.cs` | `3cd26c47cc10a2e1682f2235fbc96eea9e76c324` |
| `Source/Biomes/Vanilla/BorealForest.cs` | `4da7462c39422651d923d2df3cc19536be2f01d4` |
| `Source/Biomes/Vanilla/ColdBog.cs` | `3053dd513e80f19624425f1e28a66c282cea023a` |
| `Source/Biomes/Vanilla/Desert.cs` | `65b647aee7baf141098d76d7787c40d78723f73b` |
| `Source/Biomes/Vanilla/ExtremeDesert.cs` | `c17c7f0640c0a9a47165b41c234b894f51428831` |
| `Source/Biomes/Vanilla/IceSheet.cs` | `ab2387a0c19858bc5a16e73d54ef3f1766617a10` |
| `Source/Biomes/Vanilla/SeaIce.cs` | `31af539b503d3e64986be67246915daad6a99b9f` |
| `Source/Biomes/Vanilla/TemperateForest.cs` | `55174ea409e616a86ed4caf153617a78a301c1a9` |
| `Source/Biomes/Vanilla/TemperateSwamp.cs` | `3982f28ee7d95b9d7708cdff3889f7cc82a23ba2` |
| `Source/Biomes/Vanilla/TropicalRainforest.cs` | `b1a313b4e45dc2c67a4fd0f55c7b1f9df2a5eb66` |
| `Source/Biomes/Vanilla/TropicalSwamp.cs` | `81397b25d4f622478437718dc128235a6a223890` |
| `Source/Biomes/Vanilla/Tundra.cs` | `12fe2606bf2cbefef2a2b7a9a6078cea165c38af` |
| `Source/Core/Configuration/ClimateConfiguration.cs` | `bb27970633cd18546d4a760bc2a1ecf95fd42176` |
| `Source/Core/Configuration/HydrologyConfiguration.cs` | `94dddcae6722a3df78d0c568067f920a6f42bfd7` |
| `Source/Core/Configuration/MMFConfiguration.cs` | `46369d6a4b17a88db122a7b240ac4172f5fac9ec` |
| `Source/Core/Planets_GameComponent.cs` | `1f38c0ba979c04a18bc84943014a1f9c1da73601` |
| `Source/MMF/Cache/EdgesCache.cs` | `14cebcc3ba8dab99b5745b6e6e4fe6ce983b38ae` |
| `Source/MMF/Cache/RegionCache.cs` | `62a6ef74207d25d9664a0e710b900336bd1c68ac` |
| `Source/MMF/Core.cs` | `ae195d1149edbba92da90f4c673a542306466466` |
| `Source/MMF/MapModeComponent.cs` | `52627df47a121fdad2cb0a73cae826ef5e7717c6` |
| `Source/MMF/MapModeUI.cs` | `77031680bcc30d59e5863569c76d9fd8fa256589` |
| `Source/MMF/MapModes/MapMode.cs` | `66e94860ad8783923addf186a2ccb946e1e0152d` |
| `Source/MMF/MapModes/MapMode_Dropdown.cs` | `8244924f886eeff277b8802ca34952b9bd174e7d` |
| `Source/MMF/MapModes/MapMode_GrowingPeriod.cs` | `e80109e59755005260d793ba57d9b0a7859988b2` |
| `Source/MMF/MapModes/MapMode_Terrain.cs` | `afb9053cfd3fda0033aa1cf0bc929009170d323d` |
| `Source/MMF/MapModes/Regions/MapMode_Features.cs` | `4dc4df591ee971d9fc791567b2207817dd3f6a36` |
| `Source/MMF/MapModes/Regions/MapMode_Region.cs` | `a0e0a2208cba65d6297d017166f4360ce6c4807b` |
| `Source/MMF/MapModes/Regions/Region.cs` | `849105875e1fe2203bd02bec2fd258b50ad30321` |
| `Source/MMF/Materials.cs` | `377f495ff5eb272cc2e40bb2c03ab48e30e131dc` |
| `Source/MMF/ModCompatibility.cs` | `473ec4af9aa2a811bbbac40656b5dc48dd68e2c6` |
| `Source/MMF/Patches.cs` | `320c67f19df0214f9191a22c6721a838f2b3056c` |
| `Source/MMF/Patches_MMF_SaveCompat.cs` | `1fd5a50c23a46d8fe992fd7d0d07de4937cf417f` |
| `Source/MMF/Resources.cs` | `c96352f8e182909ca8e7151f9588da20f07eb439` |
| `Source/MMF/Settings.cs` | `1e19046daeed04143ec1d31c9d9c2bd672a27768` |
| `Source/MMF/TaskHandler.cs` | `80f32de08258784a9cc7cc10eff0b9d6cdc42476` |
| `Source/MMF/TileUtilities.cs` | `633d6c09698427f1d67d0e3dea5f6ff3b19e12d3` |
| `Source/MMF/WorldLayers/WorldLayer_MapMode.cs` | `f8cd058ea38584bb0fe3fae0b9865023ca448c5a` |
| `Source/MMF/WorldLayers/WorldLayer_MonsoonWind.cs` | `cac943630e5fbb4a5e9cddd9afdc3201638aabc4` |
| `Source/MMF/WorldLayers/WorldLayer_OrographicUplift.cs` | `c04188acfa4d00051fc24697a3ef2480f344dee2` |
| `Source/MMF/WorldLayers/WorldLayer_RainShadow.cs` | `c914bcabef5830247c691e14b4c578212228a339` |
| `Source/MMF/WorldLayers/WorldLayer_Region.cs` | `69ab8add52477cedf0dc97b92b6a2703bbfe352d` |
| `Source/MMF/WorldLayers/WorldLayer_RidgeNormal.cs` | `cc2a82c67d4fa4d49b43cb1ec166cc2ed4de608c` |
| `Source/MMF/WorldLayers/WorldLayer_Ridges.cs` | `b4eddf93529331af7de83a9aac70bf155d678a09` |
| `Source/MMF/WorldLayers/WorldLayer_Selection.cs` | `243ef1a3c2f60c7b5a784a1dcfa4a5c57e6487b0` |
| `Source/MMF/WorldLayers/WorldLayer_Terrain.cs` | `bc1a8cf0593a0c2af7a6e9aaa98a2bab2006530d` |
| `Source/MMF/WorldLayers/WorldLayer_WindDirection.cs` | `180459b7f92e083616c48e2e9e56ae1051020ddd` |
| `Source/MMF/WorldLayers/WorldRegenHandler.cs` | `ceaf334101b2beb2ab1316c5acf5b3b9cc15f25f` |
| `Source/MapModeFramework_Shim/TypeForwarders.cs` | `28223c7a4bfccff7a313f6ffa3f2df8b6805d9af` |
| `Source/Patches/Biomes/Patch_BiomeDef_Worker.cs` | `d40de2d155c61afd060b896d00bf884e9992831a` |
| `Source/Patches/Climate/DiurnalSwing.cs` | `ea04e3636b0d8fbb834cf664ad5ebeb69796822b` |
| `Source/Patches/Climate/TemperaturePatches.cs` | `27a2017abedfe3e8ab4f5c9b1da57ea1162de21c` |
| `Source/Patches/Gameplay/PlantSeasonPatches.cs` | `446a29eb031a9dc5b27e820faab332e9b0916c5e` |
| `Source/Utilities/WorldGen/ClimateGeometryHelpers.cs` | `08b161ffd2e3a2400a12d832a374fac1805adc17` |
| `Source/Utilities/WorldGen/SpatialTileIndex.cs` | `dcde84c08a8f5bbda9c38b604b4498ecfdb93a51` |
| `Source/WorldGen/Astronomy/AxialTiltCurves.cs` | `640164fdb8d39385b868bd40ec858095e3281629` |
| `Source/WorldGen/Astronomy/SolarGeometry.cs` | `2415bd87fa561f443652cc419b2d475dfdaf3dc1` |
| `Source/WorldGen/Climate/BakeQuantizer.cs` | `f00ad0089d9b4b804f2c07c77c681c7ca65b0539` |
| `Source/WorldGen/Climate/Circulation/CirculationLayer.cs` | `e11e261ab329b00273ec13192cc4139d39f333d3` |
| `Source/WorldGen/Climate/Climate.cs` | `08b90df71f8939456c7fdbb0f6f26ff2f3557140` |
| `Source/WorldGen/Climate/ClimateBakeRecord.cs` | `8203bc1b7ea91a777bed9b09d6cd79f1f1259979` |
| `Source/WorldGen/Climate/ClimateData.cs` | `aedbd279b5a87ca62e787d3959c797f0f4e32c8f` |
| `Source/WorldGen/Climate/ClimateDiagnostics.cs` | `a62f4511c587a6e9aae739f86acfd85a85cba074` |
| `Source/WorldGen/Climate/ClimateModelVersion.cs` | `af5ed8d8002648c41c3906f27586ea2b815f862e` |
| `Source/WorldGen/Climate/ClimateOrchestrator.cs` | `f2b9e4dccbadb14d74d4772297e43ecd87d79eae` |
| `Source/WorldGen/Climate/ClimatePack.cs` | `4de5b5e83521af37a45e63f2ad652e3ac3827292` |
| `Source/WorldGen/Climate/ClimateReferenceData.cs` | `dc8e7f1719690378ca12a8996aa92ecaa7a99596` |
| `Source/WorldGen/Climate/ClimateSample.cs` | `2d5f3fd1763ae3cb0379ca99bff61022c432ecdc` |
| `Source/WorldGen/Climate/ClimateUtility.cs` | `80a5fa9b662c5de8b3df006671cca71fc06ae91d` |
| `Source/WorldGen/Climate/DailyRange.cs` | `a9187fad031350879c9001dd040f41da8a103187` |
| `Source/WorldGen/Climate/IClimateLayer.cs` | `e899c9ef9cd741fde4247ccfb85b1e50d91cb83a` |
| `Source/WorldGen/Climate/Layers/GeographyLayer.cs` | `7ba26fd54b1858ff652496cc48cfa4d90716017c` |
| `Source/WorldGen/Climate/Layers/HydrologyLayer.cs` | `f420e6619fc829a945f27071c5d132f69842c3c9` |
| `Source/WorldGen/Climate/Layers/MaritimeLayer.cs` | `5e86459d0181f1f70e762692ad2cb18421a0d6fc` |
| `Source/WorldGen/Climate/Layers/SeasonalityLayer.cs` | `2ed97fb140e298e89fc56aaad39dd95e23542254` |
| `Source/WorldGen/Climate/Layers/TemperatureLayer.cs` | `71fd2f886ec6f12a4b9faca2ffd1531d5806e0e5` |
| `Source/WorldGen/Climate/Mesh/CoarseMesh.cs` | `8e6e8821f5467144a6d46f272a6f031ff75b343e` |
| `Source/WorldGen/Climate/Moisture/MoistureBudgetLayer.cs` | `c652e6272a983475b5bc2348c8dc369d139f3209` |
| `Source/WorldGen/Climate/Moisture/MoistureMath.cs` | `34772f1243bbd674e54778391390105f2ffd810e` |
| `Source/WorldGen/Climate/Moisture/PotentialEvaporation.cs` | `7548219385b04fe928212c760d24f79a03209f4a` |
| `Source/WorldGen/Climate/Moisture/UpperMoistureLayer.cs` | `1a63b3620c4de6044113a0ea9c4aec464af0529f` |
| `Source/WorldGen/Constants/EarthScaleConstants.cs` | `d0e91548eb1219e892c566325c62c9ca63e7a8a7` |
| `Source/WorldGen/Geography/EarthHeightmap.cs` | `b7a47358f85836625a0bd80bb259ad6bd1b635fc` |
| `Source/WorldGen/Geography/WaterBodies.cs` | `602805725d6e46068c45f96404ddb649db7a7f21` |
| `Source/WorldGen/Hydrology/Core/HydrologySimulator.cs` | `640b3aec61f54dff23aeca129e0ee2c85de80574` |
| `Source/WorldGen/Hydrology/Core/IHydrologyEngine.cs` | `0bea4ac9b113eb33d40e874eed215c15ccd0c9e5` |
| `Source/WorldGen/Hydrology/Logic/ChunkMerger.cs` | `3255a2cd08dde970883e86c94bf27120546a6d71` |
| `Source/WorldGen/Hydrology/Logic/FlowAccumulator.cs` | `b6173723ebe2000ee61ccbdeb6643b6ee6ea3205` |
| `Source/WorldGen/Hydrology/Logic/SimpleMinHeap.cs` | `de6a9a45120c0641e79619467a0865cf40bf93dd` |
| `Source/WorldGen/Hydrology/Logic/SpillAnalyzer.cs` | `66d95384fd9981ff9e8517c3a1314e47aedff0ee` |
| `Source/WorldGen/Hydrology/Models/ClimateEvaporationInput.cs` | `3e29aef9ac01f8b2a02a3b8e99ffe8730d87b404` |
| `Source/WorldGen/Hydrology/Models/ClimateFlowInput.cs` | `97e9e8eb73b5a0c4b7b2bb1c944c88a4001f0043` |
| `Source/WorldGen/Hydrology/Models/IEvaporationInput.cs` | `fa09dc439315f337536ce618ba4285e0f75f837a` |
| `Source/WorldGen/Hydrology/Models/IFlowInput.cs` | `3483e9e8bf65da74f30932b1c551d46c2458d78e` |
| `Source/WorldGen/Hydrology/Models/SpillChunk.cs` | `31483f4288e5a828415ddfeae068cb854fde81da` |
| `Source/WorldGen/Hydrology/Models/SpillInput.cs` | `e3d694155f2c173b2b04349607bd81d94cda5158` |
| `Source/WorldGen/Hydrology/Models/TopologyEvaporationInput.cs` | `8c9d318b0ac1122af599afd86e255ff0380c385c` |
| `Source/WorldGen/Hydrology/Models/UniformFlowInput.cs` | `907abb9b2842d750222e764e54fba89df10a7634` |
| `Source/WorldGen/RiverDefOf.cs` | `1e9a4cff0ad65f3def104499929678b0f001e0aa` |
| `Source/WorldGen/Solvers/SteadyTransportSolver.cs` | `d8dda3988f994ddf91462c39dca01da4fe5285d3` |
| `Source/WorldGen/TerrainAnalysis/BasinAggregator.cs` | `067bf14762b5e0cf9fc6d4d4a18dec095d57bc60` |
| `Source/WorldGen/TerrainAnalysis/ElevationSmoother.cs` | `bf5f911c4ae96cd2e9dc31ddf40a20cab5918120` |
| `Source/WorldGen/TerrainAnalysis/ElevationStratifier.cs` | `81c458d6c91d93ccf8d8b917992f61a1a4a91b67` |
| `Source/WorldGen/TerrainAnalysis/FillAndSpillSimulator.cs` | `0f66469ce65985c92a86bd84cdf8888c9e9cf2ef` |
| `Source/WorldGen/TerrainAnalysis/ProminenceAnalyzer.cs` | `436f527a80f2d1c0a16cfdf8cf77a45f694fc513` |
| `Source/WorldGen/TerrainAnalysis/RidgeOrientationCalculator.cs` | `9f842866e7353b1dd23d8f12fd5916ade4dedbbe` |
| `Source/WorldGen/TerrainAnalysis/TerrainAnalysisBase.cs` | `9978b8fe4c66e16c80530d118de8d1200663fb49` |
| `Source/WorldGen/TerrainAnalysis/TerrainAnalysisOrchestrator.cs` | `32636fab1fc5d2f938edf8c79ea3111b1f342795` |
| `Source/WorldGen/TerrainAnalysis/TerrainValidator.cs` | `62f9444c369c5b9b62ea8c26f68f38a72ba5e2c1` |
| `Source/WorldGen/TerrainAnalysis/WatershedRidgeDetector.cs` | `dd81467815f5f341957b437195753c64d76dd7de` |
| `Source/WorldGen/WorldGenerationState.cs` | `ee78aeb86b2b242617a463e33b00bbc20b08dde5` |

### E – Separates Kompatibilitäts-/Bedarfs-Thema; keine pauschale Übernahme

| RP2 Pfad | Original Git-Blob-SHA1 |
|---|---|
| `Source/Biomes/Compat/MedievalOverhaul_DarkForest.cs` | `fa8e51af6df47f6f21f2e0705e46b6d682ea0709` |
| `Source/Biomes/Compat/MoreVanillaBiomes_DesertOasis.cs` | `8639f36ae6034b5032c71ac9627fd8451f3f26f7` |
| `Source/Biomes/Compat/MoreVanillaBiomes_IceFloes.cs` | `9fa4b4487a4e79c392b904f28ddf7691a47a42b4` |
| `Source/Biomes/Compat/MoreVanillaBiomes_Marsh.cs` | `396cf904964d9df4c17309dc0bf15052472b5ea5` |
| `Source/Biomes/Compat/MoreVanillaBiomes_Sandbar.cs` | `eac10125c0e8e3433f1e5d70ec281e97923a986b` |
| `Source/Compatibility/AlphaBiomes_Compat.cs` | `0731b05f7c277370591937be438afa93bae730bf` |
| `Source/Compatibility/AtmosphereOverhaulCompat.cs` | `17a0863a813db40e2aaaf3ea282d8559553be28b` |
| `Source/Compatibility/BiomeCompatWorkerRedirect.cs` | `ccea13041736340b26a1f58092b401538404a792` |
| `Source/Compatibility/CelestialLightingCompat.cs` | `73c8c0714b23748d14312f6d618bc078152230ef` |
| `Source/Compatibility/DLC_Biotech_Compat.cs` | `00828667587546620478309793df7a9fad62c0f1` |
| `Source/Compatibility/DLC_Odyssey_Compat.cs` | `fb3f789283e7168bf470c9647edc4aeac6c2e7e6` |
| `Source/Compatibility/DynamicAtmosphereCompat.cs` | `09d44c6bb753a242bfd03c606b3b4182c5a3671e` |
| `Source/Compatibility/DynamicPlanetsCompat.cs` | `3577badeda60d5f88670337004843df56a00791d` |
| `Source/Compatibility/FactionChooseBiomes_Compat.cs` | `042a6105b3efe5d19496da7200d69aee05b0750d` |
| `Source/Compatibility/FactionControl_Compat.cs` | `b995742ef25b21818e4aad62b4731e20c091b283` |
| `Source/Compatibility/FernyMods/Worldbuilder_Compat.cs` | `feb3273d41d086266d8004488651a1cbc129f05d` |
| `Source/Compatibility/FernyMods/Worldbuilder_PresetData.cs` | `54dc914bcd43ffafd6c1ce6bb51ee8474b910154` |
| `Source/Compatibility/GeologicalLandforms/NoiseAdapters.cs` | `2123cb85c1a809e33be0b4edd44c4276a6a21593` |
| `Source/Compatibility/GeologicalLandforms/Patch_GL_BiomeTransitions.cs` | `47e3c73c676bbd0aa935fd79d5a88bbf7cec46c4` |
| `Source/Compatibility/GeologicalLandforms/Patch_GL_Performance.cs` | `a595846f7a9bc9d90f326de7866d0f8805cd6dfa` |
| `Source/Compatibility/ICompatibilityModule.cs` | `d83e3e2be770eb88c9361c807334d43f3c811cc5` |
| `Source/Compatibility/MVBOasis_Compat.cs` | `259ca639ce5cff51ccf1075ff2a328977f75015a` |
| `Source/Compatibility/MedievalOverhaul_Compat.cs` | `f1405078ab61ea5d387dd962ad35125cd39ffb49` |
| `Source/Compatibility/ModCompatibilityRegistry.cs` | `b2f805aa13285509e2f10218d22a18ba154c619b` |
| `Source/Compatibility/MyLittlePlanet_Compat.cs` | `5dbfac7cda6b80d0fc66da45061bd8e7e5541862` |
| `Source/Compatibility/PlanetaryLightingWeatherCompat.cs` | `6befda40b4bfe50b06d86b52d23018a00bfc964d` |
| `Source/Compatibility/PollutionTweaks_Compat.cs` | `774dcc7da973c98e7fcd8b5de4525bafc419434d` |
| `Source/Compatibility/RealisticAxialTilt_Compat.cs` | `375b32cbc7a6041988d370ae5d36e35cd0ed7cd1` |
| `Source/Compatibility/VFEInsectoids_Compat.cs` | `4657941c48ad7dc3132e667462523c66f187b7ad` |
| `Source/Compatibility/VanillaFishingExpanded_Compat.cs` | `e40380dc5b17a4500ccef4042b0c386a29abeb5f` |
| `Source/Compatibility/VanillaLandmarksExpanded_Compat.cs` | `f85ff0b1bbc9d830f406143aad5c7f6539833ccc` |
| `Source/Compatibility/WorldTechLevel_Compat.cs` | `9e44aad403e2e25d27e30ecadb6257d151cd3040` |
| `Source/Patches/Gameplay/SaveGameLoadPatch.cs` | `88d8843f233b339e69352d17dbb40f4e3c0a9b12` |
| `Source/Patches/WorldGen/Patch_FactionGenerator_SettlementDensity.cs` | `878660711485175863ef2e53532659125cfbae9e` |
| `Source/Patches/WorldGen/Patch_FeatureWorker_MountainRange.cs` | `1d14b5bfacff5e5aed9b702840c0108a145a7260` |
| `Source/Patches/WorldGen/Patch_WorldGenStep_Lakes.cs` | `bed8a41918823d1a16a897e9320c5b38480ac411` |
| `Source/Patches/WorldGen/Patch_WorldGenStep_Mutators.cs` | `eed7bf55d78e0f7961c4ccb415db255bc749a5e6` |

### F – RP2-Infrastruktur; keine eigenständige Portierung vorgesehen

| RP2 Pfad | Original Git-Blob-SHA1 |
|---|---|
| `Source/API/RealisticPlanetsAPI.cs` | `4be8ec7d668adf9c68be31816609aa065c3df18d` |
| `Source/Core/Configuration/ConfigValue.cs` | `82ebff96602d0ed3cec6a4ed636e228da1824fb3` |
| `Source/Core/Configuration/FeatureConfiguration.cs` | `e18a503f559a0b25d8c390e8215d8dd7043d6540` |
| `Source/Core/Configuration/IntegrationConfiguration.cs` | `ee1b1be588765de8100aa4c6529df9cdf6ea6b29` |
| `Source/Core/Controller.cs` | `60a7561061eda1407fd99a6e704115d480c49dcf` |
| `Source/Core/PlanetsSettings.cs` | `5992261ae95dbc3489dd45d0d1147e131e6a75c5` |
| `Source/Core/Planets_Initializer.cs` | `f6a6667c5a082dd745e1abfa4506d00fcb58ecad` |
| `Source/DebugTools/DebugActionBase.cs` | `9a0be2b54579029ce4b86aeda7540c1c3f572a53` |
| `Source/DebugTools/ExportWriter.cs` | `c0923af969cc0de83604620ae8d7fcbca1bf60fa` |
| `Source/DebugTools/Exports/BiomeSelectionExport.cs` | `6332c4c75c1a8244c65585535fc9b8b86d3d8f0d` |
| `Source/DebugTools/Exports/CirculationInputsExport.cs` | `3d5f624706289addd55189e3e5153bfa03492570` |
| `Source/DebugTools/Exports/DrainageSummaryExport.cs` | `c60701169469dda5d8375d5b201ba7c794a52239` |
| `Source/DebugTools/Exports/MoistureVsDistanceExport.cs` | `686997f750f7616fcd6fcd5b741b6b9afcf2ab44` |
| `Source/DebugTools/Exports/RawDataExports.cs` | `48001dc55874f42081293f43b1ab989f47f90d27` |
| `Source/DebugTools/Tools/BakeRoundTripCheck.cs` | `e5343e223aa75f8f4bdf1eceb131a1616bc5108f` |
| `Source/DebugTools/Tools/TileInspector.cs` | `7e48519b47021b9dca72b928cf1c70e7c7a23932` |
| `Source/Utilities/Logging/RPLog.cs` | `d9044ee9a4a8523bdfcfc4f5e71b6749e5bc1978` |
| `Source/Utilities/Random/DeterministicRng.cs` | `685ff34b44b265ef67bbdfbf33cf9ffbd2496220` |
| `Source/Utilities/Random/PlacementNoiseHelper.cs` | `f1cd25a4e8e3aaa4240de66546b580d26d80d640` |
| `Source/Utilities/Serialization/BinaryDataExposeUtility.cs` | `eacc1275d396a52d5d97a75449ee6a744ac57256` |
| `Source/Utilities/Text/WorldInfoStrings.cs` | `b706492f4fa0a02e2d76cb68d01f2c60ce703b46` |
