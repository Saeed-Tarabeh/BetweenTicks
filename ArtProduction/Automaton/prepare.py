"""Reproduce the accepted Automaton. Python 3.13.0, Pillow 11.0.0, NumPy 2.2.1.
Default: compare in memory. --output NEW_DIRECTORY writes separate copies.
"""
import argparse
import hashlib
from io import BytesIO
from pathlib import Path

import numpy as np
from PIL import Image, ImageFilter

HERE = Path(__file__).resolve().parent
SOURCE = HERE.parents[1] / "ArtSource/Automaton_Attempt01/Automaton.png"
SOURCE_HASH = "3ecde4d201a522a8fb0e2e39a4f7a7e73cb3047da5e969b7740e06aae57c0020"
HIGHLIGHT = np.array([230, 223, 202])
STATES = {"Amber.png": [232, 184, 109], "Frozen.png": [128, 184, 201]}


def sprites():
    data = SOURCE.read_bytes()
    if hashlib.sha256(data).hexdigest() != SOURCE_HASH:
        raise ValueError("Unexpected Automaton original")
    image = Image.open(BytesIO(data))
    alpha = image.getchannel("A").point(lambda v: v if v > 8 else 0)
    image.putalpha(alpha)
    base = image.crop(alpha.getbbox()).resize((139, 240), Image.Resampling.LANCZOS)
    pixels = np.array(base).astype(float)
    rgb = pixels[:, :, :3]

    # Soft upper-left highlight inside the existing silhouette.
    edge = 1 - np.array(base.getchannel("A").filter(ImageFilter.GaussianBlur(3))) / 255
    light = np.pad(edge, ((2, 0), (2, 0)), constant_values=1)[:-2, :-2]
    rim = np.minimum(.44, .52 * light + .24 * edge)

    # Tilted lens in visible-body coordinates. Keep the first revision inside it.
    y, x = np.mgrid[:240, :139]
    d = np.hypot((x - 125 + .16 * (y - 66)) / 11, (y - 66) / 16)
    rim = np.where(d < 1.48, rim, np.minimum(.74, 2.2 * rim))
    lit = rgb + rim[:, :, None] * np.maximum(0, HIGHLIGHT - rgb)
    weight = np.clip((1.48 - d) * 1.28, 0, 1)
    weight *= .76 + .24 * (rgb[:, :, 0] / 255)
    weight = weight[:, :, None]
    for name, color in STATES.items():
        lens = np.array(color) + np.maximum(0, 1 - d[:, :, None] * 2.3) * (HIGHLIGHT - color) * .85
        result = pixels.copy()
        result[:, :, :3] = lit * (1 - weight) + weight * lens
        result[pixels[:, :, 3] == 0] = 0
        sprite = Image.new("RGBA", (256, 256))
        sprite.paste(Image.fromarray(np.uint8(result.round())), (58, 8))
        buffer = BytesIO()
        sprite.save(buffer, format="PNG")
        yield name, buffer.getvalue()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path)
    output = parser.parse_args().output
    if output:
        output.mkdir()
    for name, data in sprites():
        if output:
            with (output / name).open("xb") as target:
                target.write(data)
        elif data != (HERE / name).read_bytes():
            raise ValueError(f"{name} differs from the accepted PNG")
        print(name, hashlib.sha256(data).hexdigest())
