# MC-008 — Recette indépendante Dot

**GO pour MC-009.** CODEX_VM exclusivement, profil fictif distinct dot-mc008, alpha-0.1.8.0. Construction 5cc8862a8329950dbe78c0a78db2e31fef4a6cf6, F1 relue ; rapport Codex 3aa199cff4871c37d7f672e4a208444cb1f56487, blob fce35a22769bc68a8e0db3f6c62cb7c05efa43bf. Distant et empreintes vérifiés : EXE 52A2EE3DEB712F1EE36414A5F461C18A17BC69A51B71C2F83B32D0AA75FE5706, DLL 7A3A9371BE18AFB5FF39F8B1BA6069F16872D1252D6A54126B1120C42D1AE2F0. Aucun changement de code.

## Parcours vérifiés indépendamment

Trois vraies captures **par mode Fenêtre**, et non par rectangle : ID 1 verte (540 × 330) ; ID 2 violette (460 × 380) ; ID 3 deuxième prise violette portant un titre long. Les deux premières ont exactement le même titre « Même titre » mais des images et descriptions différentes. La troisième réutilise la même fenêtre que la seconde, elle reste une fiche indépendante. Chaque capture comparée pixel par pixel à la mire avant enregistrement.

| Geste | Effet observé sur Windows et relu dans SQLite |
|---|---|
| Catalogue vide, première prise, puis trois | Singulier « 1 capture » correct ; IDs dans l’ordre 3, 2, 1, trois BLOB et six liens de tags |
| Ouvrir la miniature verte de l’homonyme 1 | Description Fenêtre témoin 1, dimensions 540 × 330 ; ajout d’une ellipse puis enregistrement |
| Retour mosaïque puis liste | Miniature réellement annotée, originale intacte, même ordonnancement |
| Ouvrir l’homonyme violet 2 depuis la liste | Description Fenêtre témoin 2, dimensions 460 × 380 ; retour dans la liste |
| Rouvrir 1, dessiner un rectangle puis abandonner | Seule l’ellipse archivée reste ; miniature sauvegardée intacte |
| Mosaïque puis redimensionnement à 740 × 540, liste | Trois colonnes, titre long tronqué, liste défile horizontalement ; fiche active signalée |
| Liste revenue à 1198 × 730, menu de la ligne ID 2 | Confirmation n° 2, focus Annuler, Échap conserve les trois paires |
| Même action, DELETE Images ignoré pour ID 2 | Erreur constatée, trois originaux, toutes fiches et liens maintenus |
| Même action après retrait du déclencheur | Seul ID 2 supprimé, IDs 3 et 1 et quatre liens conservés |
| Relance directe, Bibliothèque puis Liste, double-clic physique sur miniature verte | Fiche 1 correcte, ellipse visible, même description et dimensions ; retour en liste puis fermeture propre |

Les assertions SQLite vérifient les BLOB exacts des trois prises, largeur/hauteur/taille, titres et descriptions, liens, IDs, intégrité des bases et clés étrangères. Après relance, les deux paires sont intactes. Les cinq changements de vue du diagnostic normal montrent **lectures PNG 0** et rélecture des fiches dans l’ordre, résultat success. Le scénario Codex à 64 fiches mesure le compteur au démarrage, défilement et ouverture ; je n’ai pas répété la charge ni l’injection spécifique de panne de rendu.

| Témoin | SHA-256 |
| --- | --- |
| Original vert 1 | 561988d7b5654b6b8a33c612d47ee4c326faf10d53ec8ac7b05893befa788de9 |
| Miniature initiale | 58ab457640723ae099c02f3ed1275ac9d10066acf6186c6464b958a9a1cb3af5 |
| Miniature après ellipse, inchangée après abandon et relance | 0701a10024aaab99e20057baf83513d3473d9e1797357b027cd52ea69575c129 |
| Original violet 3 (identique aux octets de la prise 2 supprimée, mais ID distinct) | 7e4fcb82cfccdf11ed6de37582441023b6060e8d154b9b8086aae95a7026d512 |

## Rendu

Comparaisons [G-04](MC-008/G04-comparaison.png) et [G-05](MC-008/G05-comparaison.png) relues visuellement côte à côte, mêmes dix exemples, dimensions utiles et thème. Structure, proportions, marges, badges, pied de page et colonnes conservés. Petits écarts de graisse, ombre et hauteur des cartes, survol de la référence G-05 non actif côté app. Les vraies images respectent leurs proportions ; la mosaïque des trois prises comporte une ellipse clairement visible après sauvegarde. Aucun écart graphique bloquant.

Preuves indépendantes fictives : [mosaïque](MC-008/Dot/mosaique.png), [après sauvegarde](MC-008/Dot/mosaique-sauvee.png), [liste](MC-008/Dot/liste.png), [mosaïque étroite](MC-008/Dot/etroit-mosaique.png), [liste étroite](MC-008/Dot/etroit-liste.png), [confirmation ciblée](MC-008/Dot/suppression.png), [erreur](MC-008/Dot/erreur.png), [homonyme restant](MC-008/Dot/reste.png), [miniature avant](MC-008/Dot/avant.png) et [après](MC-008/Dot/apres.png). Contrôles MC-009 identifiés mais non encore actifs. DPI réel 96 ; 150 % physique non vérifié.

## Environnement de développement

Banc adapté MireDot.ps1 -Bibliotheque, observateur SQLite indépendant et manipulation directe au redémarrage. Deux assertions du banc ont été ajustées sans toucher à l’app : le titre long conserve son espace final et le conteneur Border ID n’est pas exposé par UI Automation. Reprise à partir des trois captures vérifiées ; phase finale terminée exit 0. Trigger d’injection retiré ; aucun provisoire ni processus Ma Capture restant, mires closes, réglages VM intacts. Données de test conservées localement. Aucune intervention sur ZI. MC-011 garde les points résiduels explicités dans MC-007.

**GO MC-009.**
