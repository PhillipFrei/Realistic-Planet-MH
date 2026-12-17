# Compatibility investigation (current AP08/AP09, 0.2.4 Vanilla+)

Base: `vanilla-plus/0.2.4`, `530b9811e7ce5af7e63a9d47c299bd70c1d0bc70`.
These task numbers refer to the current compatibility work, not the historical master plan.

## AP08: offline evidence and limits

A supplied legacy-save diagnostic set was analyzed locally; private save, log and game binaries are deliberately not committed.

- Save metadata versus current configuration: 242 saved / 220 active package IDs; 27 saved IDs absent, 5 new IDs.
- 3,262 missing-Def messages, 434 distinct (type, name) pairs; three RP-prefixed distinct pairs. Do not equate name prefix with proven ownership.
- One explicitly empty Site parts list among 40 serialized Site objects. Log contains one empty-parts warning and two failed world-object-layer regenerations involving Site.MainSitePartDef and Site.Material.
- 794 GUI-sort error events matched the world-interface and expandable-world-object stack. 17 of those contain an explicit Faction.IsPlayer frame; the rest need independent attribution. This establishes concrete failure paths for rendering and GUI execution, not the exact user-visible incident timeline.
- A missing foreign faction Def is recorded, but the serialized faction with that Def was not directly referenced by a tile-bearing world object in the supplied save. Do not assign the GUI failure to that faction without runtime proof.
- No world measurement markers were present. Neither a fresh-world comparison nor a controlled re-test has been performed.

Do not remove invalid sites, replace Defs, suppress native errors globally, or mutate the save. Before designing a migration, restore the required foreign mods in an isolated compatible test environment and reproduce from a disposable copy. RP2 and MH are mutually exclusive. If a distinct RP2-specific migration is eventually needed, first request approval and validate original data preservation and idempotence.

## AP09: scope audit and remaining isolation

The 0.2.4 source preparation chain installs seven targets:
- WorldGenerator.GenerateWorld (prefix/postfix/finalizer)
- WorldGrid.RegisterPlanetLayer (settings overload, prefix/finalizer)
- WorldGrid.RegisterPlanetLayer (direct overload, prefix)
- WorldGenStep_Terrain.SetupElevationNoise (postfix)
- PageUtility.StitchedPages (prefix)
- Page_CreateWorldParams.<CanDoNext>b__20_0 (custom page generation scope)
- Page_CreateWorldParams.Reset (custom page postfix)

The scope comes from a thread-local generation request, gated to the matching world grid and root layer; the finalizer clears the active state. Neutral sea level is identity; nonneutral wraps a terrain instance's noise only for the matching root. No direct camera, frame, background, or world-interface rendering target appears in this registration set. This reduces the plausibility of a direct MH rendering patch conflict; it does not exclude indirect effects through generated data or a runtime patch interaction.

The supplied log independently contains three SOS2 bridge UI tick errors and one Map Preview/SOS2 compatibility warning. Neither establishes the cause of the paused-zoom visual symptom. The local SOS2 binary matches the supplied reference hash; actual render/camera method IL and controlled frame observation remain outstanding. No changes to SOS2 or Waylith are proposed.

## Next controlled cases

Keep versions, settings, map type and zoom sequence fixed. Start with disposable newly generated worlds; separately test a legacy-save copy. Record full logs locally, screenshots/video of the symptom with pause/run transitions, and exact mod versions. Repeat each case.

| Case | MH | SOS2 | Other mods | Check |
|---|---|---|---|---|
| A | off | on | minimum requirements | paused zoom, running zoom, world-map return |
| B | grid 7, 100%, Vanilla sea | on | same as A plus MH | same |
| C | grid 7, 100%, Low sea | on | same as B | same |
| D | grid 7, 100%, Vanilla sea | off | minimum requirements | native planet/menu behavior |
| E | matched source-era configuration | as required | restore missing foreign mods where compatible | legacy save copy, world objects, menu, logs |
| F | as B and C | on | representative real modlist | repeat isolated result |

Do not load the legacy save as an approved MH migration. Compare symptom presence and failure signatures by case. If A reproduces the flicker, investigate SOS2/Waylith interaction separately before introducing MH-specific changes. If only B/C reproduce it, audit geometry/root-layer state and exact camera transition before designing a narrowly scoped MH fix. AP07 measurement matrix and AP10 API stability remain open.

## Offline diagnostic tool

From this directory:
```sh
python3 -m unittest -v
python3 diagnose.py --log /path/to/Player.log --save /path/to/test-copy.rws --config /path/to/ModsConfig.xml
```

The optional save/config pair is compared by distinct normalized package IDs. The event parser expects the timestamped Waylith log format; counts are log events, not frames or confirmed root causes. Report output is aggregate (no raw lines or save names); keep it private if needed. No game files are modified. Three synthetic tests and the local reference-set run passed. No gameplay code, package version, or release changed in this diagnostic step.
