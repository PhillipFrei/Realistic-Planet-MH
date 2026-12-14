# 0.2.3 AP03 – Fünf native Meeresspiegelstufen

Stand 14.12.2026. Basis AP02 8c6400d346d1ce4f6fa707caa31859b3e54f5a43, AP01 56858326531b8719f2ec51701c48817b4009ed5a. Modulimplementierung abgeschlossen; kein neuer Installationsbuild und keine Spielabnahme.

## Implementierung

Originale SeaLevel-Enum-Identitäten bleiben Low=0, Normal=1, SlightlyHigh=2, EarthLike=3, High=4. ElevationTransform.Resolve aktiviert alle fünf Stufen. Native nominelle Noise-Range -500 bis 5000 m; für nichtneutrale Stufen Startkalibrierung RP2-Minima * 5000/9000. Maximal-Endpunkt 5000 bleibt unverändert. Affine Transformation a=(5000-minimum)/5500, b=minimum+500*a, e'=a*e+b. Positive Steigung, kein Clipping. Normal liefert das bestehende exakte Identity-Objekt und führt keinen Noise-Zugriff und kein Wrapping aus. Die AP02-Integration bleibt unverändert: nur ein lokaler Instanz-Noise-Wrapper bei aktiver nichtneutraler Root-Surface-Generierung, einmalige Anwendung, Abschlussvertrag, Finalizer, keine weiteren Harmony-Ziele, keine Def- oder statischen Spiel-Feldschreibzugriffe, keine zusätzlichen RNG-Aufrufe.

| Stufe | Nominelles Minimum (m) | Maximum-Endpunkt (m) |
|---|---:|---:|
| Low | -333.3333 | 5000 |
| Normal / Vanilla | -500 | 5000 |
| Slightly high | -666.6667 | 5000 |
| Earth-like | -833.3333 | 5000 |
| Very high | -1111.1111 | 5000 |

Die Nullschwelle im ursprünglichen Noise steigt mit der Meeresspiegelstufe strikt monoton. Dies beweist die Richtung der mathematischen Transformation, nicht die tatsächlichen Ozeananteile nach nativer Geografie. Es sind nominelle Endpunkte, keine harte Höhengrenze. Nichtneutrale Stufen ändern auch Landhöhen und können damit native Temperatur-, Niederschlags-, Hilliness-, Biom- und Hydrologieergebnisse beeinflussen. Earth-like ~71% ist weiterhin ein zu messendes Kalibrierungsziel, kein bestätigter Flächenanteil. Keine Biomquoten und keine Rückkehr zum RP2-Generator.

## Nachweise

- Private .NET 10.0.100 Builds der erweiterten Hauptassembly und der unveränderten Referenzassembly gegen echte bereitgestellte 1.7-DLLs: je 0 Fehler/0 Warnungen. Assembly-CSharp SHA256 4957abfe8a95520371d3559cda67308e31442277b2a5bbe659410ea8250fdbeb. Haupt-DLL SHA256 735306f08e1285defc15963af7394f8000d373e3c5952695e5744848dd789278; Referenz-DLL SHA256 9901f3a05dbdeb8e2f0d4d86db6afdd108a1f1363d056e00f50f6c49f52aced3. Keine Spiel-DLL veröffentlicht.
- 273 portable Modul-/Mathematik-/Scope-Prüfungen insgesamt: Enum-Identitäten, exakte Neutral-Identity, nominelle Endpunkte, affine Interpolation, positive Steigung, geordnete Nullschwellen, kein Clipping, Grid 5/7/10/11 und Abdeckung 5/30/100% auf Request-Ebene, einmalige Anwendung, Fremdlayer, Fehler, nachfolgende Neutralwelt, Threadisolation, Cleanup. Synthetische Prüfungen, keine RimWorld-Weltgenerierung.
- 59 unveränderte AP04 Profil-/Geometrie-Regressionen mit exakt SHA-verifiziertem Testquellcode bestanden; keine echten Nutzerprofile oder Scribe-Spieltests.
- 56 unveränderte statische API-/IL-Prüfungen erneut bestanden, inklusive tatsächlicher nativer ScaleBias-Semantik und genau eines lokalen Instanzfeld-Adapters.
- Erneute AP02/AP03 extend-Quellcodevorbereitung aus dem unveränderten ausgelieferten 0.2.2-Quellcode: 17 C#-Dateien und csproj bytegleich zum kompilierten Stand. Nicht die gesamte Repository-Prepare-Kette lokal ausgeführt. Die aktualisierte GitHub-CI führt diese Kette und 273+59 portable Prüfungen aus; Ergebnis separat prüfen. AP02-CI vollständig erfolgreich (49358560918, 49358560990).
- Private Buildskript-Ausgabepfade explizit mit -o festgelegt, da der lokale SDK automatisch bin/linux/amd64 erzeugt. Shell-Syntax geprüft; das gesamte Skript einschließlich Repository-Prepare noch nicht durchlaufen. Einzelne Builds, Tests und Audit erfolgreich.
- Originalreferenzen, Profildateien, 0.2.2-Branch unverändert.

## AP04 Anschluss

Die neue Berechnung ist über GeometryRequest.Begin(..., seaLevel) erreichbar, der bestehende UI-Callback übergibt aber weiterhin den neutralen Standardwert. AP04 muss Originalslider, Reset/Random, Snapshot und Callback verdrahten; Legacy SeaLevel aus RP2-Presets (inkl. Hyperion Low), v1/v2 Default Normal, neuer Schema-3-Store, ReadOnly-Archive, Default/Collision-Verhalten gemäß AP01. Kein aktiver RP2-Generator. Die bisherigen UI-/Profiltests erweitern. AP05 Diagnose requested/effective level, AppliedCount und Ozean/See-Unterscheidung; AP06 Paket; AP07 reale Messung und Kalibrierung. Keine freigegebene Weltgröße oder bestätigte Ozeanquote aus diesen statischen Tests ableiten.
