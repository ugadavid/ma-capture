# MC-004 — Dessiner et saisir du texte libre

**Cible proposée** `alpha-0.1.4.0` · Windows `0.1.4.0` · **Entrée** GO de Dot sur [MC-003](MC-003-stockage-et-enregistrement.md).

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

Réutiliser l’éditeur WPF et le stockage de MC-003. Examiner `DemoGestures.cs` et `Samples.cs` pour les gestes et l’aspect. Le texte « Commentaire » de MC-001 est un exemple fixe. David attend de pouvoir saisir ses propres mots sur une vraie prise.

[002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [003 · Stockage](../docs/conception/003-architecture-et-modele-de-donnees.md) · [004 · Intégrité](../docs/conception/004-integrite-sauvegardes-et-cas-limites.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-03](../docs/graphisme/03-editeur.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

1. Activer Sélection, Rectangle, Ellipse, Flèche, Ligne et Texte sur la prise réelle. Garder les commandes validées, leurs icônes, couleurs et épaisseurs. Choisir le style avant dessin et permettre de le modifier sur l’objet sélectionné. Les formes fermées laissent intégralement visible l’image à l’intérieur.
2. Avec Texte, cliquer à l’endroit voulu et saisir directement un texte libre avec accents, espaces et ponctuation. Une saisie annulée ne laisse ni objet vide ni texte factice. Distinguer l’annotation visible du champ Commentaire documentaire. La reprise d’un texte existant par double-clic sera éprouvée en MC-005.
3. Conserver chaque objet et son style dans les coordonnées de l’original, indépendamment du zoom et du décalage d’affichage. Réutiliser un même rendu pour l’éditeur et la miniature enregistrée, exploitable ensuite pour l’export. Ne jamais incruster les objets dans le BLOB original.
4. Chaque modification effective alimente le JSON de travail et l’état modifié. Une simple sélection, un geste vide ou abandonné laisse intact l’état antérieur. Enregistrer le JSON courant et la miniature avec la fiche. Rouvrir les objets séparément.

## Recette sur Windows

**Repères du document 005** · EX-04, EX-08, EX-11 à EX-13, EX-17 à EX-18, EX-37, EX-41 à EX-42 · UX-02, REC-02. Vérifier ici la partie livrée des critères transversaux, puis leur totalité en MC-014.

- **Codex** dessine chaque objet sur une mire textuelle. Tester les tracés inversés, les styles, les extrémités, une ellipse et un encadré rouge. Échantillonner le centre sur des pixels témoins. Comparer objets, texte, style, positions et BLOB avant et après sauvegarde puis réouverture. Injecter une écriture du catalogue sans effet et vérifier la protection du brouillon.
- **Dot** capture une phrase, l’encadre, ajoute une flèche puis saisit « MBolo, où est passé le café ? ». Annuler une deuxième saisie, sélectionner le rectangle sans déplacement et rouvrir le premier dessin après relance. Vérifier lisibilité, transparence, accents et absence de « Commentaire » imposé.

**Preuve attendue.** Joindre un avant/après issu d’une vraie prise fictive, une relecture des objets et le contrôle indépendant de l’original.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer `.\MaCapture.ps1` sur le profil de recette. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-004.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-004_recette_Dot.md`, contrôle son SHA distant et décide de la correction ou du passage à [MC-005](MC-005-edition-zoom-et-historique.md). Aucune intervention sur ZI.
