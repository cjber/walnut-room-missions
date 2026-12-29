using System.Collections.Generic;

namespace WalnutRoomMissions
{
    /// <summary>Translation keys for this mod's config menu and console command text.</summary>
    public static class ModTextKeys
    {
        public const string RewardMissing = "command.walnut_missions.missing_reward";
        public const string GiftMissing = "command.walnut_missions.missing_gift";
        public const string ShopMissing = "command.walnut_missions.missing_shop";
        public const string ShopItemMissing = "command.walnut_missions.missing_shop_item";
        public const string CommandDescription = "command.walnut_missions.description";
        public const string CommandReloaded = "command.walnut_missions.reloaded";
        public const string CommandPromoted = "command.walnut_missions.promoted";
        public const string CommandStatus = "command.walnut_missions.status";
        public const string CommandMission = "command.walnut_missions.mission";
        public const string CommandRequires = "command.walnut_missions.requires";
        public const string CommandBoard = "command.walnut_missions.board";
        public const string CommandEmpty = "command.walnut_missions.empty";
        public const string CommandWeek = "command.walnut_missions.Week";
        public const string CommandTwoWeeks = "command.walnut_missions.TwoWeeks";
        public const string CommandMonth = "command.walnut_missions.Month";
        public const string CommandTrue = "command.walnut_missions.True";
        public const string CommandFalse = "command.walnut_missions.False";
        public const string CommandStanding = "command.walnut_missions.standing";
        public const string CommandStandingNone = "command.walnut_missions.standing.none";
        public const string CommandStandingPending = "command.walnut_missions.standing.pending";
        public const string CommandStandingNext = "command.walnut_missions.standing.next";
        public const string CommandStandingTop = "command.walnut_missions.standing.top";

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
            RewardMissing,
            GiftMissing,
            ShopMissing,
            ShopItemMissing,
            CommandDescription,
            CommandReloaded,
            CommandPromoted,
            CommandStatus,
            CommandMission,
            CommandRequires,
            CommandBoard,
            CommandEmpty,
            CommandWeek,
            CommandTwoWeeks,
            CommandMonth,
            CommandTrue,
            CommandFalse,
            CommandStanding,
            CommandStandingNone,
            CommandStandingPending,
            CommandStandingNext,
            CommandStandingTop,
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
