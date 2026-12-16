#!/usr/bin/env bash
# Package the built mod as dist/walnut-room-missions.zip.
set -euo pipefail
cd "$(dirname "$0")/.."

out=WalnutRoomMissions/bin/Release/net6.0
stage=dist/stage/WalnutRoomMissions
rm -rf dist/stage
mkdir -p "$stage"
cp "$out/WalnutRoomMissions.dll" WalnutRoomMissions/manifest.json "$stage/"
cp -r WalnutRoomMissions/i18n "$stage/"
rm -f dist/walnut-room-missions.zip
(cd dist/stage && zip -qr ../walnut-room-missions.zip WalnutRoomMissions)
rm -rf dist/stage
echo "Packaged dist/walnut-room-missions.zip"
