using System.Linq;
using WalnutRoomMissions;
using Xunit;

public class ShopEditRulesTests
{
    private static readonly ShopOffer[] Offers =
    {
        new("(O)74", 40),
        new("(O)645", 6),
    };

    [Fact]
    public void AddsAllOffersToAnEmptyShop()
    {
        ShopEditPlan plan = ShopEditRules.Plan(new ShopEntry[0], Offers);

        Assert.Empty(plan.RemoveIds);
        Assert.Equal(Offers.Select(o => o.ItemId), plan.AddOffers.Select(o => o.ItemId));
    }

    [Fact]
    public void KeepsUnrelatedEntries()
    {
        var existing = new[]
        {
            new ShopEntry("VanillaEntry", "(O)858", null),
            new ShopEntry("OtherMod_Item", "(O)999", "(O)858"),
        };

        ShopEditPlan plan = ShopEditRules.Plan(existing, Offers);

        Assert.Empty(plan.RemoveIds);
        Assert.Equal(Offers.Length, plan.AddOffers.Count);
    }

    [Fact]
    public void ReplacesItsOwnStaleEntryWithTheCurrentOffer()
    {
        var existing = new[]
        {
            new ShopEntry(new ShopOffer("(O)74", 40).EntryId, "(O)74", "(O)858"),
            new ShopEntry(new ShopOffer("(O)645", 6).EntryId, "(O)645", "(O)858"),
        };

        ShopEditPlan plan = ShopEditRules.Plan(existing, Offers);

        Assert.Equal(Offers.Select(o => o.EntryId), plan.RemoveIds);
        Assert.Equal(Offers.Length, plan.AddOffers.Count);
    }

    [Fact]
    public void SkipsAnOfferAnotherEntryAlreadySellsForQiGems()
    {
        var existing = new[]
        {
            new ShopEntry("OtherMod_PrismaticShard", "(O)74", ShopLoot.QiGemItemId),
        };

        ShopEditPlan plan = ShopEditRules.Plan(existing, Offers);

        Assert.Empty(plan.RemoveIds);
        Assert.Equal(new[] { "(O)645" }, plan.AddOffers.Select(o => o.ItemId));
    }

    [Fact]
    public void StillAddsItsOfferWhenAnotherEntrySellsTheItemForGold()
    {
        var existing = new[]
        {
            new ShopEntry("OtherMod_PrismaticShard", "(O)74", null),
        };

        ShopEditPlan plan = ShopEditRules.Plan(existing, Offers);

        Assert.Empty(plan.RemoveIds);
        Assert.Equal(Offers.Select(o => o.ItemId), plan.AddOffers.Select(o => o.ItemId));
    }

    [Fact]
    public void ReplacesItsOwnEntryWhenAnotherModAlsoSellsTheSameItem()
    {
        var existing = new[]
        {
            new ShopEntry(new ShopOffer("(O)74", 40).EntryId, "(O)74", "(O)858"),
            new ShopEntry("OtherMod_PrismaticShard", "(O)74", ShopLoot.QiGemItemId),
        };

        ShopEditPlan plan = ShopEditRules.Plan(existing, Offers);

        Assert.Equal(new[] { new ShopOffer("(O)74", 40).EntryId }, plan.RemoveIds);
        Assert.Equal(new[] { "(O)645" }, plan.AddOffers.Select(o => o.ItemId));
    }
}
