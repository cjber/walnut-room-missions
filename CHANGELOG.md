# Changelog

All notable changes to this project are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project uses
[Semantic Versioning](https://semver.org/).

## [Unreleased]

### Added

- Four new missions: Island Orchard, Dragon's Hoard, Serpent Hunt and Golden Clutch, for twelve in all.
- Generic Mod Config Menu support: the four options appear in its menu and changes apply without restarting.
- `walnut_missions reload` console command reloads `config.json` and refreshes the mission data, strings and shop loot.
- Mission board descriptions name the extra item reward when item rewards are on.

### Changed

- New icon: a hand-drawn Qi Gem and Golden Walnut.
- Tropical Angler's board text uses British spelling.
- Raised the minimum SMAPI version to 4.5.2.

### Fixed

- Missions are marked as island orders so Qi's board styles them correctly and only offers them after the island is unlocked.
- The extra shop offers skip an item another mod already sells for Qi Gems instead of listing it twice.
- Mission text stays available when the new missions are turned off while one of them is still active.
- Out-of-range or non-numeric reward multipliers are clamped safely and saved back to `config.json`.

## [1.0.0] - 2026-12-16

### Added

- Eight new Mr. Qi missions on the Walnut Room special orders board, each paying Qi Gems plus an item reward.
- Qi Gem rewards for every Walnut Room mission, vanilla ones included, scaled by a configurable multiplier (1.5x by default).
- Prismatic Shards, Golden Animal Crackers, Golden Mystery Boxes, Treasure Totems, Iridium Sprinklers and Radioactive Bars in Qi's Walnut Room shop.
- `walnut_missions` console command listing the missions, rewards and what is on Qi's board.
