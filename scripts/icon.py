#!/usr/bin/env python3
"""Draw media/icon-400.png from the hand-placed 25x25 pixel grid below, scaled 16x with nearest neighbour."""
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
    "O": (90, 52, 16),     # walnut outline
    "G": (255, 227, 138),  # walnut highlight
    "g": (240, 183, 47),   # walnut gold
    "b": (196, 127, 26),   # walnut shadow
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

WALNUT = [
    "..OOOOO..",
    ".OGGObgO.",
    "OGgbgOgbO",
    "OGggbObgO",
    "OgbggOgbO",
    "OggbgObgO",
    "ObgbgOgbO",
    ".ObbbObO.",
    "..OOOOO..",
]

SIZE, SCALE = 25, 16


def main() -> None:
    grid = [["."] * SIZE for _ in range(SIZE)]
    # Each gem row is centred on column 11, starting at row 2.
    for y, row in enumerate(GEM):
        x0 = 11 - len(row) // 2
        for x, ch in enumerate(row):
            grid[2 + y][x0 + x] = ch
    for y, row in enumerate(WALNUT):
        for x, ch in enumerate(row):
            if ch != ".":
                grid[15 + y][15 + x] = ch

    image = Image.new("RGB", (SIZE, SIZE))
    image.putdata([PALETTE[ch] for row in grid for ch in row])
    out = Path(__file__).resolve().parent.parent / "media" / "icon-400.png"
    image.resize((SIZE * SCALE, SIZE * SCALE), Image.NEAREST).save(out)
    print(f"Wrote {out}")


if __name__ == "__main__":
    main()
