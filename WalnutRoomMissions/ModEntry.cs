using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.GameData.Shops;
using StardewValley.GameData.SpecialOrders;

namespace WalnutRoomMissions
{
    public sealed class ModEntry : Mod
    {
        private const string ConfigMenuModId = "spacechase0.GenericModConfigMenu";

        private ModConfig config = new();

        public override void Entry(IModHelper helper)
        {
            this.config = helper.ReadConfig<ModConfig>();
            if (ConfigRules.Normalize(this.config))
                helper.WriteConfig(this.config);

            GameStateQuery.Register(
                QiStanding.MissionsCompletedQueryKey,
                (string[] query, GameStateQueryContext context) =>
                {
                    if (!ArgUtility.TryGetInt(query, 1, out int required, out string error, "int missionsRequired"))
                        return GameStateQuery.Helpers.ErrorResult(query, error);
                    return QiStanding.CountMissions(Game1.player.team.completedSpecialOrders) >= required;
                }
            );
            helper.Events.Content.AssetRequested += this.OnAssetRequested;
            helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
            helper.Events.GameLoop.DayStarted += (_, _) => this.UpdateStanding();
            helper.ConsoleCommands.Add(
                "walnut_missions",
                helper.Translation.Get(ModTextKeys.CommandDescription),
                (_, args) => this.OnCommand(args)
            );
        }

        /// <summary>The missions the board may offer: the contracts only while standing is on.</summary>
        private IEnumerable<MissionDef> ActiveMissions => this.config.QiStanding ? MissionCatalog.Every : MissionCatalog.All;

        private float Multiplier => RewardRules.NormalizeMultiplier(this.config.GemRewardMultiplier);

        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            IGenericModConfigMenuApi? configMenu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>(ConfigMenuModId);
            if (configMenu == null)
                return;

            configMenu.Register(this.ModManifest, this.ResetConfig, this.SaveConfigAndRefresh);
            configMenu.AddBoolOption(
                this.ModManifest,
                () => this.config.AddMissions,
                value =>
                {
                    this.config.AddMissions = value;
                },
                () => this.Helper.Translation.Get(ModTextKeys.ConfigAddMissionsName),
                () => this.Helper.Translation.Get(ModTextKeys.ConfigAddMissionsTooltip)
            );
            configMenu.AddNumberOption(
                this.ModManifest,
                () => this.config.GemRewardMultiplier,
                value =>
                {
                    this.config.GemRewardMultiplier = value;
                },
                () => this.Helper.Translation.Get(ModTextKeys.ConfigGemMultiplierName),
                () => this.Helper.Translation.Get(ModTextKeys.ConfigGemMultiplierTooltip),
                min: RewardRules.MinMultiplier,
                max: RewardRules.MaxMultiplier,
                interval: 0.5f,
                formatValue: value => $"{RewardRules.NormalizeMultiplier(value).ToString("0.##", CultureInfo.InvariantCulture)}x"
            );
            configMenu.AddBoolOption(
                this.ModManifest,
                () => this.config.ItemRewards,
                value =>
                {
                    this.config.ItemRewards = value;
                },
                () => this.Helper.Translation.Get(ModTextKeys.ConfigItemRewardsName),
                () => this.Helper.Translation.Get(ModTextKeys.ConfigItemRewardsTooltip)
            );
            configMenu.AddBoolOption(
                this.ModManifest,
                () => this.config.QiStanding,
                value =>
                {
                    this.config.QiStanding = value;
                },
                () => this.Helper.Translation.Get(ModTextKeys.ConfigStandingName),
                () => this.Helper.Translation.Get(ModTextKeys.ConfigStandingTooltip)
            );
            configMenu.AddBoolOption(
                this.ModManifest,
                () => this.config.AddShopLoot,
                value =>
                {
                    this.config.AddShopLoot = value;
                },
                () => this.Helper.Translation.Get(ModTextKeys.ConfigShopLootName),
                () => this.Helper.Translation.Get(ModTextKeys.ConfigShopLootTooltip)
            );
        }

        private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
        {
            if (e.NameWithoutLocale.IsEquivalentTo("Data/SpecialOrders"))
                e.Edit(asset => this.EditOrders(asset.AsDictionary<string, SpecialOrderData>().Data), AssetEditPriority.Late);
            else if (e.NameWithoutLocale.IsEquivalentTo("Strings/SpecialOrderStrings"))
                e.Edit(asset => this.EditStrings(asset.AsDictionary<string, string>().Data), AssetEditPriority.Late);
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Mail"))
                e.Edit(asset => this.EditMail(asset.AsDictionary<string, string>().Data), AssetEditPriority.Late);
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Shops"))
                e.Edit(asset => this.EditShop(asset.AsDictionary<string, ShopData>().Data), AssetEditPriority.Late);
        }

        private void EditOrders(IDictionary<string, SpecialOrderData> orders)
        {
            if (this.config.AddMissions)
            {
                foreach (MissionDef mission in this.ActiveMissions)
                    orders[mission.OrderId] = this.BuildOrder(mission);
            }

            float multiplier = this.Multiplier;
            foreach (SpecialOrderData order in orders.Values.Where(order => RewardRules.IsQiOrder(order.OrderType)))
            {
                foreach (SpecialOrderRewardData reward in order.Rewards ?? new List<SpecialOrderRewardData>())
                {
                    if (reward.Type == "Gems" && reward.Data != null && reward.Data.TryGetValue("Amount", out string? amount))
                    {
                        string? scaled = RewardRules.ScaleGemsText(amount, multiplier);
                        if (scaled != null)
                            reward.Data["Amount"] = scaled;
                    }
                }
            }
        }

        private SpecialOrderData BuildOrder(MissionDef mission)
        {
            var rewards = new List<SpecialOrderRewardData>
            {
                new() { Type = "Gems", Data = new Dictionary<string, string> { ["Amount"] = mission.Gems.ToString(CultureInfo.InvariantCulture) } },
            };
            bool includeItemReward = false;
            if (this.config.ItemRewards)
            {
                if (ItemRegistry.Exists("(O)" + mission.Item.ItemId))
                {
                    includeItemReward = true;
                    rewards.Add(new SpecialOrderRewardData
                    {
                        Type = "Object",
                        Data = new Dictionary<string, string>
                        {
                            ["Item"] = mission.Item.ItemId,
                            ["Amount"] = mission.Item.Amount.ToString(CultureInfo.InvariantCulture),
                        },
                    });
                }
                else
                    this.Monitor.LogOnce(this.Helper.Translation.Get(ModTextKeys.RewardMissing, new { item = mission.Item.ItemId, mission = mission.Key }), LogLevel.Warn);
            }

            return new SpecialOrderData
            {
                Name = $"[{mission.NameKey}]",
                Requester = "Qi",
                Duration = Enum.Parse<QuestDuration>(mission.Duration),
                Repeatable = true,
                RequiredTags = mission.RequiredTags,
                Condition = mission.Condition,
                OrderType = MissionCatalog.QiOrderType,
                SpecialRule = "",
                Text = mission.OrderText(includeItemReward),
                Objectives = mission.Objectives.Select((objective, i) => new SpecialOrderObjectiveData
                {
                    Type = objective.Type,
                    Text = $"[{mission.ObjectiveKey(i)}]",
                    RequiredCount = objective.RequiredCount.ToString(CultureInfo.InvariantCulture),
                    Data = new Dictionary<string, string>(objective.Data),
                }).ToList(),
                Rewards = rewards,
            };
        }

        private void EditStrings(IDictionary<string, string> strings)
        {
            foreach (string key in MissionCatalog.Every.SelectMany(mission => mission.StringKeys))
                strings[key] = this.Helper.Translation.Get(key);
        }

        private void EditMail(IDictionary<string, string> mail)
        {
            foreach (StandingRank rank in QiStanding.Ranks)
            {
                if (!ItemRegistry.Exists("(O)" + rank.Gift.ItemId))
                    this.Monitor.LogOnce(this.Helper.Translation.Get(ModTextKeys.GiftMissing, new { item = rank.Gift.ItemId, rank = rank.Key }), LogLevel.Warn);
                else
                    mail[rank.LetterKey] = rank.MailText(this.Helper.Translation.Get(rank.LetterTextKey), this.Helper.Translation.Get(rank.NameKey));
            }
        }

        /// <summary>Raise the player's rank to match the missions completed, and have Qi write for each new one. Runs on DayStarted because overnight shipping is credited after DayEnding.</summary>
        private void UpdateStanding()
        {
            if (!this.config.QiStanding || !Context.IsWorldReady)
                return;

            int completed = QiStanding.CountMissions(Game1.player.team.completedSpecialOrders);
            foreach (StandingRank rank in QiStanding.Reached(completed).Where(rank => !Game1.player.mailReceived.Contains(rank.FlagKey)))
            {
                Game1.player.mailReceived.Add(rank.FlagKey);
                Game1.player.mailbox.Add(rank.LetterKey);
                this.Monitor.Log(this.Helper.Translation.Get(ModTextKeys.CommandPromoted, new { rank = this.Helper.Translation.Get(rank.NameKey), count = completed }), LogLevel.Info);
            }
        }

        private void EditShop(IDictionary<string, ShopData> shops)
        {
            if (!shops.TryGetValue(ShopLoot.ShopId, out ShopData? shop))
            {
                this.Monitor.Log(this.Helper.Translation.Get(ModTextKeys.ShopMissing, new { shop = ShopLoot.ShopId }), LogLevel.Warn);
                return;
            }

            shop.Items ??= new List<ShopItemData>();
            ShopEditPlan plan = ShopEditRules.Plan(
                shop.Items.Select(item => new ShopEntry(item.Id, item.ItemId, item.TradeItemId)),
                this.ActiveShopOffers
            );

            var removeIds = plan.RemoveIds.ToHashSet(StringComparer.Ordinal);
            shop.Items.RemoveAll(item => removeIds.Contains(item.Id));

            foreach (ShopOffer offer in plan.AddOffers)
            {
                if (!ItemRegistry.Exists(offer.ItemId))
                {
                    this.Monitor.LogOnce(this.Helper.Translation.Get(ModTextKeys.ShopItemMissing, new { item = offer.ItemId }), LogLevel.Warn);
                    continue;
                }

                shop.Items.Add(new ShopItemData
                {
                    Id = offer.EntryId,
                    ItemId = offer.ItemId,
                    TradeItemId = ShopLoot.QiGemItemId,
                    TradeItemAmount = offer.GemCost,
                    Price = 0,
                    Condition = offer.Condition,
                });
            }
        }

        private IEnumerable<ShopOffer> ActiveShopOffers
        {
            get
            {
                if (this.config.AddShopLoot)
                    foreach (ShopOffer offer in ShopLoot.All)
                        yield return offer;
                if (this.config.QiStanding)
                    foreach (ShopOffer offer in ShopLoot.Reserve)
                        yield return offer;
            }
        }

        private void OnCommand(string[] args)
        {
            if (args.Length > 0 && string.Equals(args[0], "reload", StringComparison.OrdinalIgnoreCase))
                this.ReloadConfig();
            else
                this.LogStatus();
        }

        private void ReloadConfig()
        {
            this.config = this.Helper.ReadConfig<ModConfig>();
            ConfigRules.Normalize(this.config);
            this.SaveConfigAndRefresh();
            this.Monitor.Log(this.Helper.Translation.Get(ModTextKeys.CommandReloaded), LogLevel.Info);
        }

        private void ResetConfig()
        {
            this.config = new ModConfig();
            this.SaveConfigAndRefresh();
        }

        private void SaveConfigAndRefresh()
        {
            ConfigRules.Normalize(this.config);
            this.Helper.WriteConfig(this.config);
            this.Helper.GameContent.InvalidateCache("Data/SpecialOrders");
            this.Helper.GameContent.InvalidateCache("Strings/SpecialOrderStrings");
            this.Helper.GameContent.InvalidateCache("Data/Shops");
            this.Helper.GameContent.InvalidateCache("Data/Mail");
        }

        private void LogStanding()
        {
            StandingStatus status = QiStanding.Status(Game1.player.team.completedSpecialOrders, Game1.player.mailReceived);
            string rank = status.CurrentRank is null
                ? this.Helper.Translation.Get(ModTextKeys.CommandStandingNone)
                : this.Helper.Translation.Get(status.CurrentRank.NameKey);
            string detail;
            if (status.PendingRank is not null)
                detail = this.Helper.Translation.Get(ModTextKeys.CommandStandingPending, new { rank = this.Helper.Translation.Get(status.PendingRank.NameKey) });
            else if (status.NextRank is null)
                detail = this.Helper.Translation.Get(ModTextKeys.CommandStandingTop);
            else
                detail = this.Helper.Translation.Get(ModTextKeys.CommandStandingNext, new
                {
                    count = status.NextRank.MissionsRequired - status.MissionsCompleted,
                    rank = this.Helper.Translation.Get(status.NextRank.NameKey),
                });
            this.Monitor.Log(
                this.Helper.Translation.Get(ModTextKeys.CommandStanding, new
                {
                    rank,
                    completed = status.MissionsCompleted,
                    total = MissionCatalog.All.Count,
                    detail,
                }),
                LogLevel.Info
            );
        }

        private void LogStatus()
        {
            var text = this.Helper.Translation;
            string Enabled(bool value) => text.Get(value ? ModTextKeys.CommandTrue : ModTextKeys.CommandFalse);
            this.Monitor.Log(text.Get(ModTextKeys.CommandStatus, new
            {
                multiplier = this.Multiplier,
                missions = Enabled(this.config.AddMissions),
                rewards = Enabled(this.config.ItemRewards),
                standing = Enabled(this.config.QiStanding),
                loot = Enabled(this.config.AddShopLoot),
            }), LogLevel.Info);
            if (this.config.AddMissions)
            {
                foreach (MissionDef mission in this.ActiveMissions)
                {
                    string item = this.config.ItemRewards ? $" + {mission.Item.Amount}x {ItemRegistry.GetDataOrErrorItem("(O)" + mission.Item.ItemId).DisplayName}" : "";
                    string requirement = mission.RequiredRank > 0
                        ? text.Get(ModTextKeys.CommandRequires, new { rank = text.Get(QiStanding.ByNumber(mission.RequiredRank).NameKey) })
                        : "";
                    this.Monitor.Log(text.Get(ModTextKeys.CommandMission, new
                    {
                        name = text.Get(mission.NameKey),
                        gems = RewardRules.ScaleGems(mission.Gems, this.Multiplier),
                        item,
                        duration = text.Get("command.walnut_missions." + mission.Duration),
                        requirement,
                    }), LogLevel.Info);
                }
            }

            if (this.config.QiStanding && Context.IsWorldReady)
                this.LogStanding();

            if (!Context.IsWorldReady)
                return;
            var offered = Game1.player.team.availableSpecialOrders.Where(order => RewardRules.IsQiOrder(order.orderType.Value)).Select(order => order.GetName()).ToList();
            this.Monitor.Log(text.Get(ModTextKeys.CommandBoard, new
            {
                missions = offered.Count > 0 ? string.Join(", ", offered) : text.Get(ModTextKeys.CommandEmpty).ToString(),
            }), LogLevel.Info);
        }
    }
}
