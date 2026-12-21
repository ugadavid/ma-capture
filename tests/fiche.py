"""Relecture indépendante et pannes ciblées du seul profil de Mire.ps1 -Fiche."""
import hashlib
import json
import os
from pathlib import Path
import sqlite3
import sys

stage = sys.argv[1]
root = Path(os.environ["LOCALAPPDATA"]) / "McSkys/MaCapture/profil-codex-mc006"
out = Path("tests/obj/mc006")
db = sqlite3.connect((root / "catalogue.db").as_uri() + "?mode=rw", uri=True)
images = sqlite3.connect((root / "images.db").as_uri() + "?mode=ro", uri=True)
db.execute("pragma foreign_keys=on")
assert not db.execute("pragma foreign_key_check").fetchall()
rows = db.execute("select * from Captures").fetchall()
blobs = images.execute("select * from Images").fetchall()
if stage == "vide":
    assert not rows and not blobs
    sys.exit()

(image, blob, sha), = blobs
assert blob == (out / "original.png").read_bytes() and hashlib.sha256(blob).digest() == sha
(cid, iid, title, date, desc, comment, cat, star, marks, preview), = rows
initial = json.loads((out / "prise.json").read_bytes())
# Le JSON omet les zéros finaux de la fraction de seconde ISO.
stamp = initial["date_capture"]
assert image == cid == iid == 1 and date == (stamp[:19] + "." + stamp[20:-6].ljust(7, "0") + stamp[-6:])
tags = db.execute("select tag_id from CaptureTags where capture_id=1 order by rowid").fetchall()
categories = db.execute("select * from Categories order by id").fetchall()
names = db.execute("select * from Tags order by id").fetchall()
print("SQLite", stage, title, date, cat, tags, star, hashlib.sha256(preview).hexdigest())
if stage == "favori":
    db.execute("update Captures set favori=1 where id=1")
    db.commit()
    sys.exit()
assert star == int(stage != "initial")
if stage in ("initial", "automatique"):
    assert title == initial["titre"] and not any((desc, comment, cat, tags, categories, names, json.loads(marks)))
    sys.exit()

summer = "L'été"
assert title == "Éclair à Grenoble" and desc == "Goûter à deux\r\nPrès de l'eau", repr(desc)
assert comment == "L'avis de Léa\r\nCafés", repr(comment)
mark, = json.loads(marks)
assert mark["text"] == "À servir chaud !"
if stage == "document":
    (out / "miniature.png").write_bytes(preview)
    (out / "annotations.json").write_text(marks, encoding="utf8")
assert preview == (out / "miniature.png").read_bytes()
assert marks == (out / "annotations.json").read_text(encoding="utf8")
assert categories == [(1, summer)] + ([] if stage == "document" else [(2, "Isère")])
extra = stage in ("distinct", "bloquer", "ignorer", "retirer", "rollback", "final")
assert names == [(1, summer), (2, "Éclair")] + ([(3, "éclair"), (4, "Eclair")] if extra else [])
if stage in ("simple", "brouillon"):
    assert cat is None and tags == [(2,)]
elif stage in ("reprise", "final"):
    assert cat == 1 and tags == [(2,), (1,)]
elif extra:
    assert cat == 1 and tags == [(2,), (1,), (3,), (4,)]
else:
    assert cat == {"document": 1, "changement": 2, "retrait": None}[stage] and tags == [(1,), (2,)]

if stage in ("brouillon", "rollback"):
    work = root / "travail/capture-en-cours.json"
    assert not work.with_suffix(".png").exists()
    draft = json.loads(work.read_bytes())
    assert draft["capture_id"] == 1 and draft["image_id"] == 1 and draft["commentaire"] == comment
    if stage == "brouillon":
        assert draft["titre"] == title and draft["annotations"] == [mark] and draft["description"] == desc
        assert draft["tags"] == "Éclair, L'été" and draft["categorie"] == ""
    else:
        assert draft["titre"] == "Essai de panne" and len(draft["annotations"]) == 2
        assert draft["categorie"] == "Orage" and draft["tags"] == "Pluie, Vent"
if stage in ("bloquer", "ignorer"):
    fault = "ABORT,'test'" if stage == "bloquer" else "IGNORE"
    db.execute(f"""create trigger mc006 before insert on CaptureTags
                   when (select titre from Captures where id=1)='Essai de panne'
                    and (select count(*) from CaptureTags)=1
                    and (select nom from Tags where id=new.tag_id)='Vent'
                   begin select raise({fault}); end""")
elif stage == "retirer":
    db.execute("drop trigger mc006")
db.commit()
