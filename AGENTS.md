# AGENTS.md

SMAPI mod for Stardew Valley 1.6.15 (SMAPI 4.5.2, C#, .NET 6) that adds eight Mr. Qi missions to the Walnut Room special orders board, raises Qi Gem rewards and adds high-value loot to Qi's Walnut Room shop.

## Commands

- Setup: install the .NET 6 SDK for the mod and the .NET 8 SDK for the tests. The mod build needs a local Stardew Valley install; the build package finds Steam or GOG installs, or set `GAME_PATH`.
- Tests only (no game install needed): `SKIP_MOD_BUILD=1 scripts/gate.sh`
- Gate (tests, mod build, `dist/walnut-room-missions.zip`): `scripts/gate.sh`
- Captures: `scripts/capture.sh` runs the test-only `tests/capture/WalnutRoomMissions.Capture` helper on Xvfb and rewrites `docs/screenshots/`; `python3 scripts/build-icon.py` rebuilds `media/icon-400.png` from the captured game sprites.
- Release: run the gate, sign and push a `vX.Y.Z` tag on `main`, then upload `dist/walnut-room-missions.zip` to the GitHub release.

## Conventions

- `Core/` holds game-independent rules, the mission catalog, shop loot and config defaults; it is compiled into both the mod and the tests. Keep game types out of it.
- Player-facing text lives in `WalnutRoomMissions/i18n/default.json`; every mission key in `Core/MissionCatalog.cs` and every config or command key in `Core/ModTextKeys.cs` needs its strings there (tests enforce it).
- `WalnutRoomMissions/manifest.json` `Version` matches the release tag and the csproj `Version`.
- No em or en dashes in any text.

## Standards

- `repo-standards`
- `game-mod`
- `stardew-mod`

## Waivers

- MOD-13: SMAPI has no headless mode; the local gate compiles the mod against the game and unit tests cover `Core/`, with no scripted full-game smoke.
- MOD-15: the game DLLs cannot be fetched in CI; CI runs the tests only and `scripts/gate.sh` builds and packages locally.
