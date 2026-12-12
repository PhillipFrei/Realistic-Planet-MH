namespace RealisticPlanetMH.Rp2Bridge;

/// <summary>
/// Only a staging project: never packaged or auto-loaded with MH 0.1.0.
/// This flag must remain false until all climate, save, and runtime tests pass.
/// </summary>
public static class Rp2ReleaseGate
{
    public const bool BackendAvailable = false;

    public static void RequireReleased()
    {
        if (!BackendAvailable)
            throw new InvalidOperationException(
                "RP2 backend is not released: ClimatePack, Scribe and world-generation validation are incomplete.");
    }
}
