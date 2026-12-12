// ORIGINAL TEST DOUBLES, NOT COPIES OF RIMWORLD CODE.
// Compile these only with -p:UseGameStubs=true. Their signatures model the subset
// of the API the AP03.3 adapter expects. A stub build cannot verify RimWorld 1.7.
using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine
{
    public readonly struct Vector2
    {
        public readonly float x, y;
        public Vector2(float x, float y) { this.x = x; this.y = y; }
    }

    public readonly struct Vector3
    {
        public readonly float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public Vector3 normalized
        {
            get
            {
                float n = MathF.Sqrt(x * x + y * y + z * z);
                return n > 0f ? new Vector3(x / n, y / n, z / n) : new Vector3(0, 0, 0);
            }
        }
    }
    // Minimal math signatures called by the source-level RP2 configuration port.
    public static class Mathf
    {
        public static int Min(int a, int b) => Math.Min(a, b);
        public static float Max(float a, float b) => Math.Max(a, b);
        public static float Clamp(float value, float min, float max) => Math.Clamp(value, min, max);
        public static bool Approximately(float a, float b) =>
            MathF.Abs(b - a) < MathF.Max(1e-6f * MathF.Max(MathF.Abs(a), MathF.Abs(b)), 1.121039e-44f * 8f);
    }
}

namespace RimWorld.Planet
{
    // Names and numeric values checked against the private 1.7 assembly.
    public enum OverallRainfall { AlmostNone = 0, Little = 1, LittleBitLess = 2, Normal = 3, LittleBitMore = 4, High = 5, VeryHigh = 6 }
    public enum OverallTemperature { VeryCold = 0, Cold = 1, LittleBitColder = 2, Normal = 3, LittleBitWarmer = 4, Hot = 5, VeryHot = 6 }

    public sealed class Tile
    {
        public float elevation, temperature, rainfall, swampiness;
    }

    public class PlanetLayer
    {
        public List<Tile> Tiles { get; set; } = new();
        public int TilesCount => Tiles.Count;
        public List<UnityEngine.Vector2> LatLon { get; } = new();
        public List<UnityEngine.Vector3> Centers { get; } = new();
        // Confirmed by the uploaded RimWorld 1.7 Assembly-CSharp metadata:
        // PlanetLayer accepts int here; WorldGrid does NOT.
        public UnityEngine.Vector2 LongLatOf(int tile) => LatLon[tile];
        public UnityEngine.Vector3 GetTileCenter(int tile) => Centers[tile];
    }

    public sealed class WorldGrid
    {
        public RimWorld.SurfaceLayer Surface { get; set; } = new();
    }

    public sealed class World
    {
        public WorldGrid grid { get; set; } = new();
    }
}

namespace RimWorld
{
    // Game 1.7: SurfaceLayer derives from RimWorld.Planet.PlanetLayer.
    public sealed class SurfaceLayer : RimWorld.Planet.PlanetLayer { }
}

namespace Verse.Noise
{
    public abstract class ModuleBase { }
}

namespace RimWorld.Planet
{
    // Confirmed by real game 1.7 metadata: NOT Verse.WorldComponent.
    public abstract class WorldComponent
    {
        protected WorldComponent(World world) { }
        public virtual void ExposeData() { }
        public virtual void FinalizeInit(bool fromLoad) { }
    }
}

namespace Verse
{
    public enum LoadSaveMode { Inactive = 0, Saving = 1, LoadingVars = 2, ResolvingCrossRefs = 3, PostLoadInit = 4 }

    public static class Scribe
    {
        public static LoadSaveMode mode;
    }

    public interface IExposable
    {
        void ExposeData();
    }

    // Test-double storage with nested prefix paths. The actual RimWorld implementation
    // writes XML nodes, NOT these flat dictionaries. This only tests call semantics.
    public static class Scribe_Values
    {
        public static readonly Dictionary<string, object> Storage = new();
        public static readonly List<(string Key, bool ForceSave)> Calls = new();
        internal static string Prefix = "";

        public static void Look<T>(ref T value, string label, T defaultValue = default!, bool forceSave = false)
        {
            string key = Prefix + label;
            Calls.Add((key, forceSave));
            if (Scribe.mode == LoadSaveMode.Saving)
                Storage[key] = value!;
            else if (Scribe.mode == LoadSaveMode.LoadingVars)
                value = Storage.TryGetValue(key, out object? item) ? (T)item : defaultValue;
        }
    }

    public static class Scribe_Deep
    {
        public static void Look<T>(ref T? value, string label, params object[] constructorArgs)
            where T : class, IExposable, new()
        {
            string oldPrefix = Scribe_Values.Prefix;
            string prefix = oldPrefix + label + "/";
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                if (!Scribe_Values.Storage.Keys.Any(k => k.StartsWith(prefix, StringComparison.Ordinal)))
                {
                    value = null;
                    return;
                }
                value = new T();
            }
            if (value is null) return;
            try
            {
                Scribe_Values.Prefix = prefix;
                value.ExposeData();
            }
            finally
            {
                Scribe_Values.Prefix = oldPrefix;
            }
        }
    }

    public static class Log
    {
        public static readonly List<string> Errors = new();
        public static void Error(string text) => Errors.Add(text);
    }
}
