"""Private JSON adapter for the SuperZip desktop process."""
import contextlib
import io
import json
import os
import sys
from types import SimpleNamespace

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import szip


def run(request):
    args = SimpleNamespace(**request)
    args.force = False
    if args.action == "create":
        args.jobs = 1
        with contextlib.redirect_stdout(io.StringIO()):
            szip.create(args)
        return []

    archive = szip.Archive(args.archive)
    index = archive.index
    if args.action == "test":
        for entry in index["files"]:
            for _ in archive.chunks(entry):
                pass
        return []
    if args.action == "list":
        return [[name, 0, True] for name in index["dirs"]] + [
            [entry["name"], entry["size"], False] for entry in index["files"]]
    if args.action != "extract":
        raise ValueError("Unknown archive operation")
    selected = {name.replace("\\", "/").rstrip("/") for name in args.selected}

    def keep(name):
        if not selected:
            return True
        while name:
            if name in selected:
                return True
            name = name.rpartition("/")[0]
        return False

    index["dirs"] = [d for d in index["dirs"] if keep(d)]
    index["files"] = [f for f in index["files"] if keep(f["name"])]
    if selected and not (index["dirs"] or index["files"]):
        raise ValueError("The selected entries are no longer available.")
    with contextlib.redirect_stdout(io.StringIO()):
        szip.extract(args, archive)
    return []


if __name__ == "__main__":
    try:
        json.dump(run(json.load(sys.stdin.buffer)), sys.stdout, ensure_ascii=True)
    except Exception as exc:
        sys.exit(f"Cannot process .sz archive: {exc}")
