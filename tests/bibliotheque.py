"""Observateur SQLite du profil jetable créé par Mire.ps1 -Bibliotheque."""
from hashlib import sha256
from io import BytesIO
import json
import os
from pathlib import Path
import sqlite3
import sys
from PIL import Image

stage = sys.argv[1]
root = Path(os.environ["LOCALAPPDATA"]) / "McSkys/MaCapture/profil-codex-mc008"
out = Path("tests/obj/mc008")
db = sqlite3.connect((root / "catalogue.db").as_uri() + "?mode=ro", uri=True)
images = sqlite3.connect((root / "images.db").as_uri() + "?mode=rw", uri=True)
if stage in ("panne", "retirer"):
    images.execute("CREATE TRIGGER mc008 BEFORE DELETE ON Images BEGIN SELECT RAISE(IGNORE); END"
                   if stage == "panne" else "DROP TRIGGER mc008")
    images.commit()
    sys.exit()

for conn in (db, images):
    assert conn.execute("PRAGMA integrity_check").fetchall() == [("ok",)]
assert not db.execute("PRAGMA foreign_key_check").fetchall()
assert not list((root / "travail").glob("*"))
rows = db.execute("""SELECT id,image_id,titre,description,annotations_json,miniature,largeur,hauteur,octets_png
                     FROM Captures ORDER BY date_capture DESC, id DESC""").fetchall()
ids = {"vide": [], "une": [1], "trois": [3, 2, 1], "final": [1]}.get(stage, [2, 1])
assert [row[0] for row in rows] == ids
assert images.execute("SELECT id FROM Images ORDER BY id DESC").fetchall() == [(i,) for i in ids]
assert db.execute("SELECT capture_id,tag_id FROM CaptureTags ORDER BY capture_id DESC").fetchall() == [(i, 1) for i in ids]
print(stage, "ordre", ids)
for i, image_id, title, description, marks, thumb, width, height, size in rows:
    assert image_id == i and title == "Homonymes" and description == f"Mire {i}"
    data = (out / f"prise{i}.png").read_bytes()
    assert images.execute("SELECT blob,sha256 FROM Images WHERE id=?", (i,)).fetchone() == (data, sha256(data).digest())
    assert (width, height) == Image.open(BytesIO(data)).size and size == len(data)
    marks = json.loads(marks)
    if i == 1:
        assert len(marks) == 1 and marks[0]["tool"] == "Rectangle"
        moved = stage in ("sauve", "abandon", "final")
        assert abs(marks[0]["a"]["x"] - (110 if moved else 40)) <= 2
        # Le bord rouge doit également s’être déplacé dans les pixels enregistrés.
        preview = Image.open(BytesIO(thumb)).convert("RGB")
        def red_at(x):
            return any(r > 160 and g < 110 and b < 150 for r, g, b in
                       preview.crop((x - 3, 65, x + 3, 85)).get_flattened_data())
        assert red_at(24) != moved and red_at(65) == moved
        saved = out / ("apres.png" if moved else "avant.png")
        if stage in ("une", "sauve"):
            saved.write_bytes(thumb)
        assert saved.read_bytes() == thumb
    else:
        assert marks == []
        fingerprint = sha256(repr((i, title, description, thumb, data)).encode()).hexdigest()
        witness = out / f"fiche{i}.sha256"
        if stage == "trois" and not witness.exists():
            witness.write_text(fingerprint)
        assert witness.read_text() == fingerprint
    print(i, "PNG", sha256(data).hexdigest(), "miniature", sha256(thumb).hexdigest())
