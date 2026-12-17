// Experimental MH compatibility path. No dependency on SOS2 at compile time.
// Only the exact privately inspected game/SOS2 builds can enable the opt-in frame fence.
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RealisticPlanetMH.VanillaPlus;

public sealed class CompatibilitySettings : ModSettings
{
    public bool PausedOrbitFence;
    public override void ExposeData() { Scribe_Values.Look(ref PausedOrbitFence, "pausedOrbitFence", false); }
}
internal static class PausedOrbitRendering
{
    private const string Owner = "mh.realisticplanetmh.compat.paused-orbit";
    private static readonly Guid GameBuild = new("0632d356-6b86-4384-b0f8-149388f92765");
    private static readonly Guid SosBuild = new("0d7db04e-2111-443c-90bb-4db5cf41a231");
    private static FieldInfo? tasksField, layersField, layerMapField, layerSectionField, sectionLayersField, sectionDirtyField;
    private static Func<Map, bool>? isSpace;
    private static MethodInfo? sosPrefix, sosPostfix, viewRectGetter;
    private static bool installed, unavailable, reported, disabledAfterError;
    private static FieldInfo? widthField,heightField,sectionsField,driverField;
    private static Action<SectionLayer>? enqueue;
    private static System.WeakReference<Map>? lastMap;
    private static float lastWidth,lastHeight;
    private static readonly HashSet<string> diagnostics=new();
    private static void Once(string key,string message)
    {
        if(diagnostics.Add(key)) Log.Message("[MH AP01] "+message);
    }
    private static void Skip(string reason)
    {
        unavailable=true;
        Once("skip","Unavailable: "+reason);
    }
    internal static CompatibilitySettings? Settings;
    internal static string Status => disabledAfterError ? "Disabled after an error for this session" : installed ? "Available (verified assembly builds)" : unavailable ? "Unavailable for this mod/game combination" : "Not initialized";
    internal static void Install()
    {
        if (installed || unavailable) return;
        if (ModsConfig.OdysseyActive) { Skip("Odyssey active"); return; }
        if (!ModsConfig.IsActive("kentington.saveourship2")) { Skip("SOS2 inactive"); return; }
        try
        {
            if (typeof(MapDrawer).Module.ModuleVersionId != GameBuild) { Skip("game build mismatch"); return; }
            var sos = AppDomain.CurrentDomain.GetAssemblies().SingleOrDefault(a => a.GetName().Name == "ShipsHaveInsides");
            if (sos == null || sos.ManifestModule.ModuleVersionId != SosBuild) { Skip("SOS2 missing or build mismatch"); return; }
            var helper = sos.GetType("SaveOurShip2.MeshRecalculateHelper", true)!;
            var manager = sos.GetType("SaveOurShip2.SectionThreadManager", true)!;
            widthField=manager.GetField("CellsWide");
            heightField=manager.GetField("CellsHigh");
            sectionsField=manager.GetField("MapSections");
            driverField=manager.GetField("Driver");
            enqueue=helper.GetMethod("RecalculatePlanetLayer",new[]{typeof(SectionLayer)})?.CreateDelegate<Action<SectionLayer>>();
            if(widthField?.FieldType!=typeof(float) || heightField?.FieldType!=typeof(float) ||
               sectionsField?.FieldType!=typeof(Dictionary<Map,Dictionary<Section,SectionLayer>>) ||
               driverField?.FieldType!=typeof(CameraDriver) || enqueue==null)
                throw new MissingMemberException("SOS2 zoom contract changed");
            tasksField = helper.GetField("Tasks", BindingFlags.Public | BindingFlags.Static);
            layersField = helper.GetField("LayersToDraw", BindingFlags.Public | BindingFlags.Static);
            layerMapField = AccessTools.Field(typeof(MapDrawLayer), "map");
            layerSectionField = AccessTools.Field(typeof(SectionLayer), "section");
            sectionLayersField = AccessTools.Field(typeof(Section), "layers");
            sectionDirtyField = AccessTools.Field(typeof(Section), "anyLayerDirty");
            viewRectGetter = AccessTools.PropertyGetter(typeof(MapDrawer), "ViewRect");
            var method = sos.GetType("SaveOurShip2.AccessExtensions", true)!.GetMethod("IsSpace", BindingFlags.Public | BindingFlags.Static, null, new[]{typeof(Map)}, null);
            sosPrefix = manager.GetMethod("Prefix", BindingFlags.Public | BindingFlags.Static, null, Type.EmptyTypes, null);
            sosPostfix = manager.GetMethod("Postfix", BindingFlags.Public | BindingFlags.Static, null, Type.EmptyTypes, null);
            var draw = AccessTools.Method(typeof(MapDrawer), "DrawMapMesh", Type.EmptyTypes);
            if (tasksField?.FieldType != typeof(List<Task>) || layersField?.FieldType != typeof(List<SectionLayer>) ||
                layerMapField?.FieldType != typeof(Map) || layerSectionField?.FieldType != typeof(Section) ||
                sectionLayersField == null || sectionDirtyField?.FieldType != typeof(bool) || viewRectGetter?.ReturnType != typeof(CellRect) || method?.ReturnType != typeof(bool) || sosPrefix == null || sosPostfix == null || draw == null)
                throw new MissingMemberException("SOS2 frame contract changed");
            isSpace = method.CreateDelegate<Func<Map,bool>>();
            var h = new Harmony(Owner);
            h.Patch(draw, prefix: new HarmonyMethod(typeof(PausedOrbitRendering), nameof(BeforeDraw)) { priority = Priority.Last },
                postfix: new HarmonyMethod(typeof(PausedOrbitRendering), nameof(AfterDraw)) { priority = Priority.First });
            installed = true;
            Log.Message($"[MH AP01] Zoom 0.2.7 registered, enabled={Settings?.PausedOrbitFence}, CameraPlus={ModsConfig.IsActive("brrainz.cameraplus")}");
        }
        catch (Exception ex) { unavailable = true; new Harmony(Owner).UnpatchAll(Owner); Log.Warning("[MH AP01] Optional compatibility unavailable: " + ex.Message); }
    }
    private sealed record Frame(List<Task> Tasks, List<SectionLayer> Layers, Task[] TaskSnapshot, SectionLayer[] LayerSnapshot);
    private static void BeforeDraw(MapDrawer __instance, Map ___map, bool __runOriginal, out Frame? __state)
    {
        __state = null;
        if (Settings?.PausedOrbitFence != true || disabledAfterError || !__runOriginal || Find.TickManager?.Paused != true ||
            !ReferenceEquals(Find.CurrentMap, ___map) || !WorldRendererUtility.DrawingMap || WorldRendererUtility.WorldSelected) { lastMap=null; return; }
        try
        {
            if (isSpace?.Invoke(___map) != true) { lastMap=null; return; }
            Once("orbit","Paused orbit draw observed.");
            var patch = Harmony.GetPatchInfo(AccessTools.Method(typeof(Game), "UpdatePlay", Type.EmptyTypes));
            if (patch == null || !patch.Prefixes.Any(p => p.PatchMethod == sosPrefix) || !patch.Postfixes.Any(p => p.PatchMethod == sosPostfix)) { Once("hooks","SOS2 UpdatePlay hooks missing."); return; }
            if (tasksField?.GetValue(null) is not List<Task> tasks || layersField?.GetValue(null) is not List<SectionLayer> layers) return;
            if (widthField?.GetValue(null) is not float width || heightField?.GetValue(null) is not float height ||
                !ZoomDecision.Valid(width,height) || !ReferenceEquals(driverField?.GetValue(null),Find.CameraDriver))
            { lastMap=null; Once("driver","Invalid SOS2 viewport or camera driver."); return; }
            bool changed=lastMap!=null && lastMap.TryGetTarget(out var prior) && ReferenceEquals(prior,___map)
                && ZoomDecision.Changed(lastWidth,lastHeight,width,height);
            if(lastMap==null || !lastMap.TryGetTarget(out var seen) || !ReferenceEquals(seen,___map)) lastMap=new(___map);
            lastWidth=width; lastHeight=height;
            if (ZoomDecision.Fill(changed,tasks.Count,layers.Count))
            {
                if (sectionsField?.GetValue(null) is not Dictionary<Map,Dictionary<Section,SectionLayer>> maps ||
                    !maps.TryGetValue(___map,out var sections)) { Once("missing","No registered SOS2 sections."); return; }
                var visible=Find.CameraDriver.CurrentViewRect;
                var batch=sections.Where(pair=>visible.Overlaps(pair.Key.CellRect)).Select(pair=>pair.Value).ToArray();
                if (batch.Length==0 || batch.Any(l=>l==null || !l.Visible || !ReferenceEquals(layerMapField?.GetValue(l),___map)))
                { Once("empty","No complete visible SOS2 batch."); return; }
                foreach(var layer in batch) enqueue!(layer);
                Once("fill",$"Zoom-only refresh queued: {batch.Length} layers at {width:F2} x {height:F2}.");
            }
            else if (changed) Once("native",$"Zoom with existing SOS2 batch: {tasks.Count} tasks, {layers.Count} layers.");
            if(tasks.Count!=layers.Count) { Once("counts","Inconsistent SOS2 batch, native fallback."); return; }
            if(tasks.Count==0) return;
            var ts = tasks.ToArray(); var ls = layers.ToArray();
            if (viewRectGetter?.Invoke(__instance, null) is not CellRect view) return;
            if (ls.Any(l => l == null || !ReferenceEquals(layerMapField?.GetValue(l), ___map) || !l.Visible ||
                layerSectionField?.GetValue(l) is not Section section || !view.Overlaps(section.Bounds) ||
                sectionDirtyField?.GetValue(section) is not false ||
                sectionLayersField?.GetValue(section) is not System.Collections.IList layerList || !layerList.Contains(l))) { Once("dirty","Layer outside clean visible set, native fallback."); return; }
            // Do not suppress foreign task failures. SOS2's original postfix remains responsible.
            if (!Task.WaitAll(ts, 50) || ts.Any(t => !t.IsCompletedSuccessfully)) { Once("timeout","Wait timed out, native fallback."); return; }
            __state = new(tasks, layers, ts, ls);
        }
        catch (Exception ex) { Fail(ex); }
    }
    private static void AfterDraw(bool __runOriginal, Frame? __state)
    {
        if (!__runOriginal || __state == null) return;
        try
        {
            // Native drawing ran with completed UVs. Consume only the unchanged transient batch,
            // so SOS2's later redundant draw cannot submit that exact batch again.
            if (!ReferenceEquals(tasksField?.GetValue(null), __state.Tasks) || !ReferenceEquals(layersField?.GetValue(null), __state.Layers) ||
                !__state.Tasks.SequenceEqual(__state.TaskSnapshot) || !__state.Layers.SequenceEqual(__state.LayerSnapshot)) return;
            __state.Tasks.Clear(); __state.Layers.Clear();
            if (!reported) { reported = true; Log.Message("[MH AP01] Optional paused-orbit frame fence applied."); }
        }
        catch (Exception ex) { Fail(ex); }
    }
    private static void Fail(Exception ex)
    {
        if (disabledAfterError) return;
        disabledAfterError = true;
        Log.Warning("[MH AP01] Optional frame fence disabled for this session: " + ex.Message);
    }
}
