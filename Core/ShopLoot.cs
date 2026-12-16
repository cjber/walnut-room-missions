using System.Collections.Generic;

namespace WalnutRoomMissions
{
    /// <summary>A high-value item added to Mr. Qi's Walnut Room shop, priced in Qi Gems.</summary>
    /// <param name="ItemId">Qualified item ID.</param>
    /// <param name="GemCost">Qi Gems per purchase.</param>
    public sealed record ShopOffer(string ItemId, int GemCost)
    {
        /// <summary>The entry ID in <c>Data/Shops</c>.</summary>
        public string EntryId => ShopLoot.Prefix + this.ItemId;
    }

    /// <summary>The loot this mod adds to the Qi Gem shop.</summary>
    public static class ShopLoot
    {
        public const string ShopId = "QiGemShop";
        public const string QiGemItemId = "(O)858";
        public const string Prefix = "cjber.WalnutRoomMissions_";

        public static readonly IReadOnlyList<ShopOffer> All = new[]
        {
            new ShopOffer("(O)74", 40),
            new ShopOffer("(O)GoldenAnimalCracker", 30),
            new ShopOffer("(O)GoldenMysteryBox", 10),
            new ShopOffer("(O)TreasureTotem", 8),
            new ShopOffer("(O)645", 6),
            new ShopOffer("(O)910", 5),
        };
    }
}
