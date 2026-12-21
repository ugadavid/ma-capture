# MC-001 — Recette indépendante Dot

**21 décembre 2026 · CODEX_VM · alpha-0.1.1.0 · GO pour la recette utilisateur.** Les six états sont reconnaissables et très proches de la référence à 100 % ; aucune simplification graphique constatée. Les limites ci-dessous ne valent pas validation par David ni GO pour MC-002.

- Révision exécutée : `572b9053bf67eeae0e25ab874754722e3051e45d` (F1, version 0.1.1.0 de l’exécutable et journal concordants).
- Publication Codex : [rapport et preuves](https://github.com/ugadavid/ma-capture/blob/6385534f65b6f7c8ca23b1a4c4af6764a334474a/reports/MC-001-socle-windows-et-identite-graphique.md), SHA distant relu `6385534f65b6f7c8ca23b1a4c4af6764a334474a`.
- Exécutable conservé, SHA-256 `C23827B97344AEBF5E128991F1788BC26310D2135A6482F20D0E9C0C33DD2500` ; DLL `E0BBE4B34976618E56375E5EE36E9DDBBBF9BB11B70EE9B9954CEAA7969C68FC`. Le banc précompilé utilise la même DLL (comparaison SHA-256), sans reconstruction ni modification du code.

## Rendu : constats personnels

Avant délégation, j’ai ouvert et manipulé le prototype HTML dans Edge sur CODEX_VM : bandeau, bibliothèque mosaïque et liste, ouverture de Mon Bureau, changement du titre, modale et annulation, splash. Ensuite, sur le véritable exécutable WPF, j’ai observé les six états au cours de vrais gestes souris/clavier. J’ai également rejoué le banc Windows livré dans un répertoire isolé et **inspecté les six paires générées côte à côte** (gauche = recadrage des PNG de référence ; droite = contenu WPF rendu à la même dimension utile, 96 dpi). Le banc n’émule ni navigateur ni captures de bureau.

| État | Dimension utile | Mon observation |
| --- | --- | --- |
| [G-01](MC-001/G01-comparaison.png) | 485 × 410 | Aperçu anthracite, logo, signature, étapes, progression et proportions conformes ; mention explicite de prévisualisation ajoutée. En usage courant, la transition très rapide mène au bandeau sans action ; je n’ai pas isolé visuellement l’instant du splash normal. |
| [G-02](MC-001/G02-comparaison.png) | 490 × 64 | Bandeau natif compact, centré, Rectangle actif au lancement, cinq commandes, pictogrammes et fermeture. Quelques pixels de différence sur la marque et le focus ; transparence/ombre réelles. |
| [G-03](MC-001/G03-comparaison.png) | 1198 × 726 | Les trois panneaux, l’illustration à 100 %, outils, tags, champs et pied de page sont présents ; épaisseur quelques pixels plus haut ; chevrons et lissage des glyphes diffèrent légèrement du navigateur. Les champs natifs n’ont pas la petite poignée HTML. Séparateur documentaire manipulé réellement (élargissement d’environ 80 px puis retour). Zoom 100 → 120 → 100 constaté. |
| [G-03P](MC-001/G03P-comparaison.png) | 1198 × 726 | Voile, modale 440 × 148 et trois choix à la même place ; focus bleu sur Annuler, utile au clavier. |
| [G-04](MC-001/G04-comparaison.png) | 1198 × 730 | Les dix cartes sont sur deux rangées de cinq, mêmes titres, dates, catégories, tags, miniatures et étoiles. Petits écarts de lissage et d’ombres, aucun élément manquant. |
| [G-05](MC-001/G05-comparaison.png) | 1198 × 861 | Les dix lignes et toutes les colonnes affichées simultanément, alignement proche ; survol et lissage variables selon le pointeur et WPF. |

J’ai réellement réduit la fenêtre d’édition à environ 1023 × 598 : l’image reste visible, palette défilante et champs accessibles. Le banc a également montré 800 × 540 et aide étroite. 150 % non essayé ; réglages Windows inchangés. Pas d’affirmation de correspondance pixel pour pixel (moteurs de rendu distincts).

## Parcours et résultats vérifiés personnellement

- **Normal** : lanceur local `-Profil dot-mc001`. Rectangle actif ; clic Plein écran ne fait que sélectionner la commande, avec explication. Bibliothèque vide, Mosaïque puis Liste zéro, Édition « Aucune capture en cours » et commandes métier désactivées. F1, 2/3/4, Échap, retour Bibliothèque puis Nouvelle capture au même bandeau. Second lancement en démo terminé, PID normal seul et contexte normal préservé. Fermeture par croix.
- **Démo** : `-Demo -Apercu -Profil dot-mc001`, aperçu identifié puis Entrée : vrai bandeau. Collection 10/3/1. Filtre Interface : 2 cartes, retrait de l’étoile de Mon Bureau, passage Liste : 2 lignes, Mon Bureau sans étoile, Ma Médiathèque étoilée. Ouverture de Mon Bureau depuis Liste et modification du titre. Annuler conserve valeur, état non enregistré et focus ; Ne pas enregistrer rend le titre original ; Enregistrer rend le nouveau titre dans la liste puis dans l’éditeur rouvert. Info date/dimensions/source simulée, zoom et séparation redimensionnable contrôlés. Fermeture du processus, relance simple `-Demo` : 10/3/1, Mon Bureau original et étoilé. Après retour en mode normal : zéro capture. Aucun catalogue.db ni images.db dans les sorties du projet.
- **Aide/diagnostic** : quatre rubriques réellement ouvertes, Présentation, Raccourcis, Version, Outils. Signalement : destination My Tickets et transfert manuel explicites, deux minutes précédant le clic, retrait des traces visible, Annuler → Outils, Échap → éditeur. Aucun envoi ni modification métier. Lecture de mes journaux distincts : `success/info` sur Liste 2 fiches, `cancelled/info` pour navigation et signalement, aucune occurrence de mes deux titres fictifs. Logs accessibles hors app.
- **Panne contrôlée** : j’ai exécuté séparément le binaire du banc `Recette.exe` sur la DLL exacte, avec ses références dans un répertoire isolé (sans modifier les sources). Code de sortie 0, tous contrôles OK, y compris 96 dpi, erreur de rendu silencieuse effectivement signalée, mosaïque et deux fiches préservées, nouvelle tentative donnant la liste et retirant le message. Journal relu : `error/error`, « vue cible absente, vue précédente vérifiée », suivi d’un `success/info` à 2 fiches. Rotation et plafond, tampon de secours, instantané des traces et annulation sont également réussis au banc. Les preuves correspondantes sont [panne](MC-001/panne.png) et [filtre](MC-001/filtre.png) dans le rapport Codex ; mes propres comparaisons, preuves et traces de recette restent locales.

## Réserves et environnement

La démonstration demeure en mémoire, sans captures réelles, sauvegarde métier, raccourci global, export ni base SQLite. Pas d’installateur. Relecture du point d’entrée et des limites, pas de test avec réseau de la VM déconnecté (aucune dépendance réseau revendiquée par les sources ; poste laissé en état), pas de test à 150 %, pas de mesure indépendante de la durée du splash normal ; Codex a observé les deux fenêtres successives et indique 285/405 ms sur son essai. Aucun collage externe du diagnostic ni contrôle exhaustif de chaque geste simulé. Ces points sont explicitement distingués de mes observations, et David conserve la validation graphique.

Nettoyage : copies des six références et six images redondantes de mon banc retirées (1 806 266 octets) après vérification de leur emplacement ; onze preuves et journaux fictifs conservés dans le dossier ignoré `tests/obj/dot-mc001/tests/obj/recette`, journaux de mon parcours dans le profil `dot-mc001` du dossier de logs. Aucun fichier brut ni binaire publié. Aucune intervention sur ZI. Le point d’entrée conservé a été relancé après nettoyage : bibliothèque vide, Nouvelle capture au bandeau, croix, aucun processus MaCapture/Recette résiduel. Les maquettes originales sont intactes.

## Pour David sur CODEX_VM

Dans PowerShell, sans relancer la compilation :

```powershell
Set-Location C:\Users\codex\Documents\Projets\ma-capture
.\MaCapture.ps1 -Demo
```

Fermer puis lancer `.\MaCapture.ps1` pour le mode normal vide. Le mode aperçu est `.\MaCapture.ps1 -Demo -Apercu`. La recette utilisateur porte sur la fidélité visuelle et le plaisir d’utilisation, pas sur la prise de vue.

**Terminé pour Dot : arrêt à MC-001.**
