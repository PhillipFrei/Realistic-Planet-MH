using Verse;

namespace RealisticPlanetMH.VanillaPlus;

// AP02 deliberately has no patches or component registrations. AP03 adds only
// reviewed geometry hooks; AP04 ports the UI/profile code across this boundary.
public sealed class VanillaPlusMod : Mod
{
    public VanillaPlusMod(ModContentPack content) : base(content)
    {
        Log.Message("[Realistic Planet MH AP02] Vanilla isolation kernel; no MH world-generation patches or RP2 definitions loaded by this package. Geometry and profiles are not implemented in this stage.");
    }
}
