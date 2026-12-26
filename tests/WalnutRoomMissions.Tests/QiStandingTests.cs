using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using WalnutRoomMissions;
using Xunit;

public class QiStandingTests
{
    private static Dictionary<string, string> Translations()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "AGENTS.md")))
            dir = dir.Parent;
        string root = dir?.FullName ?? throw new InvalidOperationException("Repo root not found");
        return JsonSerializer.Deserialize<Dictionary<string, string>>(
            File.ReadAllText(Path.Combine(root, "WalnutRoomMissions", "i18n", "default.json")))!;
    }

    [Fact]
    public void RanksAreNumberedInOrderWithRisingThresholds()
    {
        Assert.Equal(Enumerable.Range(1, QiStanding.Ranks.Count), QiStanding.Ranks.Select(r => r.Number));
        Assert.Equal(QiStanding.Ranks.OrderBy(r => r.MissionsRequired), QiStanding.Ranks);
        Assert.Equal(QiStanding.Ranks.Count, QiStanding.Ranks.Select(r => r.MissionsRequired).Distinct().Count());
        Assert.True(QiStanding.Ranks.Last().MissionsRequired <= MissionCatalog.All.Count);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 0)]
    [InlineData(3, 1)]
    [InlineData(5, 1)]
    [InlineData(6, 2)]
    [InlineData(9, 3)]
    [InlineData(12, 3)]
    public void ReachedListsEveryRankEarned(int completed, int ranks)
    {
        Assert.Equal(ranks, QiStanding.Reached(completed).Count);
    }

    [Fact]
    public void NextIsTheFirstRankNotYetEarned()
    {
        Assert.Equal("Regular", QiStanding.Next(0)!.Key);
        Assert.Equal("Partner", QiStanding.Next(3)!.Key);
        Assert.Null(QiStanding.Next(9));
    }

    [Theory]
    [InlineData(2, 0, null, null, "Regular")]
    [InlineData(2, 1, "Regular", null, "Partner")]
    [InlineData(2, 3, "Insider", null, null)]
    [InlineData(3, 0, null, "Regular", "Partner")]
    [InlineData(6, 1, "Regular", "Partner", "Insider")]
    [InlineData(6, 2, "Partner", null, "Insider")]
    [InlineData(9, 2, "Partner", "Insider", null)]
    [InlineData(9, 3, "Insider", null, null)]
    [InlineData(9, 0, null, "Insider", null)]
    public void StatusDistinguishesUnlockedAndPendingRanks(
        int completedCount,
        int flaggedRanks,
        string? currentKey,
        string? pendingKey,
        string? nextKey)
    {
        var completed = MissionCatalog.All.Take(completedCount).Select(m => m.OrderId);
        var flags = QiStanding.Ranks.Take(flaggedRanks).Select(r => r.FlagKey);

        StandingStatus status = QiStanding.Status(completed, flags);

        Assert.Equal(completedCount, status.MissionsCompleted);
        Assert.Equal(currentKey, status.CurrentRank?.Key);
        Assert.Equal(pendingKey, status.PendingRank?.Key);
        Assert.Equal(nextKey, status.NextRank?.Key);
    }

    [Fact]
    public void CountsDistinctMissionsAndIgnoresContractsAndOtherOrders()
    {
        string[] completed =
        {
            MissionCatalog.All[0].OrderId,
            MissionCatalog.All[0].OrderId,
            MissionCatalog.All[4].OrderId,
            MissionCatalog.Contracts[0].OrderId,
            "Gunther",
        };

        Assert.Equal(2, QiStanding.CountMissions(completed));
    }

    [Fact]
    public void MailAndFlagKeysAreUniquePerRankAndPrefixed()
    {
        string[] keys = QiStanding.Ranks.SelectMany(r => new[] { r.FlagKey, r.LetterKey }).ToArray();
        Assert.Equal(keys.Length, keys.Distinct().Count());
        Assert.All(keys, key => Assert.StartsWith("cjber.WalnutRoomMissions_", key));
        Assert.All(QiStanding.Ranks, r => Assert.Equal($"PLAYER_HAS_MAIL Current {r.FlagKey}", r.Condition));
    }

    [Fact]
    public void LetterEnclosesTheGiftAndNamesTheRankInItsTitle()
    {
        StandingRank rank = QiStanding.Ranks[0];

        Assert.Equal("Body%item object 288 5 %%[#]Title", rank.MailText("Body", "Title"));
    }

    [Fact]
    public void EveryRankStringIsTranslated()
    {
        Dictionary<string, string> translations = Translations();
        foreach (string key in QiStanding.StringKeys)
            Assert.False(string.IsNullOrWhiteSpace(translations.GetValueOrDefault(key)), $"Missing translation {key}");
    }

    [Fact]
    public void ThereIsOneContractPerRankAndEachNeedsItsRank()
    {
        Assert.Equal(QiStanding.Ranks.Select(r => r.Number), MissionCatalog.Contracts.Select(c => c.RequiredRank));
        Assert.Equal(
            new[]
            {
                "cjber.WalnutRoomMissions_MISSIONS_COMPLETED 3",
                "cjber.WalnutRoomMissions_MISSIONS_COMPLETED 6",
                "cjber.WalnutRoomMissions_MISSIONS_COMPLETED 9",
            },
            MissionCatalog.Contracts.Select(c => c.Condition));
        Assert.All(MissionCatalog.Contracts, c => Assert.True(c.Objectives.Count >= 2));
    }

    [Fact]
    public void ContractsPayMoreThanAnyOrdinaryMission()
    {
        Assert.All(MissionCatalog.Contracts, c => Assert.True(c.Gems > MissionCatalog.All.Max(m => m.Gems)));
    }

    [Fact]
    public void OrdinaryMissionsAreNeverGated()
    {
        Assert.All(MissionCatalog.All, m => Assert.Equal("", m.Condition));
    }

    [Fact]
    public void ReserveStockIsGatedByRankAndPricedInGems()
    {
        Assert.NotEmpty(ShopLoot.Reserve);
        Assert.All(ShopLoot.Reserve, offer => Assert.InRange(offer.RequiredRank, 1, QiStanding.Ranks.Count));
        Assert.All(ShopLoot.Reserve, offer => Assert.True(offer.GemCost > 0));
        Assert.All(ShopLoot.All, offer => Assert.Equal("", offer.Condition));
        string[] ids = ShopLoot.All.Concat(ShopLoot.Reserve).Select(o => o.EntryId).ToArray();
        Assert.Equal(ids.Length, ids.Distinct().Count());
        foreach (StandingRank rank in QiStanding.Ranks)
            Assert.Contains(ShopLoot.Reserve, offer => offer.RequiredRank == rank.Number);
    }

    [Fact]
    public void ReserveStockCarriesItsRankCondition()
    {
        ShopOffer offer = ShopLoot.Reserve.First(o => o.RequiredRank == 2);

        Assert.Equal("PLAYER_HAS_MAIL Current cjber.WalnutRoomMissions_Rank_Partner", offer.Condition);
    }
}
