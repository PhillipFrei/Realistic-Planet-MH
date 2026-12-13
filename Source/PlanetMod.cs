using HarmonyLib;
using UnityEngine;
using Verse;

namespace RealisticPlanetMH;

public sealed class PlanetSettings : ModSettings
{
    public int Grid = 7;
    public bool ScaleSettlements = true;
    public override void ExposeData()
    {
        Scribe_Values.Look(ref Grid, "grid", 7);
        Scribe_Values.Look(ref ScaleSettlements, "scaleSettlements", true);
        Grid = Grid is >= 6 and <= 8 ? Grid : 7;
    }
}

public sealed class PlanetMod : Mod
{
    public const string Id = "mh.realisticplanetmh";
    public static PlanetSettings Settings = null!;
    public static bool Enabled { get; private set; }
    public PlanetMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<PlanetSettings>();
        var version = typeof(Mod).Assembly.GetName().Version;
        if (version is not { Major: 1, Minor: 7 })
        {
            Log.Error("[Realistic Planet MH] Requires RimWorld 1.7; patches disabled.");
            return;
        }
        if (Compatibility.ConflictingGenerator)
        {
            Log.Error("[Realistic Planet MH] Realistic Planets 2 is active; MH patches disabled. Disable the competing generator before creating an MH world.");
            return;
        }
        var harmony = new Harmony(Id);
        try
        {
            RegisterPatches(harmony);
            Enabled = true;
            if (Compatibility.BordersActive) Log.Message("[Realistic Planet MH] Borders of the Rim detected: MH settlement scaling disabled; 1.7 integration testing pending.");
            Log.Message($"[Realistic Planet MH] 0.1.6 initialized against {version}. Runtime acceptance pending.");
        }
        catch (Exception e)
        {
            harmony.UnpatchAll(Id);
            Log.Error($"[Realistic Planet MH] API/patch mismatch; all MH patches disabled: {e}");
        }
    }
    // RP2-style class registration, but MH requires atomic rollback: no partial generator.
    internal static void RegisterPatches(Harmony harmony)
    {
        foreach (var type in typeof(PlanetMod).Assembly.GetTypes().Where(t => t.IsDefined(typeof(HarmonyPatch), false)).OrderBy(t => t.FullName, StringComparer.Ordinal))
        {
            try { harmony.CreateClassProcessor(type).Patch(); }
            catch (Exception e) { throw new InvalidOperationException("MH patch registration failed: " + type.FullName, e); }
        }
    }
    public override string SettingsCategory() => "Realistic Planet MH";
    public override void DoSettingsWindowContents(Rect rect)
    {
        var list = new Listing_Standard();
        list.Begin(rect);
        list.Label("New worlds only: 100% planet coverage. Existing worlds retain their saved grid.");
        foreach (var grid in new[] { 6, 7, 8 })
            if (list.RadioButton($"Grid {grid}" + (grid == 7 ? " (default)" : ""), Settings.Grid == grid)) Settings.Grid = grid;
        list.CheckboxLabeled("Adjust settlement density (automatically yields to Borders of the Rim)", ref Settings.ScaleSettlements);
        list.Label("Experimental build: in-game, save/load and compatibility tests are pending.");
        list.End();
    }
}
