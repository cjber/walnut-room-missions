# Walnut Room Missions

[![CI](https://github.com/cjber/walnut-room-missions/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/walnut-room-missions/actions/workflows/ci.yml)
[![Release](https://github.com/cjber/walnut-room-missions/actions/workflows/release.yml/badge.svg)](https://github.com/cjber/walnut-room-missions/releases)

Walnut Room Missions adds twelve new Mr. Qi missions to the Walnut Room on Ginger Island, and a standing that Qi raises as you finish them: letters with gifts, harder contracts on the board and reserve stock in his shop. Install it with SMAPI and check Qi's special orders board each week.

![Qi's board in the Walnut Room offering Dragon's Hoard for 60 Qi Gems and Serpent Hunt for 45, with the room around it](docs/screenshots/qi-board.png)

*Mr. Qi's board in the Walnut Room offering Dragon's Hoard for 60 Qi Gems and Serpent Hunt for 45, with the room's screens and the Qi Gem display behind it. The board was set to these two for the capture; in normal play it rolls two Qi missions each week.*

![Mr. Qi's mission board in the Walnut Room](docs/screenshots/qi-room.png)

*The Walnut Room with the player at Mr. Qi's mission board, its new-mission marker lit, and Mr. Qi at his desk.*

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

## Qi's standing

Mr. Qi keeps count of the new missions you finish. Each mission counts once, for the whole farm team, and missions that finish overnight in the shipping bin count that same night. Reaching a rank brings a letter with a gift and reserve stock in his shop the next morning, and lets the weekly board offer a contract. A farmhand who joins after the team reached a rank gets theirs on joining:

| Rank | Missions finished | Letter gift | Contract | Reserve stock (Qi Gems) |
| --- | --- | --- | --- | --- |
| Qi's Regular | 3 | 5 Mega Bombs | Slayer's Contract | Omni Geode (2), Mega Bomb (3) |
| Qi's Partner | 6 | 2 Magic Rock Candies | Grower's Contract | Magic Rock Candy (20), Iridium Bar (4) |
| Qi's Insider | 9 | Prismatic Shard | Collector's Contract | Golden Coconut (50) |

![Mr. Qi's letter to a new Qi's Regular with five Mega Bombs enclosed](docs/screenshots/qi-letter.png)

*Mr. Qi's letter on reaching Qi's Regular, with the gift of five Mega Bombs enclosed.*

Qi's own challenges and the contracts do not count towards a rank. Ranks stay once earned. Run `walnut_missions` to see your rank and how many missions are left for the next one.

## Contracts

Each rank opens one contract. They are longer than a mission, ask for two things at once and pay more than any mission. Like missions they take a slot on the board when Qi rolls it each week:

| Contract | Needs | Goal | Base reward |
| --- | --- | --- | --- |
| Slayer's Contract | Qi's Regular | Slay 300 volcano monsters and reach floor 250 of the Skull Cavern within two weeks | 80 Qi Gems + 20 Mega Bombs |
| Grower's Contract | Qi's Partner | Ship 400 iridium-quality fruits or vegetables and 200 artisan goods within two weeks | 90 Qi Gems + 25 Iridium Bars |
| Collector's Contract | Qi's Insider | Collect 30 Diamonds and 3 Prismatic Shards before the season ends | 120 Qi Gems + 3 Prismatic Shards |

![Qi's board offering Slayer's Contract for 120 Qi Gems and Grower's Contract for 135, both for 14 days](docs/screenshots/qi-contracts.png)

*Slayer's Contract and Grower's Contract on the board, paying 120 and 135 Qi Gems at the default 1.5x multiplier, each open for 14 days. The board was set to these two for the capture.*

## Qi's shop

Qi's Walnut Room shop also sells the items below from the start, and keeps the reserve stock above back for ranked players:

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

![Qi's Gem shop listing Mega Bomb for 3 Qi Gems, Magic Rock Candy for 20, Iridium Bar for 4 and Golden Coconut for 50](docs/screenshots/qi-reserve.png)

*The reserve stock at Qi's Insider: Mega Bomb for 3 Qi Gems, Magic Rock Candy for 20, Iridium Bar for 4 and Golden Coconut for 50. Omni Geode, the Regular stock, sits just above.*

Run `walnut_missions` in the SMAPI console to list the missions with their current rewards, your standing and what is on Qi's board right now. Run `walnut_missions reload` to reload `config.json` and refresh the missions, item rewards and shop loot without restarting.

## Config

`config.json` is created in the mod folder after the first launch:

| Option | Default | What it does |
| --- | --- | --- |
| `AddMissions` | `true` | Add the twelve new missions, and the contracts when `QiStanding` is on, to Qi's board. |
| `GemRewardMultiplier` | `1.5` | Multiplier for the Qi Gem reward of every Walnut Room mission, vanilla ones included (0 to 10; rewards never drop below 1 gem). |
| `ItemRewards` | `true` | Give the item reward on top of Qi Gems for the new missions. |
| `QiStanding` | `true` | Track Qi's standing: rank letters, the three contracts and the reserve shop stock. Earned ranks are kept while it is off. |
| `AddShopLoot` | `true` | Add the extra loot to Qi's Walnut Room shop. |

If [Generic Mod Config Menu](https://www.nexusmods.com/stardewvalley/mods/5098) is installed, the five options appear in its menu and changes apply without restarting. Without it, edit `config.json` and run `walnut_missions reload`. Out-of-range or non-numeric multipliers are clamped to the allowed range and saved back.

Reward changes apply to new missions the board offers; a mission already on the board or accepted keeps the reward it was offered with. Shop loot changes apply the next time you open Qi's shop.

## Languages

The mod is available in English, French, German, Hungarian, Italian, Japanese, Korean, Brazilian Portuguese, Russian, Simplified Chinese, Spanish and Turkish. All languages except English are machine translated. Corrections are welcome.

## Compatibility

- Works in single player and multiplayer. In multiplayer, install it on the host and every player in the session, and keep the same config on each. It uses the game's special order system and has no custom network code. Finished missions count for the whole team, each player earns their own rank letters and reserve stock, and the board offers contracts by the team's tally.
- The mod changes game data when it loads and adds no world objects. Removing it leaves your saves loadable; the rank flags it sets are plain mail flags the game ignores.
- Other mods that add Qi missions or change Qi's shop can be installed alongside it. The extra shop offers are skipped when another entry already sells the same item for Qi Gems, and the Qi Gem multiplier applies to every Qi order on the board, including other mods' Qi missions. A mod that replaces the same board or shop entries may conflict.

## Development

Needs the .NET 6 SDK for the mod and the .NET 8 SDK for the tests. Building the mod also needs a local Stardew Valley install; the build finds a Steam or GOG install automatically, or set `GAME_PATH`.

```bash
scripts/gate.sh                  # tests, mod build, dist/walnut-room-missions.zip
SKIP_MOD_BUILD=1 scripts/gate.sh # tests only, no game needed
```

The missions are regular `Qi` special orders added to `Data/SpecialOrders`, built from the game's objective types (slay, ship, fish, donate, reach floor, collect). Rewards use the game's Qi Gem and object rewards. Shop loot is added to the `QiGemShop` entry in `Data/Shops`. The contracts' `Condition` is a game state query, registered by the mod, that reads the team's completed missions live when the board rolls each week. On `DayStarted`, after overnight shipping has been credited, the mod sets a mail flag per rank reached and adds the rank letter straight to the player's mailbox; the reserve stock's `Condition` is a game state query on that per-player flag, and the rank letters are added to `Data/Mail`. Mission, rank and letter text lives in `WalnutRoomMissions/i18n/default.json`.

`scripts/capture.sh` starts a new game in the real game on Xvfb, builds every mission through the game's own special order code and fails if any title, description or objective line is unresolved, an item ID does not exist or a reward is missing. It also checks that each contract stays closed until the team's mission tally reaches 3, 6 or 9, then plays a real Sunday into Monday: it finishes a mission by day, ships two more through the shipping bin, checks the overnight board roll offers the Regular contract (other Qi orders are held back so the roll is predictable) and the Regular letter arrives, takes its gift, finishes three more missions by day and checks that the Partner letter arrives on Tuesday and no gift comes twice. It then rewrites `docs/screenshots/`. `python3 scripts/icon.py` redraws `media/icon-400.png` from its pixel grid.

See [THIRD_PARTY.md](THIRD_PARTY.md) for credits and licences.

## Contributing

See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) and [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md).

## Licence

[MIT](LICENSE)

## Support

Free, with nothing locked behind it. If it saves you time, you can [sponsor me on GitHub](https://github.com/sponsors/cjber), which takes no fees, or [buy me a coffee on Ko-fi](https://ko-fi.com/cjber). For help or bug reports, [join me on Discord](https://discord.gg/FpHugGxRJY) or [open an issue](https://github.com/cjber/walnut-room-missions/issues).

[![Join me on Discord](https://raw.githubusercontent.com/cjber/forever-core/main/docs/discord-button.png)](https://discord.gg/FpHugGxRJY) [![Sponsor me on GitHub](https://raw.githubusercontent.com/cjber/forever-core/main/docs/github-sponsors-button.png)](https://github.com/sponsors/cjber) [![Support me on Ko-fi](https://raw.githubusercontent.com/cjber/forever-core/main/docs/kofi-button.png)](https://ko-fi.com/cjber)

Made by Cillian Berragan · [cillian.dev](https://cillian.dev/) · [GitHub](https://github.com/cjber)
