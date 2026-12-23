"""Observateur indépendant du seul profil jetable de Mire.ps1 -Navigation."""
import hashlib
import json
import os
from pathlib import Path
import sqlite3
import sys

stage = sys.argv[1]
root = Path(os.environ["LOCALAPPDATA"]) / "McSkys/MaCapture/profil-codex-mc016-mc007"
out = Path("tests/obj/mc016-mc007")
db = sqlite3.connect((root / "catalogue.db").as_uri() + "?mode=rw", uri=True)
images = sqlite3.connect((root / "images.db").as_uri() + "?mode=rw", uri=True)
db.execute("pragma foreign_keys=on")
for conn in (db, images):
    assert conn.execute("pragma integrity_check").fetchall() == [("ok",)]
assert not db.execute("pragma foreign_key_check").fetchall()
rows = db.execute("select * from Captures order by id").fetchall()
blobs = images.execute("select * from Images order by id").fetchall()
links = db.execute("select * from CaptureTags order by capture_id, tag_id").fetchall()
work = root / "travail/capture-en-cours.json"
files = sorted(p.suffix for p in work.parent.glob("*"))
print(stage, "paires", [r[:2] for r in rows], "images", [r[0] for r in blobs], "liens", links, "travail", files)
if stage == "vide":
    assert not (rows or blobs or links or files)
    sys.exit()

faults = {
    "insertion": (db, "before insert on Captures", "ABORT,'test'"),
    "miseajour": (db, "before insert on CaptureTags when new.capture_id=2 and new.tag_id=2", "IGNORE"),
    "image": (images, "before delete on Images", "IGNORE"),
    "incident": (db, "before delete on Captures", "ABORT,'test'"),
}
if stage in faults:
    conn, event, action = faults[stage]
    conn.execute(f"create trigger mc007 {event} begin select raise({action}); end")
    conn.commit()
    sys.exit()
if stage == "retirer":
    for conn in (db, images):
        conn.execute("drop trigger if exists mc007")
        conn.commit()
    sys.exit()

assert db.execute("select * from Categories").fetchall() == [(1, "Mires")]
assert db.execute("select * from Tags order by id").fetchall() == [(1, "Partage"), (2, "Essai")]
assert rows[0][0:3] == (1, 1, "Temoin") and rows[0][6] == 1
fingerprint = hashlib.sha256(repr((rows[0], blobs[0])).encode()).hexdigest()
witness = out / "temoin.sha256"
if stage == "temoin":
    witness.write_text(fingerprint)
assert witness.read_text() == fingerprint
n = 1 if stage in ("temoin", "echec1", "final") else 2
assert len(rows) == n
assert links == [(i, t) for i in range(1, n + 1) for t in (1, 2)]
partial = stage in ("orpheline", "collision", "nettoyer")
assert len(blobs) == (1 if partial else 2 if stage == "echec1" else n)
for i, (iid, blob, sha) in enumerate(blobs, 1):
    assert i == iid and hashlib.sha256(blob).digest() == sha
    assert blob == (out / f"prise{i}.png").read_bytes()
if n == 2:
    assert rows[1][:3] == (2, 2, "Cible") and rows[1][6] == 1
    assert rows[1][5] == ("Finx" if stage == "modifiee" else "")
    assert json.loads(rows[1][8]) == []
if stage in ("echec1", "collision"):
    assert files == [".json", ".png"]
    state = json.loads(work.read_bytes())
    assert state["image_id"] == (2 if stage == "echec1" else None)
    if stage == "echec1":
        assert state["titre"] == "Cible" and state["tags"] == "Partage, Essai"
        assert work.with_suffix(".png").read_bytes() == blobs[1][1]
elif stage == "echec2":
    assert files == [".json"]
    state = json.loads(work.read_bytes())
    assert state["capture_id"] == 2 and state["commentaire"] == "Finx"
else:
    assert not files
if stage == "nettoyer":
    # Hors application, après arrêt du processus. Conserver le cas INT-14 localement.
    for name in ("catalogue.db", "images.db"):
        (out / name).write_bytes((root / name).read_bytes())
    assert db.execute("delete from Captures where id=2 and image_id=2").rowcount == 1
    db.commit()
