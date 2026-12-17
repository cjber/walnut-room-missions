using System;
using StardewModdingAPI;

namespace WalnutRoomMissions
{
    /// <summary>The subset of Generic Mod Config Menu's API this mod uses.</summary>
    public interface IGenericModConfigMenuApi
    {
        void Register(IManifest mod, Action reset, Action save, bool titleScreenOnly = false);

        void AddBoolOption(
            IManifest mod,
            Func<bool> getValue,
            Action<bool> setValue,
            Func<string> name,
            Func<string>? tooltip = null,
            string? fieldId = null);

        void AddNumberOption(
            IManifest mod,
            Func<float> getValue,
            Action<float> setValue,
            Func<string> name,
            Func<string>? tooltip = null,
            float? min = null,
            float? max = null,
            float? interval = null,
            Func<float, string>? formatValue = null,
            string? fieldId = null);
    }
}
