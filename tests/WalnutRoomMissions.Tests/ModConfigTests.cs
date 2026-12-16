using WalnutRoomMissions;
using Xunit;

public class ModConfigTests
{
    [Fact]
    public void DefaultsMatchTheDocumentedConfig()
    {
        var config = new ModConfig();
        Assert.True(config.AddMissions);
        Assert.Equal(1.5f, config.GemRewardMultiplier);
        Assert.True(config.ItemRewards);
        Assert.True(config.AddShopLoot);
    }
}
