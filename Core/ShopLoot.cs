using System.Collections.Generic;

namespace WalnutRoomMissions
{
    /// <summary>A high-value item added to Mr. Qi's Walnut Room shop, priced in Qi Gems.</summary>
    /// <param name="ItemId">Qualified item ID.</param>
    /// <param name="GemCost">Qi Gems per purchase.</param>
    /// <param name="RequiredRank">The standing rank the player needs to see it in the shop; 0 for none.</param>
    public sealed record ShopOffer(string ItemId, int GemCost, int RequiredRank = 0)
    {
        /// <summary>The game state query that gates the entry, empty when every player sees it.</summary>
        public string Condition => this.RequiredRank > 0 ? QiStanding.ByNumber(this.RequiredRank).Condition : "";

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

        /// <summary>The stock Qi keeps back for each standing rank.</summary>
        public static readonly IReadOnlyList<ShopOffer> Reserve = new[]
        {
            new ShopOffer("(O)749", 2, 1),
            new ShopOffer("(O)288", 3, 1),
            new ShopOffer("(O)279", 20, 2),
            new ShopOffer("(O)337", 4, 2),
            new ShopOffer("(O)791", 50, 3),
        };
    }
}
