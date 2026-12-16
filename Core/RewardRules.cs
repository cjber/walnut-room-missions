using System;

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
            int scaled = (int)Math.Round(amount * NormalizeMultiplier(multiplier), MidpointRounding.AwayFromZero);
            return Math.Max(1, scaled);
        }

        /// <summary>Scale a raw <c>Amount</c> value from special order data. Values that are not plain integers (like randomized tokens) are left as-is.</summary>
        public static string ScaleGemsText(string amount, float multiplier) =>
            int.TryParse(amount.Trim(), out int value) ? ScaleGems(value, multiplier).ToString() : amount;

        /// <summary>Whether a special order belongs on the Walnut Room board.</summary>
        public static bool IsQiOrder(string? orderType) => orderType == MissionCatalog.QiOrderType;
    }
}
