namespace RealisticPlanetMH.ClimateModes;

/// <summary>
/// Herkunft der Klima-/Biomberechnung einer NEU generierten Welt.
/// Der Wert muss später pro Welt serialisiert werden; keine nachträgliche Migration
/// bestehender Welten durch bloße Änderung der Mod-Einstellungen.
/// </summary>
public enum WorldClimateMode : byte
{
    Vanilla = 0,
    RealisticPlanets2 = 1
}

/// <summary>
/// AP02-Vertrag, KEIN Generator. RP2 ist ausdrücklich gesperrt,
/// bis Portierung, Laufzeittests und Savegame-Migration bestanden sind.
/// Verhindert, dass eine vorbereitete Einstellung als aktives Feature erscheint.
/// </summary>
public static class ClimateModeContract
{
    public const WorldClimateMode DefaultMode = WorldClimateMode.Vanilla;
    public const bool Rp2BackendReleased = false;

    public static bool IsAvailable(WorldClimateMode mode) =>
        mode == WorldClimateMode.Vanilla ||
        (mode == WorldClimateMode.RealisticPlanets2 && Rp2BackendReleased);

    public static bool MayRunRp2TerrainOverride(WorldClimateMode mode) =>
        mode == WorldClimateMode.RealisticPlanets2 && Rp2BackendReleased;

    public static bool MayShowRp2ClimateControls(WorldClimateMode mode) =>
        mode == WorldClimateMode.RealisticPlanets2 && Rp2BackendReleased;
}
