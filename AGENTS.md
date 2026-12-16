# AGENTS.md

SMAPI mod for Stardew Valley 1.6.15 (SMAPI 4.5.2, C#, .NET 6) that adds new Mr. Qi missions to the Walnut Room special orders board, raises Qi Gem rewards and adds high-value loot to Qi's Walnut Room shop.

## Commands

- Gate (tests, mod build, package): `scripts/gate.sh`
- Tests only (no game install needed): `SKIP_MOD_BUILD=1 scripts/gate.sh`

## Conventions

- `Core/` holds game-independent rules and the mission catalog; it is compiled into both the mod and the tests. Keep game types out of it.
- Player-facing text lives in `WalnutRoomMissions/i18n/default.json`; every mission key in `Core/MissionCatalog.cs` needs its strings there (a test enforces it).
- The mod project needs a local Stardew Valley install; CI runs only the tests.
- No em or en dashes in any text.

## Standards

- `repo-standards`
