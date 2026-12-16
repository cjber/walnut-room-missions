# Walnut Room Missions

Gives Mr. Qi's Walnut Room more to do: eight new missions on his special orders board, bigger Qi Gem rewards for every Walnut Room mission, and high-value loot in his Qi Gem shop.

For Stardew Valley 1.6.15 with SMAPI 4.5.2.

![Qi's special orders board offering two of the new missions](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/qi-board.png)

![Qi's Walnut Room shop with the added loot](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/qi-shop.png)

## New missions

They join Qi's vanilla challenges in the weekly rotation of the Walnut Room board:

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
- Qi's shop adds Prismatic Shards (40 gems), Golden Animal Crackers (30), Golden Mystery Boxes (10), Treasure Totems (8), Iridium Sprinklers (6) and Radioactive Bars (5).

## Install

1. Install [SMAPI](https://smapi.io).
2. Unzip the mod into `Stardew Valley/Mods`.
3. Launch the game through SMAPI and visit the Walnut Room (100 Golden Walnuts found).

## Config

Edit `config.json` in the mod folder after the first launch:

- `AddMissions` (default `true`): add the new missions to Qi's board.
- `GemRewardMultiplier` (default `1.5`): Qi Gem multiplier for every Walnut Room mission, 0 to 10.
- `ItemRewards` (default `true`): give the item reward on top of Qi Gems.
- `AddShopLoot` (default `true`): add the extra loot to Qi's shop.

## Console command

`walnut_missions` lists the missions with their current rewards and what is on Qi's board right now.

## Compatibility

Missions are standard special orders, so progress, the quest log and multiplayer work as they do for vanilla missions. Mission text is translatable through `i18n`. Source: https://github.com/cjber/walnut-room-missions
