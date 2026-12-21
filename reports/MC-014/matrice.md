# MC-014 · Matrice des 112 critères

[Rapport et limites](../MC-014.md) · [Critères 005](../../docs/conception/005-exigences-et-criteres-de-validation.md) · [Parcours 002](../../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [Intégrité 004](../../docs/conception/004-integrite-sauvegardes-et-cas-limites.md)

**14.1** désigne un constat sur le programme installé. **Banc** désigne une injection ou un rendu WPF compilé à la même révision. **Reprise** renvoie à une observation de campagne nominative, **Mixte** associe des niveaux de preuve. Les liens BR et BZ mènent aux injections du banc, A et E aux sources. Les résultats et les limites matérielles sont détaillés dans le rapport.

## Exigences

| Critère | Méthode | Témoin | Résultat observé | Preuve |
|---|---|---|---|---|
| EX-01 | Capture et comparaison intégrale | A, B, écran | Trois PNG aux dimensions et pixels attendus | 14.1 · [Capture](essais.md#capture) |
| EX-02 | Lancement normal | Bandeau | Rectangle bleu, deux autres modes actifs | Banc · [G02](G02-comparaison.png) |
| EX-03 | Échap pendant la sélection | Rectangle | Retour, aucun PNG, trace cancelled | 14.1 · [Capture](essais.md#capture) |
| EX-04 | Glisser sur la mire | 540 × 330 | Éditeur immédiat, quatre repères et fiche visibles | 14.1 · [Stockage](essais.md#stockage) |
| EX-05 | Lire puis modifier le titre | Prise 1 et champ Titre | Horodatage proposé et écriture relue | 14.1 · [Stockage](essais.md#stockage) |
| EX-06 | Cliquer sans saisie | Prise 1 | Une paire archivée | 14.1 · [Stockage](essais.md#stockage) |
| EX-07 | Bouton et Ctrl+S | Prises 1 et 2 | Même validation après retrait du verrou | 14.1 · [Stockage](essais.md#stockage) |
| EX-08 | Relancer après restauration | Mire A | Flèche, fiche, liens et favori retrouvés | 14.1 · [Zip](essais.md#zip) |
| EX-09 | Enchaîner après validation | Première paire | Seconde prise possible sans classement | 14.1 · [Stockage](essais.md#stockage) |
| EX-10 | Rappeler puis demander Rectangle | Note Iris | Trois décisions avant tout remplacement | 14.1 · [Raccourci](essais.md#raccourci) |
| EX-11 | Dessiner puis sélectionner | Cinq objets | Formes, ligne, flèche, texte éditables | Mixte · [D04](../MC-004_recette_Dot.md) [Edition](essais.md#edition) |
| EX-12 | Comparer les centres | Rectangle et ellipse | 16 988 pixels intérieurs identiques | 14.1 · [Edition](essais.md#edition) |
| EX-13 | Changer les styles | Rectangle et légende | Cadre violet et taille du texte relus | Mixte · [Edition](essais.md#edition) [D04](../MC-004_recette_Dot.md) |
| EX-14 | Modifier les objets | Poignées, texte au bord | Déplacement, taille, texte et suppression vérifiés | Mixte · [D05](../MC-005_recette_Dot.md) [Edition](essais.md#edition) |
| EX-15 | Ctrl+Z puis Ctrl+Y | Flèche non enregistrée | État propre puis même JSON restauré | 14.1 · [Export](essais.md#export) |
| EX-16 | Molette, taille réelle, adaptation | Repères de la mire | Positions conservées au pixel près | Mixte · [D05](../MC-005_recette_Dot.md) [Edition](essais.md#edition) |
| EX-17 | Rouvrir l’annotation | Texte et formes | Objets accessibles séparément | Mixte · [D05](../MC-005_recette_Dot.md) [Edition](essais.md#edition) |
| EX-18 | Relire le SHA et les octets | Deux états de la fiche | BLOB identique, miniature et JSON mis à jour | 14.1 · [Edition](essais.md#edition) |
| EX-19 | Inspecter les panneaux | Éditeur, Documentation et Infos | Champs accessibles à droite | Mixte · [G03](G03-comparaison.png) [Zip](essais.md#zip) |
| EX-20 | Relire les relations | Mires, Un et Deux | Une catégorie, deux associations | 14.1 · [Zip](essais.md#zip) |
| EX-21 | Modifier après réouverture | Mire onze | Commentaire modifié, même paire | 14.1 · [Reprise](essais.md#reprise) |
| EX-22 | Passer de liste à mosaïque | Mire A restaurée | Même titre et étoile | 14.1 · [Zip](essais.md#zip) |
| EX-23 | Croiser texte, filtre et tri | Homonymes et accents | Ordre et résultats cohérents dans les deux vues | Reprise · [D09](../MC-009_recette_Dot.md) |
| EX-24 | Relire avant et après sauvegarde | Ellipse puis abandon du rectangle | Seule l’ellipse archivée apparaît | Reprise · [D08](../MC-008_recette_Dot.md) |
| EX-25 | Refuser la suppression | Cible et témoin | Deux paires, quatre liens conservés | Mixte · [C07](../MC-007.md) [Navigation](essais.md#navigation) |
| EX-26 | Confirmer et relire SQLite | Cible | Paire et associations retirées, témoin intact | Mixte · [C07](../MC-007.md) [Navigation](essais.md#navigation) |
| EX-27 | Décoder les deux formats | Mire dix et flèche | Rendus annotés complets | 14.1 · [Export](essais.md#export) |
| EX-28 | Exporter avant validation | Texte en saisie puis flèche hors vue | État courant inclus | 14.1 · [Export](essais.md#export) |
| EX-29 | Comparer les bases | Prise neuve puis fiche modifiée | Pas d’archivage implicite | 14.1 · [Export](essais.md#export) |
| EX-30 | Copier puis coller | DIB final et collage historique Paint | Image complète, collage externe antérieur | Mixte · [Export](essais.md#export) [D10](../MC-010_recette_Dot.md) |
| EX-31 | Contrôler schéma et sorties | Fichiers exportés | Aucune table ou colonne de suivi | 14.1 · [Stockage](essais.md#stockage) [Export](essais.md#export) |
| EX-32 | Inspecter menus et code | Bandeau, éditeur et bibliothèque | Aucun import ni collage d’image entrant | Mixte · [G02](G02-comparaison.png) [G03](G03-comparaison.png) [G04](G04-comparaison.png) [E](../../src/Export.cs) |
| EX-33 | Inspecter les tables | Deux fichiers | Métier séparé de l’entrepôt | 14.1 · [Stockage](essais.md#stockage) |
| EX-34 | PRAGMA et lecture du BLOB | Images | id, blob, sha256 de 32 octets | 14.1 · [Stockage](essais.md#stockage) |
| EX-35 | PRAGMA table_info | Quatre tables avec ID | Clés primaires entières | 14.1 · [Stockage](essais.md#stockage) |
| EX-36 | Insérer deux PNG identiques | Deux prises A | Deux ID distincts et deux fiches | 14.1 · [Stockage](essais.md#stockage) |
| EX-37 | Lire la fiche et les tables | Flèche de Mire A | JSON courant sans historique | 14.1 · [Zip](essais.md#zip) [Stockage](essais.md#stockage) |
| EX-38 | Examiner la requête et le banc | Liste, recherche, tri | 0 BLOB pour 64 fiches, 2 pour 2 ouvertures | Banc · [Bibliothèque](../../tests/Bibliotheque.cs) [Résultats](../MC-014.md#environnement-de-développement) |
| EX-39 | Examiner connexions et panne | Seconde insertion refusée | Pas d’ATTACH, premier commit indépendant | Mixte · [A](../../src/Archive.cs) [Stockage](essais.md#stockage) |
| EX-40 | Interrompre après PNG | Processus enfant png | Prise récupérée avant édition | Banc · [BR](../../tests/Reprise.cs) |
| EX-41 | Interrompre après saisie | Mire onze et flèche | Dernier JSON complet relu | 14.1 · [Reprise](essais.md#reprise) |
| EX-42 | Interrompre la modification | Brouillon onze | ID et JSON sans second PNG | 14.1 · [Reprise](essais.md#reprise) |
| EX-43 | Bloquer INSERT Captures | Prise 2 | Une fiche, deux images et travail protégé | 14.1 · [Stockage](essais.md#stockage) |
| EX-44 | Empêcher la purge | PNG verrouillé | Paire validée avant nettoyage, nouvel essai possible | 14.1 · [Stockage](essais.md#stockage) |
| EX-45 | Tuer entre insertions | Frontières blob et id | Image protégée puis paire unique | Banc · [BR](../../tests/Reprise.cs) |
| EX-46 | Opposer ID et empreinte | Orphelins et SHA trompeur | Priorité ID contrôlée, aucun rattachement abusif | Banc · [BR](../../tests/Reprise.cs) |
| EX-47 | Relancer avec orphelins | Jeu mixte | Deux orphelins retirés, valeurs communes intactes | Banc · [BR](../../tests/Reprise.cs) |
| EX-48 | Retirer l’image | Fiche et tags | Fiche résiduelle et liens nettoyés | Banc · [BR](../../tests/Reprise.cs) |
| EX-49 | Couper la suppression | Frontière suppression | Aucune paire résiduelle à la seconde relance | Banc · [BR](../../tests/Reprise.cs) |
| EX-50 | Relancer après arrêt | Prise annotée | Image visible sous les trois choix | 14.1 · [Reprise](essais.md#reprise) |
| EX-51 | Annuler la demande | Nouvelle prise sur Note Iris | PNG, JSON et bases intacts | 14.1 · [Raccourci](essais.md#raccourci) |
| EX-52 | Injecter un refus silencieux | Écriture ignorée | Erreur visible, édition et brouillon conservés | 14.1 · [Reprise](essais.md#reprise) |
| EX-53 | Demander une nouvelle prise | Édition modifiée | Trois choix, voile et image conservée | Mixte · [Raccourci](essais.md#raccourci) [G03P](G03P-comparaison.png) |
| EX-54 | Exercer les trois décisions | Commentaire Note Iris | Maintien, validation ou abandon explicite | 14.1 · [Raccourci](essais.md#raccourci) |
| EX-55 | Créer et décompresser | Archive A | Deux bases intégrales relues | 14.1 · [Zip](essais.md#zip) |
| EX-56 | Sauvegarder avec brouillon | Version A | Annulation préserve, validation inclut le travail | 14.1 · [Zip](essais.md#zip) |
| EX-57 | Remplacer et relancer | B vers A | Fiche A, étoile, liens et image restaurés | 14.1 · [Zip](essais.md#zip) |
| EX-58 | Présenter des ZIP invalides | Incomplet, tronqué et incohérents | Refus sans altération de B | Mixte · [BZ](../../tests/Zip.cs) [Zip](essais.md#zip) |
| EX-59 | Demander le remplacement | Mire B | Avertissement explicite et Échap efficace | 14.1 · [Zip](essais.md#zip) |
| EX-60 | Inspecter le déploiement et lancer | Compte VM, runtime embarqué | Parcours local sans compte applicatif, réseau non coupé | 14.1 · [Setup](../MC-014.md#installation) |
| EX-61 | Laisser démarrer | Ouverture réelle et aperçu figé | Bandeau automatique, aucune action exigée | Mixte · [G01](G01-comparaison.png) [G02](G02-comparaison.png) [Raccourci](essais.md#raccourci) |
| EX-62 | Injecter Ctrl+Alt+C hors focus | Fenêtre B et conflit réservé | Même instance, aucune prise, conflit géré, Win+Maj+S antérieur | Mixte · [Raccourci](essais.md#raccourci) [D13](../MC-013_recette_Dot.md) |
| EX-63 | Relancer sur la fiche étoilée | Mire A | Booléen et action Retirer retrouvés | 14.1 · [Zip](essais.md#zip) |
| EX-64 | Basculer avec filtre | Deux favoris et retrait | Étoiles cohérentes sans copie | Reprise · [D09](../MC-009_recette_Dot.md) |
| EX-65 | Comparer les modales | Navigation, reprise et suppression | Voile, focus et actions conformes | Mixte · [G03P](G03P-comparaison.png) [Reprise](essais.md#reprise) [Navigation](essais.md#navigation) |
| EX-66 | Inspecter les deux vues | Dix exemples | Actions unitaires uniquement | Banc · [G04](G04-comparaison.png) [G05](G05-comparaison.png) |

## Parcours

| Critère | Méthode | Témoin | Résultat observé | Preuve |
|---|---|---|---|---|
| UX-01 | Archiver sans renseigner | Prise A | Titre automatique et une paire | 14.1 · [Stockage](essais.md#stockage) |
| UX-02 | Tracer en rouge et écrire | Cadre, légende et fond | Objets conservés, source intacte | 14.1 · [Edition](essais.md#edition) |
| UX-03 | Renseigner puis rouvrir | Grenoble et deux tags | Textes et associations conservés | Reprise · [D06](../MC-006_recette_Dot.md) |
| UX-04 | Déplacer et renommer | Flèche et titre modifiés | Coordonnées relues, ID 1 stable | Mixte · [Edition](essais.md#edition) [T05](../../tests/edition.py) |
| UX-05 | Demander une prise puis Annuler | Note Iris | Aucun remplacement | 14.1 · [Raccourci](essais.md#raccourci) |
| UX-06 | Choisir Ne pas enregistrer | Note rejetée | Abandon puis sélection possible | 14.1 · [Raccourci](essais.md#raccourci) |
| UX-07 | Alt+F4 et Enregistrer | Commentaire modifié | Fermeture et relecture conforme | 14.1 · [Navigation](essais.md#navigation) |
| UX-08 | Refuser INSERT à la fermeture | Prise 2 | Éditeur ouvert, travail conservé | 14.1 · [Navigation](essais.md#navigation) |
| UX-09 | Arrêter brutalement | Mire onze | Éditeur et choix de reprise | 14.1 · [Reprise](essais.md#reprise) |
| UX-10 | Annuler la reprise | Mire onze | PNG et JSON conservés | 14.1 · [Reprise](essais.md#reprise) |
| UX-11 | Filtrer et changer de vue | Carnet du lundi et Commun | Mêmes résultats | Reprise · [D09](../MC-009_recette_Dot.md) |
| UX-12 | Exporter le rendu courant | PNG annoté | Sortie aplatie, fiche inchangée | 14.1 · [Export](essais.md#export) |
| UX-13 | Copier l’image | DIB et PNG | Pixels conformes, aucun ajout | 14.1 · [Export](essais.md#export) |
| UX-14 | Zoomer puis adapter | Texte et contours | Repères de l’original conservés | 14.1 · [Edition](essais.md#edition) |
| UX-15 | Filtrer les favoris | Étoile et liste | Filtre cohérent après bascule | Reprise · [D09](../MC-009_recette_Dot.md) |
| UX-16 | Rappeler depuis B | Mire au premier plan | PID unique et bandeau sans prise | 14.1 · [Raccourci](essais.md#raccourci) |
| UX-17 | Comparer la confirmation | Description hhh | Ordre et focus des boutons vérifiés | Banc · [G03P](G03P-comparaison.png) |

## Intégrité

| Critère | Méthode | Témoin | Résultat observé | Preuve |
|---|---|---|---|---|
| INT-01 | Couper après création | PNG seul | Prise récupérable | Banc · [BR](../../tests/Reprise.cs) |
| INT-02 | Interrompre après saisie | Titre et flèche | Dernier JSON complet relu | 14.1 · [Reprise](essais.md#reprise) |
| INT-03 | Arrêter avant fiche | Frontière blob | BLOB sans fiche protégé | Banc · [BR](../../tests/Reprise.cs) |
| INT-04 | Arrêter après fiche | Frontière fiche et reliquat verrouillé | Paire unique, nettoyage au retour | Mixte · [BR](../../tests/Reprise.cs) [Stockage](essais.md#stockage) |
| INT-05 | Injecter une image seule | Jeu mixte | Orpheline effacée | Banc · [BR](../../tests/Reprise.cs) |
| INT-06 | Retirer le BLOB | Fiche et associations | Nettoyage limité à la cible | Banc · [BR](../../tests/Reprise.cs) |
| INT-07 | Couper l’édition archivée | Brouillon onze | JSON seul, ID réutilisé | 14.1 · [Reprise](essais.md#reprise) |
| INT-08 | Annuler la navigation | Nouvelle capture | Empreintes identiques | 14.1 · [Raccourci](essais.md#raccourci) |
| INT-09 | Abandonner la modification | Note rejetée | Valeur archivée seule après retour | 14.1 · [Raccourci](essais.md#raccourci) |
| INT-10 | Déclencher ABORT ou IGNORE | Triggers du catalogue | Échec signalé et travail disponible | 14.1 · [Stockage](essais.md#stockage) |
| INT-11 | Sauvegarder et relire | Mire A | ZIP exploitable et deux bases intègres | 14.1 · [Zip](essais.md#zip) |
| INT-12 | Fournir une archive incomplète | B en place | Échec et B inchangé | Banc · [BZ](../../tests/Zip.cs) |
| INT-13 | Restaurer puis relancer | A sur B | Deux bases A concordantes | 14.1 · [Zip](essais.md#zip) |
| INT-14 | Interrompre entre suppressions | Processus enfant arrêté | Plus de fiche isolée au retour | Banc · [BR](../../tests/Reprise.cs) |

## Réception

| Critère | Méthode | Témoin | Résultat observé | Preuve |
|---|---|---|---|---|
| REC-01 | Inspecter le lancement | Bandeau | Rectangle présélectionné | Banc · [G02](G02-comparaison.png) |
| REC-02 | Mesurer le centre du tracé | Rectangle rouge | Fond lisible inchangé | 14.1 · [Edition](essais.md#edition) |
| REC-03 | Exporter sans sauvegarder | PNG et JPEG | Rendu courant sans archivage | 14.1 · [Export](essais.md#export) |
| REC-04 | Coller dans Paint | Flèche non enregistrée | Collage externe antérieur, DIB final relu | Mixte · [D10](../MC-010_recette_Dot.md) [Export](essais.md#export) |
| REC-05 | Afficher après validation | Ellipse en mosaïque | Aperçu annoté visible | Reprise · [D08](../MC-008_recette_Dot.md) |
| REC-06 | Modifier un objet existant | Réédition de la légende | Miniature différente, SHA original identique | 14.1 · [Edition](essais.md#edition) |
| REC-07 | Demander puis refuser | Cible | Paires et liens conservés | 14.1 · [Navigation](essais.md#navigation) |
| REC-08 | Confirmer la suppression | Cible | Seul le témoin subsiste | 14.1 · [Navigation](essais.md#navigation) |
| REC-09 | Démarrer après INSERT image | Prise 2 sans fiche | BLOB protégé et reprise proposée | 14.1 · [Stockage](essais.md#stockage) |
| REC-10 | Démarrer avec deux orphelins | Jeu mixte | Nettoyage sans alerte | Banc · [BR](../../tests/Reprise.cs) |
| REC-11 | Lancer sans argument | Fin interactive | Bandeau atteint sans intervention | Mixte · [Setup](../MC-014.md#installation) [G01](G01-comparaison.png) [G02](G02-comparaison.png) |
| REC-12 | Injecter la combinaison | Mire B active | Un processus, aucune capture automatique | 14.1 · [Raccourci](essais.md#raccourci) |
| REC-13 | Étoiler, changer de vue, relancer | Mire A et filtres Dot | Favori persistant et filtre cohérent | Mixte · [Zip](essais.md#zip) [D09](../MC-009_recette_Dot.md) |
| REC-14 | Afficher les trois modales | Abandon, suppression et reprise | Graphisme et décisions cohérents | Mixte · [G03P](G03P-comparaison.png) [Navigation](essais.md#navigation) [Reprise](essais.md#reprise) |
| REC-15 | Inspecter la liste | Dix exemples | Aucune case de sélection groupée | Banc · [G05](G05-comparaison.png) |
