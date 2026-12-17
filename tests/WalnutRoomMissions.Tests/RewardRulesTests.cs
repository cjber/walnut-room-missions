using System.Collections.Generic;
using System.Linq;
using WalnutRoomMissions;
using Xunit;

public class RewardRulesTests
{
    [Theory]
    [InlineData(20, 1.5f, 30)]
    [InlineData(25, 1.5f, 38)]
    [InlineData(50, 1f, 50)]
    [InlineData(10, 2f, 20)]
    [InlineData(10, 0.5f, 5)]
    public void ScalesGems(int amount, float multiplier, int expected) =>
        Assert.Equal(expected, RewardRules.ScaleGems(amount, multiplier));

    [Fact]
    public void NeverDropsARewardBelowOne() => Assert.Equal(1, RewardRules.ScaleGems(10, 0f));

    [Fact]
    public void LeavesZeroRewardsAlone() => Assert.Equal(0, RewardRules.ScaleGems(0, 3f));

    [Fact]
    public void CapsHugeRewardsInsteadOfOverflowing() =>
        Assert.Equal(int.MaxValue, RewardRules.ScaleGems(int.MaxValue, 10f));

    [Fact]
    public void NegativeRewardsAreLeftAlone() => Assert.Equal(-5, RewardRules.ScaleGems(-5, 2f));

    [Theory]
    [InlineData(-1f, 0f)]
    [InlineData(100f, 10f)]
    [InlineData(float.NaN, 1f)]
    [InlineData(float.PositiveInfinity, 1f)]
    [InlineData(2.5f, 2.5f)]
    public void NormalizesMultiplier(float value, float expected) =>
        Assert.Equal(expected, RewardRules.NormalizeMultiplier(value));

    [Fact]
    public void ScalesPlainAmountText() => Assert.Equal("60", RewardRules.ScaleGemsText(" 40 ", 1.5f));

    [Fact]
    public void LeavesTokenAmountsAlone() => Assert.Equal("{Reward:Count}", RewardRules.ScaleGemsText("{Reward:Count}", 2f));

    [Fact]
    public void LeavesBlankAmountTextAlone()
    {
        Assert.Null(RewardRules.ScaleGemsText(null, 2f));
        Assert.Equal("", RewardRules.ScaleGemsText("", 2f));
        Assert.Equal("   ", RewardRules.ScaleGemsText("   ", 2f));
    }

    [Theory]
    [InlineData("Qi", true)]
    [InlineData(" Qi ", true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("qi", false)]
    [InlineData("Gems", false)]
    public void DetectsQiOrders(string? type, bool expected) => Assert.Equal(expected, RewardRules.IsQiOrder(type));

    [Fact]
    public void ShopOffersAreQualifiedUniqueAndPricedInGems()
    {
        Assert.NotEmpty(ShopLoot.All);
        Assert.Equal(ShopLoot.All.Count, ShopLoot.All.Select(o => o.ItemId).Distinct().Count());
        Assert.All(ShopLoot.All, o => Assert.StartsWith("(", o.ItemId));
        Assert.All(ShopLoot.All, o => Assert.True(o.GemCost > 0));
        Assert.All(ShopLoot.All, o => Assert.StartsWith("cjber.WalnutRoomMissions_", o.EntryId));
    }

    [Fact]
    public void ShopOffersMatchTheDocumentedPrices()
    {
        var expected = new Dictionary<string, int>
        {
            ["(O)74"] = 40,
            ["(O)GoldenAnimalCracker"] = 30,
            ["(O)GoldenMysteryBox"] = 10,
            ["(O)TreasureTotem"] = 8,
            ["(O)645"] = 6,
            ["(O)910"] = 5,
        };

        Assert.Equal("QiGemShop", ShopLoot.ShopId);
        Assert.Equal("(O)858", ShopLoot.QiGemItemId);
        Assert.Equal(expected.Count, ShopLoot.All.Count);
        foreach (ShopOffer offer in ShopLoot.All)
            Assert.Equal(expected[offer.ItemId], offer.GemCost);
    }
}
