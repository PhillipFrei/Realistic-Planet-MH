# AP01 – Planet flicker: paused zoom (0.2.4 Vanilla+)
17.12.2026. Revised plan AP01; historical AP08/AP09 findings remain in AP08_AP09_STATUS.md.

## Current status
The reported symptom is flicker during zoom on SOS2 orbital maps, when paused, not when playing normally or on the world map. The same-scene comparison without MH has not yet been performed. No MH runtime changes are justified until this comparison. No SOS2/Waylith source or binary is modified.

## Static evidence (local ARM64 RimWorld 1.7.5041 rev1065 / SOS2 2.9)
Examined actual method IL and Harmony attributes, not upstream source assumptions. Relevant local assemblies match the reference archive hashes. No third-party game binaries, raw IL dumps, private logs, or save data in Git.

1. SOS2 **RenderPlanetBehindMap.Prefix**, patch on Verse.MapDrawer.DrawMapMesh:
   - Odyssey-active path returns without this rendering; otherwise the orbital-map path manipulates native world camera state, draws world layers, renders skybox/world cameras to the same planet texture and restores their prior texture targets and world-render mode to map mode.
   - If the cached planet was already rendered and ModSettings_SoS.renderPlanet is false, it skips the rendering. With renderPlanet true it redraws on map draw calls even while paused. ModSettings_SoS serializes the bool with default true; the English tooltip says default off, so trust actual UI/current configuration rather than the tooltip default. UI label: Dynamic planet rendering. Off disables continuous day/night rendering, not necessarily the background itself.
   - SOS2's ShipMapComp.MapComponentTick / TravelEffects can invalidate the cache; tick work ceases on pause.
2. SOS2 **SectionThreadManager.Prefix/Postfix**, patch on Verse.Game.UpdatePlay:
   - Prefix reads map-camera center and pixels per cell; recalculates visible background section UVs when camera position changes. Each recalculation is scheduled as a background task.
   - MeshRecalculateHelper.RecalculateMesh changes the layer mesh's finalized flag and UVs, then finalizes the mesh. The lock in this method does not appear in native MapDrawLayer.DrawLayer.
   - Native Game.UpdatePlay calls TickManager.TickManagerUpdate before World.WorldUpdate and Map.MapUpdate/MapDrawer.DrawMapMesh. TickManager returns early on pause; map drawing continues. Native MapDrawLayer.DrawLayer only submits finalized, enabled meshes. SOS2 postfix waits for tasks and explicitly submits the recalculated planet meshes.
   - Therefore timing of native draw versus worker finalization and additional mesh submission can differ between paused and running frames. Missing/duplicate submission and UV update timing are testable hypotheses, not a proven visual cause.
3. Actual Waylith camera path: UnityStubs.Camera.Render captures pending mesh commands and delegates to ICameraTextureRenderer. RimWorld.dll Bootstrap.ConfigureFrameRenderer installs CameraTextureBaker as the renderer. CameraTextureBaker.Render builds draw items, flushes pending texture commands and invokes RecordAndSubmit, which submits graphics and waits for a fence. This is the actual camera path; do not assume the separate RenderTextureDrawFeature is the SOS2 camera path.
4. SOS2 WorldUpdateRadiusHandler (World.WorldUpdate prefix/postfix) temporarily adjusts orbit radius and background-camera offset. This may affect apparent background geometry, but no direct MH hook targets these frame methods.
5. The 0.2.4 MH constructor registers the four geometry/elevation hook targets and three UI hooks documented earlier. Its root-scope gate applies only to requested world generation; its finalizer cleans up. No MH direct camera/mesh/frame patch has been found. Geometry/terrain differences and indirect mod interactions remain possible.

## Controlled reproduction (one variable at a time)
Use a disposable test copy of a reproducible orbital scene, with fixed camera position, zoom sequence, mod/DLC versions, resolution and all other settings. Never overwrite the original save. Prefer a clean test world; do not treat an RP2 legacy save as an approved MH migration.

| Case | MH | SOS2 Dynamic planet rendering | Test | Decision |
|---|---|---|---|---|
| A | enabled | current setting | pause, repeated zoom, run, zoom, world map | establish baseline |
| B | disabled | same as A | same sequence in test copy | if B also flickers, MH is not necessary |
| C | disabled | toggle setting relative to B | same sequence | isolate continuous render/cache effect without MH |
| D | enabled | same as C | same sequence | check interaction |
| E (if only MH reproduces) | enabled, Grid 7 / 100% / Vanilla sea vs Low | keep fixed | fresh matched test worlds | separate geometry/elevation effect from runtime |

Record whether the flicker occurs in paused/running state, whether the background disappears or shifts (whole frame vs section), and which setting was selected. If possible capture a short screen recording. Restore original setting after each comparison. If the minimal setup does not reproduce, add other mods in groups and isolate the dependency. Only design a bounded MH fix once MH-specific causality has supporting evidence, and validate both SOS2 and native generation. If the issue occurs without MH, do not introduce a blanket MH patch to hide a foreign mod bug.

## Private control-build evidence
Reconstructed 55 GitHub source/reference text blobs from base 530b9811e7ce5af7e63a9d47c299bd70c1d0bc70 and verified all Git blob hashes. Prepared original 0.2.4 chain, built using temporary .NET SDK 10.0.405 ARM64 with actual Assembly-CSharp, UnityStubs, Waylith and Harmony game references matching supplied hashes. Main and separate reference assemblies each compiled with zero warnings and zero errors.

- 273 + 98 + 59 + 43 = 473 portable C# checks; 19 Python comparison tests passed (492 total).
- 56 + 14 + 11 = 81 static API/IL checks passed.
- Initial profile test run rejected the macOS /var symlink in the default temporary path. Retest used a canonical /private/tmp temporary directory; no protection or runtime source was removed. For offline audit restore, generated temporary audit projects referenced the local Mono.Cecil 0.11.6 assembly from a prior build in lieu of retrieving the package. Audits passed; GitHub source remained unchanged.
- Exact original packaging script validated six-member main ZIP and four negative payload checks. New archive SHA-256: c9fbea6dee1c2dec51914ea617e98100b6fb97394d55900f76953c29c15a776b. Main DLL SHA-256: 918c48ab8018d44f71e862f9827cd12bb966955b34a1a2c0add426b290c21420. All five non-DLL ZIP members identical to earlier 0.2.4 ZIP; rebuilt DLL differs byte-for-byte, so use one consistent build for each test series.
- Delivered as a separately named 0.2.4 AP01 control-build ZIP, not a fix or new release. Folder RealisticPlanetMH and package ID unchanged. Game files and profiles not modified. Runtime/visual validation remains open.

Next: case A/B result, followed by C/D if required. 
