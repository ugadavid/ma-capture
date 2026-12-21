"""Observateur indépendant du seul profil de recette MC-009."""
from hashlib import sha256
import os
from pathlib import Path
import sqlite3
import sys

stage = sys.argv[1]
root = Path(os.environ["LOCALAPPDATA"]) / "McSkys/MaCapture/profil-codex-mc009"
out = Path("tests/obj/mc009")
db = sqlite3.connect((root / "catalogue.db").as_uri() + "?mode=rw", uri=True)
images = sqlite3.connect((root / "images.db").as_uri() + "?mode=ro", uri=True)
faults = {
    "ignore": "CREATE TRIGGER mc009 BEFORE UPDATE OF favori ON Captures BEGIN SELECT RAISE(IGNORE); END",
    "refus": "CREATE TRIGGER mc009 BEFORE UPDATE OF favori ON Captures BEGIN SELECT RAISE(ABORT,'test'); END",
    "annule": """CREATE TRIGGER mc009 AFTER UPDATE OF favori ON Captures
                 BEGIN UPDATE Captures SET favori=old.favori WHERE id=old.id; END""",
    "retirer": "DROP TRIGGER mc009"
}
if stage in faults:
    db.execute(faults[stage])
    db.commit()
    sys.exit()

for conn in (db, images):
    assert conn.execute("PRAGMA integrity_check").fetchall() == [("ok",)]
assert not db.execute("PRAGMA foreign_key_check").fetchall()
assert not list((root / "travail").glob("*"))
if stage == "vide":
    for conn, table in [(db, "Captures"), (db, "Categories"), (db, "Tags"), (images, "Images")]:
        assert not conn.execute(f"SELECT 1 FROM {table}").fetchall()
    sys.exit()

final = stage in ("renomme", "final")
assert db.execute("SELECT id,nom FROM Categories ORDER BY id").fetchall() == [
    (1, "Planète" if final else "Atelier"), (2, "Studio")]
assert db.execute("SELECT id,nom FROM Tags ORDER BY id").fetchall() == [
    (1, "Océan" if final else "Bleu"), (2, "Corail"), (3, "Jade")]
assert db.execute("SELECT * FROM CaptureTags ORDER BY 1,2").fetchall() == [
    (1, 1), (1, 2), (2, 1), (2, 2), (3, 1)]
assert images.execute("SELECT id FROM Images ORDER BY id").fetchall() == [(1,), (2,), (3,)]
rows = db.execute("""SELECT id,image_id,titre,description,commentaire,categorie_id,favori,miniature
                     FROM Captures ORDER BY id""").fetchall()
assert len(rows) == 3
flags = "".join(str(row[6]) for row in rows)
print(stage, "favoris par ID 1,2,3", flags)
assert flags == ("101" if final else stage)
for i, image, title, description, comment, category, favorite, thumb in rows:
    assert image == i and title == ("Aurore" if i == 3 else "Étoile boréale")
    assert description == ("Quartz" if i == 1 else "Sauvé" if i == 3 and stage == "final" else "")
    assert comment == ("Saphir" if i == 2 else "")
    assert category == (None if i == 2 else 1)
    original = (out / f"prise{i}.png").read_bytes()
    assert images.execute("SELECT blob,sha256 FROM Images WHERE id=?", (i,)).fetchone() == (original, sha256(original).digest())
    path = out / f"miniature{i}.png"
    if stage == "000":
        path.write_bytes(thumb)
    assert thumb == path.read_bytes()
if stage == "final":
    assert not db.execute("SELECT 1 FROM sqlite_schema WHERE type='trigger'").fetchall()
