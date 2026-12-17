# Walnut Room Missions

Adds twelve new Mr. Qi missions, higher Qi Gem rewards and high-value shop loot to the Walnut Room on Ginger Island.

For Stardew Valley 1.6.15 with SMAPI 4.5.2 or later.

![Qi's special orders board in the Walnut Room offering Dragon's Hoard for 60 Qi Gems and Serpent Hunt for 45](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/qi-board.png)

*Qi's board offering Dragon's Hoard (60 Qi Gems and three Magic Rock Candies) and Serpent Hunt (45 Qi Gems and 10 Mega Bombs). The board was set to these two for the capture; in normal play it rolls two Qi missions each week.*

## New missions

The new missions join Qi's own challenges in the weekly rotation of the Walnut Room board, and none of them repeats one:

- **Volcanic Purge**: slay 150 volcano monsters in a week. 30 Qi Gems + Prismatic Shard.
- **Iridium Harvest**: ship 300 iridium-quality fruits or vegetables in a week. 30 Qi Gems + 20 Hyper Speed-Gro.
- **Tropical Angler**: catch 30 Stingrays, Lionfish or Blue Discus in a week. 25 Qi Gems + 2 Golden Mystery Boxes.
- **Artisan Empire**: ship 250,000g of artisan goods in a week. 40 Qi Gems + 10 Iridium Bars.
- **Bones and Embers**: put 100 Bone Fragments and 50 Cinder Shards in Qi's box within two weeks. 35 Qi Gems + 3 Treasure Totems.
- **Deep Dive**: reach floor 200 of the Skull Cavern in a week. 50 Qi Gems + 2 Prismatic Shards.
- **Diamond Rush**: collect 15 Diamonds in a week. 25 Qi Gems + Prismatic Shard.
- **Island Feast**: ship 100 cooked dishes in a week. 20 Qi Gems + Golden Animal Cracker.
- **Island Orchard**: ship 300 Bananas, Pineapples or Mangoes in a week. 30 Qi Gems + 20 Deluxe Fertilizer.
- **Dragon's Hoard**: put 10 Dragon Teeth and 20 Magma Caps in Qi's box within two weeks. 40 Qi Gems + 3 Magic Rock Candies.
- **Serpent Hunt**: slay 150 Serpents or Royal Serpents in a week. 30 Qi Gems + 10 Mega Bombs.
- **Golden Clutch**: collect 20 Golden Eggs in a week. 35 Qi Gems + Prismatic Shard.

## Stronger rewards

- Every Walnut Room mission, Qi's vanilla ones included, pays 1.5x Qi Gems by default.
- The item reward is added to your inventory when the mission completes, and the mission description on the board names it while item rewards are on.
- Qi's shop adds Prismatic Shards (40 gems), Golden Animal Crackers (30), Golden Mystery Boxes (10), Treasure Totems (8), Iridium Sprinklers (6) and Radioactive Bars (5).

![Qi's Gem shop listing Golden Mystery Box for 10 Qi Gems, Treasure Totem for 8, Iridium Sprinkler for 6 and Radioactive Bar for 5](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/qi-shop.png)

*The last four items in Qi's Gem shop: Golden Mystery Box for 10 Qi Gems, Treasure Totem for 8 Qi Gems, Iridium Sprinkler for 6 Qi Gems and Radioactive Bar for 5 Qi Gems.*

## Install

Requires Stardew Valley 1.6.15, SMAPI 4.5.2 or later, and access to the Walnut Room (100 Golden Walnuts found).

1. Install [SMAPI](https://smapi.io).
2. Unzip the mod into `Stardew Valley/Mods`.
3. Launch the game through SMAPI and visit the special orders board in the Walnut Room.

## Config

If Generic Mod Config Menu is installed, the four options appear in its menu and changes apply without restarting. Otherwise edit `config.json` in the mod folder after the first launch:

- `AddMissions` (default `true`): add the new missions to Qi's board.
- `GemRewardMultiplier` (default `1.5`): Qi Gem multiplier for every Walnut Room mission, 0 to 10. Rewards never drop below 1 gem.
- `ItemRewards` (default `true`): give the item reward on top of Qi Gems.
- `AddShopLoot` (default `true`): add the extra loot to Qi's shop.

![The Walnut Room Missions page in Generic Mod Config Menu with Add missions, Qi Gem multiplier 1.5x, Item rewards and Shop loot](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/gmcm-settings.png)

*The Walnut Room Missions page in Generic Mod Config Menu, with Add missions on, Qi Gem multiplier at 1.5x, Item rewards on and Shop loot on.*

Reward changes apply to new missions the board offers; a mission already on the board or accepted keeps the reward it was offered with. Shop loot changes apply the next time you open Qi's shop.

## Console command

`walnut_missions` lists the missions with their current rewards and what is on Qi's board right now. `walnut_missions reload` reloads `config.json` and refreshes the missions, item rewards and shop loot.

## Compatibility

Works in single player and multiplayer. In multiplayer, install it on the host and every player in the session, and keep the same config on each. The mod changes game data when it loads, adds no world objects and has no custom network code. Removing it leaves your saves loadable.

Other mods that add Qi missions or change Qi's shop can be installed alongside it. The extra shop offers are skipped when another entry already sells the same item for Qi Gems, and the Qi Gem multiplier applies to every Qi order on the board, including other mods' Qi missions.

Source: https://github.com/cjber/walnut-room-missions
