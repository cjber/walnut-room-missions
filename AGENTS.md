# AGENTS.md

SMAPI mod for Stardew Valley 1.6.15 (SMAPI 4.5.2, C#, .NET 6) that adds twelve Mr. Qi missions to the Walnut Room special orders board, raises Qi Gem rewards and adds high-value loot to Qi's Walnut Room shop.

## Commands

- Setup: install the .NET 6 SDK for the mod and the .NET 8 SDK for the tests. The mod build needs a local Stardew Valley install; the build package finds Steam or GOG installs, or set `GAME_PATH`.
- Tests only (no game install needed): `SKIP_MOD_BUILD=1 scripts/gate.sh`
- Gate (tests, mod build, `dist/walnut-room-missions.zip`): `scripts/gate.sh`
- Game check and captures: `flock -o ~/.cache/agent-scratch/mods-restructure/capture.lock scripts/capture.sh` (its builds run with no MSBuild or Roslyn server, so nothing outlives the run holding the lock) runs the test-only `tests/capture/WalnutRoomMissions.Capture` helper on Xvfb, builds every mission through the game's own special order code (fails on unresolved text, unknown item IDs or missing rewards) and rewrites `docs/screenshots/`.
- Icon: `python3 scripts/icon.py` redraws `media/icon-400.png` from its hand-placed pixel grid.
- Release: run the gate, sign and push a `vX.Y.Z` tag on `main`, then upload `dist/walnut-room-missions.zip` to the GitHub release.

## Conventions

- `Core/` holds game-independent rules, the mission catalog, shop loot and config defaults; it is compiled into both the mod and the tests. Keep game types out of it.
- Player-facing text lives in `WalnutRoomMissions/i18n/default.json`; every mission key in `Core/MissionCatalog.cs` and every config or command key in `Core/ModTextKeys.cs` needs its strings there (tests enforce it).
- `WalnutRoomMissions/manifest.json` `Version` matches the release tag; it is the only place the version lives.
- No em or en dashes in any text.

## Standards

- `repo-standards`
- `game-mod`
- `stardew-mod`

## Waivers

- MOD-13: SMAPI has no headless mode; the local `scripts/capture.sh` run is the game harness (it checks every mission in game), and CI runs the `Core/` unit tests.
- MOD-15: the game DLLs cannot be fetched in CI; CI runs the tests only and `scripts/gate.sh` builds and packages locally.
