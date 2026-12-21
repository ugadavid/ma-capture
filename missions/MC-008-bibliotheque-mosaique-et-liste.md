# MC-008 — Parcourir la bibliothèque en mosaïque et en liste

**Cible proposée** `alpha-0.1.8.0` · Windows `0.1.8.0` · **Entrée** GO de Dot sur [MC-007](MC-007-navigation-et-suppression.md).

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

Remplacer le parcours de réouverture minimal par la bibliothèque complète sur les vraies fiches du profil. Partir de `Library.cs`, des contrôles de rendu de MC-001 et des miniatures produites à la sauvegarde. Conserver le jeu de démo à part.

[002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [003 · Stockage](../docs/conception/003-architecture-et-modele-de-donnees.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-03](../docs/graphisme/03-editeur.png) · [G-04](../docs/graphisme/04-bibliotheque-mosaique.png) · [G-05](../docs/graphisme/05-bibliotheque-liste.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

1. Reproduire G-04 et G-05 dans leur intégralité, avec navigation, cartes, lignes, colonnes, badges, étoiles et actions unitaires. Les commandes en attente de MC-009 restent identifiables. Utiliser une même requête de catalogue et une même identité de fiche pour les deux présentations. Aucune case de sélection multiple.
2. Afficher les miniatures annotées du dernier état **enregistré**. Rafraîchir après création, mise à jour et suppression. Une édition abandonnée ne change pas la miniature. Ne charger les BLOB originaux qu’à la demande. Vérifier les lectures réellement effectuées.
3. Ouvrir la bonne fiche dans l’éditeur commun par les gestes prévus, dont le double-clic. Préserver autant que possible vue, position et fiche active au retour. Vérifier le résultat après tri ou suppression de la ligne précédente. Une action locale sur une carte ne doit jamais provoquer une ouverture parasite.
4. Traiter catalogue vide, une fiche, longue liste, défilement, redimensionnement, titre long et absence de miniature. Conserver le dernier état fiable si le rendu demandé échoue et permettre un nouvel essai. Activer la suppression confirmée de MC-007 dans les deux vues.

## Recette sur Windows

**Repères du document 005** · EX-17, EX-21 à EX-22, EX-24 à EX-26, EX-38, EX-66 · UX-04 et 11 (vues), REC-05 à 08 et 15. Vérifier ici la partie livrée des critères transversaux, puis leur totalité en MC-014.

- **Codex** compare les séquences d’ID et le contenu visible après bascule. Mesurer les chargements d’originaux sur un jeu dépassant une page. Modifier puis enregistrer une annotation, comparer les miniatures et l’original, puis répéter en abandonnant. Rejouer la panne de rendu silencieuse de MC-001 sur données persistantes et vérifier la reprise.
- **Dot** crée plusieurs vraies prises de fenêtres fictives dont deux de même titre. Retrouver la bonne par son image, ouvrir, modifier, sauvegarder et revenir dans les deux présentations. Supprimer l’une après annulation préalable et confirmer l’identité de celle qui reste. Comparer les deux fenêtres aux maquettes en taille normale et réduite.

**Preuve attendue.** Fournir G-04/G-05 côte à côte avec la référence sur le jeu fictif, puis un constat sur le catalogue réel. Indiquer lectures de BLOB, identités et miniatures observées.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer `.\MaCapture.ps1` sur le profil de recette. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-008.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-008_recette_Dot.md`, contrôle son SHA distant et décide de la correction ou du passage à [MC-009](MC-009-recherche-classement-et-favoris.md). Aucune intervention sur ZI.
