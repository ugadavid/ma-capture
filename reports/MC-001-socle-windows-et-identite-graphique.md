# MC-001 — Socle Windows et identité graphique

**Verdict Codex · contrôles ciblés réussis à 100 % d’échelle Windows.** Les six états ont été comparés sur CODEX_VM. Les différences de rendu et les limites des essais sont détaillées ci-dessous. La recette indépendante de Dot et l’acceptation graphique de David restent à faire.

| Construction essayée le 21 décembre 2026 | Valeur relue |
| --- | --- |
| Produit et version Windows | Ma Capture · `alpha-0.1.1.0` · `0.1.1.0` |
| [Sources exécutées](https://github.com/ugadavid/ma-capture/commit/572b9053bf67eeae0e25ab874754722e3051e45d) | `572b9053bf67eeae0e25ab874754722e3051e45d` |
| Construction conservée | 2026-12-21 10:54:23 UTC · Release · Windows 11 Professionnel |
| Départ | `main` propre et synchronisée à `da40dea` · Boîte à `6e2ad71` |
| Publication | Le commit qui ajoute ce rapport et les PNG suit la construction. Il ne modifie ni les sources ni le numéro de version. |

## Rejouer sur CODEX_VM

Dans PowerShell, depuis le dossier ci-dessous, lancer une commande à la fois. Quitter avec la croix entre deux modes. Pour reprendre exactement le binaire vérifié, garder le lanceur sans `-Compiler`. Codex a utilisé `-Profil codex`. Dot peut utiliser son propre profil.

```powershell
Set-Location C:\Users\codex\Documents\Projets\ma-capture
.\MaCapture.ps1 -Profil dot
.\MaCapture.ps1 -Demo -Profil dot
.\MaCapture.ps1 -Demo -Apercu -Profil dot
```

**F1 → 3** affiche la version, le mode, la date et la révision. La commande d’aperçu fige le splash illustratif jusqu’au clic ou à une touche. En mode normal, Rectangle est sélectionné et les trois modes ne font que changer la sélection. Bibliothèque ouvre la collection vide. En démonstration, Rectangle ouvre une illustration neuve. Pour retrouver les dix témoins, ouvrir Bibliothèque depuis le bandeau.

### Construction et banc

- C# et WPF sur le SDK .NET 10.0.404 fixé par `global.json`, Windows Desktop 10.0.15 installé. WPF fournit fenêtres flottantes sans cadre, contrôles clavier, mise en page en pixels logiques et dessin vectoriel. Aucune dépendance NuGet externe, aucun serveur ni navigateur embarqué. Les géométries proviennent des SVG du dépôt. Les illustrations fictives sont redessinées en WPF. Aucune ressource externe ajoutée. Segoe UI et Tahoma sont utilisées sur le système Windows licencié, sans redistribution. Les crédits et licences sont accessibles dans Outils.
- [Projet](../src/MaCapture.csproj) pour les métadonnées uniques, [lanceur](../MaCapture.ps1), [instructions](../README.md), `.gitignore`. Dans [src](../src), Program et Workshop gèrent fenêtres et navigation, Theme, Ui et Icons les composants partagés, Library et Editor les deux espaces, Samples et DemoGestures les exemples, Help et Journal l’assistance locale. Références de conception et maquettes intactes.
- `dotnet build src -c Release` a compilé sans erreur ni avertissement. `dotnet run --project tests -c Release -p:UseSharedCompilation=false` a reconstruit puis exécuté le [banc Windows](../tests/Recette.cs) sur la révision ci-dessus, code de sortie 0. Le banc sollicite les événements des contrôles WPF dans leurs fenêtres ouvertes. Le lancement par PowerShell et les gestes Windows ont fait l’objet d’essais séparés.
- Le stockage des fiches, étoiles, catégories, dessins, retours arrière et zoom est limité à la démonstration en mémoire. Les commandes d’export et de copie d’image indiquent la simulation. Aucune base, migration, prise de vue, interception globale, opération de masse, distribution ou intervention sur ZI.

## Comparaisons des six états

Prototype manipulé dans Edge, notamment filtre Interface, bascule de vue, ouverture et annulation après saisie. Les comparaisons utilisent à gauche la région utile du PNG du prototype et à droite le rendu WPF de la fenêtre ouverte, à la même taille, sans redimensionnement. Le banc utilise `RenderTargetBitmap` sur la zone applicative seule pour exclure le bureau et tout contenu privé. Les ombres extérieures et le cadre du système ne sont donc pas mesurés. Les PNG de droite sont des preuves de test, jamais chargées par Ma Capture.

| État et comparaison | Zone utile | Constat et différences |
| --- | --- | --- |
| [G-01 côte à côte](MC-001/G01-comparaison.png) · [aperçu WPF](MC-001/G01.png) | 485 × 410 | Anthracite, logo, signature, quatre lignes et 52 % sur l’aperçu uniquement. Mention d’aperçu ajoutée, titre un peu plus large. Le vrai démarrage n’affiche que la préparation de l’interface. |
| [G-02 côte à côte](MC-001/G02-comparaison.png) · [normal](MC-001/G02.png) | 490 × 64 | Rectangle bleu, cinq commandes, trois séparateurs. Alignement des pictogrammes et espacements à quelques pixels près. En démo, la mention apparaît sous la marque. |
| [G-03 côte à côte](MC-001/G03-comparaison.png) · [éditeur](MC-001/G03.png) | 1 198 × 726 | En-tête 74, panneaux 153 et 340, illustration à 100 %, même titre témoin saisi pour comparer. Épaisseur environ 5 px plus haut. Chevrons plus fins. Les zones de texte défilent sans poignée HTML. |
| [G-03P côte à côte](MC-001/G03P-comparaison.png) · [dialogue](MC-001/G03P.png) | 1 198 × 726 | Modale 440 × 148 centrée, voile et ordre des boutons conservés. Focus bleu sur Annuler, pas de soulignement orthographique du navigateur. |
| [G-04 côte à côte](MC-001/G04-comparaison.png) · [mosaïque](MC-001/G04.png) | 1 198 × 730 | Deux rangées de cinq, dix titres, trois favoris, dates et pastilles. Le survol peut relever une carte de 2 px. Petites différences d’ombre et de lissage vectoriel des miniatures. |
| [G-05 côte à côte](MC-001/G05-comparaison.png) · [liste](MC-001/G05.png) | 1 198 × 861 | Dix lignes de 58 px sans défilement à cette dimension. Les lignes survolées diffèrent selon la position du pointeur. Le texte des colonnes et des tags varie légèrement avec le moteur typographique. |

**Échelle réellement testée** · 96 dpi, soit 100 %. Pas de second environnement à 150 % disponible dans la session. Aucun changement de réglage Windows. [Éditeur à 800 × 540](MC-001/etroit.png) avec panneaux défilants, [aide à 400 px de largeur extérieure](MC-001/aide-etroite.png) avec deux rangées de rubriques. Largeur minimale de l’atelier 680 px. Les dispositions mobiles du HTML sous ce seuil ne sont pas proposées. Le rendu des glyphes, du focus et des ombres diffère entre WPF et Edge.

## Résultats de recette

| Critère | Vérification |
| --- | --- |
| MC1-01 | Lanceur local, PID 8264 lors du contrôle final. Un second lancement en démo s’est terminé en moins de 3 s. L’instance normale est restée seule et réactive. Arrêt confirmé après clic sur la croix. Aucune dépendance réseau à l’exécution. Réseau du poste laissé actif. |
| MC1-02 | Deux fenêtres successives observées sans intervention, premier handle à 285 ms puis bandeau à 405 ms sur cet essai. Déclenchement par le premier rendu, sans temporisation. L’aperçu identifié a été ouvert séparément et quitté par Entrée. |
| MC1-03 | Centrage vérifié par rapport à la zone de travail, bord utile à 10 px du haut. Même bandeau Windows 8652366 retrouvé après Nouvelle capture. |
| MC1-04 | Parcours normal au lanceur après nettoyage, Mosaïque puis Liste à zéro, [Édition vide](MC-001/vide.png), F1, Version, Échap, Bibliothèque et retour. Commandes indisponibles grisées avec explication. |
| MC1-05 | Comparaisons ci-dessus. La première ouverture en développement a révélé un double rattachement du titre au redimensionnement. Corrigé et rejoué. Barre de défilement inutile de G-05 corrigée et couverte par un test. |
| MC1-06 | Même titre fictif essayé avant chaque choix. Annuler conserve le brouillon et le statut, Ne pas enregistrer rend le titre initial à la réouverture, Enregistrer rend le titre modifié dans la session. Annuler également essayé par clic dans l’exécutable. |
| MC1-07 | 10 fiches, 3 favoris, 1 à classer. [Interface en Liste](MC-001/filtre.png) après retrait de l’étoile de Mon Bureau. Deux fiches dans le bon ordre et seule Ma Médiathèque étoilée. Réinitialisation 10/3/1 constatée au lanceur. Recherche Glencoe, date de Mon Bureau dans Infos et zoom 100 → 120 → 100 vérifiés au banc. |
| MC1-08 | Relecture des appels et des sorties. Aucune base trouvée ni écriture de document métier. Le diagnostic local est le seul producteur de fichiers de l’application. Les preuves relèvent du projet de test séparé. |
| MC1-09 | F1, les deux boutons d’aide, 1 à 4, pavé numérique au banc et Échap. Retour au titre modifié et au champ de recherche. Version et révision relues dans les deux modes, propriétés du .exe et diagnostics concordants. |
| MC1-10 | Consultation après relance, ouverture du dossier dans l’Explorateur et copie volontaire du diagnostic acceptée par Windows. Aucun collage externe vérifié. Signalement local essayé jusqu’au retrait des traces et à l’annulation. Aucun envoi. Voir les trois résultats ci-dessous. |
| MC1-11 | Nettoyage, relance et arrêt vérifiés. Le SHA de publication est communiqué séparément après contrôle de la branche distante. |

Les gestes de tracé, chaque menu secondaire et le redimensionnement manuel du séparateur n’ont pas fait l’objet d’une recette exhaustive. Le passage réel de minuit et l’expiration sur plusieurs jours n’ont pas été attendus. La simulation de panne porte sur l’absence de rendu demandé, pas sur un plantage du processus.

## Diagnostic et incident reproduit

Accès hors application par `%LOCALAPPDATA%\McSkys\Logs\MaCapture\profil-codex\`, sous-dossier `normal` ou `demo`. F1 → Outils expose le dossier, la lecture et la copie. Le JSONL UTC est plafonné par jour, taille et ancienneté, avec les paramètres indiqués dans le [README](../README.md). Le banc a vérifié la rotation avec des segments de 1 Kio et un plafond de 3 Kio, puis 260 événements sur une destination impossible, 256 conservés en mémoire. Le témoin de saisie est absent des traces.

| Demande | Constat relu et dernière étape | Résultat et gravité |
| --- | --- | --- |
| Liste filtrée | Structure de liste visible, 2 fiches distinctes, ordre, titres et états d’étoile vérifiés | `success` · `info` |
| Annuler la navigation | Dialogue fermé, éditeur actif, titre modifié et état non enregistré conservés | `cancelled` · `info` |
| Annuler le signalement | Aperçu fermé, Outils retrouvé sans transfert | `cancelled` · `info` |
| Liste avec rendu bloqué une fois au banc | Vue initiale vérifiée et demande acceptée. Liste absente malgré l’absence d’exception. [Mosaïque filtrée préservée avec message](MC-001/panne.png). Réessai réussi et message retiré. | `error` · `error` |

Une seule erreur dans la session automatisée finale, celle injectée. Aucun compteur de réussite artificiel. Le signalement fige les deux minutes précédant le clic, accepte attendu et constat, montre la destination My Tickets et le texte exact. Retirer puis réinclure les traces restitue le même instantané. Le transfert reste entièrement manuel.

## Environnement de développement

Sources, outils de reproduction, sortie Release locale `src\bin\Release\net10.0-windows\MaCapture.exe`, traces utiles et preuves fictives conservés. Doublons PNG du banc retirés après contrôle d’identité, segments du test de rotation retirés. Une instance intermédiaire dont l’aide était inaccessible à l’outil de contrôle a été arrêtée par son PID après vérification du chemin. L’aide finale a été rejouée avec succès. Explorateur de test fermé, aucun serveur ni réglage temporaire. Relance contrôlée par le lanceur conservé. Aucun binaire, profil ou journal brut dans la publication.

**Arrêt à MC-001.**
