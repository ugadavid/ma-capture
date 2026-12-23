# MC-016 — Garder les commandes visibles et faciliter l’édition

**23 décembre 2026 · Mission autonome · CODEX_VM uniquement**  
**Départ** [alpha-0.1.15.0](../reports/MC-015_recette_Dot.md) · **Cible proposée** `alpha-0.1.16.0` · Windows `0.1.16.0`

Coucou Dot et Codex ! 🐦 La recette personnelle de MC-015 est passée. David a ensuite relevé cinq points en utilisant Iris. Voici le parcours à réussir sur la nouvelle version.

> J’agrandis la bibliothèque et je peux toujours cliquer sur **+ Nouvelle capture** en bas à droite. Je prends une grande image. Dans l’éditeur, je zoome, je me déplace dans les deux sens et je dessine une flèche épaisse. J’enregistre, puis je retrouve **+ Nouvelle capture** au même endroit, sans repasser par la bibliothèque.

**La publication de la fiche ne lance rien.** Au GO de David, Dot confie MC-016 à Codex, puis vérifie lui-même la construction livrée. David garde le transfert, l’installation et la recette personnelle sur Zenith Ice.

Lire [AGENTS.md](../AGENTS.md) et les [règles communes](README.md#règles-à-appliquer-dans-chaque-fiche). Sur CODEX_VM, vérifier `C:\Users\codex\Documents\Projets\ma-capture`, l’origine `ugadavid/ma-capture`, la branche et `git status`. Faire `git fetch origin` puis, sur `main`, `git merge --ff-only origin/main`. Préserver les travaux existants. Relever le SHA d’entrée et la version du [projet](../src/MaCapture.csproj). Un seul intervenant à la fois dans la copie.

## 1. Corriger le bas de fenêtre masqué à l’agrandissement

**Défaut observé sur 15.0.** Dans Bibliothèque → Mosaïque, après agrandissement de la fenêtre principale, le bas de la colonne des catégories reste visible. La barre des tâches Windows est présente. Le pied de fenêtre et **+ Nouvelle capture** disparaissent. Le signalement concerne la fenêtre d’Iris. Le mode de capture « Plein écran » garde le comportement validé en MC-015.

- Reproduire d’abord par double-clic dans l’en-tête avec une barre des tâches visible. Relever la zone de travail du moniteur actif, les limites de la zone cliente et celles des commandes du bas dans le même repère. Examiner [Workshop.cs](../src/Workshop.cs), notamment `WindowChrome`, le changement d’état et le placement de `Footer`. Distinguer un débordement sous la barre des tâches d’un défaut de mise en page interne.
- En **Édition, Mosaïque et Liste**, garder tout le contenu utile dans la zone de travail du bon écran. Les boutons du bas doivent être entièrement visibles et cliquables. Tenir compte de la barre des tâches réelle, des coordonnées négatives et des échelles différentes. Éviter les marges fixes et le calcul systématique sur l’écran principal.
- Comparer avant/après sur des données fictives. Montrer la fenêtre entière avec sa limite basse et la barre des tâches. Contrôler le clic réel sur le dernier bouton. Un état Windows « agrandi » et une capture de la seule zone cliente ne suffisent pas à prouver que le bouton est accessible.

## 2. Ajouter Agrandir / Restaurer

Dans l’en-tête commun à Édition et Bibliothèque, conserver l’ordre **ZIP · Aide · Réduire · Agrandir / Restaurer · Fermer**. Intercaler entre le tiret et la croix un seul bouton avec le carré usuel, puis les deux carrés superposés quand la fenêtre est agrandie. L’icône, l’infobulle et le nom accessible suivent l’état réel, y compris après un double-clic ou une commande Windows. Conserver le bandeau flottant compact.

Réutiliser la même bascule pour le bouton et le double-clic sur la partie libre de l’en-tête. Restaurer la taille et la position précédentes. Vérifier le glissement, le clavier, la réduction puis le retour par la barre des tâches et par **Ctrl + Alt + C**, puis **Échap**. Préserver brouillon, saisie non validée, focus, sélection, zoom, historique et filtres. Surveiller la perte de focus dans [Gestures.cs](../src/Gestures.cs) et l’état mémorisé par [Shortcut.cs](../src/Shortcut.cs).

## 3. Proposer + Nouvelle capture directement dans l’éditeur

Partager le [bouton de la bibliothèque](../src/Library.cs) avec [EditorFooter](../src/Editor.cs). Même plus, libellé, style et alignement à droite. Ordre dans l’éditeur **Supprimer · Exporter · Enregistrer · + Nouvelle capture**. Garder la commande disponible même dans l’éditeur vide.

Réutiliser `NewCapture()` et le parcours de **Ctrl + N**. Le bandeau s’ouvre sans prendre d’image. En présence de modifications, vérifier **Enregistrer** (continuer après succès seulement), **Ne pas enregistrer** (abandon explicite) et **Annuler** (retrouver la saisie et le travail en cours). Provoquer aussi un échec d’enregistrement. Aucun écrasement du provisoire, aucune fiche vide, aucun doublon.

## 4. Élargir le choix des épaisseurs de trait

Proposer **2, 4, 7, 10, 15, 20 et 30 pixels** à l’échelle de l’image originale. Garder 4 par défaut. Appliquer aux lignes, flèches, rectangles et ellipses, avant tracé et sur sélection. Conserver le rendu des trois épaisseurs existantes et les réglages actuels du texte. Vérifier qu’une flèche épaisse garde une pointe lisible et que les contours conservent leur intérieur transparent.

Deux pièges dans la 15.0. [Le sélecteur](../src/Editor.cs) lit le premier caractère du libellé (`val[0]`). [Mark.Validate](../src/Annotations.cs) n’admet que 2, 4 et 7. Utiliser une même liste de valeurs numériques pour le choix et la validation. Vérifier notamment que **20 px reste 20 px** dans le brouillon, après reprise, sauvegarde, réouverture et restauration ZIP. Contrôler Annuler/Rétablir, miniature, PNG, JPEG, copie et intégrité de l’original.

## 5. Séparer défilement et zoom sur l’image

| Geste sur la zone d’image | Résultat |
| --- | --- |
| Molette seule | Défilement vertical, zoom et position horizontale inchangés. |
| **Ctrl + molette** | Zoom avant ou arrière avec les pas existants. Garder autant que possible le point visé sous le pointeur. |
| **Alt + molette** | Défilement horizontal. Vers le haut pour aller à gauche, vers le bas pour aller à droite. Zoom et position verticale inchangés. |

Limiter ces gestes à la zone d’image. Si l’axe ne déborde pas ou si une limite est atteinte, rester en place sans basculer vers une autre action. Éviter le double défilement et la prise de focus par un menu au relâchement d’Alt. Conserver les commandes **− / +**, **100 %**, **Adapter** et le défilement propre des autres panneaux. Aucun déplacement de la vue ne modifie les annotations ni l’état enregistré.

## Recette sur Windows et remise

**Codex** adapte [Raccourci.ps1](../tests/Raccourci.ps1) qui vérifie déjà `IsZoomed`, [Edition.ps1](../tests/Edition.ps1) qui attend encore un zoom à la molette seule, [Annotations.ps1](../tests/Annotations.ps1) et [Navigation.ps1](../tests/Navigation.ps1). **Dot** rejoue le parcours de tête sur le véritable exemplaire installé, avec un profil fictif distinct. Refaire une annulation, un échec et le contrôle du bas de fenêtre après restauration.

- **Fenêtre.** Comparer les vues concernées au [prototype](../docs/graphisme/ma-capture-prototype.html) et au [guide](../docs/graphisme/guide-des-ecrans-ma-capture.md). Respecter logo, identité d’Iris, marges, contrastes et commandes. À 680 unités de large, vérifier que les nouvelles commandes, le statut et les actions existantes restent accessibles sans chevauchement. Tester un changement de vue en fenêtre agrandie. Distinguer essais Windows, géométrie simulée à 100/125/150 % et vérifications laissées à David sur ses trois écrans.
- **Image.** Utiliser une mire plus grande que la zone visible dans les deux axes. Mesurer les deux décalages et le zoom avant et après chaque geste, dans les deux sens, puis à une limite. Tracer après déplacement sur un repère connu et le retrouver au même endroit à 100 % et dans le fichier exporté. Refaire sur une image entièrement visible.
- **Aide et diagnostic.** Actualiser le [README](../README.md), les passages concernés de [002](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md), [005](../docs/conception/005-exigences-et-criteres-de-validation.md) et du guide. Vérifier F1 / ? avec **Présentation, Raccourcis, Version, Outils**, les gestes, les licences et le retour à la saisie.
- Vérifier les effets et le journal sous `%LOCALAPPDATA%\McSkys\Logs\MaCapture\profil-<profil>\normal\`. Distinguer `success` vérifié, `cancelled` volontaire et respecté, `error` avéré, y compris un faux succès. En cas de doute, garder la dernière étape certaine. Éviter une trace par cran de molette. Contrôler **F1 → 4 → Quelque chose n’a pas fonctionné**, les deux minutes précédentes, l’aperçu, le retrait des traces, la copie et l’annulation. Aucun envoi vers My Tickets. Fournir un exemple d’échec expurgé.

**Livraison privée.** Rester en WPF et .NET 10. Alpha de test jetable, schéma inchangé, zéro migration. Conserver les protections des originaux et l’isolation de la démo. Limiter le changement à ces cinq points et aux contrôles associés. Garder hors du dépôt les captures personnelles, journaux bruts, données et binaires.

1. Construire le [Setup Inno](../installer/README.md) depuis les sources publiées. Définir la version une fois et vérifier sa concordance entre F1, exécutable, diagnostic, installateur, manifeste et notice. Tester l’installation neuve et la mise à jour depuis `alpha-0.1.15.0` sur la VM, avec témoins de même schéma.
2. Sur le vrai Setup, croiser les choix. **Créer un raccourci sur le Bureau** est coché en neuf et reprend le choix précédent en mise à jour. Vérifier cible, icône et absence de doublon. **Lancer Ma Capture** est coché par défaut en fin d’installation interactive dans les deux cas. Terminer lance une seule instance installée si coché, aucune si décoché ou en mode silencieux.
3. Déposer Setup, manifeste, SHA-256, notice de transfert et courte grille des cinq contrôles dans `C:\Users\codex\Documents\Livraisons\MaCapture-alpha-0.1.16.0-ZI\`. Adapter le dossier à la révision livrée. Aucune intervention sur ZI.

**Clôture.** Chacun retire ses seuls essais temporaires, restaure les réglages, vérifie la relance installée et renseigne « Environnement de développement ». Distinguer SHA d’entrée, de construction et de rapport. Consigner reproduction, cause établie ou limite, commandes, preuves visuelles contrôlées et verdict.

Codex publie ses livrables et `reports/MC-016.md`, puis s’arrête. Dot vérifie la même construction, publie `reports/MC-016_recette_Dot.md` et remet son verdict à David. Pour chacun, contrôler le diff, faire commit et push sur `origin/main` même si le résultat est partiel, bloqué ou négatif. Vérifier et transmettre le SHA distant et les liens GitHub. Si le push échoue, préciser le blocage et le SHA local. Aucun push forcé. Arrêt après MC-016.
