#!/usr/bin/env python3
"""Draw media/icon-400.png: one Qi Gem, hand-placed on the 25x25 pixel grid below and scaled 16x with nearest neighbour."""
from pathlib import Path

from PIL import Image

PALETTE = {
    ".": (46, 33, 64),     # flat background
    "o": (26, 11, 46),     # gem outline
    "w": (255, 255, 255),  # gem highlight
    "l": (215, 166, 255),  # gem light facet
    "m": (163, 92, 240),   # gem mid facet
    "d": (109, 43, 191),   # gem dark facet
    "k": (74, 22, 138),    # gem girdle
}

GEM = [
    "ooooooooooo",
    "owwllllmmmddo",
    "owwlllllmmmmddo",
    "owlllllllmmmmmddo",
    "owllllllllmmmmmmddo",
    "okkkkkkkkkkkkkkkkkkko",
    "olllllllmmmmmmddddo",
    "ollllllmmmmmddddo",
    "olllllmmmmmdddo",
    "ollllmmmmdddo",
    "olllmmmmddo",
    "ollmmmddo",
    "olmmmdo",
    "olmdo",
    "omo",
    "o",
]

SIZE, SCALE = 25, 16


def main() -> None:
    grid = [["."] * SIZE for _ in range(SIZE)]
    # Each gem row is centred on column 12, starting at row 4.
    for y, row in enumerate(GEM):
        x0 = 12 - len(row) // 2
        for x, ch in enumerate(row):
            grid[4 + y][x0 + x] = ch

    image = Image.new("RGB", (SIZE, SIZE))
    image.putdata([PALETTE[ch] for row in grid for ch in row])
    out = Path(__file__).resolve().parent.parent / "media" / "icon-400.png"
    image.resize((SIZE * SCALE, SIZE * SCALE), Image.NEAREST).save(out)
    print(f"Wrote {out}")


if __name__ == "__main__":
    main()
