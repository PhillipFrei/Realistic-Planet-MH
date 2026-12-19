# Vorgeschlagener Arbeitsplan: RP2-Originalcode zuerst (19.12.2026)

Basis: MH 0.2.11, Commit 52af7c63f4c59799f0a43d44b2a32ade7f7fa043, PR #24. RP2-Original: Koth-87/RP2-Public, Commit 4c070862e59fb4fef1393c183a2d808ea08f1def. Acht relevante archivierte Originaldateien wurden anhand ihrer Git-Blob-Hashes mit dem Original abgeglichen. Dieser Plan ist ein Vorschlag vor der Umsetzung; keine Änderung an der Mod-DLL.

## Architektur
- MH bleibt eine eigenständige 1.7-kompatible Mod auf RP2-Quellbasis; native RimWorld-Weltgenerierung bleibt der Standard. Nicht zusätzlich RP2 aktivieren.
- Reihenfolge pro Funktion: Original unverändert verwenden, wenn kompatibel; andernfalls kleinster erforderlicher 1.7-Adapter; eigene Lösung nur nach belegter Unvereinbarkeit und Dokumentation.
- Keine vollständige RP2-Terrain-/Klima-/Biome-/Hydrologie-Ersetzung und kein MMF ohne gesonderte Entscheidung. Kein Rückkehr der SOS2-/Kamerapatches. Keine neue dauerhafte globale Mutation oder Save-Migration.
- Pro Funktion genau eine Implementierung. Ursprüngliche Eingabewerte und RP2-Serialisierung erhalten; funktionierende MH-Profilverwaltung und Pflichtfraktionen schützen.
- Lizenzherkunft, CC BY-NC-SA 4.0 für abgeleiteten RP2-Code, Attribution und Änderungsvermerk erhalten. Keine fremden Binärreferenzen/privaten Logs/Saves auf GitHub.

## Befunde (Quellvergleich, noch keine Ingame-Abnahme)
| Funktion | Original vs MH 0.2.11 | Entscheidung |
|---|---|---|
| Antike Straßen | RP2 skaliert ancientSitesPer100kTiles in GenerateAncientSites; MH ändert die Mindestlänge der Fundortkette | Originalen Ansatz testen; Nebenwirkung auf Anzahl antiker Fundorte dokumentieren. |
| Fraktionsstraßen | RP2 verändert Endpunkt-Auswahl (0,05-Schwelle) und zusätzliche Knoten; MH verändert spätere Link-Wahrscheinlichkeiten | Originalen Ansatz mit eng begrenztem Generierungsscope portieren. 1.7-IL enthält GenerateRoadEndpoints, die Lambda-Schwelle 0,05 und FloatRange.RandomInRange. |
| Flüsse | RP2 ersetzt Flusszeichnung bei vorhandenen RP2-Klima-/Drainagedaten; MH skaliert nativen Zufluss | Originale Schwellenlogik isoliert prüfen. Nicht RP2-Drainagebackend einschalten, wenn native Generierung dadurch ersetzt würde. Falls erforderlich native Adaption begründet behalten. |
| Gebirgshöhe | RP2 skaliert sämtliche positiven Höhen; MH skaliert innerhalb der Gebirgsmaske | Originale Skalierung isoliert prüfen, vor nativer Temperatur/Biomwahl; keine Doppelanwendung. |
| Gebirgshäufigkeit | RP2 HillinessAnalyzer benutzt mountainousness, MH verbreitert native Gebirgszonen per Noise | Originalklassifikation und Datenabhängigkeiten prüfen; nur übernehmen, wenn kompatibel mit nativer Terrain-/Biomlogik. |
| Meeresspiegel | RP2 verändert Höhenbereich mit Obergrenze 9000; MH lokaler Noise-Adapter mit 1.7-Obergrenze 5000 und neutraler Normalstufe | Originalstufen und Wirkung prüfen; native neutrale Identität bleibt verbindlich. Keine statische readonly-Def-Manipulation. |
| Achsenneigung | RP2-Mathematik für Jahresmitteltemperatur bereits übernommen; saisonale Wirkung fehlt bewusst | Behalten; Beschriftung der eingeschränkten Wirkung prüfen. Keine Laufzeit-Astronomie ohne gesonderte Freigabe. |
| Höhlen | RP2/GL-Formel 0,4 − 0,7 × Faktor (Sonderfall 0) bereits in MH; temporäres Feld statt dauerhaft | Formel behalten, API-/Scope-Kompatibilität prüfen. |
| Menü/Presets | Originalmethoden und Übersetzungen teilweise übernommen; native Lebensdauer, projektionierte Profile und gesicherte Original-XML | Originalnahe Reihenfolge/Bedienung, fehlende unterstützte Felder zuordnen (insbesondere climateConfig.mountainHeight/mountainousness prüfen), keine stillen Verluste. Nicht unterstützte Features eindeutig als inaktiv benennen. |

## Neue Reihenfolge, bestehender Plan wird vor AP11 ergänzt
- AP11a – vollständiges Funktionsinventar RP2/MH mit Methode, Quell-Commit, Abhängigkeit, Eingabefeld, aktuellem und gewünschtem Verhalten. Baseline 0.2.11 sichern.
- AP11b – Original-Straßenlogik zuerst; alte DensityHooks der betroffenen Straßen entfernen; konkrete API/IL-Tests auf 1.7; 0/100/200 % und Side effects.
- AP11c – Terrain, Meeresspiegel und Flüsse isoliert prüfen und nur tragfähige Originalmodule übernehmen; keine Aktivierung des vollständigen RP2-Generators.
- AP11d – Menü, alte RP2-Welt-/Fraktionsprofile, gespeicherte MH-Profile, Defaults, Reset, Random, DLC-/Mod-Gates prüfen und vervollständigen. Quell- und Patchinventar bereinigen; Änderungen am Verhalten kennzeichnen.
- AP12 – gemeinsame Abschlussprüfung: gleicher Seed/Geometrie/neutrale Einstellungen, einzelne Regler (min/normal/max), mehrere Seeds, Messwerte, Profil-Roundtrip, alte Save-Kopie erst bei nachgewiesener Kompatibilität, M3/Waylith- und repräsentativer Modlistentest. Technische Tests pro Teilpaket, Ingame-Abnahme gesammelt am Ende. Kein Erfolg allein aus Kompilierung ableiten.

Quellen: Originaldateien Source/Patches/WorldGen/Patch_WorldGen_Densities.cs, Patch_WorldGenStep_Rivers.cs, Patch_WorldGenStep_Terrain.cs, Source/WorldGen/WorldGenerationOrchestrator.cs, TerrainAnalysis/HillinessAnalyzer.cs, Source/Compatibility/GeologicalLandforms_Compat.cs, Source/UI/Pages/Page_CreateWorldParamsRP.cs und Source/Presets/WorldGen/WorldGenPresetManager.cs, lokaler MH-0.2.11-Quellstand und lokal geprüfte 1.7-Assembly-CSharp-Metadaten/IL. Historischer Direkport-Plan aus RPMH_023_Uebergabe_04_Historie.zip und korrigierte Übergabe 0.2.4.
