namespace WalnutRoomMissions
{
    /// <summary>Validation and repair for values read from <c>config.json</c>.</summary>
    public static class ConfigRules
    {
        /// <summary>Clamp the Qi Gem multiplier to the allowed range. Returns whether anything changed.</summary>
        public static bool Normalize(ModConfig config)
        {
            float normalized = RewardRules.NormalizeMultiplier(config.GemRewardMultiplier);
            if (normalized == config.GemRewardMultiplier)
                return false;

            config.GemRewardMultiplier = normalized;
            return true;
        }
    }
}
