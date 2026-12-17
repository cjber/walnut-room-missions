# Walnut Room Missions

[![CI](https://github.com/cjber/walnut-room-missions/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/walnut-room-missions/actions/workflows/ci.yml)
[![Release](https://github.com/cjber/walnut-room-missions/actions/workflows/release.yml/badge.svg)](https://github.com/cjber/walnut-room-missions/releases)

Walnut Room Missions adds twelve new Mr. Qi missions, higher Qi Gem rewards and high-value shop loot to the Walnut Room on Ginger Island. Install it with SMAPI and check Qi's special orders board each week.

![Qi's special orders board in the Walnut Room offering Dragon's Hoard for 60 Qi Gems and Serpent Hunt for 45](docs/screenshots/qi-board.png)

*Qi's board offering Dragon's Hoard (60 Qi Gems and three Magic Rock Candies) and Serpent Hunt (45 Qi Gems and 10 Mega Bombs). The board was set to these two for the capture; in normal play it rolls two Qi missions each week.*

## Install

Requires:

- Stardew Valley 1.6.15
- [SMAPI](https://smapi.io) 4.5.2 or later
- Access to the Walnut Room on Ginger Island (100 Golden Walnuts found)

1. Download the zip from the releases page, or build it (see Development below).
2. Unzip it into `Stardew Valley/Mods`, so you have `Mods/WalnutRoomMissions/manifest.json`.
3. Launch the game through SMAPI.

After launch, take the ferry to Ginger Island and open Qi's special orders board in the Walnut Room. The board rolls two Qi missions each week, and the new ones join Qi's own challenges in that rotation.

## Missions

None of these repeat one of Qi's own challenges:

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
| Island Orchard | Ship 300 Bananas, Pineapples or Mangoes in a week | 30 Qi Gems + 20 Deluxe Fertilizer |
| Dragon's Hoard | Put 10 Dragon Teeth and 20 Magma Caps in Qi's box within two weeks | 40 Qi Gems + 3 Magic Rock Candies |
| Serpent Hunt | Slay 150 Serpents or Royal Serpents in a week | 30 Qi Gems + 10 Mega Bombs |
| Golden Clutch | Collect 20 Golden Eggs in a week | 35 Qi Gems + Prismatic Shard |

Base Qi Gem rewards are multiplied by `GemRewardMultiplier` (1.5x by default), which also applies to Qi's vanilla missions. The item reward is added to your inventory when the mission completes, and the mission description on the board names the extra item while `ItemRewards` is on. Only one mission that uses Qi's box is offered at a time, as with Qi's own donation challenges.

## Qi's shop

Qi's Walnut Room shop also sells:

| Item | Price |
| --- | --- |
| Prismatic Shard | 40 Qi Gems |
| Golden Animal Cracker | 30 Qi Gems |
| Golden Mystery Box | 10 Qi Gems |
| Treasure Totem | 8 Qi Gems |
| Iridium Sprinkler | 6 Qi Gems |
| Radioactive Bar | 5 Qi Gems |

![Qi's Gem shop listing Golden Mystery Box for 10 Qi Gems, Treasure Totem for 8, Iridium Sprinkler for 6 and Radioactive Bar for 5](docs/screenshots/qi-shop.png)

*The last four items in Qi's Gem shop: Golden Mystery Box for 10 Qi Gems, Treasure Totem for 8 Qi Gems, Iridium Sprinkler for 6 Qi Gems and Radioactive Bar for 5 Qi Gems.*

Run `walnut_missions` in the SMAPI console to list the missions with their current rewards and what is on Qi's board right now. Run `walnut_missions reload` to reload `config.json` and refresh the missions, item rewards and shop loot without restarting.

## Config

`config.json` is created in the mod folder after the first launch:

| Option | Default | What it does |
| --- | --- | --- |
| `AddMissions` | `true` | Add the twelve new missions to Qi's board. |
| `GemRewardMultiplier` | `1.5` | Multiplier for the Qi Gem reward of every Walnut Room mission, vanilla ones included (0 to 10; rewards never drop below 1 gem). |
| `ItemRewards` | `true` | Give the item reward on top of Qi Gems for the new missions. |
| `AddShopLoot` | `true` | Add the extra loot to Qi's Walnut Room shop. |

If [Generic Mod Config Menu](https://www.nexusmods.com/stardewvalley/mods/5098) is installed, the four options appear in its menu and changes apply without restarting. Without it, edit `config.json` and run `walnut_missions reload`. Out-of-range or non-numeric multipliers are clamped to the allowed range and saved back.

![The Walnut Room Missions page in Generic Mod Config Menu with Add missions, Qi Gem multiplier 1.5x, Item rewards and Shop loot](docs/screenshots/gmcm-settings.png)

*The Walnut Room Missions page in Generic Mod Config Menu, with Add missions on, Qi Gem multiplier at 1.5x, Item rewards on and Shop loot on.*

Reward changes apply to new missions the board offers; a mission already on the board or accepted keeps the reward it was offered with. Shop loot changes apply the next time you open Qi's shop.

## Compatibility

- Works in single player and multiplayer. In multiplayer, install it on the host and every player in the session, and keep the same config on each. It uses the game's special order system and has no custom network code.
- The mod changes game data when it loads and adds no world objects. Removing it leaves your saves loadable.
- Other mods that add Qi missions or change Qi's shop can be installed alongside it. The extra shop offers are skipped when another entry already sells the same item for Qi Gems, and the Qi Gem multiplier applies to every Qi order on the board, including other mods' Qi missions. A mod that replaces the same board or shop entries may conflict.

## Development

Needs the .NET 6 SDK for the mod and the .NET 8 SDK for the tests. Building the mod also needs a local Stardew Valley install; the build finds a Steam or GOG install automatically, or set `GAME_PATH`.

```bash
scripts/gate.sh                  # tests, mod build, dist/walnut-room-missions.zip
SKIP_MOD_BUILD=1 scripts/gate.sh # tests only, no game needed
```

The missions are regular `Qi` special orders added to `Data/SpecialOrders`, built from the game's objective types (slay, ship, fish, donate, reach floor, collect). Rewards use the game's Qi Gem and object rewards. Shop loot is added to the `QiGemShop` entry in `Data/Shops`. Mission text lives in `WalnutRoomMissions/i18n/default.json`.

`scripts/capture.sh` loads a test save in the real game on Xvfb, builds every mission through the game's own special order code and fails if any title, description or objective line is unresolved, an item ID does not exist or a reward is missing. It then rewrites `docs/screenshots/`. `python3 scripts/icon.py` redraws `media/icon-400.png` from its pixel grid.

See [THIRD_PARTY.md](THIRD_PARTY.md) for credits and licences.

## Contributing

See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) and [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md).

## Licence

[MIT](LICENSE)
