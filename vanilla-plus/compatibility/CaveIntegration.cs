using System.Reflection;
using Verse;
namespace RealisticPlanetMH.VanillaPlus;

internal static class CaveIntegration
{
    private static FieldInfo? threshold;
    private static bool checkedOnce;
    internal static bool Available=>threshold!=null;
    internal static void Bind()
    {
        if(checkedOnce || !ModsConfig.IsActive("m00nl1ght.geologicallandforms")) return;
        checkedOnce=true;
        try
        {
            var gl=AppDomain.CurrentDomain.GetAssemblies().SingleOrDefault(x=>x.GetName().Name=="GeologicalLandforms");
            if(gl==null || gl.ManifestModule.ModuleVersionId!=new Guid("fd499506-7164-4087-81c0-01754755aa0a"))
                throw new NotSupportedException("Unverified Geological Landforms build");
            var type=gl.GetType("GeologicalLandforms.Patches.Patch_RimWorld_WorldGenStep_Terrain",true)!;
            var field=type.GetField("CaveSystemNoiseThreshold",BindingFlags.Static|BindingFlags.NonPublic);
            if(field?.FieldType!=typeof(float) || field.IsInitOnly || field.IsLiteral)
                throw new MissingFieldException("CaveSystemNoiseThreshold");
            threshold=field;
            Log.Message("[MH AP10] Geological Landforms 1.8.1 cave control available.");
        }
        catch(Exception ex){Log.Warning("[MH AP10] Cave control inactive: "+ex.Message);}
    }
    internal static CaveThreshold? Start(float density)
    {
        if(!Available || density==1f) return null;
        var scope=CaveThreshold.Begin(threshold,density);
        return scope;
    }
}
