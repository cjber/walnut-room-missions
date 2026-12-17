using System;
using System.Globalization;

namespace WalnutRoomMissions
{
    /// <summary>Qi Gem reward scaling for Walnut Room special orders.</summary>
    public static class RewardRules
    {
        public const float MinMultiplier = 0f;
        public const float MaxMultiplier = 10f;

        /// <summary>Clamp a configured multiplier to a safe range; non-numbers fall back to 1.</summary>
        public static float NormalizeMultiplier(float value) =>
            float.IsNaN(value) || float.IsInfinity(value) ? 1f : Math.Clamp(value, MinMultiplier, MaxMultiplier);

        /// <summary>Scale a Qi Gem reward, rounding to the nearest gem and never dropping a reward below 1.</summary>
        public static int ScaleGems(int amount, float multiplier)
        {
            if (amount <= 0)
                return amount;
            double scaled = Math.Round(amount * (double)NormalizeMultiplier(multiplier), MidpointRounding.AwayFromZero);
            if (scaled >= int.MaxValue)
                return int.MaxValue;
            return Math.Max(1, (int)scaled);
        }

        /// <summary>Scale a raw <c>Amount</c> value from special order data. Blank values and values that are not plain integers (like randomized tokens) are left as-is.</summary>
        public static string? ScaleGemsText(string? amount, float multiplier)
        {
            if (string.IsNullOrWhiteSpace(amount))
                return amount;
            return int.TryParse(amount.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                ? ScaleGems(value, multiplier).ToString(CultureInfo.InvariantCulture)
                : amount;
        }

        /// <summary>Whether a special order belongs on the Walnut Room board.</summary>
        public static bool IsQiOrder(string? orderType) =>
            string.Equals(orderType?.Trim(), MissionCatalog.QiOrderType, StringComparison.Ordinal);
    }
}
