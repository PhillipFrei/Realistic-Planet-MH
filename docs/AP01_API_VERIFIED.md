# AP01 – API-Prüfung aus den bereitgestellten DLLs

Prüfdatum: 11.12.2026. Statische Metadaten-/IL-Prüfung, kein Ingame-Test.

- `0Harmony.dll`: `0Harmony, Version=3.0.0.0, Culture=neutral, PublicKeyToken=null`; SHA-256 `7252fbe77bc96fcfb5e6aa446a4957f4547de312d889046fe3ec7d15f7f0fcf5`
- `Assembly-CSharp.dll`: `Assembly-CSharp, Version=1.7.9833.26819, Culture=neutral, PublicKeyToken=null`; SHA-256 `4957abfe8a95520371d3559cda67308e31442277b2a5bbe659410ea8250fdbeb`
  - Zielframework: .NETCoreApp,Version=v10.0
  - Referenzen: System.Runtime 10.0.0.0, UnityStubs 1.0.0.0, System.Collections 10.0.0.0, System.Threading 10.0.0.0, System.Linq 10.0.0.0, System.Text.RegularExpressions 10.0.0.0, com.rlabrecque.steamworks.net 0.0.0.0, Waylith 1.0.0.0, System.Xml.ReaderWriter 10.0.0.0, System.Linq.Expressions 10.0.0.0, System.Collections.Concurrent 10.0.0.0, Brutal.Core.Logging 2026.9.0.0, System.Threading.Thread 10.0.0.0, System.Xml.XPath 10.0.0.0, System.Xml.XDocument 10.0.0.0, System.Threading.ThreadPool 10.0.0.0, System.Reflection.Emit.ILGeneration 10.0.0.0, System.Reflection.Emit.Lightweight 10.0.0.0, System.Runtime.InteropServices 10.0.0.0, Waylith.Windowing 1.0.0.0, System.Diagnostics.StackTrace 10.0.0.0, System.IO.MemoryMappedFiles 10.0.0.0, Waylith.AssetBake 1.0.0.0, System.Threading.Tasks.Parallel 10.0.0.0, ISharpZipLib 1.0.0.0, System.Linq.Parallel 10.0.0.0, System.Memory 10.0.0.0, Brutal.Vulkan 2026.9.0.0, System.Security.Cryptography 10.0.0.0, System.Reflection.Primitives 10.0.0.0, System.Xml.XmlSerializer 10.0.0.0, System.Console 10.0.0.0
- `HarmonyMod.dll`: `HarmonyMod, Version=3.0.4.0, Culture=neutral, PublicKeyToken=null`; SHA-256 `fa9e8b667d09ad5b4adf833ed18ebd5a6524fbb9362ed8568968eec7d7cbe801`
- `HarmonyMod.RuntimeIL.dll`: `HarmonyMod.RuntimeIL, Version=3.0.4.0, Culture=neutral, PublicKeyToken=null`; SHA-256 `e26903e93404f4b2967ad33e9cc086f35faa13545ae83d64d70f486502bdc5e3`
- `UnityStubs.dll`: `UnityStubs, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null`; SHA-256 `fffc170bbd6fbba8a215fed5b5bdc03d150acd2f7e01b910e4b389dc7eb3eb01`
- `Waylith.dll`: `Waylith, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null`; SHA-256 `d85e755ce937e2af69f638afc820d3af1863092a5d7affab69caf69d009f187c`

## Bestätigte Signaturen

- `RimWorld.Planet.World RimWorld.Planet.WorldGenerator.GenerateWorld(System.Single planetCoverage, System.String seedString, RimWorld.Planet.OverallRainfall overallRainfall, RimWorld.Planet.OverallTemperature overallTemperature, RimWorld.Planet.OverallPopulation population, RimWorld.Planet.LandmarkDensity landmarkDensity, System.Collections.Generic.List`1<RimWorld.FactionDef> factions, System.Single pollution)`
- `RimWorld.Planet.PlanetLayer RimWorld.Planet.WorldGrid.RegisterPlanetLayer(RimWorld.PlanetLayerDef def, System.Nullable`1<UnityEngine.Vector3> origin, System.Single radius, System.Single viewAngle, System.Single extraCameraAltitude, System.Int32 subdivisions, System.Single backgroundWorldCameraOffset, System.Single backgroundWorldCameraParallaxDistancePer100Cells, System.Nullable`1<UnityEngine.Vector3> overrideViewCenter)`
- `System.Void RimWorld.FactionGenerator.GenerateFactionsIntoWorldLayer(RimWorld.Planet.PlanetLayer layer, System.Collections.Generic.List`1<RimWorld.FactionDef> factions)`
- `System.Void RimWorld.Page_CreateWorldParams.DoWindowContents(UnityEngine.Rect rect)`
- `System.Void RimWorld.Planet.PlanetLayer.ExposeData()`

## Weitere Verträge

- Genau ein FloatRange.get_RandomInRange-Aufruf in der Fraktionsgenerierung.
- PlanetLayer speichert subdivisions in ExposeData unter dem gleichnamigen Schlüssel.
- Alle geprüften Verträge erfüllt. Keine proprietären Methodenimplementierungen in diesem Bericht.

