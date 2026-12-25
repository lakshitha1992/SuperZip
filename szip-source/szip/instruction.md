# szip instructions

szip packs files and folders into one `.sz` file. It is lossless: you get back the same bytes.

## Install
You need Python 3.8 or newer. No other packages.

## Use
On Windows type `python`; on Linux or macOS type `python3`.

| Task | Command |
|---|---|
| Compress | `python szip.py c backup.sz myfolder notes.txt` |
| Extract | `python szip.py x backup.sz -o restored` |
| List | `python szip.py l backup.sz` |
| Check for damage | `python szip.py t backup.sz` |

Options: `-l fast|normal|max` (default `max`), `-j N` blocks at once, `-f` overwrite.

`max` is slow and uses a lot of memory. If memory runs out, use `-j 1`.

## How the engine works
1. Identical files are stored once.
2. Similar file types are placed together and cut into 16 MiB blocks.
3. Each block is tried with zlib, bzip2 and LZMA2 (with x86 and delta filters). The smallest wins.
4. If nothing makes a block smaller, it is stored as is.

## Format (little-endian)
`SZA1` | blocks | index (XZ-compressed JSON) | index offset (8 bytes), index length (4), `SZAE`

The index lists files (name, position, size, SHA-256, time), folders, and blocks (method, raw size, packed size).
Methods: 0 store, 1 zlib, 2 bzip2, 3 XZ.

## Limits
- No tool can shrink every file. JPG, MP4, ZIP and encrypted files are already dense and will barely change.
- No password protection. Symbolic links are skipped, and file permissions are not saved.
- `.sz` is also used by Snappy, a different format. Other zip programs cannot open these files.
