using WalnutRoomMissions;
using Xunit;

public class ConfigRulesTests
{
    [Fact]
    public void LeavesValidConfigAlone()
    {
        var config = new ModConfig { GemRewardMultiplier = 2.5f };

        Assert.False(ConfigRules.Normalize(config));
        Assert.Equal(2.5f, config.GemRewardMultiplier);
    }

    [Theory]
    [InlineData(-3f, 0f)]
    [InlineData(25f, 10f)]
    [InlineData(float.NaN, 1f)]
    [InlineData(float.PositiveInfinity, 1f)]
    public void ClampsMultiplierAndReportsChange(float input, float expected)
    {
        var config = new ModConfig { GemRewardMultiplier = input };

        Assert.True(ConfigRules.Normalize(config));
        Assert.Equal(expected, config.GemRewardMultiplier);
    }

    [Fact]
    public void StopsReportingChangeOnceNormalized()
    {
        var config = new ModConfig { GemRewardMultiplier = 99f };

        Assert.True(ConfigRules.Normalize(config));
        Assert.False(ConfigRules.Normalize(config));
        Assert.Equal(10f, config.GemRewardMultiplier);
    }
}
