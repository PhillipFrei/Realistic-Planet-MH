// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/WorldGen/Climate/ClimateData.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: extract world-independent field/array container, replace Unity Vector3 with
// System.Numerics.Vector3 and RimWorld Hilliness[] with int[] (adapter pending).
// No WorldComponent, Scribe, ClimatePack, ClimateBakeRecord, or Find.World accesses;
// only the original allocation defaults, diagnostic copy and weighted wind semantics
// are retained, with additional reset / validation to prevent stale world data.
#nullable disable
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;

namespace RealisticPlanetMH.Rp2Port.Climate;

/// <summary>Original RP2 four-type drainage classification, values preserved.</summary>
public enum DrainageType : byte
{
    ExorheicOcean = 0,
    EndorheicLake = 1,
    FilledSpilling = 2,
    FilledTerminal = 3
}

/// <summary>
/// Isolated **runtime arrays**, not a RimWorld WorldComponent or a save-file format.
/// Must be connected to the genuine WorldComponent, ClimatePack and BakeRecord in a
/// later 1.7 adapter; exposing this object does not serialize world climate.
/// </summary>
public sealed class ClimateData
{
    public int TileCount { get; private set; }
    public bool Tier2HydrologyEnabled { get; private set; }
    public bool ArraysReady { get; private set; }

    // ========== BASIC GEOGRAPHY ==========
            public float[] Latitude;
            public float[] Longitude;
            public float[] LatitudeSigned;
            public float[] ElevationKm;
            /// <summary>Atmospheric column depth fraction p_s / p_0 = exp(-max(ElevationKm, 0) / 8 km).</summary>
            public float[] ColumnDepth;
    
            /// <summary>
            /// Exact meters after lake conversion and bathymetry normalization, before whole-meter tile rounding.
            /// Used by fill-and-spill and load-time diagnostic rebuilds so drainage trees are identical after reload.
            /// </summary>
            public float[] ExactElevationMeters;
            public Vector3[] TileCenters;
    
            // ========== OCEAN & WATER BODY DATA ==========
            public bool[] OceanMask;
            public bool[] TrueOceanMask;
            public int[] WaterBodyID;
            public int[] NearestOceanTile;
            public float[] OceanDistKm;
            public float[] InlandBodyStrength;
            public float[] InlandWaterDistKm;
            public float[] InlandWaterInfluence;
    
            // ========== SCALAR BASELINES ==========
            public float PoleMean;
            public float EquatorMean;
            public float BaseRain;
            public bool EarthGeography;
    
            // ========== TEMPERATURE FIELDS ==========
            public float[] LatitudinalSeaLevelTemp;
            public float[] SST;
            public float[] CurrentsAnomalySST;
            public float[] CoastalModerationStrength;
            public float[] AnnualMeanTemp;
    
            // ========== CONTINENTALITY & SEASONALITY ==========
            public float[] Continentality;
            public float[] SeasonalAmp;
            public float[] MaxSummerTemp;
            public float[] MinWinterTemp;
    
            // ========== WIND, CIRCULATION & MARITIME ==========
            public Vector3[] WindDirection;
            public Vector3[] SummerWind;
            public Vector3[] WinterWind;
            public Vector3[] EquinoxWind;
    
            public float[] JuneConvergence;
            public float[] DecemberConvergence;
            public float[] EquinoxConvergence;
    
            public Vector3[] TransportJune;
            public Vector3[] TransportDecember;
            public Vector3[] TransportEquinox;
    
            // Coarse-mesh runtime fields populated by CirculationLayer for UpperMoistureLayer and MoistureBudgetLayer.
            public int[] TileCell;
            public int[] CellCoverTile;
            public float[] CellAnnual;
            public float[] CellAmp;
            public float[] CellTransportJuneEast;
            public float[] CellTransportJuneNorth;
            public float[] CellTransportDecEast;
            public float[] CellTransportDecNorth;
            public float[] CellTransportEqEast;
            public float[] CellTransportEqNorth;
    
            public float[] MaritimeJune;
            public float[] MaritimeDecember;
            public float[] MaritimeEquinox;
            public float[] MaritimeAnnual;
            public float[] UpwindSST;
            public float[] ContinentalAir;
    
            public float[] WindSpeed;
            public float[] ConvergenceIndex;
            public int[] UpwindNeighbor;
            public float[] UpwindReliefIndex;
            public float[] LeewardShadowIndex;
    
            // ========== MOISTURE & RAINFALL ==========
            public float[] MonsoonBoost;
            public float[] MonsoonMoistureSource;
            public float[] MonsoonLiftIndex;
            public float[] TemperatureCapacity;
    
            public float[] AdvectedIncomingMoistureMm;
            public float[] AdvectedRemainingMoistureMm;
            public float[] AdvectedCondensationMm;
            public float[] AdvectedDryingRatio;
    
            public float[] MoistureDeletedMm;
            public float[] SummerCondensationMm;
            public float[] WinterCondensationMm;
            public float[] EquinoxCondensationMm;
            public float[] DriestSeasonRainMm;
            public float[] WettestSeasonRainMm;
            public float[] SummerIncomingMm;
            public float[] WinterIncomingMm;
            public float[] SummerDeletedMm;
            public float[] WinterDeletedMm;
    
            // ========== WS30 / WS31 MOISTURE BUDGET DIAGNOSTICS ==========
            public float[] PrecipitableWaterMm;
            public float[] UpperColumnWaterMm;
            public float[] OceanEvaporationMm;
            public float[] LandEvaporationMm;
            public float[] RainHumidMm;
            public float[] RainRisingMm;
            public float[] RainUpperMm;
            // Season columns are that season's contribution to the annual total. Weights 0.25, 0.25, 0.50 are already applied.
            public float[] RainHumidJuneMm;
            public float[] RainHumidDecemberMm;
            public float[] RainHumidEquinoxMm;
            public float[] RainRisingJuneMm;
            public float[] RainRisingDecemberMm;
            public float[] RainRisingEquinoxMm;
            public float[] RainUpperJuneMm;
            public float[] RainUpperDecemberMm;
            public float[] RainUpperEquinoxMm;
            public float[] OceanEvapJuneMm;
            public float[] OceanEvapDecemberMm;
            public float[] OceanEvapEquinoxMm;
            // Moisture-carrier divergence (s^-1) after the rising-air cap. Positive is sinking.
            public float[] CarrierDivergenceJune;
            public float[] CarrierDivergenceDecember;
            public float[] CarrierDivergenceEquinox;
            public float[] DistanceAlongWindKm;
            public float[] OceanWaterShare;
    
            public float[] AnnualRainfall;
            public float[] PotentialEvapotranspiration;
            public float[] DailyRangeC;
            public float[] AridityIndex;
    
            // ========== TERRAIN METRICS & RIDGES ==========
            public float[] Prominence;
            public float[] Relief;
            public float[] Ruggedness;
            public float[] Steepness;
            public int[] HillinessClassification;
    
            public int[] ElevationBand;
            public float[] BandThresholds;
            public float[] SmoothedElevation;
            public bool[] IsMajorPeak;
            public byte[] RidgeTier;
            public bool[] IsRidgeTile;
            public Vector3[] RidgeNormal;
            public int[] RidgeNeighborSystemID;
    
            // ========== HYDROLOGY – TIER 1 TOPOLOGY ==========
            public int[] FlowDirectionTopology;
            public float[] FlowAccumulationTopology;
            public float[] FlowRain;
            public bool[] EndorheicMask;
            public int[] InitialBasinID;
            public int[] MergedBasinIDTopology;
            public int[] RiverSystemIDTopology;
            public int[] SpillDirectionTopology;
            public int[] MergedLakeIDTopology;
            public DrainageType[] DrainageTypeClassification;
    
            // ========== HYDROLOGY – TIER 2 CLIMATE RUN ==========
            public int[] FlowDirectionHydrology;
            public float[] FlowAccumulationHydrology;
            public int[] MergedBasinIDHydrology;
            public int[] SpillDirectionHydrology;
            public int[] MergedLakeIDHydrology;
            public int[] RiverSystemIDHydrology;
            public bool[] EndorheicMaskHydrology;
            public float[] RiverPresence;
            public byte[] RiverMagnitude;
            public byte[] WaterBodyType;
    
            public float[] Swampiness;
    
            

    /// <summary>
    /// Original RP2 array layout/defaults. Unlike upstream, this implementation
    /// clears all former arrays before rebuilding so Tier-2 and diagnostics cannot
    /// leak from a prior world. Lazy overlay arrays remain null.
    /// </summary>
    public void InitializeArrays(int tileCount, bool includeTier2 = false)
        {
            if (tileCount <= 0) throw new ArgumentOutOfRangeException(nameof(tileCount), "Climate data requires at least one tile.");
            // Deliberate safety change: RP2's original init left lazy and former Tier-2 arrays alive.
            ClearAllArrays();
            TileCount = tileCount;
            Tier2HydrologyEnabled = includeTier2;
            Latitude = new float[tileCount];
            Longitude = new float[tileCount];
            LatitudeSigned = new float[tileCount];
            ElevationKm = new float[tileCount];
            ColumnDepth = new float[tileCount];
            TileCenters = new Vector3[tileCount];

            OceanMask = new bool[tileCount];
            TrueOceanMask = new bool[tileCount];
            WaterBodyID = new int[tileCount];
            NearestOceanTile = new int[tileCount];
            OceanDistKm = new float[tileCount];
            InlandBodyStrength = new float[tileCount];
            InlandWaterDistKm = new float[tileCount];
            InlandWaterInfluence = new float[tileCount];

            for (int i = 0; i < tileCount; i++)
                WaterBodyID[i] = -1;

            LatitudinalSeaLevelTemp = new float[tileCount];
            SST = new float[tileCount];
            CurrentsAnomalySST = new float[tileCount];
            CoastalModerationStrength = new float[tileCount];
            AnnualMeanTemp = new float[tileCount];

            Continentality = new float[tileCount];
            SeasonalAmp = new float[tileCount];

            WindDirection = new Vector3[tileCount];
            SummerWind = new Vector3[tileCount];
            WinterWind = new Vector3[tileCount];
            EquinoxWind = new Vector3[tileCount];
            WindSpeed = new float[tileCount];
            ConvergenceIndex = new float[tileCount];
            UpwindNeighbor = new int[tileCount];
            UpwindReliefIndex = new float[tileCount];
            LeewardShadowIndex = new float[tileCount];

            MonsoonBoost = new float[tileCount];
            MonsoonMoistureSource = new float[tileCount];
            MonsoonLiftIndex = new float[tileCount];

            TemperatureCapacity = new float[tileCount];

            AdvectedIncomingMoistureMm = new float[tileCount];
            AdvectedRemainingMoistureMm = new float[tileCount];
            AdvectedCondensationMm = new float[tileCount];
            AdvectedDryingRatio = new float[tileCount];
            MoistureDeletedMm = new float[tileCount];
            SummerCondensationMm = new float[tileCount];
            WinterCondensationMm = new float[tileCount];
            EquinoxCondensationMm = new float[tileCount];
            DriestSeasonRainMm = new float[tileCount];
            WettestSeasonRainMm = new float[tileCount];
            SummerIncomingMm = new float[tileCount];
            WinterIncomingMm = new float[tileCount];
            SummerDeletedMm = new float[tileCount];
            WinterDeletedMm = new float[tileCount];

            AnnualRainfall = new float[tileCount];
            PotentialEvapotranspiration = new float[tileCount];
            DailyRangeC = new float[tileCount];
            AridityIndex = new float[tileCount];

            MaxSummerTemp = new float[tileCount];
            MinWinterTemp = new float[tileCount];

            Prominence = new float[tileCount];
            Relief = new float[tileCount];
            Ruggedness = new float[tileCount];
            Steepness = new float[tileCount];
            HillinessClassification = new int[tileCount];

            ElevationBand = new int[tileCount];
            BandThresholds = new float[6];
            SmoothedElevation = new float[tileCount];
            IsMajorPeak = new bool[tileCount];
            RidgeTier = new byte[tileCount];
            IsRidgeTile = new bool[tileCount];

            RidgeNormal = new Vector3[tileCount];
            RidgeNeighborSystemID = new int[tileCount];

            for (int i = 0; i < tileCount; i++)
            {
                RidgeNormal[i] = Vector3.Zero;
                RidgeNeighborSystemID[i] = -1;
                UpwindNeighbor[i] = -1;
            }

            FlowDirectionTopology = new int[tileCount];
            FlowAccumulationTopology = new float[tileCount];
            FlowRain = new float[tileCount];
            EndorheicMask = new bool[tileCount];
            InitialBasinID = new int[tileCount];
            MergedBasinIDTopology = new int[tileCount];
            RiverSystemIDTopology = new int[tileCount];
            SpillDirectionTopology = new int[tileCount];
            MergedLakeIDTopology = new int[tileCount];
            DrainageTypeClassification = new DrainageType[tileCount];

            if (includeTier2)
            {
                FlowDirectionHydrology = new int[tileCount];
                FlowAccumulationHydrology = new float[tileCount];
                MergedBasinIDHydrology = new int[tileCount];
                SpillDirectionHydrology = new int[tileCount];
                MergedLakeIDHydrology = new int[tileCount];
                RiverSystemIDHydrology = new int[tileCount];
                EndorheicMaskHydrology = new bool[tileCount];
                RiverPresence = new float[tileCount];
                RiverMagnitude = new byte[tileCount];
                WaterBodyType = new byte[tileCount];
            }

            for (int i = 0; i < tileCount; i++)
            {
                FlowDirectionTopology[i] = -1;
                FlowAccumulationTopology[i] = 1.0f;
                EndorheicMask[i] = false;
                InitialBasinID[i] = -1;
                MergedBasinIDTopology[i] = -1;
                RiverSystemIDTopology[i] = -1;
                SpillDirectionTopology[i] = -1;
                MergedLakeIDTopology[i] = -1;
                DrainageTypeClassification[i] = DrainageType.ExorheicOcean;
                if (!includeTier2)
                    continue;
                FlowDirectionHydrology[i] = -1;
                FlowAccumulationHydrology[i] = 0f;
                MergedBasinIDHydrology[i] = -1;
                SpillDirectionHydrology[i] = -1;
                MergedLakeIDHydrology[i] = -1;
                RiverSystemIDHydrology[i] = -1;
                EndorheicMaskHydrology[i] = false;
                RiverPresence[i] = 0f;
                RiverMagnitude[i] = 0;
                WaterBodyType[i] = 0;
            }

            Swampiness = new float[tileCount];
        }

    public void ClearAllArrays()
    {
        foreach (FieldInfo field in GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
            if (field.FieldType.IsArray)
                field.SetValue(this, null);
        TileCount = 0;
        Tier2HydrologyEnabled = false;
        ArraysReady = false;
    }

    /// <summary>Checks lengths of every non-null tile array; coarse-mesh cell arrays differ by design.</summary>
    public IReadOnlyList<string> ValidateArrayLengths()
    {
        var errors = new List<string>();
        if (TileCount <= 0)
        {
            errors.Add("TileCount");
            return errors;
        }
        foreach (FieldInfo field in GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
        {
            if (!field.FieldType.IsArray || field.Name.StartsWith("Cell", StringComparison.Ordinal))
                continue; // CellCoverTile, CellAnnual, CellTransport*: coarse mesh, not tile-count arrays.
            if (field.GetValue(this) is not Array values) continue; // null = lazily computed or optional.
            int expected = field.Name == nameof(BandThresholds) ? 6 : TileCount;
            if (values.Length != expected)
                errors.Add($"{field.Name}: {values.Length} != {expected}");
        }
        return errors;
    }

    /// <summary>A portable readiness indicator, not a save/load or gameplay-world validation.</summary>
    public void MarkArraysReady()
    {
        if (Latitude is null || Longitude is null || ElevationKm is null
            || AnnualMeanTemp is null || AnnualRainfall is null || OceanMask is null)
            throw new InvalidOperationException("Required climate arrays are missing.");
        var errors = ValidateArrayLengths();
        if (errors.Count != 0)
            throw new InvalidOperationException("Climate array length mismatch: " + string.Join("; ", errors));
        ArraysReady = true;
    }

    /// <summary>
    /// Retains the *shallow-reference* semantics of RP2.CopyDiagnosticsFrom;
    /// each copied field refers to source's array, not a deep clone.
    /// Requires matching world grid size to avoid cross-world array corruption.
    /// </summary>
    public void CopyDiagnosticsFrom(ClimateData source)
        {
            if (source == null)
                return;
            if (TileCount <= 0 || source.TileCount != TileCount)
                throw new ArgumentException("Diagnostic arrays must come from an equally sized initialized world.", nameof(source));
            WindDirection = source.WindDirection;
            SummerWind = source.SummerWind;
            WinterWind = source.WinterWind;
            EquinoxWind = source.EquinoxWind;
            JuneConvergence = source.JuneConvergence;
            DecemberConvergence = source.DecemberConvergence;
            EquinoxConvergence = source.EquinoxConvergence;
            TransportJune = source.TransportJune;
            TransportDecember = source.TransportDecember;
            TransportEquinox = source.TransportEquinox;
            TileCell = source.TileCell;
            CellCoverTile = source.CellCoverTile;
            CellAnnual = source.CellAnnual;
            CellAmp = source.CellAmp;
            CellTransportJuneEast = source.CellTransportJuneEast;
            CellTransportJuneNorth = source.CellTransportJuneNorth;
            CellTransportDecEast = source.CellTransportDecEast;
            CellTransportDecNorth = source.CellTransportDecNorth;
            CellTransportEqEast = source.CellTransportEqEast;
            CellTransportEqNorth = source.CellTransportEqNorth;
            MaritimeJune = source.MaritimeJune;
            MaritimeDecember = source.MaritimeDecember;
            MaritimeEquinox = source.MaritimeEquinox;
            MaritimeAnnual = source.MaritimeAnnual;
            UpwindSST = source.UpwindSST;
            ContinentalAir = source.ContinentalAir;
            WindSpeed = source.WindSpeed;
            ConvergenceIndex = source.ConvergenceIndex;
            UpwindNeighbor = source.UpwindNeighbor;
            OceanDistKm = source.OceanDistKm;
            InlandBodyStrength = source.InlandBodyStrength;
            InlandWaterDistKm = source.InlandWaterDistKm;
            InlandWaterInfluence = source.InlandWaterInfluence;
            TrueOceanMask = source.TrueOceanMask;
            WaterBodyID = source.WaterBodyID;
            NearestOceanTile = source.NearestOceanTile;
            LatitudinalSeaLevelTemp = source.LatitudinalSeaLevelTemp;
            SST = source.SST;
            CurrentsAnomalySST = source.CurrentsAnomalySST;
            CoastalModerationStrength = source.CoastalModerationStrength;
            TemperatureCapacity = source.TemperatureCapacity;
            AdvectedIncomingMoistureMm = source.AdvectedIncomingMoistureMm;
            AdvectedRemainingMoistureMm = source.AdvectedRemainingMoistureMm;
            AdvectedCondensationMm = source.AdvectedCondensationMm;
            AdvectedDryingRatio = source.AdvectedDryingRatio;
            MoistureDeletedMm = source.MoistureDeletedMm;
            SummerCondensationMm = source.SummerCondensationMm;
            WinterCondensationMm = source.WinterCondensationMm;
            EquinoxCondensationMm = source.EquinoxCondensationMm;
            PrecipitableWaterMm = source.PrecipitableWaterMm;
            UpperColumnWaterMm = source.UpperColumnWaterMm;
            OceanEvaporationMm = source.OceanEvaporationMm;
            LandEvaporationMm = source.LandEvaporationMm;
            RainHumidMm = source.RainHumidMm;
            RainRisingMm = source.RainRisingMm;
            RainUpperMm = source.RainUpperMm;
            RainHumidJuneMm = source.RainHumidJuneMm;
            RainHumidDecemberMm = source.RainHumidDecemberMm;
            RainHumidEquinoxMm = source.RainHumidEquinoxMm;
            RainRisingJuneMm = source.RainRisingJuneMm;
            RainRisingDecemberMm = source.RainRisingDecemberMm;
            RainRisingEquinoxMm = source.RainRisingEquinoxMm;
            RainUpperJuneMm = source.RainUpperJuneMm;
            RainUpperDecemberMm = source.RainUpperDecemberMm;
            RainUpperEquinoxMm = source.RainUpperEquinoxMm;
            OceanEvapJuneMm = source.OceanEvapJuneMm;
            OceanEvapDecemberMm = source.OceanEvapDecemberMm;
            OceanEvapEquinoxMm = source.OceanEvapEquinoxMm;
            CarrierDivergenceJune = source.CarrierDivergenceJune;
            CarrierDivergenceDecember = source.CarrierDivergenceDecember;
            CarrierDivergenceEquinox = source.CarrierDivergenceEquinox;
            DistanceAlongWindKm = source.DistanceAlongWindKm;
            OceanWaterShare = source.OceanWaterShare;
            ColumnDepth = source.ColumnDepth;
            SummerIncomingMm = source.SummerIncomingMm;
            WinterIncomingMm = source.WinterIncomingMm;
            SummerDeletedMm = source.SummerDeletedMm;
            WinterDeletedMm = source.WinterDeletedMm;
            MonsoonMoistureSource = source.MonsoonMoistureSource;
            MonsoonLiftIndex = source.MonsoonLiftIndex;
            PotentialEvapotranspiration = source.PotentialEvapotranspiration;
            DailyRangeC = source.DailyRangeC;
            Prominence = source.Prominence;
            Relief = source.Relief;
            Ruggedness = source.Ruggedness;
            Steepness = source.Steepness;
            HillinessClassification = source.HillinessClassification;
            ElevationBand = source.ElevationBand;
            BandThresholds = source.BandThresholds;
            SmoothedElevation = source.SmoothedElevation;
            IsMajorPeak = source.IsMajorPeak;
            RidgeTier = source.RidgeTier;
            IsRidgeTile = source.IsRidgeTile;
            RidgeNormal = source.RidgeNormal;
            RidgeNeighborSystemID = source.RidgeNeighborSystemID;
            FlowDirectionTopology = source.FlowDirectionTopology;
            FlowRain = source.FlowRain;
            EndorheicMask = source.EndorheicMask;
            InitialBasinID = source.InitialBasinID;
            MergedBasinIDTopology = source.MergedBasinIDTopology;
            RiverSystemIDTopology = source.RiverSystemIDTopology;
            SpillDirectionTopology = source.SpillDirectionTopology;
            MergedLakeIDTopology = source.MergedLakeIDTopology;
            DrainageTypeClassification = source.DrainageTypeClassification;
            FlowDirectionHydrology = source.FlowDirectionHydrology;
            FlowAccumulationHydrology = source.FlowAccumulationHydrology;
            MergedBasinIDHydrology = source.MergedBasinIDHydrology;
            SpillDirectionHydrology = source.SpillDirectionHydrology;
            MergedLakeIDHydrology = source.MergedLakeIDHydrology;
            RiverSystemIDHydrology = source.RiverSystemIDHydrology;
            EndorheicMaskHydrology = source.EndorheicMaskHydrology;
            RiverPresence = source.RiverPresence;
            RiverMagnitude = source.RiverMagnitude;
            WaterBodyType = source.WaterBodyType;
        }

    /// <summary>
    /// Original RP2 rule: a restored save has three wind, three transport and three
    /// convergence arrays of the expected tile count. Does not itself check contents.
    /// </summary>
    public bool HasSavedWind()
    {
        int n = TileCount;
        return n > 0
            && LengthIs(SummerWind, n) && LengthIs(WinterWind, n) && LengthIs(EquinoxWind, n)
            && LengthIs(TransportJune, n) && LengthIs(TransportDecember, n) && LengthIs(TransportEquinox, n)
            && LengthIs(JuneConvergence, n) && LengthIs(DecemberConvergence, n)
            && LengthIs(EquinoxConvergence, n);
    }

    private static bool LengthIs(Array values, int n) => values != null && values.Length == n;

    /// <summary>
    /// Original RP2 weighted annual wind, with 0.25 June + 0.25 December + 0.5 equinox.
    /// Vector3 uses System.Numerics until the explicit Unity boundary adapter is implemented.
    /// </summary>
    public bool TryDeriveAnnualWind()
    {
        if (TileCount <= 0 || !LengthIs(SummerWind, TileCount)
            || !LengthIs(WinterWind, TileCount) || !LengthIs(EquinoxWind, TileCount))
            return false;

        int n = TileCount;
        if (!LengthIs(WindSpeed, n)) WindSpeed = new float[n];
        if (!LengthIs(WindDirection, n)) WindDirection = new Vector3[n];
        if (!LengthIs(ConvergenceIndex, n)) ConvergenceIndex = new float[n];

        bool haveConv = LengthIs(JuneConvergence, n) && LengthIs(DecemberConvergence, n)
            && LengthIs(EquinoxConvergence, n);

        for (int tile = 0; tile < n; tile++)
        {
            Vector3 sumW = SummerWind[tile], winW = WinterWind[tile], eqW = EquinoxWind[tile];
            Vector3 wind = 0.25f * sumW + 0.25f * winW + 0.5f * eqW;
            float meanSpd = 0.25f * sumW.Length() + 0.25f * winW.Length() + 0.5f * eqW.Length();
            WindSpeed[tile] = meanSpd;
            if (wind.LengthSquared() > 0.25f)
                WindDirection[tile] = Vector3.Normalize(wind);
            else if (meanSpd > 0.5f)
            {
                Vector3 dominant = sumW.LengthSquared() >= winW.LengthSquared() ? sumW : winW;
                WindDirection[tile] = dominant.LengthSquared() > 0.04f ? Vector3.Normalize(dominant) : Vector3.Zero;
            }
            else
                WindDirection[tile] = Vector3.Zero;

            ConvergenceIndex[tile] = haveConv
                ? 0.25f * JuneConvergence[tile] + 0.25f * DecemberConvergence[tile]
                    + 0.5f * EquinoxConvergence[tile]
                : 0f;
        }
        return true;
    }

    public void DeriveAnnualWind() => TryDeriveAnnualWind();
}
