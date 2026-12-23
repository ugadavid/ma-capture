# Ma Capture

Application Windows locale dédiée à la **capture d’écran**, à son **annotation** et à la **gestion documentaire des captures réalisées par l’application**.

## Essayer MC-016 sur CODEX_VM

Première alpha Windows 11 en C# et WPF. La compilation utilise PowerShell, Git, le SDK .NET 10.0.404 et Windows Desktop 10. La première restauration des paquets Microsoft.Data.Sqlite et SQLitePCLRaw utilise NuGet si le cache local est vide. L’application fonctionne hors ligne. Depuis la racine du dépôt, choisir **une** commande et fermer Ma Capture par la croix avant de changer de mode.

```powershell
.\MaCapture.ps1 -Profil dot-mc016
.\MaCapture.ps1 -Demo -Profil dot-mc016
.\MaCapture.ps1 -Demo -Apercu -Profil dot-mc016
```

Le lanceur compile si le binaire manque. Après modification des sources, ajouter `-Compiler` pour reconstruire, application fermée. Sans cette option, il réutilise la construction locale. La version et le dernier commit touchant les sources, le SDK fixé ou le lanceur sont dans **F1 → Version**. Un arbre source modifié indique « travail local ».

- **Normal** — préparer des mires fictives. Rectangle accepte les deux sens et se limite aux bords de l’écran de départ. Fenêtre montre et prend la portion visible sur l’écran cliqué. Dégager la cible. Plein écran prend immédiatement l’écran unique ou laisse choisir au clic parmi les écrans actifs. Échap ou clic droit annule la sélection.
- **Agrandir / Restaurer** ou un double-clic dans l’en-tête alterne entre la zone de travail du moniteur courant et la position précédente. La barre des tâches reste accessible.
- **Réduire (−)** garde la vue et le brouillon. Cliquer sur la barre des tâches pour restaurer. Si disponible, Ctrl + Alt + C rappelle le bandeau de l’instance ouverte, même réduite. Échap sur ce bandeau retrouve la vue précédente. Ctrl + N prépare une nouvelle prise. Fermer (× ou Alt + F4) quitte après traitement des modifications.
- **Annoter** — choisir un outil, une couleur et une épaisseur, puis glisser pour tracer. Les lignes, flèches et contours acceptent 2, 4 (par défaut), 7, 10, 15, 20 ou 30 px de l’original. Texte ouvre la saisie sur l’image. Entrée ou un clic ailleurs valide, Échap abandonne la saisie ou le tracé. Sélection permet de changer le style d’un objet, même après réouverture. Le PNG reste intact et seule la sauvegarde actualise la miniature.
- **Explorer l’image** — la molette défile verticalement. Alt + molette défile horizontalement (haut vers la gauche, bas vers la droite). Ctrl + molette zoome sous le pointeur. Le pourcentage rétablit la taille réelle, Adapter suit la fenêtre.
- **Enregistrer** — garder le titre proposé ou le modifier, puis cliquer sur Enregistrer ou utiliser Ctrl + S. Pour rouvrir une capture après relance, cliquer sur sa miniature ou son titre dans Bibliothèque. Dans l’éditeur ou la bibliothèque, **+ Nouvelle capture** ou Ctrl + N revient au bandeau sans prendre d’image. En cas de modifications, choisir Enregistrer, Ne pas enregistrer ou Annuler. Un échec garde le travail ouvert.
- **Protection** — le profil normal sous `%LOCALAPPDATA%\McSkys\MaCapture\profil-dot-mc016\` contient `catalogue.db`, `images.db` et le dossier `travail`. Le PNG provisoire accompagne une nouvelle prise. Le JSON protège le titre et les objets validés après une courte pause. En cas d’interruption, Annuler garde le travail ouvert. Ne pas enregistrer abandonne le brouillon. Si la capture est enregistrée mais le nettoyage bloqué, réessayer Enregistrer.
- **Démonstration** — ouvrir Bibliothèque, filtrer sur Interface, basculer une étoile puis passer en Liste. Cliquer sur un titre pour éditer sa fiche. Essayer aussi Rectangle depuis le bandeau. Les gestes sur les illustrations et les fiches restent en mémoire. La relance réinitialise les dix exemples. L’option `-Apercu` fige l’illustration du démarrage jusqu’au clic ou à une touche.
- **Limites** — une prise par écran, sans assemblage. Aucune capture réelle dans la démo.
- **Diagnostic** — F1 puis 4 pour consulter le journal, ouvrir son dossier ou copier les détails techniques. Le signalement vers My Tickets est manuel. Le bouton fige les deux minutes précédentes, puis permet de retirer les traces ou d’annuler. Aucun envoi. Hors application, ouvrir `%LOCALAPPDATA%\McSkys\Logs\MaCapture\profil-dot-mc016\` puis `normal` ou `demo`. Le profil par défaut est `local`. Utiliser des noms fictifs alphanumériques, tiret ou souligné, 32 caractères maximum. Les variables de processus `MC_LOG_DAYS`, `MC_LOG_FILE_KB`, `MC_LOG_TOTAL_KB` règlent la conservation par profil et mode (14 jours, 256 Kio par fichier, 4 096 Kio au total). En cas d’indisponibilité, les 256 derniers événements non écrits restent en mémoire.

Pour rejouer les contrôles Windows, fermer l’application et lancer `dotnet run --project tests -c Release -p:UseSharedCompilation=false`. Ce banc ouvre ses propres fenêtres, injecte une panne de présentation et produit les comparaisons dans `tests/obj/recette/`. Il reconstruit le projet. Sur la VM à un écran et 100 %, lancer séparément `pwsh -STA -File tests/Mire.ps1 -Installe` et la même commande avec `-Raccourci` pour contrôler l’exemplaire installé sur mires fictives. Voir [MC-015](missions/MC-015-capture-multi-ecrans-et-reduction.md) pour la grille physique.

## Dossier de conception

1. [001 — Vision et périmètre fonctionnel](docs/conception/001-vision-et-perimetre.md) — objectifs, parcours, fonctions incluses/exclues, principes confirmés et arbitrages ouverts.
2. [002 — Parcours utilisateurs et ergonomie](docs/conception/002-parcours-utilisateurs-et-ergonomie.md) — écrans, outils, raccourcis, bibliothèque et dialogue **Enregistrer / Ne pas enregistrer / Annuler**.
3. [003 — Architecture et modèle de données](docs/conception/003-architecture-et-modele-de-donnees.md) — deux bases SQLite, BLOB et SHA-256, annotations, fichier provisoire et contrôle de cohérence.
4. [004 — Intégrité, sauvegardes et cas limites](docs/conception/004-integrite-sauvegardes-et-cas-limites.md) — fichiers provisoires, reprise après plantage, contrôle des orphelins et sauvegarde/restauration ZIP.
5. [005 — Exigences et critères de validation](docs/conception/005-exigences-et-criteres-de-validation.md) — exigences V0, critères observables et plans de recette UX, intégrité et décisions finales.

## Ma Capture · Pilotage de la V0

**[Les treize missions et le mandat de Dot](missions/README.md)** · [Commencer par MC-002](missions/MC-002-capture-reelle.md) · [Remise privée MC-014](missions/MC-014-installateur-et-recette-finale.md)

David a validé [MC-001](missions/MC-001-socle-windows-et-identite-graphique.md) sur CODEX_VM le 21 décembre 2026. Le défaut de sélection du rectangle rouge, confirmé en recette, est repris dans MC-002. [Rapport Codex](reports/MC-001-socle-windows-et-identite-graphique.md) · [Recette de Dot](reports/MC-001_recette_Dot.md)

Dès réception du feu vert global de David, Dot pilote la [feuille de route V0](docs/planification/feuille-de-route-v0.md) jusqu’à la remise privée. Il vérifie personnellement chaque étape, fait corriger les écarts et lance la suivante après son GO. David conserve la recette personnelle et l’installation sur ZI.

## Référence graphique et interactive

**Pour reproduire l'interface dans l'application Windows native :**

- [Prototype HTML interactif de référence](docs/graphisme/ma-capture-prototype.html) — disposition, style, navigation et interactions visibles. **Le JavaScript est une simulation, pas la logique native à copier.**
- [Guide des écrans pour Codex](docs/graphisme/guide-des-ecrans-ma-capture.md) — ordre des écrans, comportements, limites des maquettes et référence des popups.
- Captures du même prototype : [01-splash](docs/graphisme/01-splash.png) · [02-bandeau](docs/graphisme/02-bandeau.png) · [03-editeur](docs/graphisme/03-editeur.png) · [03-editeur-popup](docs/graphisme/03-editeur-popup.png) · [04-mosaique](docs/graphisme/04-bibliotheque-mosaique.png) · [05-liste](docs/graphisme/05-bibliotheque-liste.png).

**Priorité en cas de divergence :** documents de conception pour le comportement et les données ; prototype HTML pour le design et les interactions visuelles ; PNG pour les états graphiques. Pas d'ajout de fonction à partir d'un détail illustratif.

**V0 décidée :** Favoris par étoile dans les deux vues, raccourci global `Ctrl + Alt + C`, popups applicatifs cohérents avec `03-editeur-popup.png`. **Pas de sélection multiple ni de traitement en masse en V0.**

**Relecture transversale :** [cohérence des cinq documents et registre des derniers détails de réalisation](docs/conception/relecture-transversale-et-points-ouverts.md). Les décisions principales sont harmonisées ; les détails ouverts sont classés par priorité, sans lancer de développement.

**Principe directeur :** capturer et annoter sans être obligé de tout documenter immédiatement ; pouvoir compléter la fiche plus tard. Pas de gestionnaire universel d’images, pas d’usine à gaz.
