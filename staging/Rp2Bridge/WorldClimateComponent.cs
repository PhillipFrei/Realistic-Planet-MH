using RimWorld.Planet;
using Verse;
using RealisticPlanetMH.Rp2Port.Climate;

namespace RealisticPlanetMH.Rp2Bridge;

/// <summary>
/// Staging-only WorldComponent for climate *metadata*, NOT a ClimatePack serializer.
/// This class is not included in the currently shipped MH mod. Never treat a
/// version/mode marker as evidence that RP2 arrays were saved or restored.
/// </summary>
public sealed class WorldClimateComponent : WorldComponent
{
    public const int CurrentSchema = 1;
    public const int VanillaMode = 0;
    public const int Rp2Mode = 1;

    private int schemaVersion = CurrentSchema;
    private int climateMode = VanillaMode;
    private bool climatePayloadPresent;
    private readonly World owner;
    private ClimateData? detachedRuntimeData;
    private bool loadedFromSave;
    private StagedClimateSavePayload? stagedLoadedPayload;

    public int SchemaVersion => schemaVersion;
    public int ClimateModeCode => climateMode;
    public bool UnsupportedRp2Payload =>
        climateMode != VanillaMode || climatePayloadPresent || schemaVersion > CurrentSchema || schemaVersion < 0;
    public bool HasTransientClimateData => detachedRuntimeData is not null;
    // Read-only diagnostic of an unreleased staged v2 header, never a playable world.
    public int StagedLoadedPackFields => stagedLoadedPayload?.SavedFieldCount ?? 0;
    public bool BelongsTo(World world) => ReferenceEquals(owner, world);

    public WorldClimateComponent(World world) : base(world)
    {
        owner = world ?? throw new ArgumentNullException(nameof(world));
    }

    /// <summary>
    /// Detached, nonpersistent RP2 work arrays: never derived from saved headers.
    /// Available for staging bridge tests only; no released MH code calls this.
    /// </summary>
    public ClimateData GetOrCreateDetachedClimateData()
    {
        if (UnsupportedRp2Payload)
            throw new InvalidOperationException("Unsupported or incomplete RP2 save cannot supply working climate data.");
        return detachedRuntimeData ??= new ClimateData();
    }

    /// <summary>
    /// Stage only a Vanilla metadata header. RP2 generation/save is blocked.
    /// The caller must not change the mode of a previously loaded world.
    /// </summary>
    public void SetModeForNewWorld(int requestedMode)
    {
        if (requestedMode != VanillaMode)
        {
            Rp2ReleaseGate.RequireReleased();
            throw new InvalidOperationException("RP2 mode requires a completed climate serializer.");
        }

        if (loadedFromSave || UnsupportedRp2Payload)
            throw new InvalidOperationException("A loaded world cannot have its climate mode rewritten.");

        schemaVersion = CurrentSchema;
        climateMode = VanillaMode;
    }

    public override void ExposeData()
    {
        // Fail closed on saving any RP2 or unknown future payload. We have no
        // ClimatePack/Scribe data format yet, so allowing a save would silently
        // destroy the climate arrays when reloading.
        if (Scribe.mode == LoadSaveMode.Saving)
        {
            if (UnsupportedRp2Payload)
                throw new InvalidOperationException(
                    "Cannot save RP2 climate metadata without a working ClimatePack serializer.");
            schemaVersion = CurrentSchema;
        }

        base.ExposeData();
        if (Scribe.mode == LoadSaveMode.LoadingVars) loadedFromSave = true;
        Scribe_Values.Look(ref schemaVersion, "mhClimateSchema", 0);
        Scribe_Values.Look(ref climateMode, "mhClimateMode", VanillaMode);
        Scribe_Values.Look(ref climatePayloadPresent, "mhClimatePayloadPresent", false);
        if (Scribe.mode == LoadSaveMode.LoadingVars)
        {
            stagedLoadedPayload = null;
            if (climateMode == Rp2Mode && climatePayloadPresent)
            {
                // The exact original RP2 v2 field labels are read here. We keep
                // this header quarantined: RP2 world loading/resaving remains off.
                var pending = new StagedClimateSavePayload();
                pending.ExposeData();
                stagedLoadedPayload = pending;
            }
        }
        else if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            // Complete the original Scribe lifecycle for the nested
            // ClimateConfiguration/HydrologyConfiguration ForceSaveAll snapshots.
            // This does NOT make an RP2 save playable or allow resaving.
            stagedLoadedPayload?.ExposeData();
        }
    }

    public override void FinalizeInit(bool fromLoad)
    {
        base.FinalizeInit(fromLoad);
        if (!fromLoad) return;
        loadedFromSave = true;
        // Never mistake temporary arrays from an earlier world/load for restored climate.
        detachedRuntimeData = null;

        if (UnsupportedRp2Payload)
            Log.Error(
                "[Realistic Planet MH] Loaded climate metadata requires an RP2 serializer or a newer schema. " +
                "This staged bridge cannot restore climate arrays. Do not generate or save an RP2 world.");
    }
}
