// Direct RP2 biome list UI preview (Kothliim), CC BY-NC-SA 4.0.
// Original: Source/UI/Dialogs/Dialog_AdvancedBiomes.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// MH: loaded-def inspection only; no biome profile, metadata or worker mutation.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using RimWorld;
using RimWorld.Planet;

namespace RealisticPlanetMH.UI
{
    /// <summary>
    /// ADVANCED BIOME CONFIGURATION DIALOG
    /// ===================================
    /// Per-world biome configuration interface with support for:
    /// - Individual biome toggles (Enabled/Disabled)
    /// - Frequency multipliers (0x to 5x). 0 removes the biome.
    /// - Search and filtering by mod source
    /// - Preset save/load system
    /// 
    /// Accessed via: World Creation > Advanced Climate > Biomes > "Open Biome Configuration..."
    /// </summary>
    public class Dialog_AdvancedBiomesPreview : Window
    {
        private Vector2 scrollPos;
        private string searchFilter = "";
        private Dictionary<string, bool> sectionCollapsed = new Dictionary<string, bool>();
        public override Vector2 InitialSize => new Vector2(900f, 700f);

        public Dialog_AdvancedBiomesPreview()
        {
            this.doCloseButton = true;
            this.doCloseX = true;
            this.closeOnClickedOutside = false;
            this.absorbInputAroundWindow = true;
            // Preview uses only current native definitions.
        }

        public override void DoWindowContents(Rect inRect)
        {
            var font = Text.Font; var anchor = Text.Anchor; var color = GUI.color; var enabled = GUI.enabled;
            try {
            // Title
            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(0f, 0f, inRect.width, 35f), "MH.RP2.AdvancedBiomeConfigTitle".Translate());
            Text.Font = GameFont.Small;

            // Header Row: Search and Global Buttons
            GUI.color = Color.yellow;
            Widgets.Label(new Rect(0f, 35f, inRect.width, 40f), "RP2 UI preview: loaded biome definitions (checkmarks = listed). Neutral frequency values are illustrative; no changes apply to generation.");
            GUI.color = Color.white;
            float topY = 80f;
            float searchWidth = 300f;
            searchFilter = Widgets.TextField(new Rect(0f, topY, searchWidth, 30f), searchFilter);
            if (string.IsNullOrEmpty(searchFilter))
            {
                Text.Font = GameFont.Tiny;
                GUI.color = Color.gray;
                Widgets.Label(new Rect(5f, topY + 4f, searchWidth, 25f), "MH.RP2.SearchBiomes".Translate());
                GUI.color = Color.white;
                Text.Font = GameFont.Small;
            }

            // Preset Buttons
            float buttonWidth = 120f;
            float buttonX = inRect.width - buttonWidth;
            
            string[] labels = ["MH.RP2.ResetClear", "MH.RP2.DeleteProfile", "MH.RP2.LoadProfile", "MH.RP2.SaveProfile"];
            foreach (string key in labels)
            {
                LockedButton(new Rect(buttonX, topY, buttonWidth, 30f), key.Translate());
                buttonX -= buttonWidth + 10f;
            }

            // Main List
            float listY = topY + 40f;
            float listHeight = inRect.height - listY - 50f;
            Rect viewRect = new Rect(0f, 0f, inRect.width - 16f, CalculateContentHeight(inRect.width));
            
            Widgets.BeginScrollView(new Rect(0f, listY, inRect.width, listHeight), ref scrollPos, viewRect);
            try {
            
            Listing_Standard list = new Listing_Standard();
            list.Begin(viewRect);

            DrawBiomeList(list);

            list.End();
            } finally { Widgets.EndScrollView(); }
            } finally { Text.Font = font; Text.Anchor = anchor; GUI.color = color; GUI.enabled = enabled; }
        }

        private static readonly string[] OdysseyBiomeDefNames = { "GlacialPlain", "Glowforest", "Grasslands", "LavaField", "Scarlands" };

        private static string GetSectionSortKey(string source)
        {
            if (source == "Core") return " A_Core";
            if (source == "Odyssey") return " B_Odyssey";
            return " C_" + source;
        }

        private void DrawBiomeList(Listing_Standard list)
        {
            // Group biomes by source: Core, Odyssey, then other mods.
            var biomes = GetFilteredBiomes()
                .GroupBy(b => GetBiomeSource(b))
                .OrderBy(g => GetSectionSortKey(g.Key));

            foreach (var group in biomes)
            {
                // Section Header
                if (!sectionCollapsed.ContainsKey(group.Key))
                    sectionCollapsed[group.Key] = false;

                bool collapsed = sectionCollapsed[group.Key];
                
                Rect headerRect = list.GetRect(30f);
                Widgets.DrawHighlightIfMouseover(headerRect);
                if (Widgets.ButtonInvisible(headerRect))
                {
                    sectionCollapsed[group.Key] = !collapsed;
                }
                
                // Draw arrow and label
                string arrow = collapsed ? "▶" : "▼";
                int totalCount = group.Count();
                
                Widgets.Label(headerRect, $"  {arrow} {group.Key} ({totalCount} loaded)");
                
                if (!collapsed)
                {
                    list.Gap(4f);
                    foreach (var biome in group.OrderBy(b => b.label))
                    {
                        DrawBiomeRow(list, biome);
                    }
                    list.Gap(10f);
                }
            }
        }

        private void DrawBiomeRow(Listing_Standard list, BiomeDef biome)
        {
            Rect rowRect = list.GetRect(50f);
            Widgets.DrawHighlightIfMouseover(rowRect);
            Rect toggleRect = new Rect(rowRect.x, rowRect.y + 13f, 24f, 24f);
            bool enabled = GUI.enabled; var color = GUI.color;
            try
            {
                GUI.enabled = false; GUI.color = Color.gray;
                bool loaded = true; Widgets.Checkbox(toggleRect.x, toggleRect.y, ref loaded);
                Rect labelRect = new Rect(rowRect.x + 35f, rowRect.y, 150f, rowRect.height);
                Widgets.Label(labelRect, biome.LabelCap);
                TooltipHandler.TipRegion(labelRect, biome.description);
                float sliderX = labelRect.xMax + 10f;
                float sliderWidth = Mathf.Max(160f, rowRect.xMax - sliderX - 170f);
                Rect freqRect = new Rect(sliderX, rowRect.y + 5f, sliderWidth, 20f);
                Widgets.HorizontalSlider(freqRect, 1f, 0f, 5f, true, "Freq: 1.00x", "0x", "5x");
                LockedButton(new Rect(rowRect.xMax - 160f, rowRect.y + 10f, 70f, 30f), "Edit");
                LockedButton(new Rect(rowRect.xMax - 80f, rowRect.y + 10f, 70f, 30f), "Reset");
            }
            finally { GUI.enabled = enabled; GUI.color = color; }
        }

        private static void LockedButton(Rect rect, string label)
        {
            bool enabled = GUI.enabled; try { GUI.enabled = false; Widgets.ButtonText(rect, label); } finally { GUI.enabled = enabled; }
        }

        private IEnumerable<BiomeDef> GetFilteredBiomes()
        {
            return DefDatabase<BiomeDef>.AllDefsListForReading
                .Where(b => ShouldShowBiome(b))
                .Where(b => string.IsNullOrEmpty(searchFilter) || 
                    b.label.IndexOf(searchFilter, StringComparison.OrdinalIgnoreCase) >= 0);
        }
        
        public static bool ShouldShowBiome(BiomeDef biome)
        {
            // Vanilla filtering: implemented, generatesNaturally
            if (!biome.implemented || !biome.generatesNaturally || biome.workerClass == null)
                return false;
            
            // Explicitly exclude Ocean and Lake (user requested)
            if (biome.defName == "Ocean" || biome.defName == "Lake")
                return false;
            
            // Check if biome can place on Surface layer using layerWhitelist/layerBlacklist
            // This works without needing a world loaded!
            PlanetLayerDef surfaceDef = PlanetLayerDefOf.Surface;
            if (surfaceDef == null)
            {
                // Fallback if Surface def not found (shouldn't happen)
                return true;
            }
            
            // Check whitelist: if whitelist exists and doesn't contain Surface, exclude
            if (!biome.layerWhitelist.NullOrEmpty() && !biome.layerWhitelist.Contains(surfaceDef))
                return false;
            
            // Check blacklist: if blacklist contains Surface, exclude
            if (!biome.layerBlacklist.NullOrEmpty() && biome.layerBlacklist.Contains(surfaceDef))
                return false;
            
            // Check if Surface layer requires whitelisted biomes only
            // If it does, and biome has no whitelist, exclude
            if (surfaceDef.onlyAllowWhitelistedBiomes && biome.layerWhitelist.NullOrEmpty())
                return false;
            
            return true;
        }

        private string GetBiomeSource(BiomeDef biome)
        {
            // DLC biomes: Odyssey (GlacialPlain, Glowforest, etc.) under "Odyssey"
            if (ModsConfig.OdysseyActive && OdysseyBiomeDefNames.Contains(biome.defName))
                return "Odyssey";

            // Mod compat: Planets.Biomes.Compat.X - group by mod
            string ns = biome.workerClass?.Namespace ?? "";
            if (ns.Contains("Planets.Biomes.Compat.AlphaBiomes"))
                return "Alpha Biomes";
            if (ns.Contains("Planets.Biomes.Compat.MoreVanillaBiomes"))
                return "More Vanilla Biomes";
            if (ns.Contains("Planets.Biomes.Compat.MedievalOverhaul"))
                return "Medieval Overhaul";
            if (ns.Contains("Planets.Biomes.Compat.ReGrowth2"))
                return "ReGrowth 2";

            // Other mods: use modContentPack name
            if (biome.modContentPack != null)
            {
                string modName = biome.modContentPack.Name;
                if (modName.Contains("Alpha Biomes")) return "Alpha Biomes";
                if (modName.Contains("More Vanilla Biomes") || modName.Contains("Vanilla Biomes")) return "More Vanilla Biomes";
                if (modName.Contains("Medieval Overhaul")) return "Medieval Overhaul";
                if (modName.Contains("ReGrowth")) return "ReGrowth 2";
                return modName;
            }

            // Core: vanilla biomes + RP2 custom biomes (RP_Permafrost, RP_Oasis, etc.)
            return "Core";
        }
        
        private float CalculateContentHeight(float width)
        {
            float height = 0f;
            
            var biomes = GetFilteredBiomes()
                .GroupBy(b => GetBiomeSource(b));

            foreach (var group in biomes)
            {
                height += 30f; // Header
                if (!sectionCollapsed.TryGetValue(group.Key, out bool collapsed) || !collapsed)
                {
                    height += 4f; // Gap
                    height += group.Count() * 50f; // Rows
                    height += 10f; // Bottom gap
                }
            }
            
            // Add 15% buffer so all sections fit when expanded.
            height *= 1.15f;
            return height;
        }
        
    }
}
