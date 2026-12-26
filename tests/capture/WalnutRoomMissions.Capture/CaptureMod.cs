using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.SpecialOrders;
using StardewValley.Internal;
using StardewValley.Inventories;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewValley.SpecialOrders;
using StardewValley.SpecialOrders.Objectives;
using StardewValley.SpecialOrders.Rewards;

namespace WalnutRoomMissions.Capture;

/// <summary>Test-only SMAPI mod that starts a fresh new game, checks every mission against the game's own special order code, opens Qi's board and shop and saves screenshots on Xvfb.</summary>
public sealed class CaptureMod : Mod
{
    private const string Prefix = "cjber.WalnutRoomMissions_";
    private const string LeftOrderId = Prefix + "DragonHoard";
    private const string RightOrderId = Prefix + "SerpentHunt";
    private const string ContractLeftId = Prefix + "SlayerContract";
    private const string ContractRightId = Prefix + "GrowerContract";
    private static readonly string[] RankKeys = { "Regular", "Partner", "Insider" };
    private static readonly string[] ContractKeys = { "SlayerContract", "GrowerContract", "CollectorContract" };
    private static readonly string[] MissionKeys =
    {
        "VolcanicPurge", "IridiumHarvest", "TropicalAngler", "ArtisanEmpire", "FossilDig", "DeepDive",
        "DiamondRush", "IslandFeast", "IslandOrchard", "DragonHoard", "SerpentHunt", "GoldenClutch",
    };
    private static readonly string[] SundayMissions = { "DragonHoard", "IslandOrchard", "IslandFeast" };
    private static readonly string[] MondayMissions = { "SerpentHunt", "GoldenClutch", "VolcanicPurge" };
    private const int ExpectedMissions = 15;
    private const string MegaBombId = "(O)288";

    private readonly string? outputDir = Environment.GetEnvironmentVariable("WR_CAPTURE_OUT");

    /// <summary>A floor tile in front of the special orders board in the Walnut Room.</summary>
    private const int WarpX = 7;
    private const int WarpY = 8;

    private int settleAttempts;
    private int attempts;
    private bool endOfNightSeen;
    private bool deterministicRoll;
    private List<string> overnightOffers = new();
    private DateTime titleSeenAt;
    private bool worldRequested;
    private bool worldReady;
    private int step;
    private DateTime stepAt;

    public override void Entry(IModHelper helper)
    {
        helper.Events.GameLoop.GameLaunched += (_, _) => this.Monitor.Log("capture mode started", LogLevel.Info);
        helper.Events.GameLoop.UpdateTicked += (_, _) => this.OnUpdateTicked();
        helper.Events.Content.AssetRequested += this.OnAssetRequested;
        helper.Events.Display.Rendering += (_, _) =>
        {
            Game1.mouseCursorTransparency = 0f;
            Game1.setMousePositionRaw(400, 2);
            if (this.viewOrigin is { } origin)
            {
                this.savedViewport = (Game1.viewport.X, Game1.viewport.Y);
                Game1.viewport.X = origin.X;
                Game1.viewport.Y = origin.Y;
            }
        };
        helper.Events.Display.Rendered += (_, _) =>
        {
            if (this.savedViewport is { } saved)
            {
                Game1.viewport.X = saved.X;
                Game1.viewport.Y = saved.Y;
                this.savedViewport = null;
            }
        };
    }

    private void OnWorldReady()
    {
        this.step = 0;
        this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(5);
        this.Monitor.Log($"world ready; location={Game1.currentLocation?.NameOrUniqueName} tile={Game1.player.TilePoint.X},{Game1.player.TilePoint.Y} day={Game1.dayOfMonth} {Game1.season}", LogLevel.Info);
    }

    private Options? titleOptions;

    /// <summary>Starts a fresh single-player game with an invented farmer, the way the title menu does after character creation, and never writes a save.</summary>
    private void CreateWorld(TitleMenu title)
    {
        this.Monitor.Log("creating a new world", LogLevel.Info);
        this.titleOptions = Game1.options;
        Game1.player.Name = Game1.player.displayName = "Ada";
        Game1.player.farmName.Value = "Juniper";
        Game1.player.favoriteThing.Value = "Tea";
        Game1.player.isCustomized.Value = true;
        // The game shows its new-player button hints once per player, tracked by these mail flags.
        Game1.player.mailReceived.Add("button_tut_1");
        Game1.player.mailReceived.Add("button_tut_2");
        Game1.whichFarm = 0;
        Game1.startingGameSeed = 424242UL;
        title.createdNewCharacter(skipIntro: true);
        Game1.saveOnNewDay = false;
    }

    private void OnUpdateTicked()
    {
        if (!this.worldRequested && Game1.activeClickableMenu is TitleMenu title)
        {
            if (this.titleSeenAt == default)
                this.titleSeenAt = DateTime.UtcNow;
            if (DateTime.UtcNow - this.titleSeenAt < TimeSpan.FromSeconds(3))
                return;
            this.worldRequested = true;
            this.CreateWorld(title);
            return;
        }

        if (this.worldRequested && !this.worldReady && Context.IsWorldReady && Game1.activeClickableMenu is null && !Game1.fadeToBlack && Game1.fadeToBlackAlpha <= 0f)
        {
            this.worldReady = true;
            Game1.options = this.titleOptions!;
            this.OnWorldReady();
        }

        if (!this.worldReady || DateTime.UtcNow < this.stepAt)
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

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (!this.deterministicRoll || !e.NameWithoutLocale.IsEquivalentTo("Data/SpecialOrders"))
            return;
        e.Edit(asset =>
        {
            IDictionary<string, SpecialOrderData> orders = asset.AsDictionary<string, SpecialOrderData>().Data;
            foreach (KeyValuePair<string, SpecialOrderData> entry in orders)
            {
                string id = entry.Key;
                SpecialOrderData order = entry.Value;
                if (order.OrderType != "Qi")
                    continue;
                bool pinned = id == Prefix + "TropicalAngler" || ContractKeys.Any(key => id == Prefix + key);
                if (!pinned)
                    order.Condition = "FALSE";
            }
        }, (AssetEditPriority)(AssetEditPriority.Late + 1));
    }

    private void RunStep()
    {
        switch (this.step)
        {
            case 0:
                this.VerifyMissions();
                this.StartSunday();
                this.step = 100;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                break;
            case 100:
                this.FinishSunday();
                break;
            case 110:
                this.WaitForMorning(8, 120);
                break;
            case 120:
                this.StartMondayView();
                break;
            case 121:
                this.WaitForMondayView();
                break;
            case 122:
                this.FinishMondayBoard();
                break;
            case 123:
                this.OpenRegularLetter();
                break;
            case 124:
                this.TakeRegularGiftAndStartMondayMissions();
                break;
            case 125:
                this.FinishMondayMissions();
                break;
            case 130:
                this.WaitForMorning(9, 131);
                break;
            case 131:
                this.VerifyTuesday();
                break;
            case 1:
                if (!this.InWalnutRoom())
                {
                    this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                    break;
                }
                this.StandAtBoard();
                this.step = 2;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(4);
                break;
            case 2:
                this.RequireClearFrame();
                this.TakeScreenshot("qi-room");
                // A smaller menu leaves the room around the board in frame, which is the composed lead.
                this.SetUiScale(0.7f);
                this.OpenBoard();
                this.step = 3;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                break;
            case 3:
                this.TakeScreenshot("qi-board");
                this.CloseMenu();
                this.SetUiScale(1f);
                this.step = 4;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                break;
            case 4:
                this.OpenShop();
                this.step = 5;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                break;
            case 5:
                this.RequireShopStock(reserve: false);
                this.TakeScreenshot("qi-shop");
                this.CloseMenu();
                this.GrantRanks();
                this.OpenBoard();
                this.step = 6;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                break;
            case 6:
                this.TakeScreenshot("qi-contracts");
                this.CloseMenu();
                this.step = 7;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                break;
            case 7:
                this.OpenLetter();
                this.step = 8;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                break;
            case 8:
                this.TakeScreenshot("qi-letter");
                this.CloseMenu();
                this.step = 9;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                break;
            case 9:
                this.OpenShop();
                this.step = 10;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
                break;
            case 10:
                this.RequireShopStock(reserve: true);
                this.TakeScreenshot("qi-reserve");
                this.CloseMenu();
                this.step = 11;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                break;
            case 11:
                this.Monitor.Log("capture complete", LogLevel.Info);
                this.step = 12;
                this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
                break;
            case 12:
                Environment.Exit(0);
                break;
        }
    }

    /// <summary>The gate a rank puts on contracts: closed with no missions completed, then open at 3, 6 and 9 non-contract missions, checked at every tally.</summary>
    private void VerifyGating()
    {
        var problems = new List<string>();
        for (int completed = 0; completed <= MissionKeys.Length; completed++)
        {
            if (completed > 0)
                Game1.player.team.completedSpecialOrders.Add(Prefix + MissionKeys[completed - 1]);

            for (int contract = 0; contract < ContractKeys.Length; contract++)
            {
                string? condition = DataLoader.SpecialOrders(Game1.content)[Prefix + ContractKeys[contract]].Condition;
                bool open = GameStateQuery.CheckConditions(condition);
                if (open != completed >= (contract + 1) * 3)
                    problems.Add($"{ContractKeys[contract]} is {(open ? "open" : "closed")} with {completed} missions completed");
            }
        }

        this.ResetStanding();
        this.FailOnProblems("contract gating check", problems);
        this.Monitor.Log("contract gating check passed", LogLevel.Info);
    }

    private void StartSunday()
    {
        Game1.dayOfMonth = 7;
        Game1.stats.DaysPlayed = 7;
        // The shipped goods earn enough to start Demetrius's farm cave event on the way to the mailbox.
        Game1.player.eventsSeen.Add("65");
        this.AcceptMissions(SundayMissions, 10);
    }

    private void FinishSunday()
    {
        FinishOrder(RequireOrder(Prefix + "DragonHoard"));

        IInventory shippingBin = Game1.getFarm().getShippingBin(Game1.player);
        shippingBin.Add(ItemRegistry.Create("(O)91", 300));
        shippingBin.Add(ItemRegistry.Create("(O)194", 100));

        if (Game1.player.team.completedSpecialOrders.Count != 1 || !Game1.player.team.completedSpecialOrders.Contains(Prefix + "DragonHoard"))
            throw new InvalidOperationException($"expected only DragonHoard completed before sleeping, found {string.Join(", ", Game1.player.team.completedSpecialOrders)}");

        this.deterministicRoll = true;
        this.Helper.GameContent.InvalidateCache("Data/SpecialOrders");
        this.endOfNightSeen = false;
        this.attempts = 0;
        Game1.NewDay(0f);
        this.step = 110;
        this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(250);
    }

    private void WaitForMorning(int day, int nextStep)
    {
        if (++this.attempts > 240)
            throw new InvalidOperationException($"overnight to day {day} did not settle (day={Game1.dayOfMonth}, menu={Game1.activeClickableMenu?.GetType().Name ?? "none"}, endOfNight={Game1.showingEndOfNightStuff}, fade={Game1.fadeToBlack}, alpha={Game1.fadeToBlackAlpha}, globalFade={Game1.globalFade})");

        if (Game1.showingEndOfNightStuff || Game1.activeClickableMenu is ShippingMenu)
            this.endOfNightSeen = true;

        if (Game1.activeClickableMenu is ShippingMenu shipping)
        {
            shipping.receiveLeftClick(shipping.okButton.bounds.Center.X, shipping.okButton.bounds.Center.Y);
            this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(250);
            return;
        }

        if (this.endOfNightSeen && !Game1.showingEndOfNightStuff && Game1.dayOfMonth == day && Game1.activeClickableMenu is null && !Game1.fadeToBlack && Game1.fadeToBlackAlpha <= 0f && !Game1.globalFade && !Game1.isWarping)
        {
            this.attempts = 0;
            this.step = nextStep;
            this.stepAt = DateTime.UtcNow;
            return;
        }

        this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(250);
    }

    private void StartMondayView()
    {
        // Opening the board rolls it when it is empty, so record what the night itself put there.
        this.overnightOffers = Game1.player.team.availableSpecialOrders.Select(order => order.questKey.Value).ToList();
        // The new farm's own mail would hide whether Qi wrote.
        Game1.player.mailbox.RemoveWhere(id => !id.StartsWith(Prefix));
        this.PrepareCaptureWindow();
        this.SetUiScale(1f);
        Microsoft.Xna.Framework.Point mailbox = Game1.player.getMailboxPosition();
        Game1.warpFarmer("Farm", mailbox.X, mailbox.Y + 1, 0);
        this.attempts = 0;
        this.step = 121;
        this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
    }

    private void WaitForMondayView()
    {
        if (++this.attempts > 20)
            throw new InvalidOperationException($"could not settle at the farm mailbox (location={Game1.currentLocation?.NameOrUniqueName}, warping={Game1.isWarping}, event={Game1.CurrentEvent?.id})");

        if (Game1.currentLocation?.Name != "Farm" || Game1.isWarping || Game1.fadeToBlack || Game1.fadeToBlackAlpha > 0f || Game1.globalFade || Game1.activeClickableMenu is not null || Game1.CurrentEvent is not null)
        {
            if (Game1.CurrentEvent is { } current)
            {
                this.Monitor.Log($"skipping event {current.id}", LogLevel.Info);
                current.skipEvent();
            }
            else if (Game1.currentLocation?.Name != "Farm" && !Game1.isWarping)
            {
                Microsoft.Xna.Framework.Point mailbox = Game1.player.getMailboxPosition();
                Game1.warpFarmer("Farm", mailbox.X, mailbox.Y + 1, 0);
            }
            this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(500);
            return;
        }

        this.TakeScreenshot("proof-monday-mailbox");
        this.OpenBoard();
        this.step = 122;
        this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(3);
    }

    private void FinishMondayBoard()
    {
        this.TakeScreenshot("proof-monday-board");
        this.CloseMenu();
        this.VerifyMonday();
        this.deterministicRoll = false;
        this.Helper.GameContent.InvalidateCache("Data/SpecialOrders");
        this.step = 123;
        this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(500);
    }

    private void VerifyMonday()
    {
        var problems = new List<string>();
        if (Game1.dayOfMonth != 8)
            problems.Add($"expected day 8, was day {Game1.dayOfMonth}");
        foreach (string key in SundayMissions)
        {
            if (!Game1.player.team.completedSpecialOrders.Contains(Prefix + key))
                problems.Add($"{key} is not completed");
        }
        if (!Game1.player.mailReceived.Contains(Prefix + "Rank_Regular"))
            problems.Add("the Regular rank flag is not set");
        int regularCount = Game1.player.mailbox.Count(id => id == Prefix + "Letter_Regular");
        if (regularCount != 1)
            problems.Add($"expected Letter_Regular once in the mailbox, found {regularCount}");
        if (!this.overnightOffers.Contains(Prefix + "SlayerContract"))
            problems.Add("SlayerContract is not on the Qi board");
        foreach (string key in ContractKeys.Skip(1))
        {
            if (this.overnightOffers.Contains(Prefix + key))
                problems.Add($"{key} is on the Qi board");
        }
        if (Game1.player.mailReceived.Contains(Prefix + "Rank_Partner"))
            problems.Add("the Partner rank flag is already set");
        List<string> stock = ShopBuilder.GetShopStock("QiGemShop").Keys.Select(item => item.QualifiedItemId).ToList();
        if (!stock.Contains("(O)749"))
            problems.Add("the Regular reserve stock (Omni Geode) is not in Qi's shop");
        if (stock.Contains("(O)279"))
            problems.Add("the Partner reserve stock (Magic Rock Candy) is already in Qi's shop");

        this.FailOnProblems("standing check", problems);
        this.Monitor.Log("Monday check passed: the Regular letter arrived and Slayer's Contract and the reserve stock are on offer", LogLevel.Info);
    }

    private void OpenRegularLetter()
    {
        Game1.currentLocation.mailbox();
        this.step = 124;
        this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(2);
    }

    private void TakeRegularGiftAndStartMondayMissions()
    {
        if (Game1.activeClickableMenu is not LetterViewerMenu letter || letter.mailTitle != Prefix + "Letter_Regular")
            throw new InvalidOperationException($"the mailbox did not open the Regular letter (menu={Game1.activeClickableMenu?.GetType().Name ?? "none"})");
        this.TakeScreenshot("proof-monday-letter");
        Microsoft.Xna.Framework.Point gift = letter.itemsToGrab.Single().bounds.Center;
        letter.receiveLeftClick(gift.X, gift.Y);
        letter.exitThisMenu();
        int bombs = Game1.player.Items.CountId(MegaBombId);
        if (bombs != 5)
            throw new InvalidOperationException($"expected 5 Mega Bombs from the Regular letter, found {bombs}");
        this.Monitor.Log("Regular gift check passed: 5 Mega Bombs taken from the letter", LogLevel.Info);
        this.AcceptMissions(MondayMissions, 20);
        Game1.warpFarmer("FarmHouse", 3, 11, 0);
        this.step = 125;
        this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(4);
    }

    private void FinishMondayMissions()
    {
        if (Game1.currentLocation is not FarmHouse home)
            throw new InvalidOperationException($"the farmer is not home (location={Game1.currentLocation?.NameOrUniqueName})");
        foreach (string key in MondayMissions)
            FinishOrder(RequireOrder(Prefix + key));
        foreach (string key in MondayMissions)
        {
            if (!Game1.player.team.completedSpecialOrders.Contains(Prefix + key))
                throw new InvalidOperationException($"{key} did not complete before sleeping");
        }
        if (Game1.player.mailReceived.Contains(Prefix + "Rank_Partner") || Game1.player.mailbox.Contains(Prefix + "Letter_Partner"))
            throw new InvalidOperationException("the Partner rank arrived the same day, before sleeping");
        this.endOfNightSeen = false;
        this.attempts = 0;
        // The game only starts the night for a farmer in bed.
        Game1.player.setTileLocation(home.GetPlayerBedSpot().ToVector2());
        Game1.player.isInBed.Value = true;
        Game1.NewDay(0f);
        this.step = 130;
        this.stepAt = DateTime.UtcNow + TimeSpan.FromMilliseconds(250);
    }

    private void VerifyTuesday()
    {
        var problems = new List<string>();
        int partnerCount = Game1.player.mailbox.Count(id => id == Prefix + "Letter_Partner");
        if (partnerCount != 1)
            problems.Add($"expected Letter_Partner once in the mailbox, found {partnerCount}");
        if (Game1.player.mailbox.Contains(Prefix + "Letter_Regular"))
            problems.Add("Letter_Regular is still in the mailbox");
        // 5 from the Regular letter and 10 from Serpent Hunt; a second gift would add 5.
        int bombs = Game1.player.Items.CountId(MegaBombId);
        if (bombs != 15)
            problems.Add($"expected 15 Mega Bombs, found {bombs}");
        if (Game1.player.mailForTomorrow.Contains(Prefix + "Letter_Regular"))
            problems.Add("Letter_Regular is still in mailForTomorrow");
        if (!Game1.player.mailReceived.Contains(Prefix + "Rank_Partner"))
            problems.Add("the Partner rank flag is not set");
        if (Game1.player.mailReceived.Contains(Prefix + "Rank_Insider"))
            problems.Add("the Insider rank flag is already set");

        this.FailOnProblems("standing check", problems);
        this.Monitor.Log("standing check passed: the Regular letter was opened, the board rolled Slayer's Contract, and three more missions made a Partner and Qi wrote", LogLevel.Info);
        this.ResetStanding();
        this.VerifyGating();
        this.settleAttempts = 0;
        this.PrepareWorld();
        this.step = 1;
        this.stepAt = DateTime.UtcNow + TimeSpan.FromSeconds(4);
    }

    private void FailOnProblems(string check, List<string> problems)
    {
        if (problems.Count == 0)
            return;
        foreach (string problem in problems)
            this.Monitor.Log($"{check} failed: {problem}", LogLevel.Error);
        Environment.Exit(1);
    }

    private void AcceptMissions(string[] keys, int baseSeed)
    {
        for (int i = 0; i < keys.Length; i++)
        {
            string id = Prefix + keys[i];
            SpecialOrder order = SpecialOrder.GetSpecialOrder(id, baseSeed + i);
            if (order is null)
                throw new InvalidOperationException($"could not build special order {id}");
            Game1.player.team.specialOrders.Add(order);
        }
    }

    private static SpecialOrder RequireOrder(string key)
    {
        foreach (SpecialOrder order in Game1.player.team.specialOrders)
        {
            if (order.questKey.Value == key)
                return order;
        }
        throw new InvalidOperationException($"special order {key} is not active");
    }

    private static void FinishOrder(SpecialOrder order)
    {
        foreach (OrderObjective objective in order.objectives)
            objective.SetCount(objective.GetMaxCount());
        order.ConfirmCompleteDonations();
    }

    private void ResetStanding()
    {
        foreach (string rank in RankKeys)
        {
            Game1.player.mailReceived.Remove(Prefix + "Rank_" + rank);
            Game1.player.mailReceived.Remove(Prefix + "Letter_" + rank);
            Game1.player.mailbox.Remove(Prefix + "Letter_" + rank);
            Game1.player.mailForTomorrow.Remove(Prefix + "Letter_" + rank);
        }
        Game1.player.team.completedSpecialOrders.RemoveWhere(id => id.StartsWith(Prefix));
        Game1.player.team.specialOrders.RemoveWhere(_ => true);
        Game1.player.team.availableSpecialOrders.RemoveWhere(order => order.orderType.Value == "Qi");
        Game1.player.team.acceptedSpecialOrderTypes.Remove("Qi");
    }

    private void GrantRanks()
    {
        foreach (string rank in RankKeys)
            Game1.player.mailReceived.Add(Prefix + "Rank_" + rank);
        Game1.player.team.availableSpecialOrders.RemoveWhere(order => order.orderType.Value == "Qi");
        Game1.player.team.acceptedSpecialOrderTypes.Remove("Qi");
        Game1.player.team.availableSpecialOrders.Add(SpecialOrder.GetSpecialOrder(ContractLeftId, 303));
        Game1.player.team.availableSpecialOrders.Add(SpecialOrder.GetSpecialOrder(ContractRightId, 404));
        Game1.exitActiveMenu();
    }

    private void SetUiScale(float scale)
    {
        Game1.options.desiredUIScale = scale;
        Game1.game1.refreshWindowSettings();
    }

    private void OpenLetter()
    {
        string key = Prefix + "Letter_Regular";
        string text = Game1.content.Load<Dictionary<string, string>>("Data/Mail")[key];
        Game1.activeClickableMenu = new LetterViewerMenu(text, key, false);
    }

    private void RequireShopStock(bool reserve)
    {
        if (Game1.activeClickableMenu is not ShopMenu shop)
            throw new InvalidOperationException("the shop is not open");
        int count = shop.forSale.Count(item => item.Name is "Omni Geode" or "Magic Rock Candy" or "Golden Coconut");
        if (reserve && count != 3)
            throw new InvalidOperationException($"the reserve stock is missing from the shop (found {count} of 3 probe items)");
        if (!reserve && count != 0)
            throw new InvalidOperationException("the reserve stock shows before any rank is reached");
    }

    private Microsoft.Xna.Framework.Point? viewOrigin;
    private (int X, int Y)? savedViewport;
    private Microsoft.Xna.Framework.Point? boardTile;

    private void RequireClearFrame()
    {
        this.Monitor.Log($"frame state: fade={Game1.fadeToBlack} alpha={Game1.fadeToBlackAlpha} global={Game1.globalFade} viewport={Game1.viewport.X},{Game1.viewport.Y}", LogLevel.Info);
        if (Game1.fadeToBlack || Game1.fadeToBlackAlpha > 0f || Game1.globalFade)
            throw new InvalidOperationException("the screen is still fading at shot time");
    }

    /// <summary>The player stands in front of the Qi board in the room, the camera following, with the board in view.</summary>
    private void StandAtBoard()
    {
        GameLocation room = Game1.currentLocation;
        if (this.boardTile is null)
        {
            var layer = room.map.GetLayer("Buildings");
            for (int x = 0; x < layer.LayerWidth; x++)
                for (int y = 0; y < layer.LayerHeight; y++)
                    if (room.doesTileHaveProperty(x, y, "Action", "Buildings") is string action)
                    {
                        this.Monitor.Log($"action tile {x},{y}: {action}", LogLevel.Info);
                        if (action.Contains("QiChallengeBoard"))
                            this.boardTile = new Microsoft.Xna.Framework.Point(x, y);
                    }
            NPC? qi = Game1.getCharacterFromName("Mister Qi");
            this.Monitor.Log($"room {layer.LayerWidth}x{layer.LayerHeight} board={this.boardTile} qi={qi?.currentLocation?.Name} {qi?.TilePoint.X},{qi?.TilePoint.Y}", LogLevel.Info);
        }
        Microsoft.Xna.Framework.Point board = this.boardTile ?? throw new InvalidOperationException("no Qi board tile in the room");
        Game1.displayHUD = false;
        // The Walnut Room is a small map: zoom the world in so it fills the frame behind Qi's menus, while the menus keep their normal size.
        Game1.options.desiredBaseZoomLevel = 2.2f;
        Game1.player.setTileLocation(new Microsoft.Xna.Framework.Vector2(board.X, board.Y + 1));
        Game1.player.FacingDirection = 0;
        this.viewOrigin = new Microsoft.Xna.Framework.Point(64, 0);
        Game1.forceSnapOnNextViewportUpdate = true;
        Game1.fadeToBlack = false;
        Game1.fadeToBlackAlpha = 0f;
        Game1.globalFade = false;
    }

    private void PrepareCaptureWindow()
    {
        if (Environment.GetEnvironmentVariable("WR_CAPTURE_XVFB") == "1")
        {
            Game1.graphics.PreferredBackBufferWidth = 1600;
            Game1.graphics.PreferredBackBufferHeight = 900;
            Game1.graphics.ApplyChanges();
            Game1.game1.Window.Position = new Microsoft.Xna.Framework.Point(0, 0);
        }
    }

    private void PrepareWorld()
    {
        this.PrepareCaptureWindow();
        Game1.timeOfDay = 1000;
        // A Monday, so a week-long mission reads 7 days and a two-week one 14 when the board opens.
        Game1.dayOfMonth = 1;
        Game1.options.desiredUIScale = 1f;
        // Qi's board makes the drawn cursor opaque again in its own draw; a hardware cursor is never drawn into the frame.
        Game1.options.hardwareCursor = true;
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
        Game1.activeClickableMenu = new SpecialOrdersBoard("Qi");
        if (Game1.activeClickableMenu is SpecialOrdersBoard board)
        {
            this.Monitor.Log($"opened board left={board.leftOrder?.GetName() ?? "none"} text={board.leftOrder?.GetDescription() ?? ""}", LogLevel.Info);
            this.Monitor.Log($"opened board right={board.rightOrder?.GetName() ?? "none"} text={board.rightOrder?.GetDescription() ?? ""}", LogLevel.Info);
        }
        else
        {
            throw new InvalidOperationException("board menu did not open");
        }
    }

    private void OpenShop()
    {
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
            for (int i = 0; i < 60; i++)
                shop.receiveScrollWheelAction(-1);
            this.Monitor.Log($"shop scrolled to index={shop.currentItemIndex}", LogLevel.Info);
        }
        else
        {
            throw new InvalidOperationException($"shop menu did not open (opened={opened}, menu={Game1.activeClickableMenu?.GetType().Name ?? "none"})");
        }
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

    /// <summary>Checks the scripted Xvfb capture window fills a 1600x900 display before taking a shot.</summary>
    private static void ValidateScreenshot()
    {
        if (Environment.GetEnvironmentVariable("WR_CAPTURE_XVFB") != "1")
            return;
        var display = Game1.graphics.GraphicsDevice.PresentationParameters;
        if (display.BackBufferWidth != 1600 || display.BackBufferHeight != 900)
            throw new InvalidOperationException($"back buffer is {display.BackBufferWidth}x{display.BackBufferHeight}, expected 1600x900");
        Microsoft.Xna.Framework.Rectangle bounds = Game1.game1.Window.ClientBounds;
        if (bounds != new Microsoft.Xna.Framework.Rectangle(0, 0, 1600, 900))
            throw new InvalidOperationException($"game window does not fill the capture display: {bounds}");
    }

    private void TakeScreenshot(string name)
    {
        ValidateScreenshot();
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
