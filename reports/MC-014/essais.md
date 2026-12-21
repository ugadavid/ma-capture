# Essais Windows sur Ma Capture installée

[Rapport](../MC-014.md) · [Matrice](matrice.md)

Exécutable du compte de recette dans `%LOCALAPPDATA%\Programs\MaCapture`. Profils `final14-mcNNN` neufs, distincts du témoin de mise à jour. Copie privée de [Mire.ps1](../../tests/Mire.ps1) et des scénarios dans `obj/MC014/mire`. Le lanceur de développement y est remplacé par le chemin installé, avec profil explicite, et les attentes de version, répertoires et oracles Python suivent ce profil. Les contrôles de contenu sont conservés. Images fictives comparées au bureau avant toute prise. Souris et clavier injectés, UI Automation pour les champs et les sélecteurs, SQLite et Pillow pour les relectures.

Chaque ouverture de travail contrôle PID unique, chemin, F1 version et révision. La seconde invocation volontaire pendant le test du mutex se ferme avant toute ouverture d’aide. La démonstration de la sonde de raccourci est demandée explicitement au banc seul. Aucune option dans les liens ou la commande de fin d’installation.

| Profil | Parcours | PID dans l’ordre des ouvertures | success | cancelled | error |
|---|---|---|---:|---:|---:|
| 002 | Capture | 13624, 1920, 5420 | 48 | 4 | 3 |
| 003 | Stockage | 14952, 4600, 5820, 3776, 7716 | 56 | 3 | 7 |
| 005 | Edition | 2416, 11760 | 95 | 4 | 1 |
| 007 | Navigation | 6988, 4236, 9956, 6392 | 96 | 10 | 5 |
| 010 | Export | 1852, 3624 | 50 | 2 | 2 |
| 011 | Reprise | 3448, 5700, 9376, 6980, 7724, 7052, 11780, 14156 | 59 | 1 | 2 |
| 012 | Zip | 10704, 14604 | 40 | 5 | 4 |
| 013 | Raccourci | 912, 1784, 5668, 10492 | 64 | 7 | 1 |

Les 13 exécutions initiales et relances des huit scénarios ont terminé avec le code 0. Le PID 1784 correspond à la sonde de démonstration et est exclu des compteurs du journal normal.

Chaque paire finale a été contrôlée en lecture seule. `integrity_check` retourne ok sur les deux bases, `foreign_key_check` ne retourne aucune ligne. Correspondance exacte des identifiants, SHA-256 recalculés, aucun trigger de test ni travail résiduel. Le journal normal porte la révision 7dfaab2 et la version 14.1. Les compteurs décrivent des événements, y compris les pannes provoquées. Gravité info pour les annulations et succès, error pour les échecs. Recherche négative de chemins Windows et des chaînes fictives de saisie dans les journaux.

## Capture

[Scénario de base](../../tests/Mire.ps1) sur 002. Rectangle 540 × 330 dans les deux sens, fenêtre B 460 × 380, écran 1920 × 1080 et nouvel essai 400 × 205. Tous les pixels du PNG et les quatre repères d’affichage contrôlés. Échap sans PNG, clic vide refusé, fenêtre disparue sans création et destination bloquée puis libérée. Abandon explicite après reprise, aucune fiche restante.

## Stockage

[Scénario](../../tests/Stockage.ps1) et [oracle](../../tests/stockage.py) sur 003. Lecture du schéma, clés, contraintes, date, miniature 320 × 196, octets et empreinte binaire. Les prises identiques sont indépendantes. Insertion de fiche refusée après insertion du BLOB 2, état 1/2 maintenu après arrêt, puis validation 2/2 avec verrou sur le PNG. Une modification ignorée et une autre altérée sont toutes deux détectées. Dernier arrêt avec nettoyage empêché, relance en 3/3 sans résidu.

## Reprise

[Scénario](../../tests/Reprise.ps1) et [oracle](../../tests/reprise.py) sur 011. Arrêts du seul PID après vérification du provisoire et nouvel examen avant relance. [Choix dans l’éditeur](reprise.png), Annuler garde titre et flèche, refus d’écriture puis validation sous verrou et nettoyage au redémarrage. Édition de la fiche existante sans PNG, abandon puis nouvelle reprise avec validation, même ID.

## Zip

[Scénario](../../tests/Zip.ps1) et [oracle](../../tests/controle_zip.py) sur 012. Écriture ignorée, annulations, sauvegarde refusée sans fichier, sauvegarde A réussie avec décompression Windows. État B préservé après [refus du remplacement](remplacement.png) et fichier invalide. Après restauration, A en liste puis mosaïque et après relance. Une paire, catégorie Mires, tags Un et Deux, flèche, favori et miniature SHA-256 `772b458c1fc6b36894125e31c2f456548e785bb81d64a864149e9f6a2a39d64e`.

## Raccourci

[Scénario](../../tests/Raccourci.ps1) sur 013. Conflit détenu par la fenêtre témoin, capture manuelle disponible, libération, sonde en démonstration et réservation en mode normal. Dix séries de deux rappels depuis B, 20 événements. Ni écriture ni prise spontanée. Sélecteur et [dialogue de départ](choix.png) protégés. Restauration depuis la bibliothèque réduite puis une seule prise volontaire exacte. Retour de F1 dans le commentaire et de la sélection dans la saisie de texte.

## Export

[Scénario](../../tests/Export.ps1) et [oracle](../../tests/export.py) sur 010. Texte seul puis [flèche hors écran](decale-editeur.png). Égalité pixel à pixel du PNG à taille réelle, du PNG défilé et du DIB obtenu sous verrou. JPEG complet avec écart moyen absolu RVB de 0,983 / 0,350 / 1,443 sur 255. Refus de remplacement et annulation sans modification du fichier, deux erreurs attendues sous verrou, annulation et rétablissement de la flèche. Après abandon et relance, une annotation enregistrée et copie conforme.

## Edition

[Scénario](../../tests/Edition.ps1) et [oracle](../../tests/edition.py) sur 005. Cinq objets sur [la mire à 100 %](origine.png). À partir de (235,232) dans la fenêtre, comparaison à l’original sur les zones (50,60) de 230 × 70 et (328,82) de 37 × 24. Les 16 100 et 888 pixels intérieurs correspondent, y compris le texte de la mire. Après réouverture, titre changé de Témoin MC-005 à Mire MC-005, flèche (270,165) → (165,225) devenue (260,180) → (167,235). Déplacement, poignées, suppression, historique, légende rééditée et focus F1, molette et adaptation. UPDATE ignoré détecté puis sauvegarde effective, miniature différente et original SHA-256 `73d87fedd64b00d293ab622eaf3655eccd9e5784a2eeaa465136bbd9f5f6f4d8`. [Rendu après relance](edition.png) identique dans la zone de comparaison, paire 1/1 inchangée.

## Navigation

[Scénario](../../tests/Navigation.ps1) et [oracle](../../tests/navigation.py) sur 007. [Refus de suppression](suppression.png) avec deux paires et quatre liens conservés. Échec d’insertion à la fermeture puis échec silencieux sur le second tag, maintien du provisoire et nouvel essai. Après Alt+F4 et Enregistrer, fermeture et relecture de Finx. Suppression confirmée depuis l’éditeur puis la liste, un témoin et deux liens restants. L’essai historique de collision nettoie lui-même sa fiche isolée après arrêt. Le contrôle distinct INT-14 provient du banc de reprise qui interrompt le processus entre les deux retraits et relance l’application.
