# Iris · Ma Capture

**Choix de David · 21 décembre 2026 · [MC-014](../../missions/MC-014-installateur-et-recette-finale.md)**

Iris a pêché le portrait. Le poisson nage toujours.

Le martin-pêcheur de la proposition B devient l’icône Windows de Ma Capture et accompagne l’installation. Le logo bleu du bandeau, le démarrage et les écrans validés restent inchangés.

[Accueil](Ma-Capture-Accueil.png) · [Fin et raccourci du Bureau](Ma-Capture-Fin.png) · [Empreintes des 29 ressources graphiques](SHA256SUMS.txt)

![Maquette de la fin de l’installation et de l’étape du raccourci. Les deux cases sont indépendantes.](Ma-Capture-Fin.png)

## Ressources pour Dot et Codex

| Emplacement | Fichiers à utiliser |
| --- | --- |
| Exécutable, fenêtres, barre des tâches, raccourcis, installation et désinstallation | [Windows/MaCapture.ico](Windows/MaCapture.ico). Les [PNG transparents](Windows) correspondent aux dix tailles de l’ICO. |
| Bienvenue et fin | [Assistant/Peche-100.png](Assistant/Peche-100.png) et ses six variantes. Le texte reste dans l’assistant. |
| En-tête des étapes intermédiaires | [Assistant/Iris-100.png](Assistant/Iris-100.png) et ses six variantes sur fond transparent. |

Pour un script Inno Setup situé dans `installer`, utiliser `Iris\Windows\MaCapture.ico` pour `SetupIconFile`, `Iris\Assistant\Peche-*.png` pour `WizardImageFile` et `Iris\Assistant\Iris-*.png` pour `WizardSmallImageFile`. Garder l’accueil et la fin visibles. Les planches de comparaison et les originaux restent dans le dépôt, hors du programme installé.

| Série en pixels | 100 % | 125 % | 150 % | 175 % | 200 % | 250 % | HD |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Scène | 202 × 386 | 269 × 515 | 336 × 643 | 403 × 772 | 430 × 824 | 534 × 1022 | 656 × 1256 |
| Portrait carré, côté | 58 | 77 | 97 | 116 | 124 | 159 | 220 |

Les sources reprennent les pixels du comparateur validé. Le [portrait](Sources/Iris.png) mesure 627 × 627 px et la [scène](Sources/Peche.png) 626 × 1254 px. La scène est centrée sans déformation. Le format HD nécessite un léger agrandissement. Garder visibles la photo dans le bec et le poisson sous l’eau.

## Les deux cases de l’assistant

- **Créer un raccourci sur le Bureau** est cochée à la première installation. Lors d’une mise à jour, reprendre le dernier choix et permettre de le modifier. Vérifier la cible, la bonne icône et l’absence de doublon.
- **Lancer Ma Capture** est cochée à la fin de chaque installation interactive réussie, mise à jour comprise. Avec **Terminer**, lancer une seule instance si la case est cochée. Si elle est décochée, fermer uniquement l’assistant. Ne rien lancer en mode silencieux.

## Contrôles

Les dix images extraites de l’ICO correspondent pixel pour pixel aux PNG transparents de 16, 20, 24, 32, 40, 48, 64, 96, 128 et 256 px. Les quatre combinaisons de cases ont été essayées dans la maquette. La recette de MC-014 sur CODEX_VM reste à faire avec le véritable installateur, en installation neuve et en mise à jour, sur fonds clair et sombre.
