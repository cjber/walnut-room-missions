using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;
using StardewValley.SpecialOrders;

namespace WalnutRoomMissions.Capture;

/// <summary>Test-only SMAPI mod that loads a fixed save, opens the real mod menus and saves screenshots on Xvfb.</summary>
public sealed class CaptureMod : Mod
{
    private const string VolcanicPurgeId = "cjber.WalnutRoomMissions_VolcanicPurge";
    private const string ArtisanEmpireId = "cjber.WalnutRoomMissions_ArtisanEmpire";

    private readonly string? saveSlot = Environment.GetEnvironmentVariable("WR_CAPTURE_SAVE");
    private readonly string? outputDir = Environment.GetEnvironmentVariable("WR_CAPTURE_OUT");
    private readonly string? textureDir = Environment.GetEnvironmentVariable("WR_CAPTURE_TEXTURES");

    private DateTime titleSeenAt;
    private bool loadRequested;
    private bool saveLoaded;
    private bool texturesDumped;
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
                this.PrepareWorld();
                this.step = 1;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(4);
                break;
            case 1:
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

        if (!this.texturesDumped)
        {
            this.texturesDumped = true;
            if (this.textureDir is not null)
            {
                this.DumpTexture("Maps/springobjects", "springobjects");
                this.DumpTexture("Characters/MrQi", "MrQi");
            }
        }

        Game1.player.team.availableSpecialOrders.RemoveWhere(order => order.orderType.Value == "Qi");
        Game1.player.team.acceptedSpecialOrderTypes.Remove("Qi");
        Game1.player.team.availableSpecialOrders.Add(SpecialOrder.GetSpecialOrder(VolcanicPurgeId, 101));
        Game1.player.team.availableSpecialOrders.Add(SpecialOrder.GetSpecialOrder(ArtisanEmpireId, 202));

        Game1.warpFarmer("Town", 46, 57, 1);
        Game1.player.FacingDirection = 1;

        this.Monitor.Log($"prepared world at Town 46,57 time={Game1.timeOfDay} qiGems={Game1.player.QiGems}", LogLevel.Info);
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

    private void DumpTexture(string assetName, string fileName)
    {
        if (string.IsNullOrEmpty(this.textureDir))
            return;

        try
        {
            Directory.CreateDirectory(this.textureDir);
            Texture2D texture = this.Helper.GameContent.Load<Texture2D>(assetName);
            string path = Path.Combine(this.textureDir, fileName + ".png");
            using FileStream stream = File.Create(path);
            texture.SaveAsPng(stream, texture.Width, texture.Height);
            this.Monitor.Log($"saved texture {path} ({texture.Width}x{texture.Height})", LogLevel.Info);
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"texture dump failed: {ex}", LogLevel.Error);
        }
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
