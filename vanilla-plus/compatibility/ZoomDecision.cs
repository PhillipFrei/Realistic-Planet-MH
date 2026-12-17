namespace RealisticPlanetMH.VanillaPlus;
internal static class ZoomDecision
{
    internal static bool Valid(float w,float h) => float.IsFinite(w) && float.IsFinite(h) && w>0 && h>0;
    internal static bool Changed(float oldW,float oldH,float w,float h) =>
        Valid(oldW,oldH) && Valid(w,h) && (oldW!=w || oldH!=h);
    internal static bool Fill(bool changed,int tasks,int layers) => changed && tasks==0 && layers==0;
}
