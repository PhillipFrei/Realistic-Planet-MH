# RP2 portable astronomy – attribution and changes

**This directory contains an adapted subset of Realistic Planets 2, not independent MIT code.**

- Original author: **Kothliim** (2026), source: [Koth-87/RP2-Public](https://github.com/Koth-87/RP2-Public/tree/4c070862e59fb4fef1393c183a2d808ea08f1def).
- License: **CC BY-NC-SA 4.0**; original `LICENSE.md` preserved here. Modifications to this subset are shared under the same terms.
- Does not imply that Kothliim endorses Realistic Planet MH.
- No game assets, RP2 binary DLLs, Map Mode Framework, proprietary game references, or environment-specific paths are copied into this directory.

| Ported source | Original RP2 source | Modifications |
|---|---|---|
| `Astronomy/AxialTilt.cs` | `Source/WorldGen/Astronomy/AxialTilt.cs` | Namespace replaced, game-independent structure retained |
| `Astronomy/AxialTiltDegrees.cs` | `Source/WorldGen/Astronomy/AxialTiltCurves.cs` | Only five category-to-degree constants/mapping extracted. `Verse.SimpleCurve`, runtime state and plant/season hooks deliberately **not** ported |
| `Astronomy/SolarSolsticeGeometry.cs` | `Source/WorldGen/Astronomy/SolarGeometry.cs` | Extracted `SolsticeInsolation`, `GetSolsticeInsolation` and `DiurnalAltitudeSpanFactor`; removed game-specific calendar, longitude, and UI calls; Unity math replaced by `System.Math`/`MathF`. Not a complete port of `SolarGeometry.cs`. |
| `Climate/ClimateData.cs` | `Source/WorldGen/Climate/ClimateData.cs` | All original 135 array field names and types retained except `UnityEngine.Vector3` → `System.Numerics.Vector3` and `Hilliness` → `int` (game adapter required); pure allocation and defaults, shallow diagnostic copy, weighted annual wind and validation extracted. WorldComponent/Scribe/ClimatePack/BakeRecord/game-dependent climate latitude/rebuild not ported. Explicit clearing on reinit and strict tile-count checks are new safety changes. |
| `WorldGenerationState.cs` | `Source/WorldGen/WorldGenerationState.cs` | Original phase fields and enum names retained; RimWorld planet/grid/noise/config/worldcomponent references replaced with explicit `IWorldGenerationReferences` game-adapter contract. No `Find.World` or registration side effects. Default config creation deferred to adapter. |
| `Astronomy/AxialAnnualInsolation.cs` | `Source/WorldGen/Astronomy/AxialAnnualInsolation.cs` | `UnityEngine.Mathf` math functions replaced by .NET 10 `System.MathF`, namespace isolated; mathematical expression and 70× calibration retained |

**Use:** The subproject compiles **only** via `Rp2Portable.csproj`; it is not referenced by `Source/RealisticPlanetMH.csproj` and is **not packaged** in the existing MH mod. A passing portable test is a proof of this small mathematical module only, not a 1.7 WorldGen test.

**Future integration gate:** The RP2 astronomy adapter must only be invoked in the explicit RP2 backend after AP05/08 and savegame-mode tests. Vanilla WorldGen and the MH 0.1.0 game DLL stay completely untouched.


## AP 03.2 – bewusst nicht portierte Originalteile

- `ClimateData : WorldComponent`, `ExposeData`, `FinalizeInit`, `ClimatePack`, `ClimateBakeRecord`, `DeriveGameplayFromTiles`, `RememberExactElevations`, `ApplyExactElevations`, `ClimateLatitudeDeg` mit `Find.World.info.Seed` bleiben der späteren RimWorld-1.7-Anbindung vorbehalten.
- `System.Numerics.Vector3` ist **nur ein transportierbarer numerischer Vektor**; Unity-Vektoren und `RimWorld.Hilliness` müssen im künftigen Adapter explizit konvertiert werden. Bis dahin **keine Spiel-API-Kompatibilität** behaupten.
- `WorldGenerationState` enthält keine echten `PlanetLayer`-/`WorldGrid`-/`ModuleBase`-Typen, sondern adapterkontrollierte Objekt-Handles. Dies ist absichtlich noch keine Ingame-Komponente.
- Änderungen gegenüber RP2: `InitializeArrays` verwirft alle alten Daten vor jeder Neuanlage; ein Diagnostik-Copy auf unterschiedliche Tilezahlen wird zurückgewiesen; `MarkArraysReady` validiert Größen, um korrupten Zustand früher zu finden. Diese Verhaltensänderungen sind gewollt und separat getestet.
