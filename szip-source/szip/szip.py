#!/usr/bin/env python3
"""szip: a lossless archiver for the .sz format. Python 3.8+, standard library only."""
import argparse, bz2, hashlib, json, lzma, os, struct, sys, tempfile, zlib
from concurrent.futures import ThreadPoolExecutor

MAGIC, END = b"SZA1", b"SZAE"
FOOTER = struct.Struct("<QI4s")          # index offset, index length, end magic
BLOCK = 16 * 1024 * 1024
STORE, ZLIB, BZ2, XZ = range(4)
DECODERS = {STORE: bytes, ZLIB: zlib.decompress, BZ2: bz2.decompress, XZ: lzma.decompress}

def xz(data, preset, pre=None, lc=3):
    main = {"id": lzma.FILTER_LZMA2, "preset": preset,
            "dict_size": max(4096, len(data)), "lc": lc, "lp": 0}
    return lzma.compress(data, format=lzma.FORMAT_XZ, filters=([pre] if pre else []) + [main])

def compress_block(data, level):
    """Try several methods and keep the smallest result."""
    best = (STORE, data)
    def attempt(method, out):
        nonlocal best
        if len(out) < len(best[1]):
            best = (method, out)
    if level == "fast":
        attempt(ZLIB, zlib.compress(data, 6))
        return best
    attempt(ZLIB, zlib.compress(data, 9))
    if level == "normal":
        attempt(XZ, xz(data, 6))
        return best
    hard = 9 | lzma.PRESET_EXTREME
    attempt(BZ2, bz2.compress(data, 9))
    attempt(XZ, xz(data, hard))
    attempt(XZ, xz(data, hard, lc=4))
    attempt(XZ, xz(data, hard, {"id": lzma.FILTER_X86}))          # programs (.exe, .dll)
    for dist in (1, 2, 3, 4):                                     # audio, images, tables
        attempt(XZ, xz(data, hard, {"id": lzma.FILTER_DELTA, "dist": dist}))
    return best

def scan(inputs, skip):
    files, dirs, seen = [], [], set()
    def add(full, name, is_dir):
        if os.path.islink(full) or os.path.abspath(full) == skip:
            return
        if name in seen:
            raise SystemExit(f"error: two inputs have the same name: {name}")
        seen.add(name)
        if is_dir:
            dirs.append(name)
        elif os.path.isfile(full):
            files.append((full, name))
    for item in inputs:
        item = os.path.abspath(item)
        if not os.path.exists(item):
            raise SystemExit(f"error: not found: {item}")
        base = os.path.dirname(item)
        rel = lambda p: os.path.relpath(p, base).replace(os.sep, "/")
        add(item, rel(item), os.path.isdir(item))
        for root, subdirs, names in os.walk(item):
            for n in subdirs:
                add(os.path.join(root, n), rel(os.path.join(root, n)), True)
            for n in names:
                add(os.path.join(root, n), rel(os.path.join(root, n)), False)
    # similar files next to each other compress better
    files.sort(key=lambda f: (os.path.splitext(f[1])[1].lower(), f[1]))
    return files, dirs

def create(args):
    out = os.path.abspath(args.archive)
    if os.path.exists(out) and not args.force:
        raise SystemExit("error: archive exists (use -f to overwrite)")
    files, dirs = scan(args.inputs, out)
    entries, blocks, known = [], [], {}
    fd, tmp = tempfile.mkstemp(dir=os.path.dirname(out), suffix=".part")
    try:
        with os.fdopen(fd, "wb") as dst, ThreadPoolExecutor(args.jobs) as pool:
            dst.write(MAGIC)
            pending, buf, total = [], bytearray(), 0
            def drain(limit):
                while len(pending) > limit:
                    size, job = pending.pop(0)
                    method, data = job.result()
                    dst.write(data)
                    blocks.append([method, size, len(data)])
            def flush():
                pending.append((len(buf), pool.submit(compress_block, bytes(buf), args.level)))
                buf.clear()
                drain(args.jobs)
            for full, name in files:
                h, size = hashlib.sha256(), 0
                with open(full, "rb") as f:
                    for chunk in iter(lambda: f.read(1 << 20), b""):
                        h.update(chunk)
                key = h.hexdigest()
                if key not in known:              # identical files are stored once
                    h, start = hashlib.sha256(), total
                    with open(full, "rb") as f:
                        while True:
                            chunk = f.read(BLOCK - len(buf))
                            if not chunk:
                                break
                            h.update(chunk)
                            buf += chunk
                            total += len(chunk)
                            if len(buf) == BLOCK:
                                flush()
                    key = h.hexdigest()
                    known[key] = (start, total - start)
                start, size = known[key]
                entries.append({"name": name, "start": start, "size": size, "sha256": key,
                                "mtime": os.path.getmtime(full)})
            if buf:
                flush()
            drain(0)
            index = lzma.compress(json.dumps({"files": entries, "dirs": dirs, "blocks": blocks}).encode())
            offset = dst.tell()
            dst.write(index)
            dst.write(FOOTER.pack(offset, len(index), END))
        os.replace(tmp, out)
    finally:
        if os.path.exists(tmp):
            os.remove(tmp)
    raw, packed = sum(e["size"] for e in entries), os.path.getsize(out)
    print(f"{len(entries)} files, {raw:,} -> {packed:,} bytes ({packed / max(raw, 1):.1%})")

class Archive:
    def __init__(self, path):
        self.f = open(path, "rb")
        length = self.f.seek(0, 2)
        self.f.seek(0)
        if length < 4 + FOOTER.size or self.f.read(4) != MAGIC:
            raise SystemExit("error: not an szip archive")
        self.f.seek(-FOOTER.size, 2)
        offset, size, end = FOOTER.unpack(self.f.read())
        if end != END:
            raise SystemExit("error: archive is truncated or damaged")
        self.f.seek(offset)
        self.index = json.loads(lzma.decompress(self.f.read(size)))
        self.pos, at = [], 4
        for _, _, packed in self.index["blocks"]:
            self.pos.append(at)
            at += packed
        self.cache = (None, b"")

    def block(self, i):
        if self.cache[0] != i:
            method, raw, packed = self.index["blocks"][i]
            self.f.seek(self.pos[i])
            data = DECODERS[method](self.f.read(packed))
            if len(data) != raw:
                raise SystemExit("error: damaged block")
            self.cache = (i, data)
        return self.cache[1]

    def chunks(self, e):
        h, at, end = hashlib.sha256(), e["start"], e["start"] + e["size"]
        while at < end:
            i, off = divmod(at, BLOCK)
            piece = self.block(i)[off:off + end - at]
            if not piece:
                raise SystemExit("error: archive is missing data")
            h.update(piece)
            at += len(piece)
            yield piece
        if h.hexdigest() != e["sha256"]:
            raise SystemExit(f"error: checksum failed: {e['name']}")

def safe_path(root, name):
    """Stop a bad archive from writing outside the output folder."""
    parts = name.split("/")
    if any(p in ("", ".", "..") or "\\" in p or ":" in p or p.endswith((" ", ".")) or getattr(os.path, "isreserved", lambda _: False)(p) for p in parts):
        raise SystemExit(f"error: unsafe path in archive: {name!r}")
    path = os.path.join(root, *parts)
    if os.path.commonpath([root, os.path.realpath(path)]) != root:
        raise SystemExit(f"error: unsafe path in archive: {name!r}")
    return path

def extract(args, archive=None):
    a = archive if archive is not None else Archive(args.archive)
    root = os.path.realpath(args.output)
    os.makedirs(root, exist_ok=True)
    for d in a.index["dirs"]:
        os.makedirs(safe_path(root, d), exist_ok=True)
    for e in a.index["files"]:
        path = safe_path(root, e["name"])
        if os.path.exists(path) and not args.force:
            raise SystemExit(f"error: {path} exists (use -f to overwrite)")
        os.makedirs(os.path.dirname(path), exist_ok=True)
        fd, tmp = tempfile.mkstemp(dir=os.path.dirname(path))
        try:
            with os.fdopen(fd, "wb") as out:
                for piece in a.chunks(e):
                    out.write(piece)
            os.replace(tmp, path)
            os.utime(path, (e["mtime"], e["mtime"]))
        finally:
            if os.path.exists(tmp):
                os.remove(tmp)
    print(f"extracted {len(a.index['files'])} files to {root}")

def show(args):
    for e in Archive(args.archive).index["files"]:
        print(f"{e['size']:>14,}  {e['name']}")

def test(args):
    a = Archive(args.archive)
    for e in a.index["files"]:
        for _ in a.chunks(e):
            pass
    print("OK: all files passed the checksum")

def main():
    p = argparse.ArgumentParser(prog="szip", description="Compressor for .sz archives")
    sub = p.add_subparsers(dest="cmd", required=True)
    c = sub.add_parser("c", help="compress")
    c.add_argument("archive")
    c.add_argument("inputs", nargs="+")
    c.add_argument("-l", "--level", choices=["fast", "normal", "max"], default="max")
    c.add_argument("-j", "--jobs", type=int, default=min(4, os.cpu_count() or 1))
    c.add_argument("-f", "--force", action="store_true")
    c.set_defaults(run=create)
    x = sub.add_parser("x", help="extract")
    x.add_argument("archive")
    x.add_argument("-o", "--output", default=".")
    x.add_argument("-f", "--force", action="store_true")
    x.set_defaults(run=extract)
    for name, fn, text in (("l", show, "list"), ("t", test, "test")):
        s = sub.add_parser(name, help=text)
        s.add_argument("archive")
        s.set_defaults(run=fn)
    args = p.parse_args()
    if getattr(args, "jobs", 1) < 1:
        p.error("--jobs must be 1 or more")
    args.run(args)

if __name__ == "__main__":
    main()
