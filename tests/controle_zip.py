"""Contrôle indépendant du seul profil de mire codex-mc012."""
import hashlib
import json
import os
from pathlib import Path
import sqlite3
import sys
import zipfile

root = Path(os.environ["LOCALAPPDATA"]) / "McSkys/MaCapture/profil-codex-mc012"
out = Path("tests/obj/mc012").resolve()
stage = sys.argv[1]
if stage in ("refus", "retirer"):
    with sqlite3.connect((root / "catalogue.db").as_uri() + "?mode=rw", uri=True) as db:
        db.execute("CREATE TRIGGER refus BEFORE UPDATE ON Captures BEGIN SELECT RAISE(IGNORE); END"
                   if stage == "refus" else "DROP TRIGGER refus")
    sys.exit()


def inspect(folder):
    result = {}
    for name, tables in (("catalogue", ["Captures", "CaptureTags", "Tags", "Categories"]),
                         ("images", ["Images"])):
        db = sqlite3.connect((folder / (name + ".db")).as_uri() + "?mode=ro", uri=True)
        assert db.execute("PRAGMA integrity_check").fetchall() == [("ok",)]
        assert not db.execute("PRAGMA foreign_key_check").fetchall()
        for table in tables:
            result[table] = db.execute("SELECT * FROM " + table + " ORDER BY rowid").fetchall()
        db.close()
    return result


active = inspect(root)
assert not list((root / "travail").glob("*")) and not (root / "restauration").exists()
if stage == "vide":
    assert not any(active.values())
    sys.exit()

with zipfile.ZipFile(out / "mire.zip") as archive:
    assert archive.namelist() == ["catalogue.db", "images.db"] and archive.testzip() is None
    files = [archive.read(name) for name in archive.namelist()]
    assert archive.comment.decode() == "".join(hashlib.sha256(data).hexdigest().upper() for data in files)
    folder = out / "windows"
    assert sorted(p.name for p in folder.iterdir()) == archive.namelist()
    assert files == [(folder / name).read_bytes() for name in archive.namelist()]

saved = inspect(folder)
assert saved["Tags"] == [(1, "Un"), (2, "Deux")] and saved["Categories"] == [(1, "Mires")]
assert saved["CaptureTags"] == [(1, 1), (1, 2)]
[(i, image, title, date, desc, note, category, favorite, marks, thumb, w, h, size)] = saved["Captures"]
[(key, blob, sha)] = saved["Images"]
assert i == key == image == favorite == category == 1 and (w, h) == (540, 330)
assert title == "Mire A" and note == "Version A" and json.loads(marks)[0]["tool"] == "Flèche"
assert thumb.startswith(b"\x89PNG") and size == len(blob) and sha == hashlib.sha256(blob).digest()
assert sha.hex().upper() == (out / "original.sha256").read_text().strip()
if stage == "B":
    assert active["Captures"][0][2] == "Mire B" and active["Images"] == saved["Images"]
    assert active["Captures"][0][7] == 0
else:
    assert active == saved
print(stage, "1/1", "original", sha.hex(), "miniature", hashlib.sha256(thumb).hexdigest())
