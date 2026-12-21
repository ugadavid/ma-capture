# MC-007 — Recette indépendante Dot

**GO pour MC-008**, alpha-0.1.7.0 sur CODEX_VM exclusivement. Construction e3ab731de8a619a02ff279d99218f9eeb3c17069 (F1 vérifiée à chaque lancement), rapport Codex a529fb45034e8eec47a0613654adf9e54882003f, blob 1e0c4eb4677b81ad0de2050278e79f3cde0e0c87. EXE SHA-256 6FB2AC8A6A2A17F6D1893185B0B81161A0C4432772F683C2CBBFA99F19661FC2 ; DLL 9431610A1B6FF48246946C91BE699AC4E0344656574A1A2F885CCAA903EB8343. Distant et empreintes vérifiés. Aucun changement de code.

## Parcours observés

Banc indépendant adapté sur profil distinct dot-mc007 ; deux prises réellement différentes, Miroir (540 × 330) et Atelier (460 × 380), pixels égaux à leurs mires et originaux vérifiés octet à octet ; tags « Commun, Recette » partagés. Empreinte de la fiche Miroir complète + miniature et image enregistrée avant création de la cible, puis comparée à chaque étape. Contrôle d’intégrité des deux bases et des clés étrangères.

| Départ | Décision ou panne | Effet observé et vérifié |
|---|---|---|
| Prise Miroir, Tags actif, Bibliothèque | Tab Enregistrer, Tab Ne pas enregistrer, Échap | Focus Tags, deux tags en JSON, PNG intact |
| Même prise | Enregistrer | Bibliothèque, une paire et deux liens, aucun provisoire |
| Atelier enregistré, commentaire « Texte provisoirex », Ctrl+N | Annuler | Éditeur, focus commentaire, JSON exact, aucun changement des bases |
| Bibliothèque, Enregistrer | UPDATE Captures ignoré silencieusement pour ID 2 | Erreur, focus commentaire, ancienne paire et liens intacts, JSON conservé |
| Même départ après retrait du trigger | Enregistrer | Bibliothèque, commentaire exact en SQLite, aucun provisoire |
| Atelier, rectangle dessiné, Ctrl+N | Échap | Rectangle dans le JSON, éditeur visible ; pas de perte |
| Bibliothèque | Ne pas enregistrer | Bibliothèque, annotation absente de la fiche enregistrée, commentaire intact |
| Fiche rouverte propre, Bibliothèque | Aucune décision | Sortie directe |
| Atelier après Ctrl+S | Clic à 10 px du bord gauche de Supprimer, Échap | Confirmation au bon nom, focus Annuler, toast hors du bouton ; deux paires et quatre liens intacts |
| Suppression confirmée | DELETE Images silencieusement ignoré pour ID 2 | Erreur, deux paires et quatre liens intacts |
| Nouvelle confirmation après retrait du trigger | Supprimer | Une paire Miroir et ses deux liens, tags conservés, fiche/image/miniature du témoin inchangées |
| Relance directe, Miroir ouvert ; saisie en Description, Ctrl+N | Annuler | Même texte visible, même zoom, aucun départ |
| Fermer | Ne pas enregistrer | Processus fermé, empreinte du témoin toujours égale, aucun provisoire |

Les deux dernières lignes ont été manipulées directement hors banc dans la fenêtre WPF, puis vérifiées en SQLite. Focus précis vérifié via le banc ; l’arbre d’accessibilité de l’outil direct signalait Titre, mais le rendu affichait le contour Annuler et le texte était bien conservé. Diagnostic success / cancelled / error contrôlé à chaque geste du banc.

## Graphisme

Comparaison effectivement regardée [G03P côte à côte](MC-007/G03P-comparaison.png) à 1198 × 726, 96 DPI, même contenu démonstration ; identiques position et dimensions de la boîte de 440 × 148, voile, ordre des choix et image visible. Différences mineures : contour bleu du focus volontaire, typographie native, texte de zoom 81 % versus 100 % illustratif (image ajustée identique). Contrôle complémentaire sur données réelles fictives [navigation](MC-007/Dot/navigation.png), [graphique](MC-007/Dot/graphique.png), [échec](MC-007/Dot/echec.png), [toast](MC-007/Dot/toast.png), [suppression](MC-007/Dot/suppression.png), [refus image](MC-007/Dot/refus-image.png), [témoin](MC-007/Dot/temoin.png). Aucun écart bloquant. 150 % physique non testé. Le singulier « 1 captures » reste à corriger en MC-008.

## Limites à reprendre impérativement en MC-011

Le test Codex de panne entre suppression d’image et suppression de fiche produit une fiche résiduelle sans image, avec erreur honnête et refus de réutiliser l'identifiant ; la récupération automatique appartient à MC-011. Je n’ai pas répété ce même incident : mon injection indépendante portait sur l’effacement d’image silencieusement ignoré et sur le refus silencieux de sauvegarde.
Lors du premier passage de mon banc, l’assertion du rectangle a lu le fichier trop tôt ; son arrêt forcé a laissé un fichier part valide de 405 octets, sans JSON final, non repris au démarrage suivant. Le témoin fictif a été déplacé vers tests/obj/dot-mc007/interruption-json.part, puis le parcours a réussi en attendant la fin de l’écriture. MC-011 devra contrôler aussi l'interruption pendant le remplacement atomique et le traitement des .part sans prendre un fichier incomplet pour un brouillon validé. Ce n'est pas un défaut constaté de la navigation normale, mais une preuve concrète à exploiter avant la remise finale.

## Environnement de développement

Banc adapté MireDot.ps1 -Navigation, observateur SQLite indépendant et deux phases sur le même profil sans changement du binaire. Triggers retirés, processus et fenêtres fictifs fermés, pointeur restauré, bases de test conservées, aucune intervention sur ZI. Deuxième phase exit 0 et relecture après relance et fermeture directe. Aucun installateur encore.

**GO MC-008.** Relance après fermeture et protection du témoin confirmées ; récupération INT-14 et fichier .part à qualifier avant la remise finale.
