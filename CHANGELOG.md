# Changelog

All notable changes to this project are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project uses
[Semantic Versioning](https://semver.org/).

## [Unreleased]

### Changed

- Collector's Contract lasts two weeks, like the other contracts, instead of ending with the season. As a two-week contract, Qi can also offer it from the 16th of a season on. A contract already accepted keeps its old end date.

## [1.1.0] - 2026-12-18

### Added

- Qi's standing: finishing 3, 6 and 9 of the new missions makes you Qi's Regular, Partner and Insider. Each rank brings a letter from Mr. Qi with a gift, a contract on the board and reserve stock in his shop.
- Three contracts: Slayer's, Grower's and Collector's, each with two objectives and a bigger reward than any mission.
- Reserve stock in Qi's shop for ranked players: Omni Geode, Mega Bomb, Magic Rock Candy, Iridium Bar and Golden Coconut.
- `QiStanding` option, in the config menu too, to turn the standing system off.
- `walnut_missions` shows your rank and how many missions are left for the next one.
- Four new missions: Island Orchard, Dragon's Hoard, Serpent Hunt and Golden Clutch, for twelve in all.
- Generic Mod Config Menu support: the five options appear in its menu and changes apply without restarting.
- `walnut_missions reload` console command reloads `config.json` and refreshes the mission data, strings and shop loot.
- Mission board descriptions name the extra item reward when item rewards are on.

### Changed

- New icon: a single hand-drawn Qi Gem.
- Tropical Angler's board text uses British spelling.
- Raised the minimum SMAPI version to 4.5.2.

### Fixed

- The extra shop offers skip an item another mod already sells for Qi Gems instead of listing it twice.
- Mission text stays available when the new missions are turned off while one of them is still active.
- Out-of-range or non-numeric reward multipliers are clamped safely and saved back to `config.json`.

## [1.0.0] - 2026-12-16

### Added

- Eight new Mr. Qi missions on the Walnut Room special orders board, each paying Qi Gems plus an item reward.
- Qi Gem rewards for every Walnut Room mission, vanilla ones included, scaled by a configurable multiplier (1.5x by default).
- Prismatic Shards, Golden Animal Crackers, Golden Mystery Boxes, Treasure Totems, Iridium Sprinklers and Radioactive Bars in Qi's Walnut Room shop.
- `walnut_missions` console command listing the missions, rewards and what is on Qi's board.
