# MC-015 — Capturer sur chacun de ses écrans et réduire Ma Capture

**21 décembre 2026 · Mission autonome · CODEX_VM uniquement**  
**Départ** [alpha-0.1.14.1](../reports/MC-014_recette_Dot.md) · **Cible proposée** `alpha-0.1.15.0` · Windows `0.1.15.0`

Coucou Dot et Codex ! 🐦 David a essayé Iris sur trois écrans. Voici le parcours à réussir d’une traite.

> Je laisse le bandeau sur le premier écran. Je trace un rectangle sur le troisième, j’annote ma capture et je réduis l’éditeur. Depuis une autre application, je rappelle le bandeau avec **Ctrl + Alt + C**. **Échap** me rend mon brouillon. Je l’enregistre avec **Ctrl + S**, puis je capture une fenêtre sur le deuxième écran.

La campagne MC-002 à MC-014 est close. **La publication de cette fiche ne lance rien.** Au feu vert de David, Dot confie uniquement MC-015 à Codex, puis fait sa propre recette de la même construction. David garde le transfert, l’installation et la recette personnelle sur Zenith Ice.

## Avant de modifier le code

Lire [AGENTS.md](../AGENTS.md) et les [règles communes](README.md#règles-à-appliquer-dans-chaque-fiche). Vérifier `ugadavid/ma-capture` dans `C:\Users\codex\Documents\Projets\ma-capture`, l’origine, la branche et `git status`. Faire `git fetch origin` puis, sur `main`, `git merge --ff-only origin/main`. Préserver le travail existant. Relever le SHA d’entrée et la version du [projet](../src/MaCapture.csproj). Un seul intervenant à la fois dans la copie.

- **Capture.** Sur la [version livrée](https://github.com/ugadavid/ma-capture/commit/7dfaab2bec81531faacbd6b65517b432c716256d), [ScreenCapture.cs](../src/ScreenCapture.cs) limite le calque, le cadrage et la vérification de la fenêtre au moniteur principal. En Rectangle et Fenêtre, une action sur un autre moniteur peut interrompre la sélection. [Capture.cs](../src/Capture.cs) signale alors « prise impossible » dès l’étape « bandeau masqué ». Plein écran prend le principal.
- **Réduction.** Dans [Workshop.cs](../src/Workshop.cs), le bandeau et l’en-tête commun offrent Fermer. [Raccourci.ps1](../tests/Raccourci.ps1) réduit la bibliothèque par `ShowWindow`. Cette vérification couvre le rappel d’une fenêtre déjà réduite. Elle laisse le geste de l’utilisateur à tester.

## 1. Choisir la cible depuis un seul bandeau

En mode normal, proposer Rectangle comme aujourd’hui. Tous les écrans actifs du bureau étendu sont accessibles dès la sélection, indépendamment de la position du bandeau et du moniteur principal. Le passage du pointeur entre écrans ne valide ni n’interrompt la prise. Les éventuels calques partagent une seule sélection et se ferment ensemble.

| Mode | Geste et résultat attendu |
| --- | --- |
| **Rectangle** | Commencer le tracé sur l’écran voulu, dans les deux sens, jusqu’aux bords inclus. Si le pointeur franchit un bord, borner le cadre visible à l’écran de départ. Le PNG correspond exactement au cadre. |
| **Fenêtre** | Survoler puis cliquer une fenêtre visible sur n’importe quel écran. Montrer le cadre réellement capturé. Pour une fenêtre à cheval, retenir la portion visible sur l’écran cliqué. Vérifier la cible au moment de la lecture. |
| **Plein écran** | Sur un seul écran, conserver la prise immédiate. À plusieurs, indiquer « Clique sur l’écran à capturer », surligner l’écran survolé et prendre au clic ce seul écran en entier, barre des tâches comprise si visible. |

**Une prise, un écran.** Aucun réglage préalable, panorama ou assemblage automatique. Masquer toutes les surfaces de Ma Capture avant de lire les pixels. Préserver le [parcours de prise](MC-002-capture-reelle.md), la protection et la relecture du PNG avant édition, l’original intact, l’enregistrement sans saisie et la reprise.

- Raisonner en pixels physiques signés du bureau virtuel, y compris à gauche ou au-dessus de l’origine. Distinguer les limites de chaque écran des espaces vides. Convertir localement vers les unités WPF selon le DPI du moniteur. Vérifier le contexte DPI du processus. Éviter les décalages au premier passage sur un autre écran.
- **Échap ou clic droit** pendant la sélection ferme tous les calques et rend le bandeau, sans prise, fiche ou clic transmis à l’application sous-jacente. Conserver les protections du travail en cours.
- En cas de cible disparue, zone vide, perte de sélection ou reconfiguration pendant le geste, nettoyer les calques, expliquer la cause connue et rendre le bandeau accessible pour réessayer. Aucune capture de remplacement sur le principal. Réévaluer les écrans à la prise suivante.

## 2. Réduire sans quitter

Ajouter **− Réduire** immédiatement à gauche de **× Fermer** dans le bandeau, l’éditeur et la bibliothèque (mosaïque et liste). Utiliser un bouton à icône, avec infobulle et nom accessible « Réduire », focus visible, Tab, Entrée et Espace. Préserver le déplacement du bandeau et le double-clic sur l’en-tête. Limiter le changement aux fenêtres concernées, sans modifier le démarrage ni les dialogues partageant [Floating](../src/Program.cs).

| Action | Effet à constater |
| --- | --- |
| Réduire puis restaurer depuis la barre des tâches | Réduction Windows effective, une seule instance. Retour à la même vue, normale ou agrandie, avec texte en cours, annotations, historique, zoom, sélection, filtres et défilement conservés selon la vue. Aucun enregistrement forcé, abandon ou dialogue de départ. |
| **Ctrl + Alt + C** depuis un autre logiciel, même après réduction | Si la combinaison était réservée, le bandeau revient seul au premier plan. Aucune capture. Depuis l’éditeur ou la bibliothèque, **Échap** sur ce bandeau ramène à la vue précédente et rend le focus. Tester aussi le bandeau lui-même réduit. |
| Nouvelle prise, **×** ou **Alt + F4** | Respecter [Enregistrer / Ne pas enregistrer / Annuler](../docs/graphisme/03-editeur-popup.png). Une fermeture effective libère le raccourci. Une annulation conserve le travail et la réservation. |

Conserver le [contrat de rappel](MC-013-raccourci-global.md) et vérifier [Shortcut.cs](../src/Shortcut.cs), notamment l’état agrandi avant réduction. Aucun contournement de modale, aucun lancement automatique, aucune icône de notification supplémentaire. La démo reste isolée. Conserver le fonctionnement manuel en cas de raccourci indisponible.

## 3. Prouver le résultat

**Codex** adapte [la mire](../tests/Mire.ps1), les [tests de géométrie](../tests/Recette.cs) et l’essai du raccourci. **Dot** rejoue le parcours décrit en tête de fiche sur l’exemplaire installé avec ses propres témoins fictifs et un profil distinct, sur les écrans disponibles. Refaire une annulation, un échec et les deux chemins de restauration. Distinguer manipulations réelles et appels simulés.

1. **Sur Windows**, tester les trois modes sur chaque écran accessible. Utiliser des mires distinctes avec repères dans les coins et au centre. Contrôler les dimensions et pixels attendus indépendamment du calcul de sélection, l’absence du bandeau et du cadre, puis rouvrir après Ctrl + S. Un PNG valide de la bonne taille pris sur le mauvais écran est un échec.
2. **Au banc**, vérifier séparément le choix de la cible, la géométrie du cadre et la zone demandée à la lecture. Couvrir trois moniteurs avec principal au centre, coordonnées négatives en X et Y, décalages, portrait, espaces vides et échelles 100, 125 et 150 %. Inclure deux écrans de même résolution avec mires différentes, les raccords, les sens de tracé, les bords, une fenêtre à cheval et la disparition de la cible. Vérifier l’absence de création parasite et la réussite de la prise suivante.
3. **Réduction.** Cliquer réellement sur le nouveau bouton de chaque vue, contrôler l’état Windows (`IsIconic`), restaurer depuis la barre des tâches puis refaire au clavier et par rappel global. Une commande `ShowWindow` seule ne valide pas le bouton. Répéter depuis un éditeur agrandi avec texte non enregistré et depuis une bibliothèque filtrée. Vérifier aussi l’absence de doublon et de sauvegarde silencieuse.
4. **Graphisme.** Comparer côte à côte aux [maquettes](../docs/graphisme/ma-capture-prototype.html) et au [guide](../docs/graphisme/guide-des-ecrans-ma-capture.md) les états G-02, G-03, G-03P, G-04 et G-05 concernés, y compris en largeur réduite. Conserver Iris, le logo bleu, les proportions et toutes les commandes. Aucun appauvrissement graphique. Documenter les écarts nécessaires à ces deux évolutions.

Si CODEX_VM ne présente qu’un écran, le dire. Distinguer **réel sur un écran**, **simulé sur trois** et **à vérifier par David**. Joindre à la remise la grille suivante à remplir sur trois écrans physiques avec des témoins fictifs différents. Laisser le bandeau sur le même écran pendant les neuf prises.

| Écran visé | Rectangle | Fenêtre | Plein écran |
| --- | --- | --- | --- |
| 1 | ☐ | ☐ | ☐ |
| 2 | ☐ | ☐ | ☐ |
| 3 | ☐ | ☐ | ☐ |

## 4. Aide et diagnostic

Actualiser les indications « écran principal », les infobulles, le [README](../README.md) et les passages concernés de [001](../docs/conception/001-vision-et-perimetre.md), [002](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) et [005](../docs/conception/005-exigences-et-criteres-de-validation.md). Respecter le périmètre historique des rapports. Dans **F1 / ?**, vérifier **Présentation, Raccourcis, Version, Outils**, les touches 1 à 4, Échap et le retour au champ. Expliquer le choix d’écran, les bords, Réduire, Fermer, Ctrl + N et le rappel d’une instance ouverte. Conserver technologies, licences et état réel du raccourci.

Dans `%LOCALAPPDATA%\McSkys\Logs\MaCapture\profil-<profil>\normal\`, distinguer sélection, validation de cible, lecture des pixels, protection, réduction et rappel. Indiquer l’étape atteinte et la cause utile. **success** exige l’effet vérifié, **cancelled** une annulation volontaire respectée et informative, **error** un échec avéré, y compris une commande sans effet ou une mauvaise cible. Si l’effet reste inconnu, consigner la dernière étape certaine. Comparer écran, état obtenu et trace expurgée pour les trois issues.

Tester **F1 → 4 → Quelque chose n’a pas fonctionné** avec les deux minutes précédentes, aperçu, retrait des traces, copie volontaire et annulation. Aucun envoi vers My Tickets. Joindre au rapport un incident reproduit sur données fictives et sa trace expurgée. Exclure titres, saisies, captures privées, chemins personnels et journaux bruts des preuves publiques.

## 5. Remise privée et arrêt

- Conserver WPF et .NET 10, les composants existants et le schéma courant. **Alpha jetable, zéro migration.** Utiliser exclusivement des profils de recette. Vérifier les protections métier sur données fictives.
- Construire le [Setup](../installer/README.md) depuis le SHA source publié. Définir la version une fois et la vérifier dans F1, l’exécutable, le diagnostic, le Setup, le manifeste et la notice. Tester l’installation neuve et la mise à jour depuis `alpha-0.1.14.1`. Vérifier les témoins de même schéma, l’icône, la cible et l’absence de doublon. Contrôler aussi le retrait et la réinstallation sur le profil de recette.
- Sur le véritable assistant, vérifier les deux choix indépendants. **Créer un raccourci sur le Bureau** est coché en neuf et reprend le dernier choix en mise à jour. **Lancer Ma Capture** est coché par défaut en fin d’installation interactive dans les deux parcours. Terminer lance une seule instance installée si coché, aucune si décoché ou en mode silencieux. Croiser les choix.
- Remettre sur la VM le Setup, le manifeste, les SHA-256, la notice de transfert et la grille de recette sous `C:\Users\codex\Documents\Livraisons\MaCapture-alpha-0.1.15.0-ZI\`. Adapter le dossier à la révision réellement livrée. Aucun binaire public, aucune intervention sur ZI.
- Chacun nettoie ses seuls essais temporaires, restaure les réglages, relance l’application installée et vérifie sa version et le parcours principal. Renseigner la rubrique **Environnement de développement** et préciser les commandes, les SHA d’entrée et de construction, les preuves, les résultats, les limites et le verdict.
- **Codex** publie les livrables et `reports/MC-015.md`, puis s’arrête. **Dot** vérifie la même construction, publie `reports/MC-015_recette_Dot.md` et rend son verdict pour la recette personnelle. Signaler explicitement les essais matériels restant à faire. Aucune mission suivante.
- **Pour chacun**, contrôler le diff, faire commit et push sur `origin/main` même si le résultat est partiel, bloqué ou négatif. Vérifier le SHA distant et les liens GitHub des livrables, puis les transmettre. En cas d’échec de publication, indiquer le blocage et le SHA local. Aucun push forcé.
