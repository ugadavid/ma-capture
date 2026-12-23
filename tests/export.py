"""Observateur indépendant du seul profil de recette MC-010."""
from hashlib import sha256
from pathlib import Path
import json
import os
import sqlite3
import sys
from PIL import Image, ImageChops, ImageStat

stage = sys.argv[1]
root = Path(os.environ["LOCALAPPDATA"]) / "McSkys/MaCapture/profil-codex-mc016-mc010"
out = Path("tests/obj/mc016-mc010")
catalog = sqlite3.connect((root / "catalogue.db").as_uri() + "?mode=ro", uri=True)
images = sqlite3.connect((root / "images.db").as_uri() + "?mode=ro", uri=True)
original = (out / "original.png").read_bytes()
base = Image.open(out / "original.png").convert("RGB")
rows = catalog.execute("SELECT id,image_id,titre,annotations_json,miniature FROM Captures").fetchall()
blobs = images.execute("SELECT id,blob,sha256 FROM Images").fetchall()
title = "Éclair : idée ?"
if stage == "neuf":
    assert not rows and not blobs
    assert (root / "travail/capture-en-cours.png").read_bytes() == original
    state = json.loads((root / "travail/capture-en-cours.json").read_bytes())
    assert state["titre"] == title and state["commentaire"] == "Hors image"
    assert state["annotations"][0]["text"] == "Mire dix"
    print("OK deux bases vides, original et fiche en travail")
else:
    assert blobs == [(1, original, sha256(original).digest())]
    row, = rows
    assert row[:3] == (1, 1, title) and json.loads(row[3])[0]["text"] == "Mire dix"
    assert len(json.loads(row[3])) == 1
    digest = sha256(repr(catalog.execute("SELECT * FROM Captures").fetchall()).encode()).hexdigest()
    if stage == "avant":
        (out / "fiche.txt").write_text(digest)
        (out / "miniature.png").write_bytes(row[4])
    assert digest == (out / "fiche.txt").read_text() and row[4] == (out / "miniature.png").read_bytes()
    print("OK fiche complète, miniature et original", digest)
    if stage == "avant":
        sys.exit()

def read(name, fmt):
    with Image.open(out / name) as im:
        assert im.format == fmt and im.size == (540, 330)
        if "A" in im.getbands():
            assert im.getchannel("A").getextrema() == (255, 255)
        return im.convert("RGB")

def equal(image, expected):
    assert not ImageChops.difference(image, expected).getbbox()

def jpeg(name, reference):
    decoded = read(name, "JPEG")
    diff = ImageChops.difference(decoded, reference)
    # Sous-échantillonnage 4:2:0. Contrôler aussi les contours en luminance à pleine résolution.
    luma = ImageChops.difference(decoded.convert("L"), reference.convert("L"))
    for box in (None, (78, 165, 185, 202), (0, 0, 154, 60)):
        mean = ImageStat.Stat(diff.crop(box) if box else diff).mean
        print(name, box, "écart moyen absolu RVB", [round(x, 3) for x in mean])
        assert max(mean) <= (3 if box is None else 16)
        assert ImageStat.Stat(luma.crop(box) if box else luma).mean[0] < 1
    assert decoded.getpixel((84, 183))[0] > 100

text = read("neuf.png", "PNG")
equal(text, read("neuf.dib", "DIB"))
equal(text, read("precedent.png", "PNG"))
box = ImageChops.difference(text, base).getbbox()
assert 79 <= box[0] <= 85 and 168 <= box[1] < 180 and 150 <= box[2] <= 184 and box[3] <= 200
red = (227, 74, 101)
assert sum(n for n, rgb in text.crop(box).getcolors(10000) if rgb == red) > 80
print("OK texte seul", box, "et PNG = DIB")
jpeg("neuf.jpg", text)
if stage == "neuf":
    sys.exit()
full = read("plein.png", "PNG")
equal(full, read("decale.png", "PNG"))
equal(full, read("plein.dib", "DIB"))
box = ImageChops.difference(full, text).getbbox()
assert 9 <= box[0] <= 11 and 0 <= box[1] <= 2 and 149 <= box[2] <= 151 and 58 <= box[3] <= 60, box
# Arrondi d'un niveau à la jonction de la pointe anticrénelée et du trait.
assert all(max(abs(a-b) for a, b in zip(full.getpixel((x, 30)), red)) <= 1 for x in range(12, 27))
assert all(full.getpixel((x, 30)) == red for x in range(27, 140))
assert full.getpixel((59, 10)) == red and sum(full.getpixel((100, y)) == red for y in range(60)) == 20
assert all(full.getpixel((x, y)) == text.getpixel((x, y)) for x, y in [(10, 26), (140, 44), (75, 15)])
print("OK flèche seule sans poignées", box, "PNG 100 % = PNG défilé = DIB")
jpeg("plein.jpg", full)
assert read("plein.jpg", "JPEG").getpixel((100, 30))[0] > 200
if stage == "repere":
    proof = read("repere.png", "PNG")
    visible = Image.open(out / "repere-reel.png").convert("RGB")
    for x, y in [(460, 310), (490, 310), (520, 310), (490, 295), (537, 325)]:
        assert proof.getpixel((x, y)) == visible.getpixel((235+x, 232+y))
        assert proof.getpixel((x, y)) == (red if y == 310 else full.getpixel((x, y)))
    print("OK ligne après défilement, écran à 100 % et PNG")
if stage in ("abandon", "relance"):
    equal(text, read("sans.dib", "DIB"))
if stage == "relance":
    equal(text, read("relance.dib", "DIB"))
    print("OK copie après relance = rendu enregistré seul")
