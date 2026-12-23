"""Native-size background derivatives. Python 3.13, NumPy 2.2.1, Pillow 11.0.0.
Run with --write to build the four PNGs here. Default: verify in memory.
"""
import argparse
import hashlib
from io import BytesIO
from pathlib import Path

import numpy as np
from PIL import Image

HERE = Path(__file__).resolve().parent
SOURCE = HERE.parents[1] / "ArtSource"
HASHES = {
    "Awakening": "0ea3333f025450744f7f2e327197c827b0d0092965abce0f6ed08eac75353ad1",
    "Crossing": "cda1afa50d9201310e7fcb4a22a142299724247daea01ec1a4fba51f83961cef",
    "Trap": "b2d9f84df4aaab663f1039d77d378a0dc6bdff748b69842ac918636f79ab889b",
    "LastTick": "7576bc01aaba81951cb46a5a9f706753a738591450cf81f305ff0c4477cb165f",
}
DARK = (21, 23, 25)
STEEL = (48, 53, 54)
METAL = (102, 80, 67)
HIGHLIGHT = (230, 223, 202)

# Normalized center, horizontal/vertical radii, peak blend, palette pivot.
# Overlaps use the strongest blend only, so compression cannot accumulate.
ROOMS = {
    "Awakening": [
        (.50, .46, .49, .19, .32, STEEL),  # rear walkway
        (.50, .90, .64, .13, .43, METAL),  # decorative floor
    ],
    "Crossing": [
        (.71, .526, .185, .32, .50, STEEL),  # suspended lift
        (.68, .51, .125, .15, .63, DARK),  # shuttle B
        (.45, .51, .21, .18, .16, HIGHLIGHT),  # lift the haze behind shuttle A
        (.18, .505, .14, .16, .34, DARK),  # spawn and takeoff
    ],
    "Trap": [
        (.693, .425, .17, .31, .42, STEEL),  # press
        (.693, .487, .125, .115, .56, STEEL),  # warning stripes
        (.51, .572, .41, .115, .24, DARK),  # blade corridor
    ],
    "LastTick": [
        (.55, .526, .45, .145, .38, STEEL),  # transfer and blade
        (.71, .535, .21, .145, .42, STEEL),  # door approach
    ],
}


def build(room):
    data = (SOURCE / f"{room}_Attempt01" / f"{room}.png").read_bytes()
    if hashlib.sha256(data).hexdigest() != HASHES[room]:
        raise ValueError(f"Unexpected original for {room}")
    image = Image.open(BytesIO(data))
    if image.mode != "RGB":
        raise ValueError(image.mode)
    y, x = np.ogrid[0:1:complex(image.height), 0:1:complex(image.width)]
    total = np.zeros((image.height, image.width))
    peak = np.zeros_like(total)
    tint = np.zeros((*total.shape, 3))
    for cx, cy, rx, ry, strength, pivot in ROOMS[room]:
        distance = np.hypot((x - cx) / rx, (y - cy) / ry)
        t = np.clip((1 - distance) / .70, 0, 1)
        weight = strength * t * t * (3 - 2 * t)
        peak = np.maximum(peak, weight)
        total += weight
        tint += weight[..., None] * pivot
    # Average overlapping pivots continuously. No resampling or spatial blur.
    tint /= np.maximum(total[..., None], 1e-12)
    rgb = np.asarray(image)
    result = rgb + peak[..., None] * (tint - rgb)
    stream = BytesIO()
    Image.fromarray(np.rint(result).astype(np.uint8)).save(stream, "PNG")
    return stream.getvalue()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Rebuild production copies")
    args = parser.parse_args()
    for room in ROOMS:
        path = HERE / f"{room}.png"
        png = build(room)
        if args.write:
            path.write_bytes(png)
        elif path.read_bytes() != png:
            raise ValueError(f"Reproduction failed for {room}")
        print(room, hashlib.sha256(png).hexdigest())
