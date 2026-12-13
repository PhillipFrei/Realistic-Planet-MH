// RP2 menu and save-flow adaptation, Kothliim, CC BY-NC-SA 4.0.
// Original: Source/UI/Pages/Page_CreateWorldParamsRP.cs; Source/UI/Dialogs/Dialog_SaveWorldGenPreset.cs.
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def. Native-only scope until the RP2 backend is released.
using RimWorld;
using RealisticPlanetMH.UI;
using UnityEngine;
using Verse;

namespace RealisticPlanetMH.Presets;

internal static class WorldPresetUI
{
    internal static WorldPresetStore Store() => new(Path.Combine(GenFilePaths.ConfigFolderPath, "RealisticPlanetMH", "NativeWorldPresets.xml"));
    internal static void Guard(Action action)
    {
        try { action(); }
        catch (Exception ex) { Log.Warning("[Realistic Planet MH] World profiles: " + ex); Messages.Message("World profiles: " + ex.Message, MessageTypeDefOf.CautionInput, false); }
    }
    private static void Menu(List<FloatMenuOption> opts)
    {
        if (opts.Count == 0) opts.Add(new FloatMenuOption("MH.RP2.NoWorldGenPresetsFound".Translate(), null));
        Find.WindowStack.Add(new FloatMenu(opts));
    }
    private static FloatMenuOption ProfileOption(NativeWorldPreset p, WorldPresetStore store, Action action) => new(
        p.Name + (StringComparer.OrdinalIgnoreCase.Equals(p.Name, store.DefaultName) ? " (Default)" : ""), () => Guard(action))
    { tooltip = new TipSignal($"{p.Description}\nVanilla, grid {p.Grid}, 100% coverage\nSeed: {p.Seed}\nSaved: {new DateTime(p.SavedDateTicks):yyyy-MM-dd HH:mm}") };
    private static void Confirm(string text, Action action) => Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(text, () => Guard(action), true));
    private static void Saved(string name) => Messages.Message("MH.RP2.WorldGenPresetSaved".Translate(name), MessageTypeDefOf.TaskCompletion, false);
    internal static void SaveMenu(WorldCreationPage page)
    {
        var store = Store(); var options = new List<FloatMenuOption> { new("MH.RP2.NewSave".Translate(), () => Guard(() => Find.WindowStack.Add(new Dialog_SaveNativeWorldPreset(page)))) };
        foreach (var p in store.Profiles) options.Add(ProfileOption(p, store, () => Confirm("MH.RP2.ConfirmOverwritePreset".Translate(p.Name), () => {
            var previous = Store().Get(p.Name); Store().Save(page.CaptureWorldPreset(previous.Name, previous.Description, previous.IncludeSeedAndName), true); Saved(p.Name);
        })));
        Menu(options);
    }
    internal static void LoadMenu(WorldCreationPage page)
    {
        var store = Store(); Menu(store.Profiles.Select(p => ProfileOption(p, store, () => {
            page.ApplyWorldPreset(Store().Get(p.Name), false); Messages.Message("MH.RP2.WorldGenPresetLoaded".Translate(p.Name), MessageTypeDefOf.TaskCompletion, false);
        })).ToList());
    }
    internal static void DeleteMenu()
    {
        var store = Store(); Menu(store.Profiles.Select(p => ProfileOption(p, store, () => Confirm("MH.RP2.ConfirmDeleteWorldGenPreset".Translate(p.Name), () => Store().Delete(p.Name)))).ToList());
    }
    internal static void SetDefaultMenu()
    {
        var store = Store(); Menu(store.Profiles.Select(p => ProfileOption(p, store, () => Store().SetDefault(p.Name))).ToList());
    }
    internal static void ApplyDefault(WorldCreationPage page)
    {
        var store = Store(); if (store.DefaultName is { } name) page.ApplyWorldPreset(store.Get(name), true);
    }
    internal static string UniqueName()
    {
        var store = Store(); string name = "New Preset";
        for (int i = 2; store.Contains(name); i++) name = "New Preset " + i;
        return name;
    }
    internal static void SaveNew(WorldCreationPage page, string name, string description, bool includeSeedAndName, bool makeDefault, Action close)
    {
        var p = page.CaptureWorldPreset(FactionPresetStore.ValidateName(name), description.Trim(), includeSeedAndName);
        void Persist(bool overwrite) { Store().Save(p, overwrite, makeDefault); Saved(p.Name); close(); }
        if (Store().Contains(p.Name)) Confirm("MH.RP2.ConfirmOverwritePreset".Translate(p.Name), () => Persist(true)); else Persist(false);
    }
}
