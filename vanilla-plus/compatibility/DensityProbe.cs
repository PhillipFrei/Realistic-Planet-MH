using HarmonyLib;
using System.Reflection;
using RimWorld.Planet;
using RealisticPlanetMH.VanillaPlus;
var h=typeof(GeometryRequest).Assembly.GetType("RealisticPlanetMH.VanillaPlus.DensityHooks",true);
foreach(var (type,method,transform,added) in new[]{(typeof(WorldGenStep_Rivers),"AccumulateFlow","Flow",1),(typeof(WorldGenStep_AncientRoads),"GenerateAncientRoads","Ancient",2),(typeof(WorldGenStep_Roads),"GenerateFinalLinks","Links",2)}){
 var original=PatchProcessor.GetOriginalInstructions(AccessTools.DeclaredMethod(type,method));
 var result=(List<CodeInstruction>)AccessTools.DeclaredMethod(h,transform).Invoke(null,new object[]{original});
 if(result.Count!=original.Count+added)throw new Exception(method);
 Console.WriteLine("PASS actual IL transformation "+method);
}
