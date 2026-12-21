# Ma Capture · De la première prise à la remise privée

**Mandat de Dot · 21 décembre 2026 · CODEX_VM uniquement**

David a validé [MC-001](MC-001-socle-windows-et-identite-graphique.md) en `alpha-0.1.1.0`. Voir les [preuves de Codex](../reports/MC-001-socle-windows-et-identite-graphique.md) et la [recette de Dot](../reports/MC-001_recette_Dot.md). La sélection du rectangle rouge déclenche à tort un état modifié. David l’a reproduit. La correction est demandée dans MC-002. Le texte fixe « Commentaire » appartient à la démonstration. MC-004 apporte le texte libre, MC-005 sa réédition.

**Dot, tu pilotes MC-002 à MC-014 dès que David te transmet le feu vert global.** Ce mandat vaut pour Ma Capture uniquement. La publication prépare le travail. La première mission à confier à Codex est **[MC-002](MC-002-capture-reelle.md)**. David n’aura pas de recette intermédiaire à réaliser.

## Les treize missions

| Fiche | Résultat que Dot doit pouvoir constater | Cible proposée |
| --- | --- | --- |
| [MC-002](MC-002-capture-reelle.md) | Un vrai PNG protégé avant l’ouverture de l’éditeur | `alpha-0.1.2.0` |
| [MC-003](MC-003-stockage-et-enregistrement.md) | Un clic pour archiver l’original, puis le rouvrir après relance | `alpha-0.1.3.0` |
| [MC-004](MC-004-dessin-et-texte-libre.md) | Des annotations modifiables sur un original intact | `alpha-0.1.4.0` |
| [MC-005](MC-005-edition-zoom-et-historique.md) | Retoucher une annotation après réouverture, à tout zoom | `alpha-0.1.5.0` |
| [MC-006](MC-006-fiche-documentaire.md) | Compléter la fiche immédiatement ou plus tard | `alpha-0.1.6.0` |
| [MC-007](MC-007-navigation-et-suppression.md) | Sortir, annuler ou supprimer sans ambiguïté | `alpha-0.1.7.0` |
| [MC-008](MC-008-bibliotheque-mosaique-et-liste.md) | Deux vues du même catalogue, miniatures à jour | `alpha-0.1.8.0` |
| [MC-009](MC-009-recherche-classement-et-favoris.md) | Un filtre et des étoiles cohérents dans les deux vues | `alpha-0.1.9.0` |
| [MC-010](MC-010-export-et-presse-papiers.md) | PNG, JPEG et collage externe du travail en cours | `alpha-0.1.10.0` |
| [MC-011](MC-011-reprise-et-controle-au-demarrage.md) | Retrouver le travail et éliminer les seuls orphelins établis | `alpha-0.1.11.0` |
| [MC-012](MC-012-sauvegarde-et-restauration-zip.md) | Un ZIP vérifié et deux bases restaurées ensemble | `alpha-0.1.12.0` |
| [MC-013](MC-013-raccourci-global.md) | Ctrl + Alt + C rappelle l’instance active sans capturer | `alpha-0.1.13.0` |
| [MC-014](MC-014-installateur-et-recette-finale.md) | Un Setup français réellement éprouvé sur CODEX_VM | `alpha-0.1.14.0` |

Les cibles font partie de la proposition soumise au feu vert global de David. Chaque ligne apporte une capacité distincte ou la première remise. Garder `alpha-0.1.x.y` et réserver le quatrième nombre aux révisions du jalon. Le numéro ne change jamais pour un simple rapport. Avant chaque tâche, vérifier la dernière version dans [le projet](../src/MaCapture.csproj) et dans l’exécutable. Si une correction exige une nouvelle construction après recette, incrémenter la révision du jalon concerné et indiquer la cible dans le correctif. Aucune promotion hors de ce plan.

## Qui fait quoi

1. **Dot prépare une seule tâche.** Lire la fiche et les [règles du projet](../AGENTS.md). Vérifier que le dernier GO porte sur le code présent. Pour MC-002, partir de la validation de MC-001 par David. Transmettre à Codex le lien exact de la fiche, le SHA à synchroniser, la cible, les limites et le défaut à reproduire le cas échéant. Demander explicitement commit, push sur `main`, rapport, vérification distante et arrêt. Un seul auteur dans la copie de travail à la fois.
2. **Codex réalise et prouve.** Tester la vraie application sur Windows avec des données de recette. Publier les changements, puis les résultats associés à la révision construite. S’arrêter à la fin de la tâche confiée, y compris si elle est partielle. L’ordre de passer à la suite appartient à Dot.
3. **Dot rejoue personnellement le parcours.** S’assurer du chemin, du mode, de la version et du SHA source. Vérifier la même construction sur un profil fictif distinct. Produire au moins un témoin indépendant du banc, une annulation si elle existe et un échec pertinent. Pour chaque changement visible, comparer la fenêtre et la maquette. Séparer ce qui a été manipulé, ce que le banc montre et ce qui reste non vérifié.
4. **Dot décide et enchaîne.** Publier la recette, vérifier le SHA et communiquer la suite sans attendre un « oui » de David. Un GO permet de confier la fiche suivante. Après MC-014, remettre le verdict, les preuves et le chemin privé à David, puis s’arrêter.

### Décider sans perdre le fil

| Constat | Décision de Dot |
| --- | --- |
| Résultat fonctionnel et visuel vérifié, aucune régression bloquante | **GO**. Indiquer le prochain identifiant, puis lancer la mission correspondante. |
| Écart reproductible dans le périmètre, y compris graphique | **À CORRIGER**. Confier un correctif ciblé `MC-NNN-C1`, puis C2 si nécessaire, avec reproduction, attendu, cible et test de non-régression. Refaire la recette concernée avant le GO. |
| Essai matériel complémentaire inaccessible | Consigner précisément la limite, le substitut éventuel et son niveau de preuve. Poursuivre si les critères obligatoires restent établis. Ne jamais présenter le banc comme une manipulation réelle. |
| Critère indispensable non démontré, risque de perte ou résultat incertain | **BLOQUÉ** pour la suite dépendante. Isoler la cause, tenter une résolution sûre dans le périmètre et documenter la dernière étape certaine. |

Dot peut découper une tâche et avancer la protection minimale d’un travail réel si nécessaire. Il traite les défauts de réalisation sans rouvrir le périmètre produit. Les détails d’ergonomie laissés ouverts par [le registre de conception](../docs/conception/relecture-transversale-et-points-ouverts.md) se règlent en recette en respectant les maquettes. Si une chaîne de corrections se répète, changer de méthode de diagnostic et exposer le blocage persistant au lieu de recommencer à l’identique.

**Revenir vers David seulement pour une décision qu’il doit prendre** ou un obstacle qui exige son intervention. Sont notamment concernés un changement de produit ou d’architecture, une permission indisponible, une cible dont la suppression est incertaine, une impasse technique documentée ou le choix de l’identité de l’installateur. Regrouper les questions, donner le constat, les options et une recommandation. Poursuivre les travaux indépendants possibles.

**Visuels de MC-014.** Dès la fin du lot éditeur, vérifier si le kit choisi par David est disponible. S’il manque, communiquer une fois les dimensions et ressources attendues pour que David et GPTouille puissent s’en occuper pendant les travaux. L’absence du kit ne bloque que l’intégration graphique définitive et la qualification finale. Ne pas inventer une mascotte ou remplacer le logo validé.

### Points d’information facultatifs, sans demande de recette

À la fin de MC-003, MC-007 et MC-010, un bref bilan peut indiquer ce qui fonctionne, le défaut notable corrigé et la suite déjà engagée. Conserver les détails dans les rapports. Après une interruption, repartir du dernier rapport de Dot vérifié sur `main`. Si seul le rapport Codex existe, reprendre à la recette. Si un correctif reste ouvert, le traiter avant d’avancer. Éviter les tâches en double.

## Règles à appliquer dans chaque fiche

### Machine, Git et version

- Travailler uniquement sur **CODEX_VM**, dépôt `ugadavid/ma-capture`, copie attendue `C:\Users\codex\Documents\Projets\ma-capture`. Vérifier identité du dépôt, `git status`, branche et changements existants. Faire `git fetch origin`, puis sur `main` `git merge --ff-only origin/main`. Relire le mandat, la fiche et les références utiles depuis cette copie. En cas de divergence, protéger les travaux locaux et résoudre sans écraser ni forcer.
- Repartir du socle Windows WPF, C# et .NET 10. Vérifier les fichiers actuels avant tout changement. Réutiliser les composants de `src/` et les contrôles de `tests/`. Adapter les scénarios devenus obsolètes en documentant pourquoi. Les choix techniques locaux appartiennent à Codex. Conserver les licences et crédits applicables.
- Une seule définition des quatre nombres et du canal. Aligner F1, exécutable, diagnostic, rapports et, à la remise, Setup, manifeste et notice. Distinguer SHA d’entrée, SHA de construction et SHA des rapports. Fermer uniquement son instance d’essai avant de reconstruire. Exemple depuis la racine pour MC-002, à adapter si le lanceur évolue.

```powershell
.\MaCapture.ps1 -Compiler -Profil codex-mc002
```

Après fermeture, Dot peut reprendre la construction avec `.\MaCapture.ps1 -Profil dot-mc002` après vérification de son identité. Le lanceur peut réutiliser un binaire ancien. Contrôler F1 et l’empreinte au lieu de se fier au dernier commit documentaire. Pour MC-014, tester l’exemplaire installé.

### Produit et protection des données

- Les [documents de conception](../README.md#dossier-de-conception) fixent le métier. Le [prototype](../docs/graphisme/ma-capture-prototype.html), le [guide](../docs/graphisme/guide-des-ecrans-ma-capture.md) et les six PNG fixent la référence visuelle. Les [critères de réception](../docs/conception/005-exigences-et-criteres-de-validation.md) guident les preuves. Une mission décrit un incrément. Ne pas compter une simulation comme fonctionnalité réalisée.
- Garder une application locale mono-utilisateur, hors ligne, à instance unique. Aucun import d’images, collage entrant d’image, OCR, masque, flou, cloud, lot, historique permanent, nouveau service ou connexion My Tickets. Ne jamais intégrer les dix exemples à un profil réel. Aucune capture sans geste explicite.
- **Alpha jetable, zéro migration.** Si le schéma change, recréer directement les deux bases du seul jeu de développement identifié. Ce régime ne change pas à la remise. Seul David peut le lever explicitement. Les protections fonctionnelles contre la perte, y compris reprise et ZIP, restent obligatoires. Préserver les données personnelles, les autres profils et les travaux tiers.
- Utiliser des fenêtres témoins entièrement fictives sur un bureau de recette maîtrisé. Vérifier le contenu visible avant capture et avant toute publication. Garder sur la VM les bases, provisoires, archives, sorties privées, binaires et journaux bruts. Ne publier que les preuves contrôlées et expurgées.

### Recette graphique, aide et diagnostic

- **Aucune simplification graphique.** Rejouer les états touchés côte à côte, mêmes dimensions utiles, thème, contenu, panneau, zoom et échelle. Contrôler les gestes, proportions, marges, icônes, contrastes, focus, saisie et fenêtres étroites. Documenter les écarts. L’échelle 150 % reste à éprouver si la VM le permet. Conserver le mode de comparaison de MC-001 et les vraies fenêtres hors simulateur.
- Tenir à jour **F1 et ?** avec Présentation, Raccourcis, Version et Outils, en précisant limites, technologies, licences et commandes réellement actives. Vérifier navigation à une main, touches 1 à 4 dans l’aide, Échap et retour à la saisie.
- Garder le diagnostic local de MC-001 sous `%LOCALAPPDATA%\McSkys\Logs\MaCapture\`, isolé par profil et mode. Journal JSONL plafonné, rotation et secours mémoire. Préserver ouverture du dossier, lecture et copie expurgée. « Quelque chose n’a pas fonctionné » fige les deux minutes précédant le clic, propose attendu et constat, aperçu, retrait des traces, copie volontaire ou annulation. Aucun envoi ni reçu simulé.
- Pour chaque action importante, identifier l’état utile et la bonne cible, puis vérifier l’effet à la source qui fait foi. **`success`** exige un effet confirmé. **`cancelled`** exige une demande volontaire respectée et vérifiée, de gravité informative, sans compteur de succès ou d’échec ni alerte automatique. **`error`** couvre échec technique, résultat faux même silencieux et annulation non respectée. Si l’effet reste inconnu, indiquer la dernière étape certaine sans verdict inventé. Ne jamais déduire une annulation d’un délai dépassé.
- Tester les trois issues quand l’action s’y prête. Comparer écran, cible, journal et effets secondaires. Ne consigner ni titre, ni contenu capturé, frappe, chemin privé, texte saisi, presse-papiers, secret ou exception brute. Ne jamais lire de contenu privé pour compléter une preuve.

### Fin de tâche et publication

- Tests ciblés sur le changement et les risques. Inclure un témoin positif, un échec représentatif et une absence d’effet silencieuse quand elle est plausible. Mesurer ce qui est annoncé. Une compilation ou un nombre de tests ne remplace pas l’essai sur Windows.
- Codex puis Dot arrêtent leurs seuls processus temporaires, restaurent les réglages et retirent les essais identifiés comme inutiles. Garder les sources, outils de reproduction, preuves, journaux utiles et le point d’entrée promis. Après nettoyage, relancer et vérifier la bonne version et le parcours principal. Inclure une rubrique **Environnement de développement** même en cas de blocage.
- **Codex** publie `reports/MC-NNN.md` et **Dot** `reports/MC-NNN_recette_Dot.md`. Pour un correctif, conserver l’historique sous son identifiant et lier la décision actualisée. Donner construction, mode, commandes, attendu et constat, limites, preuves visuelles pertinentes et verdict. Dot note la prochaine action et les éventuels correctifs en attente. Un rapport bref et vérifiable suffit.
- Pour chacun, contrôler le diff, faire commit et push sur `origin/main`, y compris pour un résultat partiel, bloqué ou négatif, même si seul le rapport est disponible. Vérifier sur GitHub la présence du commit, les liens des livrables et le SHA distant. Transmettre les SHA et liens à la restitution. Si le push échoue, garder le SHA local et signaler l’obstacle. Aucun push forcé.
- Le mandat prend fin après la remise privée qualifiée de MC-014 ou sur instruction de David. **David seul transfère et installe sur ZI** et décide de l’acceptation personnelle. Aucune autre mission, distribution publique ou modification d’un autre projet.
