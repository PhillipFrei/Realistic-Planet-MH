using RimWorld;
using Verse;
namespace RealisticPlanetMH.Presets;
internal static class LegacyBiomeUI
{
    internal static void Open()
    {
        var config = GenFilePaths.ConfigFolderPath;
        var options = new List<FloatMenuOption>();
        foreach (var file in LegacyProfiles.BiomeFiles(config))
        {
            var label = Path.GetFileNameWithoutExtension(file) + " [archive only] (" + Path.GetRelativePath(config,file) + ")";
            options.Add(new FloatMenuOption(label,()=>WorldPresetUI.Guard(()=>Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                "Copy this RP2 biome profile unchanged into the MH archive? Vanilla biome selection is not altered.",
                ()=>WorldPresetUI.Guard(()=>{LegacyProfiles.CopyRaw(file,Path.Combine(config,"RealisticPlanetMH","Rp2BiomeArchive-v1")); Messages.Message("Profile archived unchanged.",MessageTypeDefOf.TaskCompletion,false);}),true)))));
        }
        if (options.Count == 0) options.Add(new FloatMenuOption("No RP2 biome profiles found",null));
        Find.WindowStack.Add(new FloatMenu(options));
    }
}
