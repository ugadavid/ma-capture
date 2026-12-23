# MC-016a — Stabiliser le survol des cartes sans perdre l’animation

**23 décembre 2026 · Correctif ciblé · CODEX_VM uniquement**  
**Départ** `alpha-0.1.16.0` · **Cible proposée** `alpha-0.1.16.1` · Windows `0.1.16.1`

Coucou Dot et Codex ! 🐦 David a reproduit la boucle de survol signalée en [recette MC-016](../reports/MC-016_recette_Dot.md). Gardons le petit mouvement qui donne vie à la mosaïque.

> Je laisse la souris sur le bord inférieur d’une carte. Elle se soulève une fois et reste en place. Je peux la laisser ainsi sans faire travailler le processeur en continu. Quand je sors, elle redescend une fois.

La publication prépare le travail. **Au GO de David**, Dot confie ce seul correctif à Codex, puis vérifie la même construction de façon indépendante. Lire [AGENTS.md](../AGENTS.md) et les [règles communes](README.md#règles-à-appliquer-dans-chaque-fiche). Vérifier sur la VM `C:\Users\codex\Documents\Projets\ma-capture`, l’origine `ugadavid/ma-capture`, la branche et `git status`. Sur `main`, faire `git fetch origin` puis `git merge --ff-only origin/main`. Préserver les travaux existants. Relever le SHA d’entrée et la version du [projet](../src/MaCapture.csproj).

## Reproduire sur la 16.0

- Partir du [complément de Codex](../reports/MC-016.md) et du [jeu de 64 fiches fictives](../tests/Bibliotheque.cs). Dans [Card, version 16.0](https://github.com/ugadavid/ma-capture/blob/111840d40042f61cf92839164b9f0c8733c41c63/src/Library.cs#L426-L460), `MouseEnter` déplace aussi la surface qui détecte le survol. Le pointeur en sort, `MouseLeave` la replace dessous, et le cycle reprend.
- Rejouer la séquence de la [mosaïque témoin](../reports/MC-016/mosaique-64.png). À 100 %, fenêtre 1198 × 730, défilement vertical 760, bord initial à Y = 723, pointe à Y = 722, bord levé à Y = 721. Recalculer les coordonnées à partir de la carte réelle sur le poste de test.
- Essayer **en entrant par le bas** puis **en faisant défiler sous un pointeur immobile** jusqu’au même bord. Comparer avec l’intérieur de la carte et un emplacement hors carte. En 16.0, le processus installé a consommé environ 1,2 s de CPU en 1,2 s au bord.

## Corriger dans la mosaïque

1. **Dissocier la zone de survol du visuel mobile.** Garder une surface stable sur l’emprise initiale de chaque carte et déplacer son visuel intérieur. Le bas reste sensible quand la carte se soulève. Le débordement visuel en haut et l’ombre ne doivent pas élargir la zone active ni voler les clics d’une voisine. Laisser les espaces entre cartes libres. Le choix technique local revient à Codex.
2. **Conserver le rendu du [prototype](../docs/graphisme/ma-capture-prototype.html) et de [G-04](../docs/graphisme/04-bibliotheque-mosaique.png)**. Même montée de deux unités WPF (2 px à 100 %), même rythme, bordure `#bcb0ec` et ombre renforcée. À la sortie, retrouver la position, l’ombre et la bordure propres à la fiche, y compris la fiche active. Conserver les dimensions et l’espacement. Aucun clignotement, saut de grille ou rognage.
3. Vérifier [Library.cs](../src/Library.cs), notamment `BindEntry`, `Entries`, `Displayed` et `EntryTop`. Conserver un identifiant d’automatisation par fiche et calculer la position mémorisée sur l’élément fixe. Aucun délai artificiel, déplacement forcé du pointeur, suppression de l’effet ou contournement de l’attente du banc.

## Preuves attendues avant de lever la réserve

| Contrôle ciblé | Résultat attendu |
| --- | --- |
| Régression WPF | Dans les deux reproductions, compter les transitions sur la carte concernée. Une fois la vue stabilisée, aucune alternance à pointeur fixe. La carte revient au repos dès la sortie réelle. [Layout](../tests/Recette.cs) atteint `ApplicationIdle` sans déplacer la souris. Borner l’essai depuis le banc et signaler un dépassement comme échec. |
| CPU sur le vrai EXE installé | Avant et après, comparer les mêmes positions et les mêmes durées après stabilisation. Sur plusieurs secondes, relever les deltas de temps CPU du processus et le temps écoulé. Au bord, la charge doit redevenir comparable au témoin au repos et y rester tant que la souris est immobile. |
| Apparence et gestes | Montrer sur données fictives la même carte au repos, soulevée et après sortie. Contrôler bords, coins, passage entre deux cartes, miniature, titre, double-clic, favori, menu et clavier. Une action atteint une seule fois la bonne fiche. Vérifier aussi le menu de démo. |
| Navigation | Rejouer recherche, réinitialisation, défilement, Liste puis Mosaïque et retour depuis l’éditeur. Réessayer aussi la bascule après l’échec simulé du banc. Conserver l’ordre, la fiche repère et la position. La bascule seule ne lit aucun original. |

**Dot** reprend le bord après défilement sur un profil distinct, mesure le CPU de la version installée et valide personnellement l’effet visuel et les clics. Consigner ce qui a été réellement testé et les limites d’échelle. Une disparition de la charge obtenue en supprimant l’animation invalide le correctif.

## Remise et arrêt

- Rester sur ce défaut. Alpha jetable, données fictives, schéma inchangé, zéro migration. Mesurer les transitions dans le banc uniquement. Préserver F1, ses quatre rubriques et le diagnostic local sous `%LOCALAPPDATA%\McSkys\Logs\MaCapture\`. Ne pas journaliser chaque survol. Garder **F1 → 4 → Quelque chose n’a pas fonctionné** et l’aperçu des deux dernières minutes, sans envoi vers My Tickets. Distinguer succès vérifié, annulation volontaire et échec pendant la recette.
- Construire le [Setup Inno](../installer/README.md) depuis le SHA publié. Définir la version une fois et contrôler F1, exécutable, diagnostic, Setup, manifeste et notice. En neuf et en mise à jour 16.0 → 16.1, croiser les choix. **Créer un raccourci sur le Bureau** coché en neuf, choix repris en mise à jour, bonne icône et cible unique. **Lancer Ma Capture** coché par défaut en fin d’installation interactive. Terminer lance une seule instance si coché, aucune si décoché ou en mode silencieux.
- Remise privée dans `C:\Users\codex\Documents\Livraisons\MaCapture-alpha-0.1.16.1-ZI\` avec Setup, manifeste, SHA-256 et notice de transfert. Aucun binaire, journal brut ni écran personnel sur GitHub. Aucune intervention sur ZI.
- Chacun nettoie ses seuls essais temporaires, restaure les réglages et vérifie la relance installée. Indiquer « Environnement de développement », SHA de construction, mesures avant/après, preuves et verdict. **Codex** publie les livrables et `reports/MC-016a.md` puis s’arrête. **Dot** publie `reports/MC-016a_recette_Dot.md` et indique si la réserve est levée.
- Pour chacun, contrôler le diff, faire commit et push sur `origin/main` même si le résultat est partiel, bloqué ou négatif. Vérifier et transmettre le SHA distant et les liens GitHub. En cas d’échec, indiquer l’obstacle et le SHA local. Aucun push forcé. Arrêt après MC-016a.
