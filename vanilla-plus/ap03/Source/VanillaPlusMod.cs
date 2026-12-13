using Verse;
namespace RealisticPlanetMH.VanillaPlus;
public sealed class VanillaPlusMod : Mod
{
    public VanillaPlusMod(ModContentPack content) : base(content) => GeometryHooks.Install();
}
