# MC-009 — Retrouver, classer et marquer ses favoris

**Cible proposée** `alpha-0.1.9.0` · Windows `0.1.9.0` · **Entrée** GO de Dot sur [MC-008](MC-008-bibliotheque-mosaique-et-liste.md).

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

Sur la bibliothèque persistante de MC-008, utiliser `Captures.favori`, les catégories et les liens de tags existants. La relecture de conception a tranché « À classer » et la gestion simple des valeurs depuis la bibliothèque.

[001 · Vision](../docs/conception/001-vision-et-perimetre.md) · [002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [003 · Stockage](../docs/conception/003-architecture-et-modele-de-donnees.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-04](../docs/graphisme/04-bibliotheque-mosaique.png) · [G-05](../docs/graphisme/05-bibliotheque-liste.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

1. Rechercher dans titre, description et commentaire. Filtrer par catégorie, tags et Favoris, trier par date ou titre. **À classer** désigne toute fiche sans catégorie, y compris si elle porte des tags. Garantir un ordre déterministe en cas d’égalité. Donner un moyen clair de revenir au catalogue complet.
2. Conserver la même requête, le même tri et les mêmes résultats en mosaïque et liste. Reprendre le comportement du prototype lorsqu’il est défini. Documenter les choix encore ouverts (termes, accents, cumul de tags et filtres). Éviter les doublons dus aux jointures et aux homonymes.
3. L’étoile bascule le seul booléen de la fiche ciblée, sans ouvrir l’éditeur. Relire le statut persistant. Retirer une étoile sous Favoris actualise immédiatement résultats et compteurs. Si l’écriture échoue ou n’a aucun effet, restaurer le dernier état vérifié et informer. Éviter qu’un enregistrement ultérieur de la fiche annule l’étoile.
4. Assurer la gestion simple des catégories et tags depuis la bibliothèque en cohérence avec la création en fiche. Préserver les associations lors d’un renommage, expliquer les collisions. Aucun module autonome, hiérarchie complexe, fusion automatique ou traitement en masse.

## Recette sur Windows

**Repères du document 005** · EX-20, EX-22 à EX-23, EX-38, EX-63 à EX-64, EX-66 · UX-03, UX-11, UX-15, REC-13 et 15. Vérifier ici la partie livrée des critères transversaux, puis leur totalité en MC-014.

- **Codex** construit un petit jeu connu avec un terme présent uniquement dans chacun des trois champs, deux titres égaux, plusieurs tags communs et une fiche sans catégorie mais taguée. Établir les ID attendus à la main. Vérifier combinaison, tri, remise à zéro, aucun résultat et bascule dans les deux sens. Injecter une mise à jour de favori sans effet.
- **Dot** classe une vraie prise, en laisse une autre à classer, marque les deux en mosaïque, passe en liste, filtre Favoris, retire une étoile puis relance. Renommer une valeur partagée et retrouver les mêmes fiches. Vérifier qu’aucun geste n’a ouvert ou dupliqué un document.

**Preuve attendue.** Donner pour chaque essai représentatif la requête, les fiches attendues et obtenues dans chaque vue et le booléen relu après relance. Inclure le cas d’échec silencieux.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer `.\MaCapture.ps1` sur le profil de recette. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-009.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-009_recette_Dot.md`, contrôle son SHA distant et décide de la correction ou du passage à [MC-010](MC-010-export-et-presse-papiers.md). Aucune intervention sur ZI.
