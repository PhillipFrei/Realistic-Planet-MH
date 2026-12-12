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
| `Astronomy/AxialAnnualInsolation.cs` | `Source/WorldGen/Astronomy/AxialAnnualInsolation.cs` | `UnityEngine.Mathf` math functions replaced by .NET 10 `System.MathF`, namespace isolated; mathematical expression and 70× calibration retained |

**Use:** The subproject compiles **only** via `Rp2Portable.csproj`; it is not referenced by `Source/RealisticPlanetMH.csproj` and is **not packaged** in the existing MH mod. A passing portable test is a proof of this small mathematical module only, not a 1.7 WorldGen test.

**Future integration gate:** The RP2 astronomy adapter must only be invoked in the explicit RP2 backend after AP05/08 and savegame-mode tests. Vanilla WorldGen and the MH 0.1.0 game DLL stay completely untouched.
