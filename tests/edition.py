"""Relecture indépendante du profil fictif MC-005."""
from hashlib import sha256
import json
import os
from pathlib import Path
import sqlite3
import sys
from PIL import Image

root = Path(os.environ["LOCALAPPDATA"]) / "McSkys/MaCapture/profil-codex-mc016-mc005"
out = Path("tests/obj/mc016-mc005")
catalog = sqlite3.connect((root / "catalogue.db").as_uri() + "?mode=rw", uri=True)
images = sqlite3.connect((root / "images.db").as_uri() + "?mode=ro", uri=True)
action = sys.argv[1]
if action == "vide":
    assert not catalog.execute("SELECT id FROM Captures").fetchall()
    assert not images.execute("SELECT id FROM Images").fetchall()
    sys.exit()
if action in ("ignorer", "retirer"):
    catalog.execute("CREATE TRIGGER mc005 BEFORE UPDATE ON Captures BEGIN SELECT RAISE(IGNORE); END"
                    if action == "ignorer" else "DROP TRIGGER mc005")
    catalog.commit()
    sys.exit()

original = (out / "original.png").read_bytes()
assert images.execute("SELECT id,blob,sha256 FROM Images").fetchall() == [(1, original, sha256(original).digest())]
(row,) = catalog.execute("SELECT id,image_id,titre,annotations_json,miniature FROM Captures").fetchall()
if action == "taille":
    label = json.loads(row[3])[4]
    assert 8 <= label["text_size"] < 23 and label["text"].endswith("de la prise")
    print("OK taille du texte en base", label["text_size"])
    sys.exit()
first = action in ("premier", "attente")
state = json.loads((out / ("initial.json" if first else "modifie.json")).read_bytes())
assert row[:3] == (1, 1, state["titre"]) and json.loads(row[3]) == state["annotations"]
thumb = out / "miniature1.png"
if action == "premier":
    thumb.write_bytes(row[4])
elif action == "attente":
    assert row[4] == thumb.read_bytes()
    assert (root / "travail/capture-en-cours.json").read_bytes() == (out / "modifie.json").read_bytes()
else:
    assert row[4] != thumb.read_bytes()
    (out / "miniature2.png").write_bytes(row[4])
print("OK JSON, miniature et BLOB", sha256(original).hexdigest())

def point(mark):
    return tuple(mark[k][axis] for k in ("a", "b") for axis in ("x", "y"))


expected = ([(25, 25, 515, 305), (400, 130, 305, 60), (270, 165, 165, 225), (25, 305, 515, 25)]
            if first else [(45, 40, 525, 310), (400, 140, 293, 60), (260, 180, 167, 235), (35, 272, 515, 7)])
marks = state["annotations"]
assert [m["tool"] for m in marks] == ["Rectangle", "Ellipse", "Flèche", "Ligne", "Texte"]
for mark, target in zip(marks[:4], expected):
    assert max(abs(p - q) for p, q in zip(point(mark), target)) <= 1, (mark, target)
assert marks[0]["color"] == ("#e34a65" if first else "#7961d4")
assert marks[4]["text"] == ("Texte au bord droit" if first else "Réédition de la légende au bord de la prise")
assert state["capture_id"] == (None if first else 1)
print("OK repères", [point(m) for m in marks])

if action == "relance":
    def photo(name):
        return Image.open(out / (name + ".png")).convert("RGB")
    assert photo("reel").crop((235, 232, 775, 562)).tobytes() == photo("original").tobytes()
    def ink(name):
        image = photo(name)
        points = []
        for x in range(310, 780):
            for y in range(530, 563):
                r, g, b = image.getpixel((x, y))
                if r > 190 and g < 118 and b < 150:
                    points.append((x, y))
        return [edge(values) for values in zip(*points) for edge in (min, max)]
    a, b = ink("saisie"), ink("texte")
    assert max(abs(p - q) for p, q in zip(a, b)) <= 1, (a, b)
    print("OK taille réelle et emprises du texte", a, b)
    assert photo("relance").crop((183, 201, 828, 593)).tobytes() == photo("final").crop((183, 201, 828, 593)).tobytes()
    print("OK rendu identique après relance")
