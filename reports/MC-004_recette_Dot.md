# MC-004 — Recette indépendante Dot

**21 décembre 2026 — GO MC-005.** Dessin et texte réellement libres sur une prise Windows, original préservé, brouillon d'annotations retrouvé à titre inchangé. Pas de réédition du texte ni d'historique réel avant MC-005.

Construction source be5d8cdc51ea65fb1145e84a0c7559a4f7bdee80, rapport [Codex](MC-004.md) 9cc43ec4823fdff139f4daf84a4b5b64e54ae284 (blob local/distant 078b747886e32670b8f97c9dadea561582b5dbbb). F1 alpha-0.1.4.0, EXE 00F096E5DB961266FCAE2C41D29DABE48F1ECF1ADCF538AFE22175E8C65AB216 et DLL FFE35D5F8F8F4BF1FDA43A26BF69111DDA39383B53B98EEB5CEA2E7CAF38C925 concordants avant/après, aucune recompilation.

## Recette indépendante

Banc adapté à mon profil dot-mc004 et ma mire fictive « Dot : café fumant ! ». Vraie fenêtre, geste de capture rectangle 540 × 330, lecture intégrale des pixels du PNG. [Avant](MC-004/Dot/avant.png) → [saisie du texte](MC-004/Dot/saisie.png) → [après](MC-004/Dot/apres.png). Les cinq objets réellement créés et relus : rectangle rouge inversé 4 px, ellipse turquoise 7 px, flèche or 7 px à 80 %, ligne or 2 px, texte « MBolo, où est passé le café ? » or 4 px. Aucun texte imposé ni modification du champ commentaire. Positions vérifiées dans les coordonnées originales à deux pixels près. Centre des formes : 26 886 pixels inchangés, traits, extrémités, texte et miniatures contrôlés par échantillons indépendants. Après défilement à 140 %, positions proches de (520,310) et (460,280) dans l'original. Les trois parcours banc (normal, démo et relance) terminés code 0.

Sur la fiche enregistrée : clic sans déplacement, même style, geste qui revient au point de départ, clic à vide, Échap en cours de tracé, texte annulé et texte d'espaces n'introduisent aucun provisoire ni faux état modifié. Puis ellipse passée au bleu 4 px, seul le JSON de travail change ; [miniature enregistrée](MC-004/Dot/miniature1.png) inchangée. Deux triggers fictifs (UPDATE ignoré/JSON altéré) produisent erreur et transaction annulée ; [échec visible](MC-004/Dot/echec.png), brouillon maintenu. Arrêt forcé du seul PID puis [reprise](MC-004/Dot/reprise.png) à titre inchangé ; Annuler conserve le brouillon. Enregistrer met à jour le JSON et la [miniature](MC-004/Dot/miniature2.png) sans changer le BLOB. Une fiche, une image, SHA binaire du BLOB 04a0aaad3fa85d3b21ab8ae13b59cfc74608619a5bb6ad973d7dbdbde3d84140, égal au PNG acquis. [Réouverture finale](MC-004/Dot/final.png) identique pixel par pixel dans la zone centrale à la reprise puis à la relance.

J'ai ensuite manipulé directement la fenêtre réelle : réouverture depuis la bibliothèque, texte « Ça chauffe, déjà ! » saisi au clavier et Entrée ; visible exactement à l'emplacement choisi, statut modifié. Second texte saisi puis Échap : il disparaît, le premier reste. Fermer puis Ne pas enregistrer : uniquement ces nouveaux essais sont abandonnés. Relecture SQLite de confirmation : cinq objets archivés, titre, miniature et original intacts. Travail vide, aucun processus restant.

## Graphisme et limites

Comparaisons G-03, G-03P et G-04, à 1198 × 726 / 730, 100 % : structure, boutons, palette, sélection, étiquettes, marges et couleurs conformes au socle validé. La saisie en place laisse visible la capture et le texte réapparaît sans cadre après validation. Les contrôles non livrés demeurent grisés, comme prévu. [Bibliothèque](MC-004/Dot/bibliotheque.png) : miniature conforme ; le libellé préexistant « 1 captures » sera corrigé au lot catalogue MC-008. Texte très long au bord susceptible d'être coupé (signalé par Codex), pas de nouvelle recette DPI 150 % physique, un écran 96 DPI, pas de réédition texte ni historique réel à ce stade. F1, retour à la saisie, annotation success/cancelled et erreurs de sauvegarde vérifiés. Les deux bases ont conservé strictement les mêmes SHA pendant la démo et la relance.

## Environnement de développement

Banc local tests/obj/dot-mc004/MireDot.ps1 -Annotations, puis -Annotations -Demo et -Annotations -Relance, copie de Annotations.ps1 et annotations.py adaptée au profil. Sources intactes. Une paire annotée fictive conservée pour preuve, aucun fichier de travail ni processus actif après la dernière fermeture. Journaux locaux et images fictives ; ni données personnelles ni logs bruts publiés, aucune intervention sur ZI.

**GO MC-005 (alpha-0.1.5.0).**
