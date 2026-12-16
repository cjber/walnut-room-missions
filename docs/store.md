# Walnut Room Missions

Adds eight new Mr. Qi missions, higher Qi Gem rewards and high-value shop loot to the Walnut Room on Ginger Island.

For Stardew Valley 1.6.15 with SMAPI 4.5.2 or later.

![Qi's special orders board in the Walnut Room showing the Volcanic Purge and Artisan Empire missions](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/qi-board.png)

*Qi's board in the Walnut Room during a real game session, showing two of the new missions with boosted Qi Gem rewards. The board was set to these two missions for the capture; in normal play it rolls two Qi missions each week.*

## New missions

The new missions join Qi's vanilla challenges in the weekly rotation of the Walnut Room board:

- **Volcanic Purge**: slay 150 volcano monsters in a week. 30 Qi Gems + Prismatic Shard.
- **Iridium Harvest**: ship 300 iridium-quality fruits or vegetables in a week. 30 Qi Gems + 20 Hyper Speed-Gro.
- **Tropical Angler**: catch 30 Stingrays, Lionfish or Blue Discus in a week. 25 Qi Gems + 2 Golden Mystery Boxes.
- **Artisan Empire**: ship 250,000g of artisan goods in a week. 40 Qi Gems + 10 Iridium Bars.
- **Bones and Embers**: put 100 Bone Fragments and 50 Cinder Shards in Qi's box within two weeks. 35 Qi Gems + 3 Treasure Totems.
- **Deep Dive**: reach floor 200 of the Skull Cavern in a week. 50 Qi Gems + 2 Prismatic Shards.
- **Diamond Rush**: collect 15 Diamonds in a week. 25 Qi Gems + Prismatic Shard.
- **Island Feast**: ship 100 cooked dishes in a week. 20 Qi Gems + Golden Animal Cracker.

## Stronger rewards

- Every Walnut Room mission, Qi's vanilla ones included, pays 1.5x Qi Gems by default.
- The item reward is added to your inventory when the mission completes.
- Qi's shop adds Prismatic Shards (40 gems), Golden Animal Crackers (30), Golden Mystery Boxes (10), Treasure Totems (8), Iridium Sprinklers (6) and Radioactive Bars (5).

![Qi's Walnut Room shop listing Golden Mystery Box, Treasure Totem, Iridium Sprinkler and Radioactive Bar for Qi Gems](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/qi-shop.png)

*The end of Qi's Walnut Room shop in the same session, with the added loot priced in Qi Gems.*

## Install

Requires Stardew Valley 1.6.15, SMAPI 4.5.2 or later, and access to the Walnut Room (100 Golden Walnuts found).

1. Install [SMAPI](https://smapi.io).
2. Unzip the mod into `Stardew Valley/Mods`.
3. Launch the game through SMAPI and visit the special orders board in the Walnut Room.

## Config

Edit `config.json` in the mod folder after the first launch:

- `AddMissions` (default `true`): add the new missions to Qi's board.
- `GemRewardMultiplier` (default `1.5`): Qi Gem multiplier for every Walnut Room mission, 0 to 10. Rewards never drop below 1 gem.
- `ItemRewards` (default `true`): give the item reward on top of Qi Gems.
- `AddShopLoot` (default `true`): add the extra loot to Qi's shop.

Reward changes apply to new missions the board offers; a mission already on the board or accepted keeps the reward it was offered with.

## Console command

`walnut_missions` lists the missions with their current rewards and what is on Qi's board right now.

## Compatibility

Works in single player and multiplayer. In multiplayer, install it on the host and every player in the session. The mod changes game data when it loads, adds no world objects and has no custom network code. Removing it leaves your saves loadable.

Source: https://github.com/cjber/walnut-room-missions
