using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RealisticPlanetMH.Presets;

[HarmonyPatch(typeof(Page_CreateWorldParams), nameof(Page_CreateWorldParams.DoWindowContents))]
public static class FactionPresetMenuPatch
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = instructions.Select(c => new CodeInstruction(c)).ToList();
        var native = AccessTools.Method(typeof(WorldFactionsUIUtility), "DoWindowContents", [typeof(Rect), typeof(List<FactionDef>), typeof(bool)]);
        var matches = codes.Where(c => c.Calls(native)).ToArray();
        if (matches.Length != 1) throw new InvalidOperationException("MH: faction UI call changed.");
        matches[0].opcode = OpCodes.Call;
        matches[0].operand = AccessTools.Method(typeof(FactionPresetMenuPatch), nameof(Draw));
        return codes;
    }
    public static void Draw(Rect rect, List<FactionDef> factions, bool isDefault)
    {
        // RP2 reference layout: four 28px buttons, 5px spacing, 40px above list.
        // Reserve space inside the column only if the native page has no header space.
        var state = FactionPresetUI.State(factions);
        if (rect.y < 58f) { rect.y += 58f; rect.height -= 58f; }
        var native = new Rect(rect.x, rect.y, rect.width - 24f, rect.height);
        WorldFactionsUIUtility.DoWindowContents(native, factions, false);
        float width = (rect.width - 15f) / 4f;
        float y = rect.y - 40f;
        var font = Text.Font; var anchor = Text.Anchor; var color = GUI.color;
        try
        {
            Text.Font = GameFont.Small;
            string[] labels = ["Save", "Load", "Delete", "Reset/Clear"];
            Action[] actions = [() => FactionPresetUI.SaveMenu(factions), () => FactionPresetUI.LoadMenu(factions), () => FactionPresetUI.DeleteMenu(factions), () => FactionPresetUI.ResetMenu(factions)];
            for (int i = 0; i < labels.Length; i++)
                if (Widgets.ButtonText(new Rect(rect.x + i * (width + 5f), y, width, 28f), labels[i])) FactionPresetUI.Guard(actions[i]);
            if (state.LoadedName is { } name && state.LoadedDefNames is { } saved && saved.SequenceEqual(factions.Select(f => f.defName)))
            {
                Text.Font = GameFont.Tiny; Text.Anchor = TextAnchor.UpperRight;
                GUI.color = new Color(.8f, .8f, .8f);
                Widgets.Label(new Rect(rect.x, y - 18f, rect.width, 18f), "Loaded: " + name);
            }
        }
        finally { Text.Font = font; Text.Anchor = anchor; GUI.color = color; }
    }
}

[HarmonyPatch(typeof(Page_CreateWorldParams), nameof(Page_CreateWorldParams.PreOpen))]
public static class FactionPresetDefaultPatch
{
    public static void Prefix(bool ___initialized, out bool __state) => __state = !___initialized;
    public static void Postfix(Page_CreateWorldParams __instance, bool __state, List<FactionDef> ___factions)
    {
        if (!__state) return;
        if (__instance is not RealisticPlanetMH.UI.WorldCreationPage) {
            Log.Message("[Realistic Planet MH] Native/third-party world creation page fallback: " + __instance.GetType().FullName);
            if (__instance.GetType() != typeof(Page_CreateWorldParams)) return;
        }
        FactionPresetUI.Guard(() => {
            FactionPresetUI.State(___factions); // capture native defaults before loading profile
            var store = FactionPresetUI.Store();
            if (store.DefaultName is { } name) FactionPresetUI.Apply(store.Get(name), ___factions);
        });
    }
}

internal static class FactionPresetUI
{
    internal sealed class PageState(List<FactionDef> initial)
    {
        public readonly FactionDef[] NativeDefaults = initial.ToArray();
        public string? LoadedName;
        public string[]? LoadedDefNames;
    }
    private static readonly ConditionalWeakTable<List<FactionDef>, PageState> States = new();
    internal static PageState State(List<FactionDef> list) => States.GetValue(list, x => new(x));
    internal static FactionPresetStore Store() => new(Path.Combine(GenFilePaths.ConfigFolderPath, "RealisticPlanetMH", "FactionPresets.xml"));
    private static string LegacyFolder => Path.Combine(GenFilePaths.ConfigFolderPath, "RealisticPlanets_FactionPresets");
    internal static void Guard(Action action)
    {
        try { action(); }
        catch (Exception ex) { Log.Warning("[Realistic Planet MH] Faction profiles: " + ex); Messages.Message("Faction profiles: " + ex.Message, MessageTypeDefOf.CautionInput, false); }
    }
    private static Dictionary<string, FactionDef> Available() => FactionGenerator.ConfigurableFactions.ToDictionary(d => d.defName, StringComparer.Ordinal);
    private static string[] Errors(FactionPreset p, Dictionary<string, FactionDef> defs) => FactionPresetStore.ValidateSelection(p.DefNames, defs.ToDictionary(k => k.Key, k => k.Value.maxConfigurableAtWorldCreation, StringComparer.Ordinal));
    internal static void Apply(FactionPreset p, List<FactionDef> target)
    {
        var defs = Available(); var errors = Errors(p, defs);
        if (errors.Length != 0) throw new InvalidOperationException("Profile not applied: " + string.Join(", ", errors));
        var resolved = p.DefNames.Select(n => defs[n]).ToArray();
        var state = State(target);
        // Native DoRow prevents removing scenario-protected factions; hidden initial rows are not editable either.
        var protectedDefs = Find.Scenario.AllParts.Select(part => part.def.preventRemovalOfFaction).Where(d => d != null).ToHashSet();
        var minimums = state.NativeDefaults.Where(d => !d.displayInFactionSelection || protectedDefs.Contains(d)).GroupBy(d => d.defName).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        foreach (var group in target.Where(d => protectedDefs.Contains(d)).GroupBy(d => d.defName)) minimums[group.Key] = Math.Max(minimums.GetValueOrDefault(group.Key), group.Count());
        var protectedErrors = FactionPresetStore.ValidateProtectedSelection(p.DefNames, minimums);
        if (protectedErrors.Length != 0) throw new InvalidOperationException("Profile not applied: " + string.Join(", ", protectedErrors));
        target.Clear(); target.AddRange(resolved); state.LoadedName = p.Name; state.LoadedDefNames = resolved.Select(f => f.defName).ToArray();
        Log.Message($"[Realistic Planet MH] Faction profile loaded: {p.Name}, {resolved.Length} entries.");
        Messages.Message($"Loaded '{p.Name}' ({target.Count(f => f.displayInFactionSelection)} factions).", MessageTypeDefOf.TaskCompletion, false);
    }
    private static FactionPreset Capture(string name, List<FactionDef> factions, string description = "") => new(name, factions.Select(f => f.defName).ToArray(), description, DateTime.Now.Ticks);
    private static FloatMenuOption Option(string label, Action action) => new(label, () => Guard(action));
    private static void Menu(List<FloatMenuOption> opts) { if (opts.Count == 0) opts.Add(new FloatMenuOption("No faction presets found", null)); Find.WindowStack.Add(new FloatMenu(opts)); }
    private static void Confirm(string text, Action action) => Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(text, () => Guard(action), true));
    private static void Name(string initial, Action<string> action) => Find.WindowStack.Add(new ProfileNameWindow(initial, action));
    private static FloatMenuOption ProfileOption(FactionPreset p, FactionPresetStore store, Action action, string? source = null)
    {
        var defs = Available(); var errors = Errors(p, defs);
        int visible = p.DefNames.Count(n => defs.TryGetValue(n, out var d) && d.displayInFactionSelection);
        string label = p.Name + (source == null && StringComparer.OrdinalIgnoreCase.Equals(p.Name, store.DefaultName) ? " (Default)" : "") + (errors.Length == 0 ? $" ({visible} factions)" : " (missing/unavailable factions)");
        string tip = p.Description + (errors.Length == 0 ? "" : "\n" + string.Join("\n", errors)) + (p.SavedDateTicks == 0 ? "" : "\nSaved: " + new DateTime(p.SavedDateTicks).ToString("yyyy-MM-dd HH:mm"));
        if (source != null) { label += " [RP2: " + Path.GetFileName(source) + "]"; tip += "\nOriginal RP2 profile (read-only). Save a new MH profile to edit or make it the default."; }
        var option = Option(label, action); option.tooltip = new TipSignal(tip); return option;
    }
    internal static void SaveMenu(List<FactionDef> target)
    {
        var store = Store(); var opts = new List<FloatMenuOption> { Option("New preset", () => Find.WindowStack.Add(new SaveWindow(target))) };
        foreach (var p in store.Profiles) opts.Add(ProfileOption(p, store, () => Confirm("Overwrite '" + p.Name + "'?", () => Store().Save(Capture(p.Name, target, p.Description), true))));
        Menu(opts);
    }
    internal static void LoadMenu(List<FactionDef> target)
    {
        var store = Store(); var opts = store.Profiles.Select(p => ProfileOption(p, store, () => Apply(Store().Get(p.Name), target))).ToList();
        foreach (var entry in FactionPresetStore.ReadLegacyProfiles(LegacyFolder, (file, ex) => Log.Warning("[Realistic Planet MH] Cannot read RP2 profile " + Path.GetFileName(file) + ": " + ex.Message)))
        {
            var file = entry.Path;
            opts.Add(ProfileOption(entry.Profile, store, () => Apply(FactionPresetStore.ReadLegacy(file), target), file));
        }
        Menu(opts);
    }
    internal static void DeleteMenu(List<FactionDef> target)
    {
        var store = Store(); Menu(store.Profiles.Select(p => ProfileOption(p, store, () => Confirm("Delete '" + p.Name + "'? This cannot be undone.", () => { Store().Delete(p.Name); if (StringComparer.OrdinalIgnoreCase.Equals(State(target).LoadedName, p.Name)) State(target).LoadedName = null; }))).ToList());
    }
    internal static void ResetMenu(List<FactionDef> target) => Menu([
        Option("Reset All", () => {
            var store = Store();
            if (store.DefaultName is { } name) { Apply(store.Get(name), target); return; }
            var state = State(target); target.Clear(); target.AddRange(state.NativeDefaults); state.LoadedName = null;
        }),
        Option("Set as Default...", () => { var s = Store(); Menu(s.Profiles.Select(p => ProfileOption(p, s, () => Store().SetDefault(p.Name))).ToList()); }),
        Option("Clear Default", () => Store().SetDefault(null)),
        Option("Copy RP2 profile to MH...", Import),
        Option("Rename preset...", () => { var s = Store(); Menu(s.Profiles.Select(p => ProfileOption(p, s, () => Name(p.Name, n => { Store().Rename(p.Name, n); if (StringComparer.OrdinalIgnoreCase.Equals(State(target).LoadedName, p.Name)) State(target).LoadedName = n; }))).ToList()); })
    ]);
    private static void Import()
    {
        if (!Directory.Exists(LegacyFolder)) throw new DirectoryNotFoundException("No RP2 profiles: " + LegacyFolder);
        var opts = new List<FloatMenuOption>();
        foreach (var path in Directory.EnumerateFiles(LegacyFolder, "*.xml").OrderBy(p => p, StringComparer.Ordinal))
        {
            var file = path;
            opts.Add(Option(Path.GetFileName(file), () => {
                var p = FactionPresetStore.ReadLegacy(file);
                var s = Store();
                if (s.Contains(p.Name)) Name(p.Name + " (RP2)", n => Store().Save(p with { Name = n }));
                else s.Save(p);
                Log.Message("[Realistic Planet MH] RP2 faction import read-only: " + p.Name);
            }));
        }
        Menu(opts);
    }
    private sealed class SaveWindow : Window
    {
        private string name, description;
        private bool makeDefault;
        private readonly List<FactionDef> selection;
        private readonly HashSet<string> existingNames;
        public SaveWindow(List<FactionDef> factions)
        {
            selection = factions.ToList(); var store = Store(); name = "New Preset";
            existingNames = store.Profiles.Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            for (int i = 2; store.Contains(name); i++) name = "New Preset " + i;
            description = string.Join("\n", selection.Where(f => f.displayInFactionSelection && f.modContentPack is { IsOfficialMod: false }).Distinct().OrderBy(f => f.modContentPack.Name).ThenBy(f => f.label).Select(f => $"{f.LabelCap} ({f.modContentPack.Name})"));
            doCloseX = true; absorbInputAroundWindow = true; closeOnClickedOutside = false; forcePause = true;
        }
        public override Vector2 InitialSize => new(500f, 320f);
        public override void DoWindowContents(Rect rect)
        {
            var font = Text.Font; var color = GUI.color;
            try {
                Text.Font = GameFont.Medium; Widgets.Label(new Rect(0, 0, rect.width, 35), "Save Faction Preset"); Text.Font = GameFont.Small;
                Widgets.Label(new Rect(0, 45, 100, 30), "Name:"); name = Widgets.TextField(new Rect(110, 45, rect.width - 110, 30), name);
                Widgets.Label(new Rect(0, 80, 100, 30), "Description:"); description = Widgets.TextArea(new Rect(110, 80, rect.width - 110, 60), description);
                Widgets.CheckboxLabeled(new Rect(0, 145, rect.width, 28), "Set as default (auto-load on world creation)", ref makeDefault);
                int count = selection.Count(f => f.displayInFactionSelection); int types = selection.Where(f => f.displayInFactionSelection).Distinct().Count();
                GUI.color = Color.gray; Widgets.Label(new Rect(0, 180, rect.width, 30), $"This preset will save {count} faction(s) ({types} unique types)"); GUI.color = color;
                if (existingNames.Contains(name.Trim())) { GUI.color = Color.yellow; Widgets.Label(new Rect(0, 215, rect.width, 30), "A preset with this name already exists"); GUI.color = color; }
                if (Widgets.ButtonText(new Rect(0, rect.height - 35, 120, 35), "Cancel")) { Close(); return; }
                bool validName = !string.IsNullOrWhiteSpace(name);
                if (!validName) GUI.color = Color.gray;
                bool save = Widgets.ButtonText(new Rect(rect.width - 120, rect.height - 35, 120, 35), "Save"); GUI.color = color;
                if (validName && Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return) { save = true; Event.current.Use(); }
                if (validName && save) Guard(() => {
                    var p = Capture(FactionPresetStore.ValidateName(name), selection, description); var s = Store();
                    void Persist(bool overwrite) { Store().Save(p, overwrite, makeDefault); Close(); }
                    if (s.Contains(p.Name)) Confirm("Overwrite '" + p.Name + "'?", () => Persist(true)); else Persist(false);
                });
            } finally { Text.Font = font; GUI.color = color; }
        }
    }
    private sealed class ProfileNameWindow : Window
    {
        private string name;
        private readonly Action<string> action;
        public ProfileNameWindow(string initial, Action<string> action) { name = initial; this.action = action; doCloseX = true; absorbInputAroundWindow = true; }
        public override Vector2 InitialSize => new(460f, 160f);
        public override void DoWindowContents(Rect rect)
        {
            Widgets.Label(new Rect(0, 0, rect.width, 28), "Profile name");
            name = Widgets.TextField(new Rect(0, 30, rect.width, 30), name);
            if (Widgets.ButtonText(new Rect(0, 72, rect.width, 30), "OK")) Guard(() => { var valid = FactionPresetStore.ValidateName(name); action(valid); Close(); });
        }
    }
}
