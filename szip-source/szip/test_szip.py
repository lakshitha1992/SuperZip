import filecmp, os, subprocess, sys, tempfile
here = os.path.dirname(os.path.abspath(__file__))
with tempfile.TemporaryDirectory() as t:
    src = os.path.join(t, "data")
    os.makedirs(os.path.join(src, "empty"))
    samples = {"a.txt": b"hello world\n" * 5000, "copy.txt": b"hello world\n" * 5000,
               "random.bin": os.urandom(100_000), "zero": b"",
               "big.dat": bytes(range(256)) * 70_000}
    for n, d in samples.items():
        with open(os.path.join(src, n), "wb") as f:
            f.write(d)
    run = lambda *a: subprocess.run([sys.executable, os.path.join(here, "szip.py"), *a], check=True)
    for level in ("fast", "normal", "max"):
        arc, out = os.path.join(t, level + ".sz"), os.path.join(t, "out_" + level)
        run("c", arc, src, "-l", level)
        run("t", arc)
        run("x", arc, "-o", out)
        _, bad, err = filecmp.cmpfiles(src, os.path.join(out, "data"), samples, shallow=False)
        assert not bad and not err and os.path.isdir(os.path.join(out, "data", "empty"))
print("ALL TESTS PASSED")
