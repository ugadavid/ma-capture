# MC-005 — Modifier les objets, zoomer et annuler

**Cible proposée** `alpha-0.1.5.0` · Windows `0.1.5.0` · **Entrée** GO de Dot sur [MC-004](MC-004-dessin-et-texte-libre.md).

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

Les objets de MC-004 doivent rester manipulables à la réouverture. Reprendre le défaut de sélection relevé en MC-001 comme test permanent dans le véritable éditeur.

[002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [003 · Stockage](../docs/conception/003-architecture-et-modele-de-donnees.md) · [004 · Intégrité](../docs/conception/004-integrite-sauvegardes-et-cas-limites.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-03](../docs/graphisme/03-editeur.png) · [G-03P](../docs/graphisme/03-editeur-popup.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

1. Sélectionner un objet, le déplacer, le redimensionner selon son type, changer son style et le supprimer avec Suppr. Le double-clic sur un texte permet de le modifier sur place. Définir des poignées lisibles et une sélection prévisible des objets superposés. Préserver la référence graphique.
2. Une modification effective constitue une action cohérente pour `Ctrl + Z` et `Ctrl + Y`. Un glisser ne génère pas une action par pixel. Préserver Rétablir après une simple sélection. Réinitialiser la branche de rétablissement lors d’une nouvelle modification effective et l’historique au changement de document. Historique de séance en mémoire uniquement.
3. Dans un champ de saisie, conserver le comportement de texte de Suppr et des raccourcis d’édition. Aucune suppression de fiche par Suppr sur la toile. Échap abandonne le geste actif sans modifier l’état antérieur.
4. Gérer molette, 100 % et adaptation à la fenêtre. Un seul repère de transformation pour rendu, pointage et poignées. Zoom, sélection et redimensionnement de fenêtre restent sans effet sur les objets, l’historique et l’état enregistré. Comparer au dernier état enregistré quand on revient exactement au contenu de référence.

## Recette sur Windows

**Repères du document 005** · EX-13 à EX-18, EX-37, EX-41 à EX-42 · UX-02, UX-04, UX-14, REC-06 (édition). Vérifier ici la partie livrée des critères transversaux, puis leur totalité en MC-014.

- **Codex** utilise des repères aux quatre coins et au centre. Contrôler allers-retours entre coordonnées, zoom et taille de fenêtre. Enchaîner déplacer, redimensionner, changer de style, supprimer, annuler et rétablir. Vérifier l’original, les objets relus et la séparation entre deux séances. Simuler un geste interrompu et un geste sans changement.
- **Dot** rouvre le dessin de MBolo. Double-cliquer sur le texte, remplacer un mot, essayer Suppr et Annuler dans la saisie puis sur l’objet. À plusieurs zooms, déplacer un élément près du bord et revenir à 100 %. Sauvegarder, sélectionner sans déplacer et sortir sans alerte. Refaire sur un brouillon modifié et vérifier que l’alerte subsiste.

**Preuve attendue.** Donner les positions attendues et constatées avec les tolérances justifiées, le résultat de la réouverture et la séquence de contrôle du focus et de Rétablir.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer `.\MaCapture.ps1` sur le profil de recette. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-005.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-005_recette_Dot.md`, contrôle son SHA distant et décide de la correction ou du passage à [MC-006](MC-006-fiche-documentaire.md). Aucune intervention sur ZI.
