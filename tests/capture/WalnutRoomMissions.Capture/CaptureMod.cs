using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;
using StardewValley.GameData.SpecialOrders;
using StardewValley.SpecialOrders;
using StardewValley.SpecialOrders.Objectives;
using StardewValley.SpecialOrders.Rewards;

namespace WalnutRoomMissions.Capture;

/// <summary>Test-only SMAPI mod that loads a fixed save, checks every mission against the game's own special order code, opens the real mod menus and saves screenshots on Xvfb.</summary>
public sealed class CaptureMod : Mod
{
    private const string Prefix = "cjber.WalnutRoomMissions_";
    private const string LeftOrderId = Prefix + "DragonHoard";
    private const string RightOrderId = Prefix + "SerpentHunt";
    private const int ExpectedMissions = 12;

    private readonly string? saveSlot = Environment.GetEnvironmentVariable("WR_CAPTURE_SAVE");
    private readonly string? outputDir = Environment.GetEnvironmentVariable("WR_CAPTURE_OUT");

    /// <summary>A floor tile in front of the special orders board in the Walnut Room.</summary>
    private const int WarpX = 7;
    private const int WarpY = 8;

    private int settleAttempts;
    private DateTime titleSeenAt;
    private bool loadRequested;
    private bool saveLoaded;
    private int step;
    private DateTime stepAt;

    public override void Entry(IModHelper helper)
    {
        helper.Events.GameLoop.GameLaunched += (_, _) => this.Monitor.Log($"capture mode started (save={this.saveSlot ?? "none"})", LogLevel.Info);
        helper.Events.GameLoop.SaveLoaded += (_, _) =>
        {
            this.saveLoaded = true;
            this.step = 0;
            this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(5);
            this.Monitor.Log($"save loaded; location={Game1.currentLocation?.NameOrUniqueName} tile={Game1.player.TilePoint.X},{Game1.player.TilePoint.Y}", LogLevel.Info);
        };
        helper.Events.GameLoop.UpdateTicked += (_, _) => this.OnUpdateTicked();
    }

    private void OnUpdateTicked()
    {
        if (!this.loadRequested && this.saveSlot is not null && Game1.activeClickableMenu is TitleMenu)
        {
            if (this.titleSeenAt == default)
                this.titleSeenAt = DateTime.UtcNow;
            if (DateTime.UtcNow - this.titleSeenAt < TimeSpan.FromSeconds(3))
                return;
            this.loadRequested = true;
            this.Monitor.Log($"loading save {this.saveSlot}", LogLevel.Info);
            Game1.exitActiveMenu();
            SaveGame.Load(this.saveSlot);
            return;
        }

        if (!this.saveLoaded || DateTime.UtcNow < this.stepAt)
            return;

        try
        {
            this.RunStep();
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"capture step {this.step} failed: {ex}", LogLevel.Error);
            Environment.Exit(1);
        }
    }

    private void RunStep()
    {
        switch (this.step)
        {
            case 0:
                this.VerifyMissions();
                this.PrepareWorld();
                this.step = 1;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(4);
                break;
            case 1:
                if (!this.InWalnutRoom())
                {
                    this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                    break;
                }
                this.OpenBoard();
                this.step = 2;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                break;
            case 2:
                this.TakeScreenshot("qi-board");
                this.CloseMenu();
                this.step = 3;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                break;
            case 3:
                this.OpenShop();
                this.step = 4;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                break;
            case 4:
                this.TakeScreenshot("qi-shop");
                this.CloseMenu();
                this.step = 5;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                break;
            case 5:
                this.OpenConfigMenu();
                this.step = 6;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                break;
            case 6:
                this.TakeScreenshot("gmcm-settings");
                this.CloseMenu();
                this.step = 7;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                break;
            case 7:
                this.Monitor.Log("capture complete", LogLevel.Info);
                this.step = 8;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                break;
            case 8:
                Environment.Exit(0);
                break;
        }
    }

    private void PrepareWorld()
    {
        Game1.timeOfDay = 1000;
        Game1.options.showMenuBackground = false;
        Game1.options.showClearBackgrounds = true;
        Game1.options.snappyMenus = false;
        Game1.options.gamepadControls = false;
        Game1.isRaining = false;
        Game1.isSnowing = false;
        Game1.isLightning = false;
        Game1.isDebrisWeather = false;
        Game1.player.QiGems = 120;

        Game1.player.team.availableSpecialOrders.RemoveWhere(order => order.orderType.Value == "Qi");
        Game1.player.team.acceptedSpecialOrderTypes.Remove("Qi");
        Game1.player.team.availableSpecialOrders.Add(SpecialOrder.GetSpecialOrder(LeftOrderId, 101));
        Game1.player.team.availableSpecialOrders.Add(SpecialOrder.GetSpecialOrder(RightOrderId, 202));

        Game1.warpFarmer("QiNutRoom", WarpX, WarpY, 0);

        this.Monitor.Log($"prepared world at QiNutRoom {WarpX},{WarpY} time={Game1.timeOfDay} qiGems={Game1.player.QiGems}", LogLevel.Info);
    }

    /// <summary>Skip the first-visit cutscene and warp back until the player stands in the Walnut Room with no event running.</summary>
    private bool InWalnutRoom()
    {
        if (++this.settleAttempts > 10)
            throw new InvalidOperationException($"could not settle in the Walnut Room (location={Game1.currentLocation?.NameOrUniqueName}, event={Game1.CurrentEvent?.id})");

        if (Game1.CurrentEvent is { } current)
        {
            this.Monitor.Log($"skipping event {current.id}", LogLevel.Info);
            current.skipEvent();
            return false;
        }

        if (Game1.currentLocation?.Name != "QiNutRoom")
        {
            if (!Game1.isWarping)
                Game1.warpFarmer("QiNutRoom", WarpX, WarpY, 0);
            return false;
        }

        return !Game1.isWarping;
    }

    private void OpenBoard()
    {
        Game1.setMousePositionRaw(1590, 890);
        Game1.activeClickableMenu = new SpecialOrdersBoard("Qi");
        if (Game1.activeClickableMenu is SpecialOrdersBoard board)
        {
            this.Monitor.Log($"opened board left={board.leftOrder?.GetName() ?? "none"} text={board.leftOrder?.GetDescription() ?? ""}", LogLevel.Info);
            this.Monitor.Log($"opened board right={board.rightOrder?.GetName() ?? "none"} text={board.rightOrder?.GetDescription() ?? ""}", LogLevel.Info);
        }
        else
        {
            this.Monitor.Log("board menu did not open", LogLevel.Error);
        }
    }

    private void OpenShop()
    {
        Game1.setMousePositionRaw(1590, 890);
        bool opened = Utility.TryOpenShopMenu("QiGemShop", null, true);
        if (opened && Game1.activeClickableMenu is ShopMenu shop)
        {
            this.Monitor.Log($"opened shop items={shop.forSale.Count} currency={shop.currency}", LogLevel.Info);
            foreach (ISalable item in shop.forSale)
            {
                shop.itemPriceAndStock.TryGetValue(item, out ItemStockInformation? stock);
                string trade = stock?.TradeItem != null ? $" trade={stock.TradeItem}x{stock.TradeItemCount}" : "";
                this.Monitor.Log($"  shop item {item.Name} price={stock?.Price}{trade}", LogLevel.Info);
            }
            for (int i = 0; i < 30; i++)
                shop.receiveScrollWheelAction(-1);
            this.Monitor.Log($"shop scrolled to index={shop.currentItemIndex}", LogLevel.Info);
        }
        else
        {
            this.Monitor.Log($"shop menu did not open (opened={opened}, menu={Game1.activeClickableMenu?.GetType().Name ?? "none"})", LogLevel.Error);
        }
    }

    private void OpenConfigMenu()
    {
        Game1.setMousePositionRaw(1590, 890);
        IGenericModConfigMenuApi? configMenu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
        IManifest? mod = this.Helper.ModRegistry.Get("cjber.WalnutRoomMissions")?.Manifest;
        if (configMenu is null || mod is null)
        {
            this.Monitor.Log($"cannot open config menu (gmcm={configMenu is not null}, mod={mod is not null})", LogLevel.Error);
            return;
        }
        configMenu.OpenModMenu(mod);
        this.Monitor.Log("opened config menu", LogLevel.Info);
    }

    private void CloseMenu()
    {
        Game1.exitActiveMenu();
        Game1.activeClickableMenu = null;
    }

    /// <summary>Build every mission through the game's own special order code and fail the run on anything a player would see broken.</summary>
    private void VerifyMissions()
    {
        Dictionary<string, SpecialOrderData> data = DataLoader.SpecialOrders(Game1.content);
        var problems = new List<string>();

        foreach ((string id, SpecialOrderData order) in data.Where(p => p.Value.OrderType == "Qi" && !p.Key.StartsWith(Prefix)))
            this.Monitor.Log($"vanilla Qi order {id}: {SpecialOrder.GetSpecialOrder(id, 1)?.GetName()} | {string.Join(" / ", order.Objectives.Select(o => $"{o.Type} {o.RequiredCount}"))}", LogLevel.Info);

        List<string> ids = data.Keys.Where(id => id.StartsWith(Prefix)).ToList();
        if (ids.Count != ExpectedMissions)
            problems.Add($"expected {ExpectedMissions} missions in Data/SpecialOrders, found {ids.Count}");

        foreach (string id in ids)
        {
            SpecialOrder? order = SpecialOrder.GetSpecialOrder(id, 7);
            if (order is null)
            {
                problems.Add($"{id}: the game could not build the order");
                continue;
            }

            var texts = new List<string> { order.GetName(), order.GetDescription() };
            texts.AddRange(order.GetObjectiveDescriptions());
            foreach (string text in texts)
            {
                if (string.IsNullOrWhiteSpace(text) || text.Contains('[') || text.Contains("Placeholder"))
                    problems.Add($"{id}: unresolved text '{text}'");
            }

            if (order.objectives.Count != data[id].Objectives.Count)
                problems.Add($"{id}: {order.objectives.Count} objectives loaded, {data[id].Objectives.Count} defined");
            foreach (OrderObjective objective in order.objectives)
            {
                if (objective.GetMaxCount() <= 0)
                    problems.Add($"{id}: objective '{objective.GetDescription()}' has no target count");
            }

            foreach (SpecialOrderObjectiveData objective in data[id].Objectives)
            {
                if (objective.Data == null || !objective.Data.TryGetValue("AcceptedContextTags", out string? tags))
                    continue;
                foreach (string tag in tags.Split(',', '/').Select(t => t.Trim().TrimStart('!')))
                {
                    if (tag.StartsWith("id_o_") && !ItemRegistry.Exists("(O)" + tag["id_o_".Length..]))
                        problems.Add($"{id}: objective tag {tag} names an item that does not exist");
                }
            }

            int gems = order.rewards.OfType<GemsReward>().Sum(r => r.amount.Value);
            if (gems <= 0)
                problems.Add($"{id}: no Qi Gem reward");
            var items = order.rewards.OfType<ObjectReward>().ToList();
            if (items.Count != 1)
                problems.Add($"{id}: expected one item reward, found {items.Count}");
            foreach (ObjectReward reward in items)
            {
                if (!ItemRegistry.Exists("(O)" + reward.itemKey.Value) || reward.amount.Value <= 0)
                    problems.Add($"{id}: item reward {reward.itemKey.Value} x{reward.amount.Value} is not a real item stack");
            }

            string itemText = string.Join(", ", items.Select(r => $"{RewardName(r)} x{r.amount.Value}"));
            this.Monitor.Log($"mission {id}: {order.GetName()} | {gems} gems + {itemText} | {order.GetDescription()} | {string.Join(" / ", order.GetObjectiveDescriptions())}", LogLevel.Info);
        }

        if (problems.Count > 0)
        {
            foreach (string problem in problems)
                this.Monitor.Log($"mission check failed: {problem}", LogLevel.Error);
            Environment.Exit(1);
        }

        this.Monitor.Log($"mission check passed: {ids.Count} missions", LogLevel.Info);

        static string RewardName(ObjectReward reward) => ItemRegistry.GetDataOrErrorItem("(O)" + reward.itemKey.Value).DisplayName;
    }

    private void TakeScreenshot(string name)
    {
        try
        {
            string dir = !string.IsNullOrEmpty(this.outputDir) ? this.outputDir : Path.Combine(Environment.CurrentDirectory, "docs", "screenshots");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, name + ".png");
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = "import",
                ArgumentList = { "-window", "root", path },
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true
            });
            if (process is null)
            {
                this.Monitor.Log("failed to start import", LogLevel.Error);
                return;
            }
            process.WaitForExit(10000);
            if (process.ExitCode == 0)
                this.Monitor.Log($"saved screenshot {path}", LogLevel.Info);
            else
                this.Monitor.Log($"import failed: {process.StandardError.ReadToEnd()}", LogLevel.Error);
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"screenshot failed: {ex}", LogLevel.Error);
        }
    }
}
