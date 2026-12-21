# MC-006 — Documenter une capture à son rythme

**Cible proposée** `alpha-0.1.6.0` · Windows `0.1.6.0` · **Entrée** GO de Dot sur [MC-005](MC-005-edition-zoom-et-historique.md).

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

Le document et ses annotations existent déjà. Brancher le panneau droit de G-03 sur le catalogue de MC-003. Garder l’éditeur commun et les onglets Documentation et Infos.

[002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [003 · Stockage](../docs/conception/003-architecture-et-modele-de-donnees.md) · [004 · Intégrité](../docs/conception/004-integrite-sauvegardes-et-cas-limites.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-03](../docs/graphisme/03-editeur.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

1. Afficher le titre automatique modifiable et la date/heure de prise non éditable. Autoriser description, commentaire documentaire, zéro ou une catégorie et plusieurs tags. Le commentaire reste dans la fiche. Préserver la largeur réglable du panneau, les champs accessibles au clavier, les libellés et les informations du document.
2. Créer une catégorie ou un tag depuis la fiche et réutiliser une valeur existante. Éviter les doublons et associations répétées. Documenter le traitement des espaces, de la casse et des homonymes. Ne jamais fusionner silencieusement des valeurs distinctes. La gestion simple depuis la bibliothèque est prévue en MC-009.
3. Permettre Enregistrer immédiatement avec le titre initial. Documenter le traitement d’un titre effacé sans imposer une saisie préalable. Sauver les champs, les associations et les annotations ensemble dans le catalogue. Maintenir ID de fiche, image, date d’origine et favori lors d’une modification ultérieure.
4. Mettre à jour le JSON de travail sans perdre la saisie rapide de fin de champ. L’abandon explicite restaure la fiche enregistrée et ses liens. Annuler la sortie conserve la saisie et le provisoire. Un échec de relation conserve l’ensemble de la dernière fiche enregistrée et laisse l’éditeur disponible. Aucun formulaire de classement obligatoire.

## Recette sur Windows

**Repères du document 005** · EX-05 à EX-09, EX-19 à EX-21, EX-41 à EX-42 · UX-01, UX-03, UX-04, INT-02 et 07 (état écrit). Vérifier ici la partie livrée des critères transversaux, puis leur totalité en MC-014.

- **Codex** compare les valeurs relues et les liens après sauvegarde, retrait d’un tag, changement puis retrait de catégorie. Tester accents, apostrophes, texte multiligne, homonymes et panne au milieu de l’écriture des liens. Sur un document existant, vérifier le JSON avec `capture_id` et l’absence de second PNG.
- **Dot** enregistre une prise en un clic et la rouvre. Saisir « Éclair à Grenoble », une description, un commentaire différent du texte dessiné, une catégorie et deux tags. Passer par F1 en cours de saisie, revenir au bon champ, sauvegarder aussitôt et relancer. Modifier uniquement la catégorie et vérifier la stabilité du reste. Contrôler le panneau étroit.

**Preuve attendue.** Comparer les états documentaires successifs, les liens, l’ID et l’original. Montrer la fiche sur données fictives avec les deux types de texte bien distincts.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer `.\MaCapture.ps1` sur le profil de recette. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-006.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-006_recette_Dot.md`, contrôle son SHA distant et décide de la correction ou du passage à [MC-007](MC-007-navigation-et-suppression.md). Aucune intervention sur ZI.
