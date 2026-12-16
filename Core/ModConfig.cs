namespace WalnutRoomMissions
{
    public sealed class ModConfig
    {
        /// <summary>Add this mod's missions to the Walnut Room special orders board.</summary>
        public bool AddMissions { get; set; } = true;

        /// <summary>Multiplier for the Qi Gem reward of every Walnut Room mission, vanilla ones included.</summary>
        public float GemRewardMultiplier { get; set; } = 1.5f;

        /// <summary>Give an item stack on top of the Qi Gems when one of this mod's missions is completed.</summary>
        public bool ItemRewards { get; set; } = true;

        /// <summary>Add high-value loot to Mr. Qi's Walnut Room shop.</summary>
        public bool AddShopLoot { get; set; } = true;
    }
}
