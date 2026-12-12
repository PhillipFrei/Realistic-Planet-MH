using System.Reflection.Emit;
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
        const float row = 36f;
        if (rect.height < 120f) { WorldFactionsUIUtility.DoWindowContents(rect, factions, isDefault); return; }
        var native = new Rect(rect.x, rect.y, rect.width, rect.height - row);
        WorldFactionsUIUtility.DoWindowContents(native, factions, isDefault);
        if (Widgets.ButtonText(new Rect(rect.x, rect.yMax - 32f, rect.width, 30f), "MH – Faction profiles / Fraktionsprofile"))
            FactionPresetUI.Guard(() => FactionPresetUI.Open(factions));
    }
}

[HarmonyPatch(typeof(Page_CreateWorldParams), nameof(Page_CreateWorldParams.PreOpen))]
public static class FactionPresetDefaultPatch
{
    public static void Prefix(bool ___initialized, out bool __state) => __state = !___initialized;
    public static void Postfix(bool __state, List<FactionDef> ___factions)
    {
        if (!__state) return;
        FactionPresetUI.Guard(() => {
            var store = FactionPresetUI.Store();
            if (store.DefaultName is { } name) FactionPresetUI.Apply(store.Get(name), ___factions);
        });
    }
}

internal static class FactionPresetUI
{
    internal static FactionPresetStore Store() => new(Path.Combine(GenFilePaths.ConfigFolderPath, "RealisticPlanetMH", "FactionPresets.xml"));
    private static string LegacyFolder => Path.Combine(GenFilePaths.ConfigFolderPath, "RealisticPlanets_FactionPresets");
    internal static void Guard(Action action)
    {
        try { action(); }
        catch (Exception ex) { Log.Warning("[Realistic Planet MH] Faction profiles: " + ex); Messages.Message("Fraktionsprofile / Faction profiles: " + ex.Message, MessageTypeDefOf.CautionInput, false); }
    }
    internal static void Apply(FactionPreset p, List<FactionDef> target)
    {
        var defs = FactionGenerator.ConfigurableFactions.ToDictionary(d => d.defName, StringComparer.Ordinal);
        var errors = FactionPresetStore.ValidateSelection(p.DefNames, defs.ToDictionary(k => k.Key, k => k.Value.maxConfigurableAtWorldCreation, StringComparer.Ordinal));
        if (errors.Length != 0) throw new InvalidOperationException("Profil nicht geladen / Not applied: " + string.Join(", ", errors));
        var resolved = p.DefNames.Select(n => defs[n]).ToArray();
        target.Clear(); target.AddRange(resolved);
        Log.Message($"[Realistic Planet MH] Faction profile loaded: {p.Name}, {resolved.Length} entries.");
    }
    private static FactionPreset Capture(string name, List<FactionDef> factions) => new(name, factions.Select(f => f.defName).ToArray());
    private static FloatMenuOption Option(string label, Action action) => new(label, () => Guard(action));
    private static void Menu(List<FloatMenuOption> opts) => Find.WindowStack.Add(new FloatMenu(opts));
    private static void Confirm(string text, Action action) => Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(text, () => Guard(action)));
    private static void Name(string initial, Action<string> action) => Find.WindowStack.Add(new ProfileNameWindow(initial, action));
    internal static void Open(List<FactionDef> target)
    {
        var store = Store();
        var opts = new List<FloatMenuOption> {
            Option("Aktuelle Fraktionen speichern / Save current", () => Name("", n => {
                var s = Store(); var p = Capture(n, target);
                if (s.Contains(p.Name)) Confirm("Profil überschreiben? / Overwrite " + p.Name + "?", () => Store().Save(p, true));
                else s.Save(p);
            })),
            Option("RP2-Profile importieren / Import", Import),
            Option("Standard deaktivieren / Clear default", () => Store().SetDefault(null))
        };
        foreach (var p in store.Profiles)
            opts.Add(Option(p.Name + " (" + p.DefNames.Length + ")" + (StringComparer.OrdinalIgnoreCase.Equals(p.Name, store.DefaultName) ? " ★" : ""), () => Actions(p.Name, target)));
        Menu(opts);
    }
    private static void Actions(string name, List<FactionDef> target) => Menu([
        Option("Laden / Load: " + name, () => Apply(Store().Get(name), target)),
        Option("Überschreiben / Overwrite", () => Confirm("Profil überschreiben? / Overwrite " + name + "?", () => Store().Save(Capture(name, target), true))),
        Option("Umbenennen / Rename", () => Name(name, n => Store().Rename(name, n))),
        Option("Löschen / Delete", () => Confirm("Profil löschen? / Delete " + name + "?", () => Store().Delete(name))),
        Option("Als Standard / Set default", () => Store().SetDefault(name))
    ]);
    private static void Import()
    {
        if (!Directory.Exists(LegacyFolder)) throw new DirectoryNotFoundException("Keine RP2-Profile gefunden / No RP2 profiles: " + LegacyFolder);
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
        if (opts.Count == 0) throw new InvalidOperationException("Keine RP2-XML-Profile / No RP2 XML profiles.");
        Menu(opts);
    }
    private sealed class ProfileNameWindow : Window
    {
        private string name;
        private readonly Action<string> action;
        public ProfileNameWindow(string initial, Action<string> action) { name = initial; this.action = action; doCloseX = true; absorbInputAroundWindow = true; }
        public override Vector2 InitialSize => new(460f, 160f);
        public override void DoWindowContents(Rect rect)
        {
            Widgets.Label(new Rect(0, 0, rect.width, 28), "Profilname / Profile name");
            name = Widgets.TextField(new Rect(0, 30, rect.width, 30), name);
            if (Widgets.ButtonText(new Rect(0, 72, rect.width, 30), "OK"))
            {
                Guard(() => { var valid = FactionPresetStore.ValidateName(name); Close(); action(valid); });
            }
        }
    }
}
