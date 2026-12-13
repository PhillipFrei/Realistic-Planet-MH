# AP03 – Vanilla+ Geometriekern

Stand 13.12.2026. AP03 implementiert und statisch geprüft. Basis AP02 e5890b6e0f1e5bd51d2ff63d8dcc8b9d1d628282. Noch keine Spielabnahme, keine installierbare Version 0.2.2. AP02-Kernel und dessen Tests bleiben separat unverändert; AP04 baut auf vanilla-plus/ap03 auf.

## Nachgewiesene Vanilla-Verträge

Echte private Assembly-CSharp.dll SHA256 4957abfe8a95520371d3559cda67308e31442277b2a5bbe659410ea8250fdbeb. Core.zip, Core/Defs/Misc/WorldLayerSettingsDefs/PlanetLayerSettings.xml: Surface radius 100, subdivisions 10, useSurfaceViewAngle true. Native PlanetLayerSettings-Konstruktor ebenfalls subdivisions 10. WorldGrid.CalculateViewCenterAndAngle berechnet den Winkel als planetCoverage * 180. Teilabdeckung wird nicht durch einen festen 180-Grad-Winkel ersetzt; Prozentwert darf nicht einfach als linearer Anteil der Vollgitter-Tilezahl behandelt werden. Native PlanetLayer.ExposeData speichert subdivisions und viewAngle. Weltinfo speichert planetCoverage. Speicherformat muss deshalb nicht zur Geometrie geändert werden; tatsächliches Save/Reload bleibt offen.

## Umsetzung

GeometryRequest.Begin(grid, coverage) ist die explizite Schnittstelle für AP04. Grid 5–11, Coverage 0.05–1.0, endliche Werte, keine stillen Clamps. Gitter 10 Standard. Die Auswahl/Veröffentlichungsgrenzen für Größen bleiben bis Spielabnahme offen. ThreadStatic Request, nur einmal konsumierbar; keine Änderung normaler GenerateWorld-Aufrufe ohne Request. AP04 muss den Request auf dem tatsächlichen LongEvent-Thread innerhalb des nativen Callbacks erzeugen und bei Erfolg, Ausnahme und Abbruch freigeben. Kein UI-Thread-Request, kein globaler Default oder automatischer Scope. Noch kein UI- oder Profilanschluss. Keine Freigabe von Grid 11.

GeometryHooks installiert ausschließlich drei genau signierte Harmony-Ziele: WorldGenerator.GenerateWorld (Coverage-Argument, Abschlussvertrag und Finalizer), WorldGrid.RegisterPlanetLayer Settings-Überladung (Root-Surface-Identitätsgate, Finalizer) und deren direkte Überladung (subdivisions-Argument). Root wird über Szenario-surfaceLayer, identisches aktuelles WorldGrid, fehlende Surface und vorhandene native ViewCenter/ViewAngle-Overrides identifiziert. Einmaliger Gate-Verbrauch nur für identisches Grid und Def. Keine Änderung von Radius, Winkel, Defs, Klima, Regen, Hilliness, Biomarbeitern, RNG, Siedlungen oder Hydrologie. Keine Neuberechnung fremder Schichten oder Spielstände. Verschachtelte Generierung im aktiven Scope abgewiesen. Fehler beim Patchen lösen Rollback des eigenen Harmony-Owners aus. Abschlussprüfung: Gate angewandt, tatsächliche Surface-Subdivisions und Winkel, Coverage, positive Tilezahl, Vollgitter exakt 10*3^n+2; Abweichung wirft Fehler vor Rückgabe an die Welterstellungsseite. Die tatsächliche Fehlerdarstellung/Cleanup im Spiel ist noch zu prüfen.

## Nachweise

- Privater .NET 10.0.100 Build gegen echte 1.7 Assembly-CSharp, UnityStubs, Waylith und 0Harmony mit warnaserror: 0 Fehler/0 Warnungen.
- 52 portable arithmetische und Zustandsprüfungen, inklusive Grid 5–11, ungültige Werte, 5/30/50/100% Anfragen, einmaliger Verbrauch, Threadisolation, Exception-Cleanup und RootGate-Identität. Keine Spielgenerierungen.
- 19 statische API-/IL-Prüfungen an Originalspiel-DLL und neuer Assembly: Zielsignaturen/Parameternamen, Root-Aufruf, Forwarding, native Winkelberechnung und Persistenz, nur explizite Patchregistrierung mit 3 Patch-Aufrufen, eigener Rollback, keine RP2/WorldGenStep/BiomeWorker/BiomeDef-Memberreferenzen, keine automatischen Startup-Attribute oder Komponenten, keine direkten Spiel-Fieldstores, keine eingebetteten Ressourcen.
- Separater reproduzierbarer Buildpfad build-private.sh in frischem Arbeitsverzeichnis erfolgreich durchlaufen; keine Schreibvorgänge in Originalspielordnern. Source- und private Referenz-Allowlist bestanden. GitHub-Workflow für portable Tests eingerichtet; keine proprietären DLLs hochgeladen.
- Grenzen: Statische Verträge sind kein Harmony-Laufzeitnachweis, kein Test der tatsächlichen Tilezahlen, keine Qualitäts-/Performance- oder Modkompatibilitätsabnahme. Externe ARM64-Runtime fehlt. Native Teilabdeckung folgt der Spielgeometrie; genaue tatsächliche Tilezahlen werden im Spiel ermittelt. Es gibt noch keinen neuen Paket-/XML-Stage für AP03, AP02-Paket-Allowlist bleibt unverändert. AP06 integriert einen neuen kontrollierten Paketpfad. Die früheren MH- und RP2-Branches bleiben unberührt.

## AP04 Anschluss

Aus 0.1.6 die native Seitenerweiterung und Profilvalidierung, aus 0.2.1 die lesende Legacy-Profilverwaltung übernehmen. Nur freigegebene UI-/Profilquellen in neue Compile-Allowlist. Native Callback Page_CreateWorldParams.<CanDoNext>b__20_0 über echte DLL erneut prüfen; GeometryRequest auf Generierungsthread um native GenerateWorld-Ausführung legen, Worldname sicher übernehmen. Keine RP2-Modkomponenten, Defs oder Patchregistrierung einbinden. Coverage und Grid getrennt; RP2-spezifische Felder sichtbar inaktiv und verlustfrei erhalten. AP05 ergänzt umfassendere Tests/Diagnose; AP06 Build/ZIP; AP07 Mac-Abnahme.

Quellen: bereitgestellte private Assembly-CSharp.dll und Core.zip; Source/WorldPatches.cs und Source/PlanetRules.cs (MH 0.1.6); full-port/AP01_VANILLA_PLUS_022.md; vanilla-plus/AP02_STATUS.md.
