// Private diagnostic only. No Harmony patches, generator or tile modifications.
using RealisticPlanetMH.Rp2Bridge;
using RealisticPlanetMH.Rp2Bridge.Configuration;
using RealisticPlanetMH.Rp2Port.Astronomy;
using RealisticPlanetMH.Rp2Port.Climate;
using RimWorld.Planet;
using Verse;
using Vector3 = System.Numerics.Vector3;

namespace RealisticPlanetMH.IngameScribeTest;

public sealed class ScribeProbe : WorldComponent
{
    private const string Prefix = "[RPMH-ScribeTest 0.1.0] ";
    private readonly World owner;
    private StagedClimateSavePayload? fixture;
    private int schema, saves;
    private bool loaded;

    public ScribeProbe(World world) : base(world) => owner = world;

    public override void FinalizeInit(bool fromLoad)
    {
        base.FinalizeInit(fromLoad);
        try
        {
            if (!fromLoad && !loaded && schema == 0)
            {
                fixture = CreateFixture();
                Verify(fixture);
                schema = 1;
                Log.Message(Prefix + "PASS NEW: synthetic fixture ready; save a disposable world.");
            }
            else if (fromLoad)
            {
                loaded = true;
                if (schema == 0 && fixture is null)
                {
                    Log.Warning(Prefix + "SKIP: no test fixture in this save. Start a new test world.");
                    return;
                }
                Require(schema == 1 && saves > 0 && fixture is not null, "saved fixture header");
                Verify(fixture!);
                Log.Message(Prefix + $"PASS LOAD: save #{saves}; 19 packs, 15 bake fields, 77 settings, detached decode and release gate verified.");
            }
        }
        catch (Exception ex) { Log.Error(Prefix + "FAIL INIT/LOAD: " + ex); }
    }

    public override void ExposeData()
    {
        base.ExposeData();
        if (Scribe.mode == LoadSaveMode.LoadingVars) { loaded = true; fixture = null; }
        if (Scribe.mode == LoadSaveMode.Saving && schema == 1)
        {
            try
            {
                Require(fixture is not null, "fixture before save");
                Verify(fixture!);
                saves = checked(saves + 1);
            }
            catch (Exception ex) { Log.Error(Prefix + "FAIL PRE-SAVE: " + ex); throw; }
        }
        Scribe_Values.Look(ref schema, "rpmhProbeSchema", 0);
        Scribe_Values.Look(ref saves, "rpmhProbeSaveCount", 0);
        Scribe_Deep.Look(ref fixture, "rpmhProbeFixture");
        if (Scribe.mode == LoadSaveMode.Saving && schema == 1)
            Log.Message(Prefix + $"PASS WRITE CALLBACK: save #{saves}; reload to verify actual XML roundtrip.");
    }

    private static StagedClimateSavePayload CreateFixture()
    {
        var climate = new ClimateConfiguration();
        var hydro = new HydrologyConfiguration();
        climate.manualPolarTemp.CurrentValue = -35.25f;
        climate.grpOceanReach.CurrentValue = 0.75f;
        climate.circHeatWarmHpaPerC.CurrentValue = 1.5f;
        climate.earthHeightmapPath.CurrentValue = "synthetic-only-never-read";
        hydro.referenceRainfallMm.CurrentValue = 1234f;
        hydro.LakeConversionEnabled.CurrentValue = true;
        var record = new StagedClimateBakeRecord();
        record.Capture(new ClimateBakeInputs(SeaLevel.EarthLike, AxialTilt.High, 7, .75f,
            (int)OverallRainfall.High, (int)OverallTemperature.Cold, 1.25f, 1234567, 480,
            "AP03.7 synthetic", EarthHeightmap: true), climate, hydro);
        var d = new ClimateData();
        d.InitializeArrays(2);
        d.SeasonalAmp![0] = 23.45f;
        d.Continentality![1] = .3f;
        d.SummerWind![0] = new Vector3(2f, -3f, 1f);
        d.ExactElevationMeters = [105.5f, -35.25f];
        d.TransportJune = [new Vector3(1, 2, 3), Vector3.Zero];
        d.TransportDecember = [Vector3.Zero, new Vector3(-1, 2, 3)];
        d.TransportEquinox = [Vector3.One, Vector3.Zero];
        d.JuneConvergence = [.25f, -.5f];
        d.DecemberConvergence = [.5f, -.25f];
        d.EquinoxConvergence = [0f, .75f];
        d.MarkArraysReady();
        var payload = new StagedClimateSavePayload();
        payload.Capture(d, record, -35.25f, 31f, 1234f);
        return payload;
    }

    private void Verify(StagedClimateSavePayload actual)
    {
        var expected = CreateFixture();
        Require(actual.climateFormat == expected.climateFormat && actual.poleMean == expected.poleMean &&
            actual.equatorMean == expected.equatorMean && actual.baseRain == expected.baseRain, "payload scalars");
        Require(actual.SavedFieldCount == 19 && expected.SavedFieldCount == 19, "19 packed fields");
        foreach (string label in ClimateGameplayPack.Labels)
        {
            var a = ClimatePackEnvelope.Read(actual.EncodedFields, label);
            var e = ClimatePackEnvelope.Read(expected.EncodedFields, label);
            Require(a is not null && e is not null && a.SequenceEqual(e), "pack " + label);
        }
        var ar = actual.bakeRecord ?? throw new InvalidDataException("Missing bake record");
        var er = expected.bakeRecord!;
        var fields = typeof(StagedClimateBakeRecord).GetFields();
        Require(fields.Length == 15, "15 bake fields");
        foreach (var field in fields.Where(f => f.Name != "climateSettings" && f.Name != "hydrologySettings"))
            Require(Equals(field.GetValue(ar), field.GetValue(er)), "bake " + field.Name);
        Require(ar.climateSettings is { ForceSaveAll: true } && ar.hydrologySettings is { ForceSaveAll: true }, "deep snapshots / ForceSaveAll");
        VerifyConfig(ar.climateSettings!, er.climateSettings!, 66);
        VerifyConfig(ar.hydrologySettings!, er.hydrologySettings!, 11);
        var decoded = actual.DecodeDetached(2);
        Require(!decoded.ArraysReady && decoded.TileCount == 2 &&
            MathF.Abs(decoded.SeasonalAmp![0] - 23.45f) < .01f &&
            decoded.ExactElevationMeters![1] == -35.25f, "detached decode");
        try { actual.DecodeDetached(3); throw new Exception("Wrong tile count accepted"); }
        catch (InvalidDataException) { }
        var bridge = owner.GetComponent<WorldClimateComponent>();
        Require(bridge is not null && bridge.BelongsTo(owner) && bridge.ClimateModeCode == WorldClimateComponent.VanillaMode &&
            !bridge.UnsupportedRp2Payload && !bridge.HasTransientClimateData, "separate vanilla bridge");
        try { Rp2ReleaseGate.RequireReleased(); throw new Exception("RP2 gate open"); }
        catch (InvalidOperationException) { }
    }

    private static void VerifyConfig(object actual, object expected, int count)
    {
        var fields = expected.GetType().GetFields().Where(f => typeof(IConfigValue).IsAssignableFrom(f.FieldType)).ToArray();
        Require(fields.Length == count, "config field count");
        foreach (var f in fields)
        {
            var value = f.FieldType.GetField("CurrentValue")!;
            Require(Equals(value.GetValue(f.GetValue(actual)), value.GetValue(f.GetValue(expected))), "config " + f.Name);
        }
    }

    private static void Require(bool condition, string label)
    {
        if (!condition) throw new InvalidDataException("Probe mismatch: " + label);
    }
}
