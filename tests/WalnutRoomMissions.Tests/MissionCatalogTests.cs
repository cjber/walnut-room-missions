using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using WalnutRoomMissions;
using Xunit;

public class MissionCatalogTests
{
    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "AGENTS.md")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Repo root not found");
    }

    private static Dictionary<string, string> Translations() =>
        JsonSerializer.Deserialize<Dictionary<string, string>>(
            File.ReadAllText(Path.Combine(RepoRoot(), "WalnutRoomMissions", "i18n", "default.json")))!;

    [Fact]
    public void ShipsTheTwelveDocumentedMissions()
    {
        var expected = new (string Key, string Name, string Duration, int Gems, string ItemId, int Amount, (string Type, int Count)[] Objectives)[]
        {
            ("VolcanicPurge", "Volcanic Purge", "Week", 30, "74", 1, new[] { ("Slay", 150) }),
            ("IridiumHarvest", "Iridium Harvest", "Week", 30, "918", 20, new[] { ("Ship", 300) }),
            ("TropicalAngler", "Tropical Angler", "Week", 25, "GoldenMysteryBox", 2, new[] { ("Fish", 30) }),
            ("ArtisanEmpire", "Artisan Empire", "Week", 40, "337", 10, new[] { ("Ship", 250000) }),
            ("FossilDig", "Bones and Embers", "TwoWeeks", 35, "TreasureTotem", 3, new[] { ("Donate", 100), ("Donate", 50) }),
            ("DeepDive", "Deep Dive", "Week", 50, "74", 2, new[] { ("ReachMineFloor", 200) }),
            ("DiamondRush", "Diamond Rush", "Week", 25, "74", 1, new[] { ("Collect", 15) }),
            ("IslandFeast", "Island Feast", "Week", 20, "GoldenAnimalCracker", 1, new[] { ("Ship", 100) }),
            ("IslandOrchard", "Island Orchard", "Week", 30, "919", 20, new[] { ("Ship", 300) }),
            ("DragonHoard", "Dragon's Hoard", "TwoWeeks", 40, "279", 3, new[] { ("Donate", 10), ("Donate", 20) }),
            ("SerpentHunt", "Serpent Hunt", "Week", 30, "288", 10, new[] { ("Slay", 150) }),
            ("GoldenClutch", "Golden Clutch", "Week", 35, "74", 1, new[] { ("Collect", 20) }),
        };

        Assert.Equal(expected.Length, MissionCatalog.All.Count);
        Dictionary<string, string> translations = Translations();
        for (int i = 0; i < expected.Length; i++)
        {
            var want = expected[i];
            MissionDef mission = MissionCatalog.All[i];
            Assert.Equal(want.Key, mission.Key);
            Assert.Equal(want.Name, translations[mission.NameKey]);
            Assert.Equal(want.Duration, mission.Duration);
            Assert.Equal(want.Gems, mission.Gems);
            Assert.Equal(want.ItemId, mission.Item.ItemId);
            Assert.Equal(want.Amount, mission.Item.Amount);
            Assert.Equal(want.Objectives.Length, mission.Objectives.Count);
            for (int j = 0; j < want.Objectives.Length; j++)
            {
                Assert.Equal(want.Objectives[j].Type, mission.Objectives[j].Type);
                Assert.Equal(want.Objectives[j].Count, mission.Objectives[j].RequiredCount);
            }
        }
    }

    [Fact]
    public void MissionKeysAreUniqueAndPrefixed()
    {
        var ids = MissionCatalog.Every.Select(m => m.OrderId).ToList();
        Assert.Equal(ids.Count, ids.Distinct().Count());
        Assert.All(ids, id => Assert.StartsWith("cjber.WalnutRoomMissions_", id));
        Assert.All(ids, id => Assert.DoesNotContain(':', id));
    }

    [Fact]
    public void MissionsUseVanillaDurationsAndObjectives()
    {
        foreach (MissionDef mission in MissionCatalog.Every)
        {
            Assert.Contains(mission.Duration, MissionCatalog.Durations);
            Assert.NotEmpty(mission.Objectives);
            Assert.All(mission.Objectives, o => Assert.Contains(o.Type, MissionCatalog.ObjectiveTypes));
            Assert.All(mission.Objectives, o => Assert.True(o.RequiredCount > 0));
        }
    }

    [Fact]
    public void EveryMissionGivesGemsAndAnItem()
    {
        Assert.All(MissionCatalog.Every, m => Assert.True(m.Gems > 0));
        Assert.All(MissionCatalog.Every, m => Assert.True(m.Item.Amount > 0));
        Assert.All(MissionCatalog.Every, m => Assert.DoesNotContain("(", m.Item.ItemId));
    }

    [Fact]
    public void TaggedObjectivesHaveTags()
    {
        foreach (ObjectiveDef objective in MissionCatalog.Every.SelectMany(m => m.Objectives).Where(o => o.Type is "Ship" or "Fish" or "Collect" or "Donate"))
        {
            Assert.True(objective.Data.TryGetValue("AcceptedContextTags", out string? tags));
            Assert.False(string.IsNullOrWhiteSpace(tags));
            Assert.DoesNotContain(" ", tags);
        }
    }

    [Fact]
    public void SlayObjectivesNameTargets()
    {
        foreach (ObjectiveDef objective in MissionCatalog.Every.SelectMany(m => m.Objectives).Where(o => o.Type == "Slay"))
            Assert.False(string.IsNullOrWhiteSpace(objective.Data["TargetName"]));
    }

    [Fact]
    public void DonationMissionsUseQiBoxAndWaitForItToBeFree()
    {
        foreach (MissionDef mission in MissionCatalog.Every.Where(m => m.Objectives.Any(o => o.Type == "Donate")))
        {
            string[] tags = mission.RequiredTags.Split(',').Select(tag => tag.Trim()).ToArray();
            Assert.Contains("!dropbox_QiChallengeBox", tags);
            foreach (ObjectiveDef objective in mission.Objectives.Where(o => o.Type == "Donate"))
            {
                Assert.Equal("QiChallengeBox", objective.Data["DropBox"]);
                Assert.Equal("QiNutRoom", objective.Data["DropBoxGameLocation"]);
            }
        }
    }

    [Fact]
    public void NoMissionUsesTheIslandTag()
    {
        // The board paints the island order paper over Qi's dark board for any tag containing "island", which hides the white text.
        foreach (MissionDef mission in MissionCatalog.Every)
            Assert.DoesNotContain("island", mission.RequiredTags);
    }

    [Fact]
    public void OrderTextNamesTheItemRewardOnlyWhenOneIsIncluded()
    {
        foreach (MissionDef mission in MissionCatalog.Every)
        {
            Assert.Equal($"[{mission.TextKey}]", mission.OrderText(includeItemReward: false));
            Assert.Equal($"[{mission.TextKey}] [{mission.RewardKey}]", mission.OrderText(includeItemReward: true));
        }
    }

    [Fact]
    public void ShipmentValueMissionsUseLargeCounts()
    {
        foreach (ObjectiveDef objective in MissionCatalog.Every.SelectMany(m => m.Objectives)
                     .Where(o => o.Data.TryGetValue("UseShipmentValue", out string? v) && v == "true"))
            Assert.True(objective.RequiredCount >= 10000);
    }

    [Fact]
    public void EveryStringKeyIsTranslated()
    {
        Dictionary<string, string> translations = Translations();
        foreach (string key in MissionCatalog.Every.SelectMany(m => m.StringKeys))
        {
            Assert.True(translations.ContainsKey(key), $"Missing translation {key}");
            Assert.False(string.IsNullOrWhiteSpace(translations[key]));
        }
    }

    [Fact]
    public void OrderTextStatesTheDuration()
    {
        Dictionary<string, string> translations = Translations();
        foreach (MissionDef mission in MissionCatalog.Every)
        {
            string stated = mission.Duration switch
            {
                "Week" => "within the week|this week|in a week",
                "TwoWeeks" => "within two weeks",
                "Month" => "before the season ends",
                _ => throw new InvalidOperationException($"No wording known for {mission.Duration}"),
            };
            Assert.Matches(stated, translations[mission.TextKey]);
        }
    }

    [Fact]
    public void TranslationsHaveNoOrphansOrDashes()
    {
        var keys = MissionCatalog.Every.SelectMany(m => m.StringKeys).Concat(QiStanding.StringKeys).Concat(ModTextKeys.All).ToHashSet();
        foreach ((string key, string value) in Translations())
        {
            Assert.Contains(key, keys);
            Assert.DoesNotContain("—", value);
            Assert.DoesNotContain("–", value);
        }
    }

    [Fact]
    public void ObjectiveKeysFollowVanillaPattern()
    {
        MissionDef mission = MissionCatalog.All.First(m => m.Objectives.Count == 2);
        Assert.Equal(
            new[]
            {
                mission.OrderId + "_Name",
                mission.OrderId + "_Text",
                mission.OrderId + "_Reward",
                mission.OrderId + "_Objective_0_Text",
                mission.OrderId + "_Objective_1_Text",
            },
            mission.StringKeys.ToArray());
    }
}
