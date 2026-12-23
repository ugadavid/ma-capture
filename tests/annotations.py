"""Relecture indépendante sur le seul profil de mire MC-004. Python 3 + Pillow."""
from hashlib import sha256
import json
import os
from pathlib import Path
import sqlite3
import sys
from PIL import Image

root = Path(os.environ["LOCALAPPDATA"]) / "McSkys/MaCapture/profil-codex-mc016-mc004"
out = Path("tests/obj/mc016-mc004")
catalog = sqlite3.connect((root / "catalogue.db").as_uri() + "?mode=rw", uri=True)
images = sqlite3.connect((root / "images.db").as_uri() + "?mode=ro", uri=True)
action = sys.argv[1]
if action == "vide":
    assert not catalog.execute("SELECT id FROM Captures").fetchall()
    assert not images.execute("SELECT id FROM Images").fetchall()
    sys.exit()
if action in ("ignorer", "alterer", "retirer"):
    catalog.execute({
        "ignorer": "CREATE TRIGGER mc004 BEFORE UPDATE ON Captures BEGIN SELECT RAISE(IGNORE); END",
        "alterer": """CREATE TRIGGER mc004 AFTER UPDATE ON Captures BEGIN
                      UPDATE Captures SET annotations_json='[]' WHERE id=NEW.id; END""",
        "retirer": "DROP TRIGGER mc004"
    }[action])
    catalog.commit()
    sys.exit()

initial = json.loads((out / "initial.json").read_bytes())
marks = initial["annotations"]
assert len(marks) == 5 and marks[-1]["text"] == "MBolo, où est passé le café ?"
for m, (tool, color, width, ax, ay, bx, by) in zip(marks, [
    ("Rectangle", "#e34a65", 4, 360, 142, 58, 63),
    ("Ellipse", "#20b6a7", 7, 464, 138, 380, 66),
    ("Flèche", "#e3ab33", 7, 421, 210, 318, 150),
    ("Ligne", "#e3ab33", 2, 391, 267, 81, 267),
    ("Texte", "#e3ab33", 4, 72, 211, 72, 211)
], strict=True):
    assert (m["tool"], m["color"], m["width"]) == (tool, color, width), m
    for point, x, y in [(m["a"], ax, ay), (m["b"], bx, by)]:
        assert abs(point["x"] - x) <= 2 and abs(point["y"] - y) <= 2, (m, x, y)
print("OK objets, positions et styles")
if action == "initial":
    sys.exit()

original = (out / "original.png").read_bytes()
assert images.execute("SELECT id,blob,sha256 FROM Images").fetchall() == [(1, original, sha256(original).digest())]
(row,) = catalog.execute("SELECT id,image_id,titre,commentaire,annotations_json,miniature FROM Captures").fetchall()
assert row[:4] == (1, 1, initial["titre"], "")
if action != "premier":
    modified = json.loads((out / "modifie.json").read_bytes())
    changed = [*marks]
    changed[1] = dict(marks[1], color="#2a85d6", width=20)
    assert modified["annotations"] == changed and modified["titre"] == initial["titre"]
assert json.loads(row[4]) == (marks if action in ("attente", "premier") else changed)
first = out / "miniature1.png"
if action == "premier":
    first.write_bytes(row[5])
elif action == "attente":
    assert row[5] == first.read_bytes()
    assert json.loads((root / "travail/capture-en-cours.json").read_bytes()) == modified
else:
    assert row[5] != first.read_bytes()
    (out / "miniature2.png").write_bytes(row[5])
print("OK JSON, miniature et BLOB", sha256(original).hexdigest())


if action not in ("pixels", "relance"):
    sys.exit()


def read(name):
    return Image.open(out / (name + ".png")).convert("RGB")


def region(image, box):
    return image.crop(box).tobytes()


def ink(image, x, y, color, radius=3):
    return any(max(abs(a-b) for a, b in zip(image.getpixel((u, v)), color)) < 22
               for u in range(x-radius, x+radius+1) for v in range(y-radius, y+radius+1))


if action == "relance":
    box = (190, 207, 820, 586)
    assert region(read("relance"), box) == region(read("final"), box)
    assert not list((root / "travail").iterdir())
    print("OK rendu identique après relance, travail vide")
    sys.exit()

red, gold, teal, blue = (227, 74, 101), (227, 171, 51), (32, 182, 167), (42, 133, 214)
before = read("avant")
assert ink(read("saisie"), 274, 470, gold, 5), "champ de saisie décalé"
for name in ["apres", "rouverture", "repris", "final"]:
    image = read(name)
    for box in [(263, 286, 602, 360), (670, 311, 703, 329)]:
        assert region(image, box) == region(before, box), (name, box)
    assert ink(image, 252, 320, red) and ink(image, 613, 350, red)
    assert ink(image, 687, 279, teal if name in ("apres", "rouverture") else blue)
    # Le trait de 2 px adapté à 119 % est anticrénelé sur plusieurs lignes.
    # Mesurer la couverture cumulée au début, au milieu et à la fin.
    for x in (281, 465, 648):
        coverage = sum((image.getpixel((x, y))[0] - 8) / (gold[0] - 8) for y in range(516, 523))
        assert abs(coverage - 2 * 645 / 540) < .15, (name, x, coverage)
    for x, y in [(563, 379), (686, 450), (274, 470)]:
        assert ink(image, x, y, gold), (name, x, y)
    print("OK", name, "contours, extrémités, texte et intérieurs transparents")
for a, b in [("apres", "rouverture"), ("repris", "final")]:
    assert region(read(a), (190, 207, 820, 586)) == region(read(b), (190, 207, 820, 586))
for name, color in [("miniature1", teal), ("miniature2", blue)]:
    image = read(name)
    assert image.size == (320, 196)
    assert image.getpixel((250, 61)) == (8, 120, 109)
    assert ink(image, 34, 60, red) and ink(image, 250, 39, color)
    assert ink(image, 188, 89, gold) and ink(image, 45, 136, gold)
print("OK miniatures annotées sans sélection")
