# AP 02 – Herkunft, Lizenzen und Attribution (verbindlicher Import-Gate)

## Nachgewiesene Quellen

| Bestandteil | Quelle | Nachweis | Beabsichtigte Behandlung |
|---|---|---|---|
| Eigenständiges MH 0.1.0 | [Basiscommit](https://github.com/PhillipFrei/Realistic-Planet-MH/tree/e62dd5f49aff89f30db2fb06c9563ae05d0e8959) | bestehende `LICENSE`: MIT | Copyright und vollständigen MIT-Hinweis für ursprüngliche MH-Dateien erhalten. |
| Realistic Planets 2 | [RP2 Commit](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def) | [`LICENSE.md`](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/LICENSE.md): **CC BY-NC-SA 4.0**, Copyright 2026 Kothliim | Nur mit Quellenangabe, vollständigem Lizenzverweis, Änderungskennzeichnung, nichtkommerzieller Nutzung und ShareAlike-Anforderungen übernehmen. |
| Integriertes RP2-MMF | [`Source/MMF/`](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/MMF), [Shim](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/MapModeFramework_Shim) | RP2 `About.xml` bezeichnet MMF als **built-in fork**, Upstream-Quelle aus dem RP2-Verzeichnis selbst ersichtlich | Ursprünglicher Autor **nozomemu / NozoMe** und MIT-Lizenz sind jetzt über die Primärquelle [nozomemu/MapModeFramework, LICENSE](https://github.com/nozomemu/MapModeFramework/blob/7fcbf7bf9a6ebbe28fecfa0211bae2bab8bbe70d/LICENSE) bestätigt: Copyright (c) 2024 nozomemu. Die späteren RP2-Fork-Änderungen stehen zusätzlich unter der RP2-Lizenz CC BY-NC-SA 4.0. Vor dem Import MIT-Text und RP2-Attribution beilegen; weitere fremde Assets/Beiträge gesondert prüfen. |
| Drittmod-Biomdefinitionen, Bilder und Übersetzungen | `1.6/Defs/`, `Textures/`, `Languages/` | Teil des RP2-Repositorys, Herkunft einzelner Fremdbeiträge nicht vollständig gesondert geprüft | Pro Asset/Übersetzung Ursprung und Lizenzkompatibilität vermerken; insbesondere markenfremde Texturen nicht blind kopieren. |
| RimWorld-/Unity-/Waylith-/Harmony-Assemblies | lokale Spiel-/Workshop-Referenzen | externe Werke/Abhängigkeiten, nicht Teil des eigenen Quellcodes | Nur private Buildreferenzen; nicht ins öffentliche Repository oder ins Mod-ZIP aufnehmen. |

## Im aktuellen AP 02 getan

- **Keine** Original-RP2-, MMF-, XML-, Bild- oder Bibliotheksdatei kopiert.
- Projekt-Lizenz `LICENSE` bleibt für den noch ausschließlich eigenständigen MH-Code **MIT**.
- `third_party/README.md` hält den getrennten Import- und Nachweispfad fest.
- Die neue ClimateMode-Contract-Quelldatei ist eigenständige MH-Codebasis; ihr RP2-Modus ist gesperrt.

## Vor der ersten RP2-Codeübernahme erforderlich

1. Originaldatei bzw. Commit für jeden Import dokumentieren.
2. Lizenzvermerk/Attribution in `third_party/RP2/` und im ausgelieferten Mod mitführen; insbesondere Autor Kothliim und Link auf CC BY-NC-SA 4.0.
3. Für abgeleiteten/zusammengeführten Quellcode die ShareAlike-Pflichten beachten; die weiterbestehenden MIT-Hinweise für früheren eigenen MH-Code nicht entfernen.
4. **Erfüllt:** MMF-Originalquelle und MIT-Lizenztext bei `nozomemu/MapModeFramework` am Commit `7fcbf7bf9a6ebbe28fecfa0211bae2bab8bbe70d` direkt nachgewiesen. Weitere Contributor-/Asset-Vermerke der RP2-Fork-Fassung vor Import einzeln prüfen.
5. Quelldateien und Ressourcen auf private/proprietäre Spieldateien prüfen; vorkompilierte 1.6-Assemblies nicht übernehmen.
6. Installationspaket mit korrekten Copyright-/Lizenzhinweisen, geänderten Dateien und Quellcodeangebot für lizenzpflichtige Teile bereitstellen.

**Status:** RP2 CC BY-NC-SA 4.0 und MMF-Original MIT sind **beide anhand ihrer offiziellen Repository-Lizenzdateien direkt nachgewiesen**. Offen bleiben die Lizenzzuordnung und Herkunft etwaiger zusätzlicher Assets/Beiträge in der RP2-MMF-Fork-Fassung sowie die konkrete Portierung und Release-Attribution.
