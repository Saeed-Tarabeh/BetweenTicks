"""Run with Python 3.13 on Windows. Re-running checks the existing OGG without replacing it."""

import argparse
import ctypes as ct
import hashlib
from contextlib import contextmanager
from pathlib import Path
from tempfile import TemporaryDirectory


HERE = Path(__file__).resolve().parent
SOURCE = HERE.parents[1] / "ArtSource/Audio/lonely_echoes_loop.flac"
OUTPUT = HERE / "TimeEngine.ogg"
DLL = Path(r"C:\Program Files\Epic Games\UE_5.8\Engine\Binaries\ThirdParty\libsndfile\Win64\libsndfile-1.dll")
SOURCE_HASH = "de4308060db1832e3f8d08d0ca73e95d6b772f20e9fc9c2362a0e8a89259d747"
DLL_HASH = "3b84c05dad55ef53df93d871af64e12bf26e5a9ef6c38e77359b17ad885ba833"
FRAMES, RATE, CHANNELS = 3_686_400, 48_000, 2
READ, WRITE = 0x10, 0x20
FLAC_PCM24, OGG_VORBIS = 0x170003, 0x200060
SET_VBR_QUALITY = 0x1300


class Info(ct.Structure):
    _fields_ = [("frames", ct.c_int64)] + [
        (name, ct.c_int) for name in ("rate", "channels", "format", "sections", "seekable")
    ]


def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def load_library(source=SOURCE):
    if digest(DLL) != DLL_HASH or digest(source) != SOURCE_HASH:
        raise ValueError("Unexpected converter or input SHA-256")
    lib = ct.CDLL(str(DLL))
    handle = ct.c_void_p
    for name, result, args in [
        ("sf_version_string", ct.c_char_p, []),
        ("sf_wchar_open", handle, [ct.c_wchar_p, ct.c_int, ct.POINTER(Info)]),
        ("sf_close", ct.c_int, [handle]),
        ("sf_error", ct.c_int, [handle]),
        ("sf_strerror", ct.c_char_p, [handle]),
        ("sf_command", ct.c_int, [handle, ct.c_int, handle, ct.c_int]),
        ("sf_readf_float", ct.c_int64, [handle, ct.POINTER(ct.c_float), ct.c_int64]),
        ("sf_writef_float", ct.c_int64, [handle, ct.POINTER(ct.c_float), ct.c_int64]),
    ]:
        fn = getattr(lib, name)
        fn.restype, fn.argtypes = result, args
    return lib


@contextmanager
def audio(lib, path, fmt, mode=READ):
    info = Info(0, RATE, CHANNELS, fmt) if mode == WRITE else Info()
    handle = lib.sf_wchar_open(str(path), mode, ct.byref(info))
    if not handle:
        raise OSError(lib.sf_strerror(None))
    try:
        if mode == READ and (info.frames, info.rate, info.channels, info.format) != (
            FRAMES, RATE, CHANNELS, fmt
        ):
            raise ValueError(f"Unexpected audio format or length in {path}")
        yield handle
    finally:
        if lib.sf_close(handle):
            raise OSError(f"Could not finalize {path}")


def decode(lib, path, fmt):
    samples = (ct.c_float * (FRAMES * CHANNELS))()
    with audio(lib, path, fmt) as src:
        count = lib.sf_readf_float(src, samples, FRAMES)
        extra = (ct.c_float * CHANNELS)()
        if count != FRAMES or lib.sf_readf_float(src, extra, 1) or lib.sf_error(src):
            raise OSError(f"Incomplete or unexpected decode of {path}")
    return samples


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", type=Path, default=SOURCE, help="Hash-verified original FLAC")
    source = parser.parse_args().source
    lib = load_library(source)
    quality = ct.c_double(0.70)
    print(lib.sf_version_string().decode(), "Vorbis quality", quality.value)
    samples = decode(lib, source, FLAC_PCM24)
    with TemporaryDirectory(dir=HERE) as folder:
        candidate = Path(folder) / OUTPUT.name
        with audio(lib, candidate, OGG_VORBIS, WRITE) as dst:
            if lib.sf_command(dst, SET_VBR_QUALITY, ct.byref(quality), ct.sizeof(quality)) != 1:
                raise OSError("Encoder rejected Vorbis quality")
            # Bound the encoder's native stack usage on Windows.
            for start in range(0, FRAMES, 4096):
                frames = min(4096, FRAMES - start)
                offset = start * CHANNELS * ct.sizeof(ct.c_float)
                block = ct.cast(ct.byref(samples, offset), ct.POINTER(ct.c_float))
                if lib.sf_writef_float(dst, block, frames) != frames or lib.sf_error(dst):
                    raise OSError("Incomplete encode")
        decoded = decode(lib, candidate, OGG_VORBIS)
        if OUTPUT.exists():
            # Container serial numbers can change. Compare all decoded samples.
            if bytes(decoded) != bytes(decode(lib, OUTPUT, OGG_VORBIS)):
                raise ValueError("Existing derivative differs. No file replaced.")
            print("Decoded samples match the existing derivative.")
        else:
            # Inherit the project folder's permissions, not the private temp directory's.
            with OUTPUT.open("xb") as target:
                target.write(candidate.read_bytes())
    print(OUTPUT, digest(OUTPUT))


if __name__ == "__main__":
    main()
