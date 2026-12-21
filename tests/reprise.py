"""Oracle SQLite du seul profil jetable codex-mc011 de Mire.ps1."""
import hashlib
import json
import os
from pathlib import Path
import sqlite3
import sys

step = sys.argv[1]
root = Path(os.environ["LOCALAPPDATA"]) / "McSkys/MaCapture/profil-codex-mc011"
work = root / "travail/capture-en-cours.json"
catalog, images = [sqlite3.connect((root / (name + ".db")).as_uri() + "?mode=rw", uri=True)
                   for name in ("catalogue", "images")]
if step == "refus":
    catalog.execute("CREATE TRIGGER refus BEFORE INSERT ON Captures BEGIN SELECT RAISE(IGNORE); END")
    sys.exit()
if step == "retirer":
    catalog.execute("DROP TRIGGER refus")
    sys.exit()
assert not catalog.execute("PRAGMA foreign_key_check").fetchall()
rows = catalog.execute("SELECT id,image_id,titre,commentaire,annotations_json FROM Captures").fetchall()
blobs = images.execute("SELECT id,blob,sha256 FROM Images").fetchall()
files = sorted(p.suffix for p in work.parent.glob("*"))
print(step, "fiches", [r[:2] for r in rows], "images", [b[0] for b in blobs], "travail", files)
if step == "vide":
    assert not rows and not blobs and not files
    sys.exit()
if step in ("neuf", "bloque", "edition"):
    state = json.loads(work.read_bytes())
    assert state["titre"] == "Mire onze" and state["annotations"][0]["tool"] == "Flèche"
    assert state["capture_id"] == (1 if step == "edition" else None)
    if step != "edition":
        assert files == [".json", ".png"] and not rows
        assert state["image_id"] == (1 if step == "bloque" else None)
        assert not blobs if step == "neuf" else blobs == [(1, work.with_suffix(".png").read_bytes(), bytes.fromhex(state["sha256"]))]
        sys.exit()
    assert state["commentaire"] == "Brouillon onze" and files == [".json"]
elif step == "reliquat":
    assert files == [".json", ".png"] and json.loads(work.read_bytes())["image_id"] == 1
else:
    assert not files
assert len(rows) == len(blobs) == 1
assert rows[0][:4] == (1, 1, "Mire onze", "Brouillon onze" if step == "modifie" else "")
assert json.loads(rows[0][4])[0]["tool"] == "Flèche"
assert blobs[0][0] == 1 and hashlib.sha256(blobs[0][1]).digest() == blobs[0][2]
assert hashlib.sha256(blobs[0][1]).hexdigest().upper() == Path("tests/obj/mc011/original.sha256").read_text().strip()
