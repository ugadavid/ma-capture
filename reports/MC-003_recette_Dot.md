# MC-003 — Recette indépendante Dot

**21 décembre 2026 — GO MC-004.** Sauvegarde et réouverture réelles, deux SQLite, erreurs représentatives et reprise sans doublon vérifiées. Profil dot-mc003, distinct de Codex, bureau fictif, CODEX_VM exclusivement.

Construction source **f53e0fec61b7d265b47e0f53fdfdb76326dfb3af**, rapport Codex [MC-003](MC-003.md) sur **2e3a1004c8be66dd6ecad708557dd2f6bbdcaa69**, blob rapport 89c12f142d7fa34e1fee2a2f268178cacddd8c72 local/distant conforme. F1 alpha-0.1.3.0 et SHA correct. EXE 2C9EE5C423B2CDC7D5266BF991EB72729B378A107343167BF3EB5D1B1A89C097, DLL 22176BEDC6813213B5B3496F9D4E071ABC9AFD6A5FDFB3392C9994BB7CD2C31E, SQLite natif B7385D722C83FB52142A00477A726723745916D22A555711EE89834C1111FB2E. Pas de recompilation.

## Recette fonctionnelle et intégrité

J'ai adapté le banc de recette de Codex avec mon profil, mes propres images témoin A (bordeaux 540 × 330) et B (bleue 460 × 380), et un scénario complémentaire de BLOB écrit sans marqueur JSON. Ce banc exerce le vrai exécutable et les gestes Windows. Contrôle séparé des fichiers SQLite par Python, depuis connexions indépendantes.

| Geste / état | Fiches / images | Vérifications |
| --- | --- | --- |
| [Première prise](MC-003/Dot/editeur1.png), titre par défaut, bouton Enregistrer | 1 / 1 | PNG de 3662 octets, exact BLOB et SHA binaire, miniature PNG, travail vide. |
| Seconde prise identique ; [INSERT fiche refusé](MC-003/Dot/interruption.png) | 1 / 2 | PNG et JSON avec id image 2 préservés après arrêt et relance. |
| Réessai après déblocage, [PNG verrouillé](MC-003/Dot/nettoyage.png) | 2 / 2 | Statut vrai « Enregistrée · nettoyage à réessayer », aucun faux succès. Déverrouiller + Ctrl+S purge sans doublon. |
| [Bibliothèque après relance](MC-003/Dot/bibliotheque.png) | 2 / 2 | Fiches indépendantes bien qu'identiques. Modifier titre de la première : JSON seul, image inchangée. |
| Verrouillage JSON et triggers UPDATE ignoré/altéré | 2 / 2 | Ancienne copie lisible, nouvelle saisie en mémoire, erreurs et navigation bloquée, données enregistrées intactes. |
| Arrêt forcé, [annulation de sortie](MC-003/Dot/modale.png), Ctrl+S | 2 / 2 | Reprise du titre, JSON préservé à Annuler et Échap, pas de rappel tardif ni contamination après abandon et passage à autre fiche. Sauvegarde par modale aussi vérifiée. |
| [Troisième prise B](MC-003/Dot/editeur3.png) | 2 / 3 | Injection explicite, sur mes seules bases d'essai, d'un BLOB correct non encore lié (id=3) avec marqueur image_id absent. Simule l'état après commit image, avant marqueur ; arrêt puis relance à cet état. |
| Réessai avec PNG verrouillé puis relance | 3 / 3 | Réutilise l'id 3 exact au lieu de créer un quatrième, relecture et purge à relance. |

Valeurs finales, indépendamment relues : paire 1/1 titre h, paire 2/2 titre automatique, paire 3/3 titre modifié manuellement « Dot - image B retrouvee ». BLOB A1/A2 3662 octets SHA 3f2a434f90db0427dcebaaf04b4095fab55bcfe1a202829b6b69a115346486f3 ; B 3794 octets SHA f1cb25ed827dbcb40f79a72dc733ad909813ec4b2478147a4ccdaf0c7c8e5dab. Miniatures 4457 / 4457 / 5187 octets. Octets exacts égaux aux PNG témoins et SHA 32 octets. Schémas, clés et FK contrôlés ; integrity_check des deux bases OK, foreign_key_check vide. Entrepôt images.db inchangé pendant modification des titres, hash final 71147ED0DD7E02272031DD4C98F2A52487AF062C73DCA7B3269456799B205DC1. État de travail vide.

## Manipulation, rendu et limites

J'ai également rouvert manuellement l'application après les deux scénarios, visualisé les trois cartes, ouvert la troisième (l'image bleue B en 460 × 380, statut enregistrée), édité le titre au clavier et Ctrl+S. Message « Capture enregistrée dans la bibliothèque », fermeture normale, SQL relu après fermeture. Les 10 exemples et les trois prises simulées en démo n'altèrent aucun des deux fichiers SQLite (SHA contrôlés avant/après), le rectangle rouge demeure non modifié lors du clic simple ; Undo/Redo vérifiés par banc.

Comparaison visuelle G-03/G-03P/G-04 aux images réelles : 1198 × 726 éditeur, 440 × 148 modale, mosaïque 1198 × 730 ; proportions, icônes, titre, couleurs, miniatures, panneaux et boutons conservés, commandes hors périmètre grisées. Le toast d'écriture longue effleure le bouton Supprimer (désactivé à ce stade), à revoir lorsque cette fonction sera branchée. Les miniatures gardent le ratio de l'original. Les dimensions et tailles de la liste complète relèvent de MC-008. Aucun nouveau DPI 150 % réel, écran unique 96 DPI, pas de coupure électrique réelle. Injection du troisième BLOB reproduit l'état intermédiaire, pas le timing exact d'un crash. Contrôle général des orphelins MC-011.

## Environnement de développement

Banc adapté tests/obj/dot-mc003/MireDot.ps1 -Stockage, puis -Demo, avec Stockage.ps1 et stockage.py copiés dans le même dossier. Le parcours stockage a fini code 0 ; démo a fini tous ses contrôles puis absence de processus (commande Get-Process sans résultat donne code 1 du wrapper, pas échec du scénario). Journaux locaux : enregistrement success/info 7, error/error 6, provisoire success/info 6 et error/error 1, navigation cancelled/info 4, reprise success/info 1. Aucune base ni log brut publié. Trois paires fictives conservées pour preuve, provisoires purgés, aucun processus MaCapture restant et empreintes de l'exe/DLL inchangées. Aucun autre profil ni ZI touché.

**Décision : GO MC-004, alpha-0.1.4.0.**
