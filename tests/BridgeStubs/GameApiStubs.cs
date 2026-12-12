// ORIGINAL TEST DOUBLES, NOT COPIES OF RIMWORLD CODE.
// Compile these only with -p:UseGameStubs=true. Their signatures model the subset
// of the API the AP03.3 adapter expects. A stub build cannot verify RimWorld 1.7.
using System;
using System.Collections.Generic;

namespace UnityEngine
{
    public readonly struct Vector2(float x, float y)
    {
        public readonly float x = x, y = y;
    }

    public readonly struct Vector3(float x, float y, float z)
    {
        public readonly float x = x, y = y, z = z;
        public Vector3 normalized
        {
            get
            {
                float n = MathF.Sqrt(x * x + y * y + z * z);
                return n > 0f ? new Vector3(x / n, y / n, z / n) : new Vector3(0, 0, 0);
            }
        }
    }
}

namespace RimWorld.Planet
{
    public sealed class Tile
    {
        public float elevation, temperature, rainfall, swampiness;
    }

    public sealed class PlanetLayer
    {
        public List<Tile> Tiles { get; set; } = new();
        public int TilesCount => Tiles.Count;
    }

    public sealed class WorldGrid
    {
        public PlanetLayer Surface { get; set; } = new();
        public List<UnityEngine.Vector2> LatLon { get; } = new();
        public List<UnityEngine.Vector3> Centers { get; } = new();
        public UnityEngine.Vector2 LongLatOf(int tile) => LatLon[tile];
        public UnityEngine.Vector3 GetTileCenter(int tile) => Centers[tile];
    }

    public sealed class World
    {
        public WorldGrid grid { get; set; } = new();
    }
}

namespace Verse.Noise
{
    public abstract class ModuleBase { }
}

namespace Verse
{
    using RimWorld.Planet;

    public abstract class WorldComponent
    {
        protected WorldComponent(World world) { }
        public virtual void ExposeData() { }
        public virtual void FinalizeInit(bool fromLoad) { }
    }

    public enum LoadSaveMode { Inactive = 0, Saving = 1, LoadingVars = 2, PostLoadInit = 3 }

    public static class Scribe
    {
        public static LoadSaveMode mode;
    }

    // Only the two Scribe_Values overloads used by our metadata bridge.
    // External production builds must use the actual Assembly-CSharp methods.
    public static class Scribe_Values
    {
        public static readonly Dictionary<string, object> Storage = new();
        public static void Look(ref int value, string label, int defaultValue = 0)
        {
            if (Scribe.mode == LoadSaveMode.Saving) Storage[label] = value;
            else if (Scribe.mode == LoadSaveMode.LoadingVars)
                value = Storage.TryGetValue(label, out object? item) ? (int)item : defaultValue;
        }
        public static void Look(ref bool value, string label, bool defaultValue = false)
        {
            if (Scribe.mode == LoadSaveMode.Saving) Storage[label] = value;
            else if (Scribe.mode == LoadSaveMode.LoadingVars)
                value = Storage.TryGetValue(label, out object? item) ? (bool)item : defaultValue;
        }
    }

    public static class Log
    {
        public static readonly List<string> Errors = new();
        public static void Error(string text) => Errors.Add(text);
    }
}
