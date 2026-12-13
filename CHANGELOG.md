# Changelog

## 0.1.6 experimental – AP09.2b

- List original RP2 world presets and inspect their XML without applying it.
- Archive original bytes in a separate versioned MH directory; native rename retains default.
- RP2 generator remains locked.

## 0.1.5 experimental – AP09 UI – 13.12.2026

- Load original RP2 faction presets directly alongside MH presets, original files read-only.
- Native world profile Save/Load/Delete/defaults, optional seed and name; separate native schema.
- Original Advanced menu, read-only climate and loaded-biome previews; native Misc dialog.
- RP2 generator and unsupported settings remain locked.

## 0.1.4 experimental – AP09.2a Direktportierung – 13.12.2026

- Direct RP2 drawing methods, original English labels and visible loaded faction preset name.
- Original random preset order and Alpha Biomes condition, with supported native fields only.
- Register Harmony classes individually; retain atomic rollback on any registration failure.
- Preserve 6–8 grid, 100% coverage and the RP2 backend release gate; game acceptance pending.

## 0.1.3 experimental – AP09.2a – 12.12.2026

- Own two-column RP2-style world creation page with independent left scrolling, faction header and native footer navigation.
- Per-page grid/name and native seed, climate, population, landmarks and pollution; unsupported backend controls locked.
- Faction profile format unchanged; protect scenario/hidden factions and invalidate stale loaded labels.
- RP2 climate gate unchanged; private compile and contract tests, Mac UI and runtime acceptance pending.

## 0.1.2 experimental – AP09.1 UI – 12.12.2026

- Four original-style faction buttons above the native list; separate menus, profile name, description, timestamp, default and reset.
- Backward-compatible profile XML; read-only RP2 metadata import.
- 29 portable checks and 149 IL contracts passed; actual game UI pending.

## 0.1.1 experimental – AP09.1 – 12.12.2026

- Fraktionsprofile: speichern, laden, umbenennen, löschen, bestätigen, Standard, lesender RP2-Import.
- Native Fraktionsauswahl und Vanilla-Generator unverändert; RP2 bleibt gesperrt.
- Privater Build 0 Fehler/0 Warnungen; 22 Profiltests und 149 IL-Vertragstests bestanden. Ingame-Abnahme offen.

## 0.1.0 experimental – 11.12.2026

- RimWorld-1.7-Schnittstellen anhand bereitgestellter DLLs verifiziert; .NET 10 / Harmony 3.
- Root-Oberfläche neuer Welten: 100 % Abdeckung, Gitter 7, optional 6 oder 8.
- Reguläre Klima-, Biom-, Gelände- und Hydrologie-Generierung erhalten.
- Siedlungsziel mit Landkapazitätsgrenze; keine Def-Mutationen; Borders erhält Vorrang.
- API-, Regel-, Fehlerpfad- und Harmony-Registrierungsprüfungen; privater Build und Paketprüfung.
- **Nicht im Spiel abgenommen**: Save/Load, tatsächliche Weltgenerierung und Modkombinationen offen.
