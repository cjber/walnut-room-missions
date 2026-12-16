# Walnut Room Missions

[![CI](https://github.com/cjber/walnut-room-missions/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/walnut-room-missions/actions/workflows/ci.yml)

A Stardew Valley SMAPI mod that gives Mr. Qi's Walnut Room more to do: eight new missions on his special orders board, bigger Qi Gem rewards for every Walnut Room mission, and high-value loot in his Qi Gem shop.

![Qi's special orders board offering the Volcanic Purge and Artisan Empire missions](docs/screenshots/qi-board.png)

*Qi's board in the Walnut Room in a real game session, showing two of the new missions with their boosted Qi Gem rewards. The board was set to these two missions for the capture; in normal play it rolls two Qi missions each week.*

![Qi's Walnut Room shop listing Golden Mystery Box, Treasure Totem, Iridium Sprinkler and Radioactive Bar for Qi Gems](docs/screenshots/qi-shop.png)

*The end of Qi's Walnut Room shop in the same session, with the added loot priced in Qi Gems.*

## Prerequisites

- Stardew Valley 1.6.15
- [SMAPI](https://smapi.io) 4.5.2 or later
- Access to the Walnut Room on Ginger Island (100 Golden Walnuts found)

## Install

1. Download the zip from the releases page, or build it (below).
2. Unzip it into `Stardew Valley/Mods`, so you have `Mods/WalnutRoomMissions/manifest.json`.
3. Launch the game through SMAPI.

## Usage

Visit the special orders board in the Walnut Room. The new missions join Qi's vanilla challenges in the weekly rotation, so the board can now offer any of these:

| Mission | Goal | Base reward |
| --- | --- | --- |
| Volcanic Purge | Slay 150 volcano monsters in a week | 30 Qi Gems + Prismatic Shard |
| Iridium Harvest | Ship 300 iridium-quality fruits or vegetables in a week | 30 Qi Gems + 20 Hyper Speed-Gro |
| Tropical Angler | Catch 30 Stingrays, Lionfish or Blue Discus in a week | 25 Qi Gems + 2 Golden Mystery Boxes |
| Artisan Empire | Ship 250,000g of artisan goods in a week | 40 Qi Gems + 10 Iridium Bars |
| Bones and Embers | Put 100 Bone Fragments and 50 Cinder Shards in Qi's box within two weeks | 35 Qi Gems + 3 Treasure Totems |
| Deep Dive | Reach floor 200 of the Skull Cavern in a week | 50 Qi Gems + 2 Prismatic Shards |
| Diamond Rush | Collect 15 Diamonds in a week | 25 Qi Gems + Prismatic Shard |
| Island Feast | Ship 100 cooked dishes in a week | 20 Qi Gems + Golden Animal Cracker |

Base Qi Gem rewards are multiplied by `GemRewardMultiplier` (1.5x by default), which also applies to Qi's vanilla missions. The item reward is added to your inventory when the mission completes.

Qi's Walnut Room shop also sells:

| Item | Price |
| --- | --- |
| Prismatic Shard | 40 Qi Gems |
| Golden Animal Cracker | 30 Qi Gems |
| Golden Mystery Box | 10 Qi Gems |
| Treasure Totem | 8 Qi Gems |
| Iridium Sprinkler | 6 Qi Gems |
| Radioactive Bar | 5 Qi Gems |

Run `walnut_missions` in the SMAPI console to list the missions with their current rewards and what is on Qi's board right now.

## Config

`config.json` is created in the mod folder after the first launch:

| Option | Default | What it does |
| --- | --- | --- |
| `AddMissions` | `true` | Add the eight new missions to Qi's board. |
| `GemRewardMultiplier` | `1.5` | Multiplier for the Qi Gem reward of every Walnut Room mission, vanilla ones included (0 to 10; rewards never drop below 1 gem). |
| `ItemRewards` | `true` | Give the item reward on top of Qi Gems for the new missions. |
| `AddShopLoot` | `true` | Add the extra loot to Qi's Walnut Room shop. |

Reward changes apply to missions the board offers after a restart; a mission already on the board or accepted keeps its reward.

## How it works

The missions are regular `Qi` special orders added to `Data/SpecialOrders`, built from the game's own objective types (slay, ship, fish, donate, reach floor, collect), so progress tracking, the quest log and multiplayer sync are the game's. Rewards use the game's Qi Gem and object rewards. The shop loot is added to the `QiGemShop` entry in `Data/Shops`. Mission text is translatable through `i18n/default.json`.

## Build and test

Needs the .NET 8 SDK; building the mod also needs a local game install (set `GamePath` in the csproj).

```bash
scripts/gate.sh                  # tests, mod build, dist/walnut-room-missions.zip
SKIP_MOD_BUILD=1 scripts/gate.sh # tests only, no game needed
```

## Contributing

See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) and [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md).

## License

[MIT](LICENSE)
