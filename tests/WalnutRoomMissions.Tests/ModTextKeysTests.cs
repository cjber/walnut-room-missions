using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using WalnutRoomMissions;
using Xunit;

public class ModTextKeysTests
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
    public void KeysAreUniqueAndNamespaced()
    {
        Assert.NotEmpty(ModTextKeys.All);
        Assert.Equal(ModTextKeys.All.Count, ModTextKeys.All.Distinct().Count());
        Assert.All(ModTextKeys.All, key => Assert.True(key.StartsWith("config.") || key.StartsWith("command.")));
    }

    [Fact]
    public void EveryKeyHasText()
    {
        Dictionary<string, string> translations = Translations();
        foreach (string key in ModTextKeys.All)
        {
            Assert.True(translations.ContainsKey(key), $"Missing translation {key}");
            Assert.False(string.IsNullOrWhiteSpace(translations[key]));
        }
    }
}
