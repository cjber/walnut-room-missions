[![Source on GitHub](https://img.shields.io/badge/source-GitHub-181717?logo=github)](https://github.com/cjber/walnut-room-missions) [![Discord](https://img.shields.io/badge/help-Discord-5865F2?logo=discord&logoColor=white)](https://discord.gg/FpHugGxRJY)

Adds twelve new Mr. Qi missions to the Walnut Room on Ginger Island, and a standing that Qi raises as you finish them: letters with gifts, harder contracts on the board and reserve stock in his shop. Check Qi's special orders board each week.

![Qi's board in the Walnut Room offering Dragon's Hoard for 60 Qi Gems and Serpent Hunt for 45, with the room around it](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/qi-board.png)

## Twelve new missions

The new missions join Qi's own challenges in the weekly rotation of the board, and none of them repeats one. Each pays Qi Gems and an item, and the board names the item in the description.

![Mr. Qi's mission board in the Walnut Room](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/qi-room.png)

The Walnut Room with the player at Mr. Qi's mission board, its new-mission marker lit, and Mr. Qi at his desk.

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

Every Walnut Room mission, Qi's own included, pays 1.5x Qi Gems by default.

## Qi's standing

Mr. Qi keeps count of the new missions you finish. Each counts once, for the whole farm team, and Qi checks the tally overnight. At 3 missions you are Qi's Regular, at 6 Qi's Partner and at 9 Qi's Insider. Each rank brings a letter with a gift and reserve stock in his shop the next morning, and lets the weekly board offer a contract.

![Mr. Qi's letter to a new Qi's Regular with five Mega Bombs enclosed](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/qi-letter.png)

Mr. Qi's letter on reaching Qi's Regular, with the gift of five Mega Bombs enclosed.

Letter gifts are 5 Mega Bombs, 2 Magic Rock Candies and a Prismatic Shard. Qi's own challenges and the contracts do not count towards a rank, and ranks stay once earned.

## Contracts

Each rank opens one contract: Slayer's Contract at Regular, Grower's Contract at Partner and Collector's Contract at Insider. They ask for two things at once and pay more than any mission, from 80 to 120 Qi Gems before the multiplier plus 20 Mega Bombs, 25 Iridium Bars or 3 Prismatic Shards. Slayer's and Grower's run two weeks, while Collector's lasts until the season ends.

![Qi's board offering Slayer's Contract for 120 Qi Gems and Grower's Contract for 135, both for 14 days](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/qi-contracts.png)

Slayer's Contract and Grower's Contract on the board, paying 120 and 135 Qi Gems at the default 1.5x multiplier, each open for 14 days. The board was set to these two for the capture.

## Shop loot

Qi's Walnut Room shop sells Prismatic Shards (40 Qi Gems), Golden Animal Crackers (30), Golden Mystery Boxes (10), Treasure Totems (8), Iridium Sprinklers (6) and Radioactive Bars (5) from the start.

![Qi's Gem shop listing Golden Mystery Box for 10 Qi Gems, Treasure Totem for 8, Iridium Sprinkler for 6 and Radioactive Bar for 5](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/qi-shop.png)

The last four items of that stock: Golden Mystery Box for 10 Qi Gems, Treasure Totem for 8, Iridium Sprinkler for 6 and Radioactive Bar for 5.

Ranks add a reserve: Omni Geode (2) and Mega Bomb (3) for Regulars, Magic Rock Candy (20) and Iridium Bar (4) for Partners, and Golden Coconut (50) for Insiders.

![Qi's Gem shop listing Mega Bomb for 3 Qi Gems, Magic Rock Candy for 20, Iridium Bar for 4 and Golden Coconut for 50](https://raw.githubusercontent.com/cjber/walnut-room-missions/main/docs/screenshots/qi-reserve.png)

The reserve stock at Qi's Insider: Mega Bomb for 3 Qi Gems, Magic Rock Candy for 20, Iridium Bar for 4 and Golden Coconut for 50.

## Config

If Generic Mod Config Menu is installed, the five options appear in its menu and changes apply without restarting. Otherwise edit `config.json` in the mod folder after the first launch:

- `AddMissions` (default `true`): add the new missions, and the contracts when `QiStanding` is on, to Qi's board.
- `GemRewardMultiplier` (default `1.5`): Qi Gem multiplier for every Walnut Room mission, 0 to 10. Rewards never drop below 1 gem.
- `ItemRewards` (default `true`): give the item reward on top of Qi Gems.
- `QiStanding` (default `true`): rank letters, the three contracts and the reserve shop stock.
- `AddShopLoot` (default `true`): add the extra loot to Qi's shop.

Reward changes apply to new missions the board offers; a mission already on the board or accepted keeps the reward it was offered with. Run `walnut_missions` in the SMAPI console to see the missions, your rank and what is on the board, and `walnut_missions reload` to reload `config.json`.

## Languages

The mod is available in English, French, German, Hungarian, Italian, Japanese, Korean, Brazilian Portuguese, Russian, Simplified Chinese, Spanish and Turkish. All languages except English are machine translated. Corrections are welcome.

## Compatibility

Needs Stardew Valley 1.6.15, SMAPI 4.5.2 or later and access to the Walnut Room (100 Golden Walnuts found). Works in single player and multiplayer: install it on the host and every player, with the same config. Finished missions count for the whole team, each player earns their own letters and reserve stock, and the board offers contracts by the team's tally. The mod adds no world objects, and removing it leaves your saves loadable.

Other mods that add Qi missions or change Qi's shop can be installed alongside it. The extra shop offers are skipped when another entry already sells the same item for Qi Gems, and the Qi Gem multiplier applies to every Qi order on the board, including other mods' Qi missions.

## Support

Free, with nothing locked behind it. If it saves you time, you can [sponsor me on GitHub](https://github.com/sponsors/cjber), which takes no fees, or [buy me a coffee on Ko-fi](https://ko-fi.com/cjber). For help or bug reports, [join me on Discord](https://discord.gg/FpHugGxRJY) or [open an issue](https://github.com/cjber/walnut-room-missions/issues).

[![Join me on Discord](https://raw.githubusercontent.com/cjber/forever-core/main/docs/discord-button.png)](https://discord.gg/FpHugGxRJY) [![Sponsor me on GitHub](https://raw.githubusercontent.com/cjber/forever-core/main/docs/github-sponsors-button.png)](https://github.com/sponsors/cjber) [![Support me on Ko-fi](https://raw.githubusercontent.com/cjber/forever-core/main/docs/kofi-button.png)](https://ko-fi.com/cjber)

Made by Cillian Berragan · [cillian.dev](https://cillian.dev/) · [GitHub](https://github.com/cjber)
