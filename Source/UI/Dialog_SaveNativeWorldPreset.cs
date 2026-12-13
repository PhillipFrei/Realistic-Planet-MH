// Direct RP2 save dialog layout (Kothliim), CC BY-NC-SA 4.0.
// Original: Source/UI/Dialogs/Dialog_SaveWorldGenPreset.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// MH: separate native-only store, no unsupported generator settings.
using System;
using UnityEngine;
using Verse;
using RimWorld;
using RealisticPlanetMH.Presets;

namespace RealisticPlanetMH.UI
{
    /// <summary>
    /// Modal dialog for saving world generation presets (CreateWorldParams + Advanced Climate).
    /// </summary>
    public class Dialog_SaveNativeWorldPreset : Window
    {
        private string presetName = "";
        private string description = "";
        private bool setAsDefault = false;
        private bool includeSeedAndName = false;
        private readonly WorldCreationPage page;

        public override Vector2 InitialSize => new Vector2(500f, 360f);

        public Dialog_SaveNativeWorldPreset(WorldCreationPage page)
        {
            this.page = page;
            this.forcePause = true;
            this.doCloseX = true;
            this.doCloseButton = false;
            this.closeOnClickedOutside = false;
            this.absorbInputAroundWindow = true;
            presetName = WorldPresetUI.UniqueName();
            description = "";
        }

        public override void DoWindowContents(Rect inRect)
        {
            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(0f, 0f, inRect.width, 35f), "MH.RP2.SaveWorldPreset".Translate());
            Text.Font = GameFont.Small;
            float y = 45f;

            Widgets.Label(new Rect(0f, y, 100f, 30f), "MH.RP2.PresetName".Translate());
            string previousName = presetName;
            presetName = Widgets.TextField(new Rect(110f, y, inRect.width - 110f, 30f), presetName);
            y += 35f;
            
            Widgets.Label(new Rect(0f, y, 100f, 30f), "MH.RP2.Description".Translate());
            description = Widgets.TextArea(new Rect(110f, y, inRect.width - 110f, 60f), description);
            y += 65f;

            Widgets.CheckboxLabeled(new Rect(0f, y, inRect.width, 28f), "MH.RP2.IncludeSeedAndName".Translate(), ref includeSeedAndName);
            y += 32f;

            Widgets.CheckboxLabeled(new Rect(0f, y, inRect.width, 28f), "MH.RP2.SetAsDefaultAutoLoad".Translate(), ref setAsDefault);
            y += 35f;

            GUI.color = Color.gray;
            Widgets.Label(new Rect(0f, y, inRect.width, 40f), "Saves the supported Vanilla settings only. RP2 climate, biome and terrain settings are not included.");
            GUI.color = Color.white;

            float buttonY = inRect.height - 35f;
            float buttonWidth = 120f;
            if (Widgets.ButtonText(new Rect(0f, buttonY, buttonWidth, 35f), "Cancel".Translate()))
                Close();

            bool canSave = !string.IsNullOrWhiteSpace(presetName);
            if (!canSave) GUI.color = Color.gray;
            if (Widgets.ButtonText(new Rect(inRect.width - buttonWidth, buttonY, buttonWidth, 35f), "Save".Translate()))
            {
                if (canSave) Save();
            }
            GUI.color = Color.white;

            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return && canSave)
            {
                Save();
                Event.current.Use();
            }
        }

        private void Save()
        {
            WorldPresetUI.Guard(() => WorldPresetUI.SaveNew(page, presetName, description, includeSeedAndName, setAsDefault, () => Close()));
        }
    }
}
