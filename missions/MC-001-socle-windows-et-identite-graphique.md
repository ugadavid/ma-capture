# MC-001 — Socle Windows natif et identité graphique de Ma Capture

**Lot A · Première application lançable · Windows 11 · CODEX_VM**  
Préparée le 15 novembre 2026, actualisée le 21 décembre 2026. **Prête à transmettre à Dot.** La publication du brief ne lance aucun développement. David donne le feu vert à Dot, qui confie cette seule mission à Codex et assure ensuite la recette indépendante.

| Repère | Décision |
| --- | --- |
| Dépôt et branche | `ugadavid/ma-capture` · `main` · vérifier `origin/main` |
| Version cible | **`alpha-0.1.1.0`** conformément au § 2 d’AGENTS.md · valeur numérique Windows dérivée **`0.1.1.0`** |
| Résultat attendu | Une application Windows locale à instance unique. David peut essayer le parcours normal et retrouver les six états de référence en démonstration. |
| Point d’arrêt | Recette sur la VM, rapport publié et retour à David. Aucune intervention sur Zenith Ice (ZI). MC-002 attend une décision distincte. |

## 1. Ce que David doit pouvoir essayer

**Parcours normal.** Ouvrir Ma Capture. Après le logo et la signature Trucabule, le petit bandeau apparaît en haut de l’écran, **Rectangle** sélectionné. Ouvrir la **Bibliothèque**, passer de **Mosaïque** à **Liste**, rejoindre **Édition** et consulter l’aide. Revenir à la bibliothèque puis au bandeau par **Nouvelle capture** et quitter. Tout fonctionne hors ligne, dans une seule instance.

**Parcours de démonstration.** Relancer la même application avec les données fictives. Retrouver les dix exemples du prototype, reconnaître les mêmes éléments dans les deux vues, ouvrir « Mon Bureau — Commandes », modifier un champ fictif, demander à changer d’espace puis choisir **Annuler**. Le contenu saisi et l’éditeur doivent toujours être là.

**Le graphisme et l’ergonomie comptent autant que le code.** Le premier résultat à juger est la fidélité de la maquette interactive dans les vraies fenêtres Windows. Aucune simplification graphique à l’initiative de l’équipe. La capture réelle commencera avec MC-002.

## 2. Avant de coder

1. **Dot** vérifie la machine, le dossier et le dépôt, sans intervenir sur ZI. Confier à Codex le lien de ce fichier et la révision à lire. Une seule personne écrit dans la copie de travail à la fois.
2. **Codex** vérifie le dépôt, la branche, `git status` et les éventuels travaux locaux. Faire `git fetch origin` puis, sur `main` et si possible sans conflit, `git merge --ff-only origin/main`. Relire ce brief dans la copie synchronisée. Préserver les changements de tiers. Signaler toute divergence au lieu de forcer la synchronisation.
3. Lire [AGENTS.md](../AGENTS.md) en entier et vérifier l’état de départ. Le [dépôt préparatoire](../README.md) contient la conception et les maquettes. Vérifier l’absence de programme ou de version plus récente avant de créer le projet. Ne pas modifier les références pour les faire coïncider avec la réalisation.
4. **Manipuler** le [prototype HTML](../docs/graphisme/ma-capture-prototype.html) localement, lire le [guide des écrans](../docs/graphisme/guide-des-ecrans-ma-capture.md) et ouvrir chacun des six PNG liés ci-dessous. Relever les gestes, états, dimensions utiles et changements de disposition avant de choisir la solution technique.

Les documents [001 · Vision, § 6](../docs/conception/001-vision-et-perimetre.md), [002 · Ergonomie, § 2](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) et [005 · Critères](../docs/conception/005-exigences-et-criteres-de-validation.md) fixent le comportement produit. Voir notamment EX-60, EX-61, EX-65 et EX-66 pour cette étape. Consulter [003 · Architecture](../docs/conception/003-architecture-et-modele-de-donnees.md), [004 · Intégrité](../docs/conception/004-integrite-sauvegardes-et-cas-limites.md), la [relecture transversale](../docs/conception/relecture-transversale-et-points-ouverts.md) et la [feuille de route](../docs/planification/feuille-de-route-v0.md) pour situer les limites des travaux futurs.

Les comportements métier relèvent des documents 001 à 005. Le HTML fixe le rendu et les interactions visuelles, les PNG montrent les états à comparer et le guide précise les éléments illustratifs. Le périmètre actuel est délimité ci-dessous. En cas de conflit substantiel, montrer précisément l’écart à Dot pour arbitrage de David et poursuivre le travail indépendant.

## 3. Une interface, deux conditions de lancement

Choisir une seule solution de bureau adaptée à Windows 11. Python avec PySide6 reste une piste. Justifier brièvement le choix par la fidélité du rendu, les fenêtres sans cadre, le bandeau flottant, la gestion du focus et la simplicité de maintenance. Limiter les dépendances, fixer leurs versions et vérifier les droits d’utilisation des ressources, icônes et polices. Fournir un point d’entrée PowerShell simple.

Intégrer d’abord la référence interactive dans l’application Windows avec ses exemples fictifs. Réutiliser les ressources et les composants visuels communs, notamment le **SVG du logo**, les icônes, styles, champs, boutons, onglets et dialogues. Préserver l’identité de chaque vue. Exclure le cadre du simulateur, ses onglets externes, sa version, le faux bureau bleu et l’écran de fermeture de démonstration. Construire de véritables contrôles interactifs dans les fenêtres de l’application. Exclure le serveur local, le chargement du simulateur dans un navigateur embarqué et les écrans constitués d’un PNG cliquable. Le JavaScript de démonstration ne devient pas le moteur Windows.

- **Démonstration de recette** — Prévoir une option explicite de lancement documentée, identifiable dans l’application. Utiliser les mêmes fenêtres et composants que le mode normal. Reproduire les exemples et les interactions de présentation du prototype sur un jeu fictif en mémoire. Les changements sont réversibles par simple relance. Aucun accès au bureau, aux fichiers personnels ou au presse-papiers pour alimenter ces exemples. Aucun effet métier externe, y compris derrière les commandes simulées. Les exemples restent séparés de tout futur catalogue.
- **Lancement normal** — Aucun exemple chargé. L’éditeur indique « Aucune capture en cours » et la bibliothèque est vide. Garder les zones, les libellés, les pictogrammes et la hiérarchie. Les commandes indisponibles sont reconnaissables et expliquées sans masquer les outils. Les modes de capture ne changent que la sélection. Aucun message de capture, d’enregistrement ou d’export réussi. L’aide et le diagnostic local fonctionnent réellement.

Conserver une instance unique, y compris lors d’un second lancement. Passer d’un mode à l’autre après fermeture. Aucune bascule silencieuse du contexte de travail.

## 4. Les six états à reproduire et à comparer

Les dimensions ci-dessous sont des repères tirés du prototype à sa largeur de référence, en pixels logiques. Respecter les proportions et les adaptations à la largeur et au facteur d’échelle Windows. Ne pas figer la fenêtre à une résolution unique.

| État de référence | Points de contrôle dans l’application |
| --- | --- |
| [G-01 · Démarrage](../docs/graphisme/01-splash.png) | Petite fenêtre anthracite centrée, accents bleus, logo, Ma Capture, Trucabule, étapes et progression. Disparition automatique dès que l’interface est prête. Lancer sans pause ni bouton. En fonctionnement normal, afficher uniquement l’initialisation réelle. Réserver les étapes fictives du PNG et l’arrêt sur image à la prévisualisation identifiée. Aucun faux contrôle SQLite ni pourcentage arbitraire au démarrage. |
| [G-02 · Bandeau](../docs/graphisme/02-bandeau.png) | Véritable petite fenêtre flottante, en haut au centre de la zone de travail. Environ 490 × 64 à la taille de référence. Fond clair, ombre, séparateurs, angles arrondis, logo. Plein écran, **Rectangle** initialement bleu, Fenêtre, Bibliothèque et croix seule. La croix ferme l’application. |
| [G-03 · Éditeur](../docs/graphisme/03-editeur.png) | En-tête commun Édition / Bibliothèque, titre, aide et fermeture. Outils libellés à gauche, grande image au centre, panneau documentaire redimensionnable à droite. À 1 200 px, le prototype réserve environ 153 et 340 px aux deux panneaux. Garder Sélection, Rectangle, Ellipse, Flèche, Ligne, Texte, couleurs, épaisseur, zoom et historique. Documentation / Infos, titre, date, catégorie, tags, description, commentaire. En bas, état, Supprimer, Exporter et **un seul Enregistrer**. |
| [G-03P · Dialogue](../docs/graphisme/03-editeur-popup.png) | Sur l’éditeur visible et assombri, reproduire la modale « Modifications non enregistrées », ses marges et la hiérarchie des boutons **Enregistrer / Ne pas enregistrer / Annuler**. Tester les trois issues sur l’exemple en mémoire. Annuler conserve le champ modifié et le contexte. Réutiliser le style pour les dialogues de l’application. |
| [G-04 · Mosaïque](../docs/graphisme/04-bibliotheque-mosaique.png) | En-tête, navigation latérale, compteurs, catégories plates, bascule de vue, recherche, tags, tri, cartes avec miniatures, titres, dates, pastilles et étoiles. À la largeur de référence, dix exemples sur deux rangées de cinq. « Nouvelle capture » rend le bandeau. |
| [G-05 · Liste](../docs/graphisme/05-bibliotheque-liste.png) | Même collection, en-tête, filtres et état de sélection. Seule la zone centrale change. Aperçu, titre, catégorie, tags, date, dimensions, taille, étoile et actions unitaires. Les deux vues ouvrent le même éditeur. Aucune sélection multiple ni action de masse. |

Dans la démonstration, conserver les gestes de navigation, les survols, le focus, les états actifs, l’ouverture d’un exemple, les interactions simulées et les retours du prototype. Vérifier au minimum que le filtre et l’étoile d’une fiche se retrouvent en changeant de vue. Une application fidèle doit permettre de retrouver les six états, y compris le dialogue par-dessus l’éditeur et les deux vues peuplées. Garder les gestes de démonstration séparés des opérations réelles à venir.

## 5. Aide, version et diagnostic dès cette alpha

### Aide locale

Rendre **F1** disponible dans l’application et utiliser les boutons **?** existants de l’éditeur et de la bibliothèque. Le bandeau garde ses cinq commandes. Présenter les quatre rubriques dans cet ordre, avec le style de Ma Capture, le focus visible et une navigation au clavier utilisable à une main. Favoriser les touches 1 à 4 quand l’aide a le focus. Échap ferme l’aide et restitue la vue, la saisie et le focus. Vérifier la lisibilité en fenêtre étroite.

1. **Présentation** — Montrer le trajet du bandeau à la bibliothèque et le retour, puis distinguer ce qu’on peut déjà faire, les exemples temporaires et les limites de cette étape.
2. **Raccourcis** — Indiquer les gestes réellement disponibles et leur contexte. Distinguer les commandes limitées à la démonstration. Ne pas annoncer de raccourci global actif.
3. **Version** — Afficher le nom, la version complète, le mode, la date de construction et la révision Git des sources exécutées. Dériver l’affichage, les métadonnées Windows applicables, le diagnostic et le rapport d’une seule définition de version. Le prototype ne donne pas sa version au logiciel. Les commits de documentation et de preuve ne font pas avancer la version. Distinguer la révision de construction du commit ultérieur des preuves. Documenter tout écart de métadonnées lié à un lancement interprété.
4. **Outils** — Présenter le rôle des technologies utilisées, les versions connues, les crédits et les licences. Y rendre le diagnostic accessible sans ajouter un cinquième onglet.

### Diagnostic local et signalement

- Dossier stable `%LOCALAPPDATA%\McSkys\Logs\MaCapture\`. En indiquer l’accès hors application. Depuis l’aide, permettre d’ouvrir le dossier, de consulter les événements et de copier les détails techniques expurgés. Séparer les essais par profil et mode.
- Journal JSONL UTF-8 hors ligne, rotation par jour et par taille, durée et volume plafonnés et configurables. Horodatage UTC, application, plateforme, version, mode, session et opération, composant, action, étape, durée, attendu, constat, résultat, gravité, dernière étape confirmée et cause ou code si connu. En cas d’indisponibilité, garder un tampon mémoire borné, signaler la limite et préserver le fonctionnement de l’atelier.
- Exclure pixels, images, titres des fenêtres ou fiches, saisies, frappes, chemins privés, identifiants sensibles, contenu du presse-papiers, secrets et messages bruts. Ne pas inclure de capture d’écran dans le diagnostic.
- **« Quelque chose n’a pas fonctionné »** doit rester accessible sans erreur détectée. Figer les **deux minutes précédant le clic**, laisser décrire l’attendu et le constat, présenter le contenu exact et la destination **My Tickets**. Permettre de retirer les traces, de copier volontairement le signalement préparé ou d’annuler. Dans MC-001, le parcours est local et le transfert manuel. Aucune connexion, aucun ticket envoyé et aucun accusé de réception simulé. Distinguer la copie du diagnostic de la future copie d’image.

### Un résultat vérifiable pour chaque action importante

Définir l’état de départ, la cible et l’effet attendu. Relire le résultat dans la vue ou la fenêtre concernée, y compris si aucun composant ne signale d’exception. Séparer le résultat de l’opération et la gravité de l’événement.

| Résultat | Scénario à reproduire | Ce qui doit être constaté |
| --- | --- | --- |
| `success` | Passer de Mosaïque à Liste après avoir filtré les exemples. | La liste est rendue. Les mêmes fiches attendues s’y trouvent, dans le bon ordre, sans doublon. Le seul changement de couleur de l’onglet ne suffit pas. |
| `cancelled` | Dans G-03P, annuler le changement d’espace après une saisie fictive. | L’éditeur, la modification et l’état non enregistré sont préservés. Trace informative, hors des compteurs de succès et d’échecs. Aucune alerte ni remontée automatique. Vérifier aussi l’annulation du signalement. |
| `error` | Dans un essai isolé, faire accepter une demande de changement de vue tout en empêchant le rendu attendu. | Détecter l’écart, préserver le dernier état fiable, expliquer l’échec et tracer la dernière étape vérifiée. Aucune réussite fictive. Garder l’injection de panne hors du parcours normal. |

Si l’effet est inconnu, indiquer ce qui reste à vérifier et la dernière étape certaine. Un délai dépassé ne prouve aucune annulation volontaire. Si l’utilisateur choisit **Annuler** et perd quand même sa saisie, l’opération est en `error`. Vérifier ensemble l’état final, le message éventuel, les traces et les effets secondaires. Contrôler les compteurs lorsqu’ils existent, sans créer de tableau de bord.

## 6. Limites de MC-001

- **MC-002 et MC-013** — Aucune prise de vue réelle, sélection du bureau ou fenêtre cible, gestion multi-écran avancée ou interception globale. Ne réserver ni `Ctrl + Alt + C` ni `Win + Maj + S`.
- **MC-003 et MC-011** — Ne créer ni `catalogue.db` ni `images.db`, ni schéma, ORM, provisoires PNG/JSON, moteur de récupération ou de réconciliation. Aucun calcul d’empreinte métier sur des captures. Les journaux techniques et les preuves de recette sont distincts du catalogue.
- **MC-004 à MC-010 et MC-012** — Reporter les moteurs de dessin et de zoom, l’historique, le classement, la recherche, les favoris persistants, la sauvegarde, la suppression, la protection des documents réels, l’export, la copie d’image et le ZIP. Aucun import, OCR, collage entrant, flou, masque, traitement en masse ou service distant. Les interactions de démonstration restent locales et fictives.
- **MC-014** — Aucun installateur, paquet de distribution, signature, publication de binaire ou transfert sur ZI. Le SVG validé reste le logo de MC-001. Pour la future livraison Windows seulement, faire valider par David l’icône et les illustrations de l’assistant français. Prévoir alors deux choix indépendants. **« Créer un raccourci sur le Bureau »** sera coché à la première installation puis reprendra le choix antérieur. **« Lancer Ma Capture »** sera coché par défaut en fin d’installation et de mise à jour. Tester alors chaque choix et l’absence de lancement en mode silencieux.

Jusqu’au signal explicite de David **« ATTENTION AUX DONNÉES »**, le code expérimental et les données de développement sont jetables. Zéro migration, zéro rétrocompatibilité artificielle. Lorsqu’un futur schéma changera, recréer les deux bases de test identifiées. Préserver les originaux, données personnelles, profils réels, modifications de tiers, maquettes, rapports, autres projets et historique Git.

## 7. Recette sur CODEX_VM

Codex exécute les contrôles ciblés sur l’application Windows. Une fois les sources et le rapport disponibles, Dot refait un parcours indépendant sur **la même révision de construction**, avec un profil fictif distinct. Donner les commandes de démarrage et le chemin de travail réellement vérifiés. Comparer les résultats à la référence et aux données témoins, indépendamment des messages de l’application.

| Réf. | Critère d’acceptation | Preuve |
| --- | --- | --- |
| MC1-01 | Lancement Windows 11 hors ligne, second lancement sans deuxième instance, fermeture propre. | Commandes, fenêtres et processus observés. |
| MC1-02 | G-01 disparaît automatiquement, sans attente ni contrôle de base simulé en mode normal. | Observation directe et, si nécessaire, image de la prévisualisation identifiée séparément. |
| MC1-03 | G-02 est compact, centré en haut, Rectangle actif. Bibliothèque puis Nouvelle capture ramène le même bandeau. | Capture Windows et contrôle du retour, de la position et de la fermeture. |
| MC1-04 | Navigation entre les deux espaces, l’aide et le bandeau. Les états vides sont utilisables et honnêtes. | Trajet effectué en mode normal, incluant la fermeture de l’aide et le retour au bon contrôle. |
| MC1-05 | G-03, G-04 et G-05 sont fidèles, à vide et avec leurs exemples. | Vues Windows comparées aux références. Vérifier aussi une fenêtre réduite et indiquer les échelles réellement essayées. |
| MC1-06 | Logo et composants partagés. G-03P est fidèle et les trois boutons agissent différemment en démonstration. | Refaire le même changement fictif avant chaque choix. Vérifier état en mémoire, abandon ou maintien dans l’éditeur. |
| MC1-07 | Mosaïque et Liste présentent les mêmes exemples. | 10 éléments, 3 favoris et 1 à classer au départ. Filtrer sur Interface, retirer l’étoile de « Mon Bureau — Commandes », passer en Liste. Les deux fiches Interface restent visibles. Seule « Ma Médiathèque » garde son étoile parmi elles. Relancer et retrouver le jeu initial. |
| MC1-08 | Absence de prise de vue réelle, de stockage métier, de raccourci global et de serveur. | Relecture du diff et des sorties réelles avant et après essai. |
| MC1-09 | Les quatre rubriques d’aide s’ouvrent. Version, mode et révision concordent. | F1, boutons « ? », gestes annoncés, métadonnées et trace du même lancement. |
| MC1-10 | Diagnostic consultable après relance. Les trois résultats sont distincts. | Essais du § 5 avec traces expurgées, aperçu figé, retrait des traces, annulation et absence d’envoi. |
| MC1-11 | Nettoyage, relance et publication vérifiés. | Bilan du § 8, chemin conservé, résultat après nettoyage et SHA distant. |

**Recette visuelle obligatoire.** Comparer côte à côte le prototype et chaque état de l’application, avec dimensions **utiles** équivalentes, même thème, taille du texte, données, panneaux, sélection et zoom. Comparer les fenêtres aux éléments correspondants des PNG en excluant l’habillage externe du simulateur. Vérifier géométrie, hiérarchie, typographie, couleurs, pictogrammes, ombres, lisibilité, focus et gestes. Conserver les preuves réelles, annoter les écarts et signaler toute comparaison impossible. Tester à 100 % et, si disponible, à 150 % sans modifier durablement le poste.

Un rendu visuellement dégradé est une non-conformité. Corriger les écarts dans le périmètre avant remise. Si une contrainte technique impose une modification visible, la soumettre à David via Dot. Si un état indispensable reste invérifiable, rendre un verdict **PARTIEL** avec la liste exacte des contrôles manquants. Distinguer compilation, tests automatisés, essais Windows et acceptation humaine. David garde la décision finale.

## 8. Remise, vérification et arrêt

1. **Codex** livre dans ce dépôt le code et les ressources utiles, les dépendances et prérequis, les tests ciblés et les instructions de lancement normal et de démonstration. Un point d’entrée local simple sur CODEX_VM suffit. Conserver de quoi rejouer la version essayée.
2. **Environnement de développement.** Isoler les essais. Arrêter uniquement les processus lancés par la mission, restaurer les réglages temporaires et retirer les résidus identifiés. Conserver preuves, sources, outils de reproduction, dépendances et journaux utiles. Épargner tout élément ambigu. Après nettoyage, relancer le point d’entrée conservé, ouvrir la bibliothèque, revenir au bandeau, fermer et vérifier l’état du dépôt et des sorties hors Git.
3. **Rapport Codex** dans `reports/MC-001-socle-windows-et-identite-graphique.md`. Indiquer verdict, version, révision de construction, choix technique, commandes exactes, fichiers modifiés, résultats par critère, zones simulées, défauts, limites et rubrique **Environnement de développement**. Joindre sous `reports/MC-001/` les captures Windows de recette contrôlées sur contenu fictif, dont les comparaisons des six états. Distinguer clairement les références, les vues réelles et les prévisualisations. Garder localement toute preuve sensible. Aucun binaire, profil, secret ou journal brut sur GitHub.
4. **Publication requise même en cas de résultat partiel, bloqué ou négatif.** Après contrôle du diff et de l’état distant, Codex effectue le commit des livrables de la mission, y compris le rapport seul si nécessaire, puis le push sur `origin/main`. Aucun passage en force ni réécriture d’historique. Vérifier sur GitHub le SHA distant et l’accès aux livrables. Transmettre à Dot le lien du rapport, le SHA vérifié et le point d’entrée local. Si le push échoue, préciser le blocage et le SHA local. Codex s’arrête.
5. **Dot** vérifie la version et la révision avant de refaire les essais. Rejouer au minimum les deux parcours du § 1, comparer les six références au rendu Windows, vérifier F1, le diagnostic et l’absence de données persistées après relance. Distinguer précisément les constats personnels des résultats repris du rapport, nettoyer ses propres essais et confirmer le point d’entrée conservé. Consigner le verdict indépendant dans `reports/MC-001_recette_Dot.md`, publier et vérifier ce rapport sur `main` après la remise de Codex. Rendre à David les deux liens, les SHA vérifiés, les limites et la commande pour essayer.

**Arrêt à MC-001.** Aucune autorisation implicite de lancer MC-002, une mission corrective ou une installation personnelle. En cas de difficulté structurante, Dot présente l’écart et les options à David.
