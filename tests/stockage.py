"""Contrôles SQLite indépendants du fournisseur de l'application. Appelé par Mire.ps1."""
import datetime
import hashlib
import json
import os
from pathlib import Path
import sqlite3
import struct
import sys

root = Path(os.environ["LOCALAPPDATA"]) / "McSkys/MaCapture/profil-codex-mc003"
out = Path("tests/obj/mc003")
catalog = sqlite3.connect((root / "catalogue.db").as_uri() + "?mode=rw", uri=True)
images = sqlite3.connect((root / "images.db").as_uri() + "?mode=ro", uri=True)
catalog.execute("pragma foreign_keys=on")
action, *args = sys.argv[1:]


def tables(db):
    return {r[0] for r in db.execute("select name from sqlite_master where type='table'")}


def reject(sql):
    try:
        catalog.execute(sql)
    except sqlite3.IntegrityError:
        return
    raise AssertionError(sql)


if action == "schema":
    assert tables(images) == {"Images"}
    assert tables(catalog) == {"Captures", "Categories", "Tags", "CaptureTags"}
    assert [r[1] for r in images.execute("pragma table_info(Images)")] == ["id", "blob", "sha256"]
    for db, table in [(images, "Images"), (catalog, "Captures"), (catalog, "Categories"), (catalog, "Tags")]:
        col = db.execute(f"pragma table_info({table})").fetchone()
        assert col[1:3] == ("id", "INTEGER") and col[5] == 1
    assert len(catalog.execute("pragma foreign_key_list(CaptureTags)").fetchall()) == 2
    assert catalog.execute("pragma foreign_key_list(Captures)").fetchone()[2] == "Categories"
    print("OK schema")
elif action in ("bloquer", "ignorer", "alterer", "retirer"):
    trigger = {
        "bloquer": "BEFORE INSERT ON Captures BEGIN SELECT RAISE(ABORT,'test'); END",
        "ignorer": "BEFORE UPDATE OF titre ON Captures BEGIN SELECT RAISE(IGNORE); END",
        "alterer": "AFTER UPDATE OF titre ON Captures BEGIN UPDATE Captures SET titre='errone' WHERE id=NEW.id; END"
    }
    if action == "retirer":
        catalog.execute("DROP TRIGGER mc003")
    else:
        catalog.execute("CREATE TRIGGER mc003 " + trigger[action])
    catalog.commit()
else:
    count, blobs = map(int, args[:2])
    rows = catalog.execute("select id,image_id,titre,date_capture,description,commentaire,categorie_id,"
                           "favori,annotations_json,miniature from Captures order by id").fetchall()
    data = images.execute("select id,blob,sha256,typeof(sha256) from Images order by id").fetchall()
    assert (len(rows), len(data)) == (count, blobs)
    assert not catalog.execute("pragma foreign_key_check").fetchall()
    assert not catalog.execute("select * from CaptureTags").fetchall()
    for i, (image, blob, sha, kind) in enumerate(data, 1):
        assert image == i and blob == (out / f"prise{i}.png").read_bytes()
        assert kind == "blob" and len(sha) == 32 and hashlib.sha256(blob).digest() == sha
        assert blob == data[0][1]
    for i, row in enumerate(rows, 1):
        state = json.loads((out / f"prise{i}.json").read_bytes())
        assert row[:2] == (i, i)
        assert row[2] == (args[2] if i == 1 and len(args) > 2 else state["titre"])
        assert datetime.datetime.fromisoformat(row[3]) == datetime.datetime.fromisoformat(state["date_capture"])
        assert row[4:9] == ("", "", None, 0, "[]")
        assert row[9].startswith(b"\x89PNG") and struct.unpack(">II", row[9][16:24]) == (320, 196)
    if count:
        reject("update Captures set favori=2 where id=1")
        reject("update Captures set categorie_id=999 where id=1")
        reject("insert into CaptureTags values(1,999)")
        reject("insert into Captures(image_id,titre,date_capture) values(1,'x','x')")
        catalog.rollback()
    print(f"OK {count} fiches, {blobs} images", [(len(x[1]), x[2].hex()[:12]) for x in data],
          [len(x[9]) for x in rows], sorted(p.suffix for p in (root / "travail").glob("*")))
