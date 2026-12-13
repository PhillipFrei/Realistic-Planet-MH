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
    private static string LegacyFolder => Path.Combine(GenFilePaths.ConfigFolderPath, "RealisticPlanets_WorldGenPresets");
    private static string ArchiveFolder => Path.Combine(GenFilePaths.ConfigFolderPath, "RealisticPlanetMH", "Rp2WorldPresetArchive-v1");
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
        var store = Store(); var options = store.Profiles.Select(p => ProfileOption(p, store, () => {
            page.ApplyWorldPreset(Store().Get(p.Name), false); Messages.Message("MH.RP2.WorldGenPresetLoaded".Translate(p.Name), MessageTypeDefOf.TaskCompletion, false);
        })).ToList();
        void Error(string file, Exception ex) => Log.Warning("[Realistic Planet MH] Cannot read RP2 world profile " + file + ": " + ex.Message);
        var originals = Rp2WorldPresetArchive.List(LegacyFolder, Error);
        var archived = Rp2WorldPresetArchive.List(ArchiveFolder, Error);
        foreach (var p in originals.Concat(archived.Where(a => !originals.Any(o => o.Digest == a.Digest))))
        {
            var label = p.Name + " [RP2 / not applicable] (" + p.SourceFile + ")";
            options.Add(new FloatMenuOption(label, () => Guard(() => Find.WindowStack.Add(new ArchiveWindow(p))))
            { tooltip = new TipSignal(p.Description + "\n" + p.Summary + "\n" + Rp2WorldPresetArchive.Status) });
        }
        Menu(options);
    }
    internal static void DeleteMenu()
    {
        var store = Store(); Menu(store.Profiles.Select(p => ProfileOption(p, store, () => Confirm("MH.RP2.ConfirmDeleteWorldGenPreset".Translate(p.Name), () => Store().Delete(p.Name)))).ToList());
    }
    internal static void RenameMenu()
    {
        var store = Store(); Menu(store.Profiles.Select(p => ProfileOption(p, store, () => Find.WindowStack.Add(new RenameWindow(p.Name)))).ToList());
    }
    private sealed class RenameWindow : Window
    {
        private readonly string oldName;
        private string name;
        public RenameWindow(string oldName) { this.oldName = oldName; name = oldName; doCloseX = true; absorbInputAroundWindow = true; }
        public override Vector2 InitialSize => new(460f, 160f);
        public override void DoWindowContents(Rect rect)
        {
            Widgets.Label(new Rect(0, 0, rect.width, 28), "Rename world preset");
            name = Widgets.TextField(new Rect(0, 30, rect.width, 30), name);
            if (Widgets.ButtonText(new Rect(0, 72, rect.width, 30), "OK")) Guard(() => { Store().Rename(oldName, name); Close(); });
        }
    }
    private sealed class ArchiveWindow : Window
    {
        private readonly Rp2WorldPresetArchive profile;
        public ArchiveWindow(Rp2WorldPresetArchive profile) { this.profile = profile; doCloseX = true; absorbInputAroundWindow = true; }
        private Vector2 scroll;
        public override Vector2 InitialSize => new(760f, 620f);
        public override void DoWindowContents(Rect rect)
        {
            var font = Text.Font;
            try {
                Text.Font = GameFont.Medium;
                Widgets.Label(new Rect(0, 0, rect.width, 32), profile.Name);
                Text.Font = GameFont.Small;
                Widgets.Label(new Rect(0, 36, rect.width, 50), Rp2WorldPresetArchive.Status + "\n" + profile.Summary);
                var outer = new Rect(0, 92, rect.width, rect.height - 140);
                // Bound rendering cost; all bytes (including unknown fields) are retained in the archive.
                string content = profile.Details.Length <= 24000 ? profile.Details : profile.Details[..24000] + "\n[Preview truncated; archive retains full XML.]";
                var inner = new Rect(0, 0, outer.width - 18, Math.Max(outer.height, Text.CalcHeight(content, outer.width - 18)));
                Widgets.BeginScrollView(outer, ref scroll, inner);
                try { Widgets.Label(inner, content); } finally { Widgets.EndScrollView(); }
                if (Widgets.ButtonText(new Rect(0, rect.height - 35, 260, 35), "Copy complete RP2 profile to MH")) Guard(() => {
                    profile.CopyToArchive(ArchiveFolder); Messages.Message("RP2 profile archived unchanged (not applied).", MessageTypeDefOf.TaskCompletion, false);
                });
                if (Widgets.ButtonText(new Rect(rect.width - 120, rect.height - 35, 120, 35), "Close".Translate())) Close();
            } finally { Text.Font = font; }
        }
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
