using System.Collections.Generic;

namespace WalnutRoomMissions
{
    /// <summary>Translation keys for this mod's config menu and console command text.</summary>
    public static class ModTextKeys
    {
        public const string CommandDescription = "command.walnut_missions.description";
        public const string CommandReloaded = "command.walnut_missions.reloaded";

        public const string ConfigAddMissionsName = "config.add_missions.name";
        public const string ConfigAddMissionsTooltip = "config.add_missions.tooltip";
        public const string ConfigGemMultiplierName = "config.gem_multiplier.name";
        public const string ConfigGemMultiplierTooltip = "config.gem_multiplier.tooltip";
        public const string ConfigItemRewardsName = "config.item_rewards.name";
        public const string ConfigItemRewardsTooltip = "config.item_rewards.tooltip";
        public const string ConfigStandingName = "config.standing.name";
        public const string ConfigStandingTooltip = "config.standing.tooltip";
        public const string ConfigShopLootName = "config.shop_loot.name";
        public const string ConfigShopLootTooltip = "config.shop_loot.tooltip";

        public static readonly IReadOnlyList<string> All = new[]
        {
            CommandDescription,
            CommandReloaded,
            ConfigAddMissionsName,
            ConfigAddMissionsTooltip,
            ConfigGemMultiplierName,
            ConfigGemMultiplierTooltip,
            ConfigItemRewardsName,
            ConfigItemRewardsTooltip,
            ConfigStandingName,
            ConfigStandingTooltip,
            ConfigShopLootName,
            ConfigShopLootTooltip,
        };
    }
}
