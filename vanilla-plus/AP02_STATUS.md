# AP02 – Vanilla+-Generatorisolation

Stand: 13.12.2026. Basis AP01 18c2fe7b4f854cef1b17e0e4bfefe72aacf0d34c. AP02 technisch umgesetzt, noch keine Spielabnahme. Dies ist ein interner Zwischenstand, nicht die installierbare Version 0.2.2.

## Umsetzung

Separate Laufzeitassembly unter vanilla-plus/Source mit expliziter Compile-Allowlist. AP02 kompiliert nur VanillaPlusMod.cs; dessen einziger Konstruktor ruft Verse.Mod und Verse.Log.Message auf. Keine Harmony-Autoregistrierung, keine RP2-Referenz, keine statischen Startinitialisierungen, Game-/World-/MapComponents, Spielwertänderungen oder Def-Registrierungen. Die bisherige RP2-Assembly und der MMF-Shim werden nicht in die neue aktive Laufzeit übernommen. Sämtliche Originalquellen, der 0.2.1-Port und dessen Profilkorrekturen bleiben im Repository als Referenzen erhalten. Die Oberfläche und die Profilverwaltung sind in der AP02-Laufzeit noch nicht aktiv; AP04 übernimmt sie gezielt aus 0.2.1 bzw. 0.1.6. Kein Laufzeitumschalter auf RP2.

Audit der tatsächlich gebauten 0.2.1-Hauptassembly: 45 Harmony-Patchklassen, 31 StaticConstructorOnStartup-Typen und 4 Mod-/Komponententypen (Controller, Planets_GameComponent, ClimateData, MapModeComponent). Alle ausgeschlossen, einschließlich automatischer Kompatibilität, Terrain, Biome, Klima, Hydro, Straßen/Siedlungen, axialer Neigung und Kartenmodi. Das schließt auch indirekte und dynamische Patchregistrierung durch RP2-Startcode aus, weil kein RP2-Code im neuen Assembly enthalten ist. Das ist eine Inventar- und Ausschlussprüfung, kein Einzeltest jeder alten Patchfunktion.

Ausgeschlossene XML-Dateien unter upstream/RP2/1.6:
- Defs/BiomeDefs/RP_ColdDesert.xml
- Defs/BiomeDefs/RP_Oasis.xml
- Defs/BiomeDefs/RP_Permafrost.xml
- Defs/BiomeDefs/RP_Prairie.xml
- Defs/BiomeDefs/RP_Savanna.xml
- Defs/BiomeDefs/RP_Steppe.xml
- Defs/MapModeDefs/MapModeDefs.xml
- Defs/Things_Plants.xml
- Patches/MMF/PlanetLayerPatches.xml
- Patches/ReGrowth2_BiomesKit.xml
- Patches/WMBP_BiomesKit.xml

Die interne Staging-Allowlist erlaubt genau vier Dateien: About/About.xml, loadFolders.xml, LICENSE.md, 1.7/Assemblies/RealisticPlanetMH.dll. Keine alten DLLs, keine Spiel-DLLs, keine Defs oder Patches, keine Wildcard-Quellen. Der Build erfolgt in einem frischen temporären Arbeitsverzeichnis. Bestehende Ausgaben werden nicht überschrieben; Originalreferenzen werden nur gelesen. Ausschließlich dieser neue Buildpfad ist Grundlage für AP03/AP04, nicht die alte full-port-Buildpipeline.

## Nachweise

- 12 portable Quell-/Pakettests bestanden, darunter Ablehnung zusätzlicher Quellen, Wildcard-Kompilation, RP2-DLL, MMF-Shim, XML-Defs und XML-Patches, fremder Ladepfade, Symlinks und Überschreiben.
- Privater .NET-10.0.100-Build gegen bereitgestellte echte RimWorld-1.7-Assembly-CSharp.dll: 0 Fehler, 0 Warnungen.
- Mono.Cecil IL-Audit: 1 Mod-Konstruktor, keine Harmony-Patches, keine Startup-Initialisierungen, keine Komponenten und ausschließlich Basiskonstruktor/Log.Message. Spieltyp-Referenzen nur Verse.Mod, Verse.ModContentPack und Verse.Log. Zusätzlich Audit des gestagten DLL und Negativkontrolle mit der alten 0.2.1-DLL: abgewiesen.
- Public-CI-Workflow vanilla-plus-ap02.yml eingerichtet: gleiche Pipeline gegen ausdrücklich synthetische API-Fixture, keine geschützten Spieldateien auf GitHub. Fixture-Pipeline lokal erfolgreich; Remote-CI-Status getrennt prüfen.
- Build-SHA256: 536766c3718913bd923e0d9b92f6dad2c399da3c518cbfd020c6d50c0cf6072c. Assembly-CSharp Referenz SHA256: 4957abfe8a95520371d3559cda67308e31442277b2a5bbe659410ea8250fdbeb. Keine Laufzeitaussage zur ARM64-Spielumgebung oder zu anderen Mods.

## Nächster Schritt AP03

Geometrie-only-Patches aus Source/WorldPatches.cs und Source/PlanetRules.cs (MH 0.1.6) anhand echter 1.7-IL erneut prüfen und ausschließlich die notwendige Root-Surface-Gitter-/Abdeckungslogik portieren. Keine Siedlungsdichteskalierung, keine RP2-Eingriffe, keine pauschalen ViewAngle-Overrides für Teilabdeckung. Scoped GenerationContext mit Fehlerbereinigung. Größen 5–11 sind Ziel, keine Freigabe ohne Prüfung. Die Allowlist und IL-/Paketprüfungen bewusst erweitern, nicht deaktivieren. AP04 danach Oberfläche und Profile; keine alten Profildateien ändern. Kein Installationstest mit dieser AP02-Kernelversion erforderlich; erst nach AP03–AP06 eine brauchbare experimentelle Version ausliefern.
