using System;
using System.Collections.Generic;
using System.Linq;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.Shops;
using StardewValley.GameData.SpecialOrders;

namespace WalnutRoomMissions
{
    public sealed class ModEntry : Mod
    {
        private ModConfig config = new();

        public override void Entry(IModHelper helper)
        {
            this.config = helper.ReadConfig<ModConfig>();
            helper.Events.Content.AssetRequested += this.OnAssetRequested;
            helper.ConsoleCommands.Add(
                "walnut_missions",
                "Lists the Walnut Room missions this mod adds, the reward multiplier and the missions on Qi's board now.",
                (_, _) => this.LogStatus()
            );
        }

        private float Multiplier => RewardRules.NormalizeMultiplier(this.config.GemRewardMultiplier);

        private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
        {
            if (e.NameWithoutLocale.IsEquivalentTo("Data/SpecialOrders"))
                e.Edit(asset => this.EditOrders(asset.AsDictionary<string, SpecialOrderData>().Data), AssetEditPriority.Late);
            else if (e.NameWithoutLocale.IsEquivalentTo("Strings/SpecialOrderStrings") && this.config.AddMissions)
                e.Edit(asset => this.EditStrings(asset.AsDictionary<string, string>().Data));
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Shops") && this.config.AddShopLoot)
                e.Edit(asset => this.EditShop(asset.AsDictionary<string, ShopData>().Data), AssetEditPriority.Late);
        }

        private void EditOrders(IDictionary<string, SpecialOrderData> orders)
        {
            if (this.config.AddMissions)
            {
                foreach (MissionDef mission in MissionCatalog.All)
                    orders[mission.OrderId] = this.BuildOrder(mission);
            }

            float multiplier = this.Multiplier;
            foreach (SpecialOrderData order in orders.Values.Where(order => RewardRules.IsQiOrder(order.OrderType)))
            {
                foreach (SpecialOrderRewardData reward in order.Rewards ?? new List<SpecialOrderRewardData>())
                {
                    if (reward.Type == "Gems" && reward.Data != null && reward.Data.TryGetValue("Amount", out string? amount))
                        reward.Data["Amount"] = RewardRules.ScaleGemsText(amount, multiplier);
                }
            }
        }

        private SpecialOrderData BuildOrder(MissionDef mission)
        {
            var rewards = new List<SpecialOrderRewardData>
            {
                new() { Type = "Gems", Data = new Dictionary<string, string> { ["Amount"] = mission.Gems.ToString() } },
            };
            if (this.config.ItemRewards)
            {
                if (ItemRegistry.Exists("(O)" + mission.Item.ItemId))
                {
                    rewards.Add(new SpecialOrderRewardData
                    {
                        Type = "Object",
                        Data = new Dictionary<string, string> { ["Item"] = mission.Item.ItemId, ["Amount"] = mission.Item.Amount.ToString() },
                    });
                }
                else
                    this.Monitor.LogOnce($"Item reward '(O){mission.Item.ItemId}' for mission {mission.Key} does not exist; it gives Qi Gems only.", LogLevel.Warn);
            }

            return new SpecialOrderData
            {
                Name = $"[{mission.NameKey}]",
                Requester = "Qi",
                Duration = Enum.Parse<QuestDuration>(mission.Duration),
                Repeatable = true,
                RequiredTags = mission.RequiredTags,
                Condition = "",
                OrderType = MissionCatalog.QiOrderType,
                SpecialRule = "",
                Text = $"[{mission.TextKey}]",
                Objectives = mission.Objectives.Select((objective, i) => new SpecialOrderObjectiveData
                {
                    Type = objective.Type,
                    Text = $"[{mission.ObjectiveKey(i)}]",
                    RequiredCount = objective.RequiredCount.ToString(),
                    Data = new Dictionary<string, string>(objective.Data),
                }).ToList(),
                Rewards = rewards,
            };
        }

        private void EditStrings(IDictionary<string, string> strings)
        {
            foreach (string key in MissionCatalog.All.SelectMany(mission => mission.StringKeys))
                strings[key] = this.Helper.Translation.Get(key);
        }

        private void EditShop(IDictionary<string, ShopData> shops)
        {
            if (!shops.TryGetValue(ShopLoot.ShopId, out ShopData? shop))
            {
                this.Monitor.Log($"Shop '{ShopLoot.ShopId}' does not exist; no loot was added.", LogLevel.Warn);
                return;
            }

            foreach (ShopOffer offer in ShopLoot.All)
            {
                if (!ItemRegistry.Exists(offer.ItemId))
                {
                    this.Monitor.LogOnce($"Shop item '{offer.ItemId}' does not exist; skipped.", LogLevel.Warn);
                    continue;
                }

                shop.Items.RemoveAll(item => item.Id == offer.EntryId);
                shop.Items.Add(new ShopItemData
                {
                    Id = offer.EntryId,
                    ItemId = offer.ItemId,
                    TradeItemId = ShopLoot.QiGemItemId,
                    TradeItemAmount = offer.GemCost,
                    Price = 0,
                });
            }
        }

        private void LogStatus()
        {
            this.Monitor.Log($"Qi Gem reward multiplier: {this.Multiplier}x. Missions added: {this.config.AddMissions}. Item rewards: {this.config.ItemRewards}. Shop loot: {this.config.AddShopLoot}.", LogLevel.Info);
            if (this.config.AddMissions)
            {
                foreach (MissionDef mission in MissionCatalog.All)
                {
                    string item = this.config.ItemRewards ? $" + {mission.Item.Amount}x {ItemRegistry.GetDataOrErrorItem("(O)" + mission.Item.ItemId).DisplayName}" : "";
                    this.Monitor.Log($"  {this.Helper.Translation.Get(mission.NameKey)}: {RewardRules.ScaleGems(mission.Gems, this.Multiplier)} Qi Gems{item} ({mission.Duration})", LogLevel.Info);
                }
            }

            if (!Context.IsWorldReady)
                return;
            var offered = Game1.player.team.availableSpecialOrders.Where(order => RewardRules.IsQiOrder(order.orderType.Value)).Select(order => order.GetName()).ToList();
            this.Monitor.Log($"On Qi's board now: {(offered.Count > 0 ? string.Join(", ", offered) : "nothing")}.", LogLevel.Info);
        }
    }
}
