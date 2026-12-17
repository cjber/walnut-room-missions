#!/usr/bin/env python3
"""Rebuild media/icon-400.png from real Stardew Valley sprites."""
from pathlib import Path
import sys
from PIL import Image

root = Path(__file__).resolve().parent.parent
textures = Path(sys.argv[1]) if len(sys.argv) > 1 else root / ".cache/capture-textures"
mrqi_path = textures / "MrQi.png"
objects_path = textures / "springobjects.png"
for path in (mrqi_path, objects_path):
    if not path.exists():
        raise SystemExit(f"missing {path}; run scripts/capture.sh first")

mrqi_sheet = Image.open(mrqi_path).convert("RGBA")
objects = Image.open(objects_path).convert("RGBA")

# Mr. Qi facing the player: first 16x32 frame of Characters/MrQi.
mrqi = mrqi_sheet.crop((0, 0, 16, 32))
# Qi Gem (object 858) and Prismatic Shard (object 74) on the 24-column spring objects sheet.
qi_gem_id, prismatic_shard_id = 858, 74
col, row = qi_gem_id % 24, qi_gem_id // 24
qi_gem = objects.crop((col * 16, row * 16, col * 16 + 16, row * 16 + 16))
col, row = prismatic_shard_id % 24, prismatic_shard_id // 24
prismatic_shard = objects.crop((col * 16, row * 16, col * 16 + 16, row * 16 + 16))

# Composed on a 50x50 pixel grid, then scaled 8x with nearest neighbour.
canvas = Image.new("RGBA", (50, 50), (42, 28, 72, 255))
canvas.alpha_composite(mrqi, (3, 9))
canvas.alpha_composite(qi_gem, (29, 7))
canvas.alpha_composite(prismatic_shard, (29, 27))
out = root / "media/icon-400.png"
canvas.resize((400, 400), Image.NEAREST).save(out)
print(f"Wrote {out}")
