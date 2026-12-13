// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/Core/Configuration/ConfigValue.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: namespace isolated in an unreleased RimWorld-1.7 staging bridge;
// original ConfigValue names/defaults, Scribe_Values.Look / IExposable,
// ForceSaveAll, reset/copy rules and legacy hillinessBias migration preserved.
// MH 0.1.5: isolated read-only dialog defaults; no generator hooks or Scribe calls from the UI.
using System;
using System.Collections.Generic;
using Verse;

namespace RealisticPlanetMH.UI.PreviewConfiguration
{
    /// <summary>
    /// Non-generic contract for a configuration entry so configuration containers can iterate
    /// their fields for Scribe persistence, reset, modification checks, and deep copying.
    /// </summary>
    public interface IConfigValue
    {
        string Name { get; }
        bool IsDebugOnly { get; }
        bool IsFeatureToggle { get; }
        bool IsModified { get; }
        void Look(bool forceSave = false);
        void Reset();
        void CopyValueFrom(IConfigValue other);
    }

    /// <summary>
    /// Configuration value holder that tracks current and default values, supports Scribe serialization,
    /// and optionally registers itself with a parent configuration list.
    /// </summary>
    public class ConfigValue<T> : IConfigValue
    {
        public T CurrentValue;
        public T DefaultValue;
        public string Name { get; }
        public bool IsDebugOnly { get; }
        public bool IsFeatureToggle { get; }

        public ConfigValue(
            T defaultValue,
            string name,
            List<IConfigValue>? registry = null,
            bool isDebugOnly = false,
            bool isFeatureToggle = false)
        {
            CurrentValue = defaultValue;
            DefaultValue = defaultValue;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            IsDebugOnly = isDebugOnly;
            IsFeatureToggle = isFeatureToggle;
            registry?.Add(this);
        }

        public bool IsModified => !EqualityComparer<T>.Default.Equals(CurrentValue, DefaultValue);

        public void Reset()
        {
            CurrentValue = DefaultValue;
        }

        public void Look(bool forceSave = false)
        {
            Scribe_Values.Look(ref CurrentValue, Name, DefaultValue, forceSave);
        }

        public void CopyValueFrom(IConfigValue other)
        {
            if (other is ConfigValue<T> typed)
                CurrentValue = typed.CurrentValue;
        }
    }
}
