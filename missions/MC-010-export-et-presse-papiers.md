# MC-010 — Exporter et copier l’image annotée

**Cible proposée** `alpha-0.1.10.0` · Windows `0.1.10.0` · **Entrée** GO de Dot sur [MC-009](MC-009-recherche-classement-et-favoris.md).

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

Réutiliser le compositeur des annotations et la couche de travail courante. L’utilisateur doit pouvoir partager une idée immédiatement, même avant le premier enregistrement. Distinguer la copie de l’image de la copie du diagnostic dans F1.

[001 · Vision](../docs/conception/001-vision-et-perimetre.md) · [002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [003 · Stockage](../docs/conception/003-architecture-et-modele-de-donnees.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-03](../docs/graphisme/03-editeur.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

1. Produire l’image complète à sa définition d’origine avec les annotations courantes, indépendamment du zoom et du défilement. Exclure poignées, curseur, panneaux, commentaire documentaire et autres éléments de l’interface. Terminer proprement l’édition de texte en cours avant composition.
2. Exporter en PNG par défaut ou JPEG. Proposer le titre courant comme nom, compatible Windows, sans modifier le titre. Laisser choisir le dossier et confirmer le remplacement par le dialogue Windows. Préserver le fichier précédent si l’écriture échoue. Vérifier le fichier final décodé, son format, sa taille en pixels et le rendu attendu, avec tolérance motivée pour JPEG.
3. Copier l’image annotée au presse-papiers Windows pour collage externe. Vérifier l’image que l’application vient d’y déposer tant qu’elle en est l’émetteur. Distinguer copie confirmée et collage observé en recette. Respecter le contenu tiers sans le collecter. Aucun import, collage entrant d’image ou envoi automatique.
4. Export et copie laissent inchangés la fiche, l’état modifié, le provisoire, les miniatures et l’historique d’édition. Aucune mémorisation de destination, aucun suivi après export. Ne pas journaliser chemins, titres ou pixels.

## Recette sur Windows

**Repères du document 005** · EX-18, EX-27 à EX-32 · UX-12 et 13, REC-03 et 04. Vérifier ici la partie livrée des critères transversaux, puis leur totalité en MC-014.

- **Codex** compare le rendu à une mire aux dimensions et marques connues, sur capture neuve et fiche archivée modifiée sans sauvegarde. Varier zoom et défilement. Inclure titre « Éclair : idée ? », annulation, refus d’écrasement, destination indisponible, contenu incorrect malgré un retour positif et presse-papiers occupé dans le banc isolé.
- **Dot** dessine une flèche non enregistrée près d’un bord, zoome ailleurs, exporte les deux formats et ouvre les fichiers dans un lecteur distinct. Coller dans Paint sur la VM, vérifier flèche, texte, taille et absence de poignées. Fermer sans enregistrer et vérifier le catalogue, puis contrôler que les fichiers restent utilisables. Aucune transmission externe.

**Preuve attendue.** Comparer le rendu sorti au témoin, le contenu de la bibliothèque avant/après et les trois issues du sélecteur. Indiquer séparément l’application utilisée et le résultat du collage.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer `.\MaCapture.ps1` sur le profil de recette. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-010.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-010_recette_Dot.md`, contrôle son SHA distant et décide de la correction ou du passage à [MC-011](MC-011-reprise-et-controle-au-demarrage.md). Aucune intervention sur ZI.
