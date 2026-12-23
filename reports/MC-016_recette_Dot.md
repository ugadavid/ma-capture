# MC-016 — Contre-recette indépendante Dot

23 décembre 2026 · CODEX_VM exclusivement · alpha-0.1.16.0 (Windows 0.1.16.0)

**Verdict : GO pour recette personnelle avec une réserve documentée.** Les cinq demandes MC-016 passent sur l'exemplaire installé. Le contrôle complémentaire a révélé un défaut de survol de carte, préexistant à la mission, qui peut temporairement saturer un cœur CPU. La bascule réelle des vues reste opérationnelle. Aucun nouveau développement ni changement du Setup après le contrôle ; correction ciblée à décider séparément. Zenith Ice n'a pas été utilisé.

## Provenance et installation

- Entrée : `3ecd04566f7e27a0dec245895da76f1d8db032fc`; construction : `111840d40042f61cf92839164b9f0c8733c41c63`. Rapports Codex : `5db624071dc4e18b22f598672d00911c2927327c`, complément `2819700fc1798c70036c6a93ab84fe231b21c914` (main distante vérifiée). Diff ciblé examiné.
- Dossier privé : `C:\Users\codex\Documents\Livraisons\MaCapture-alpha-0.1.16.0-ZI\`. Cinq fichiers ; les quatre entrées de SHA256SUMS recalculées et comparées, sans écart. Setup 65 768 676 octets, SHA-256 `2908A393E4B36A505D7140CF71AB891D5118174551B9D6CD5DBDBF660C4B66A7`.
- Exécution par Dot des vrais Setup 15.0 puis 16.0 en mode silencieux (codes 0, version numérique relue après chaque étape, aucune instance lancée). Les deux bases témoins du profil local conservent leurs empreintes exactes ; liens Bureau et Démarrer vers le vrai EXE installé. EXE `33F40DD3E7C9FDA19E188FFF1A4A59C342170F2C227DBF6B2275F4FD49040C3B`, DLL `260D00204BDF523B13B81F4BDEF0BD280769AC1477219B3C53394FB983EAF9FC`, identiques au manifeste.
- F1 Version : libellé et SHA construction confirmés dans chacun des cinq parcours. Les différents choix du vrai assistant interactif (Bureau et Lancer) et l'installation neuve ont été testés par Codex et documentés dans [son rapport](MC-016.md) ; je n'ai pas rejoué indépendamment chaque combinaison ni la désinstallation dans ce lot. La contre-recette a porté sur la vraie mise à jour, les raccourcis et l'application installée.

## Cinq demandes, vérifications indépendantes

Bancs du dépôt rejoués en série sous PowerShell 7 STA sur le vrai EXE (copies de scripts à l'identique sauf noms des profils et chemins des sorties, cinq profils Dot fictifs distincts).

| Parcours installé | Assertions OK | Code de sortie |
|---|---:|---:|
| Raccourci | 285 | 0 |
| Edition | 95 | 0 |
| Annotations | 75 | 0 |
| Navigation | 106 | 0 |
| Export | 106 | 0 |
| **Total** | **667** | **5/5 à zéro** |

1. Fenêtre agrandie : écran physique VM 1920 × 1080 à 96 DPI, zone de travail 1920 × 1032. Dans les trois vues, client (0,0,1920,1032). Bouton Nouvelle capture Mosaïque/Liste (1756,984,148,37) et Édition (1756,980,148,37), entièrement dans la zone utile ; véritables clics souris sur le pied et bandeau retrouvé en Mosaïque, Liste et Édition vide. [Bureau complet Mosaïque](MC-016-Dot/mosaique.png) et [éditeur](MC-016-Dot/editeur.png) : barre des tâches présente. La 15.0 documentée par Codex descendait à y=1087 alors que la zone utile s'arrête à 1032 : [preuve avant](MC-016/avant.png) contrôlée visuellement ; la reproduction initiale de 15.0 est celle de Codex, pas de Dot.
2. Agrandir/Restaurer : glissement, bouton, double-clic, clavier, position et dimensions restaurées ; réduction puis rappel Ctrl+Alt+C, Échap et retour à la saisie, zoom, historique et filtres sans écriture intempestive. À [680 × 540](MC-016-Dot/etroit.png), les quatre boutons et le statut restent lisibles et séparés, sans chevauchement ; titre et onglet Documentation en ellipse, palettes défilables. Comparatifs G03 / G04 / G05 régénérés à mêmes dimensions et examinés visuellement : identité, palette, composition et densité préservées, nouveaux boutons explicitement demandés ; zoom effectif 81 % au lieu du 100 % fictif de la maquette. Nuances d'état et de contenu ne sont pas une preuve d'identité pixel.
3. Nouvelle capture : nouvelle fiche sauvegardée puis bandeau rendu, annulation et abandon explicite observés. Échec injecté à l'insertion : 1 paire existante, 2 images, PNG et JSON provisoires gardés ; nouveau geste empêché, [message d'échec visible](MC-016-Dot/echec.png). Retrait de l'injection, réessai donnant exactement deux paires. Échec de modification et collision également rejoués ; journal distingue success, cancelled et error. Pas de doublon après relance.
4. Épaisseurs : ellipse 7 → 20 px, annulation, rétablissement, double échec, interruption/reprise, sauvegarde et réouverture ; 20 px relu dans SQLite. Contours transparents. [Flèche 20 px exportée](MC-016-Dot/fleche-20.png) : pointe nette ; PNG à 100 % = PNG défilé = DIB presse-papiers, JPEG vérifié, trait à 180 % positionné au repère source (519,44 ; 310). Banc ZIP distinct code 0, 51 assertions : récupération après interruption interbase, restauration, trait de 20 et original intacts. Relecture SQLite indépendante des cinq profils : une paire et un BLOB par profil, SHA BLOB corrects, integrity_check et foreign_key_check réussis, aucun provisoire résiduel.
5. Molette : mire 540 × 330 débordant dans les deux axes à 160 %, fenêtre réduite à 800 × 540 ; offsets % mesurés X50/Y50 → molette bas X50/Y68,75 → retour ; Alt bas X58,633/Y50 → retour ; Ctrl haut 180 % X50,207/Y49,379 → Ctrl bas 160 % X50/Y50. À la butée X100/Y100, défilements ne changent pas le zoom. Sur image entièrement visible, molette et Alt sans effet, Ctrl 100→120→100. Aucune modification du document. La [grande mire 1800 × 965](MC-016/parcours.png) a été effectivement testée par Codex et sa preuve inspectée par Dot ; mon essai indépendant a utilisé le débordement à fenêtre réduite et zoom élevé, pas une seconde mire de 1800 × 965.

Diagnostic : F1 et quatre rubriques relues, retour à la saisie, traces expurgées et identité confirmées, deux erreurs de verrou d'export/copie strictement provoquées. Aucun envoi vers My Tickets. Les résultats d'édition et de navigation sont distincts des vérifications de diagnostic.

## Réserve réelle : boucle de survol antérieure à MC-016

Le banc WPF supplémentaire isolé a atteint 66 contrôles, puis son journal est resté sur « longue 1198 × 730, DPI fenêtre 96 » pendant plus de deux minutes, CPU actif. Je n'ai pas compté cette exécution comme réussie ; seul le processus Recette.exe de ce banc a été arrêté (code -1). Codex a reproduit et instrumenté la séquence : le survol au bord inférieur d'une carte la remonte de 2 px ; entrée/sortie de souris se succèdent dans une boucle, et l'attente Dispatcher ApplicationIdle du banc ne se termine plus. Position exacte de mon pointeur non enregistrée. Ce code est présent avant MC-016 ; avec pointeur hors des cartes, contrôle du banc ciblé code 0. Sur installation réelle 16.0, les 64 fiches et leur ordre sont retrouvés par clic Liste puis Mosaïque en 60 et 74 ms, sans lecture des originaux. CPU au bord inférieur : environ un cœur mobilisé tant que le pointeur reste exactement sur ce bord ; déplacer le pointeur l'arrête. [Mesures et preuves](MC-016.md#complément-du-23-décembre--survol-de-la-mosaïque-à-64-fiches).

Donc anomalie de produit préexistante, pas uniquement du banc, ni perte de données établie. À corriger lors d'un petit lot séparé si David le décide : conserver l'animation et l'apparence tout en stabilisant la zone interactive de la carte. Ne pas supprimer l'effet graphique sous prétexte de facilité. Elle ne bloque pas les cinq demandes ni la recette personnelle ; je laisse la construction et le périmètre MC-016 intacts.

## Environnement et remise

Tous les essais sur CODEX_VM, .NET 10 / WPF / Inno / PowerShell 7 STA / Python SQLite. Les cinq profils et leurs journaux, plus le profil de relance et les sorties volumineuses Dot de ce seul lot ont été retirés après vérification de leur emplacement. Petits journaux privés du diagnostic conservés dans le répertoire de banc ignoré par Git. Après premier nettoyage : lancement isolé du vrai EXE 16.0, clic Bibliothèque, Agrandir, puis clic réel sur Nouvelle capture tout en bas, bandeau retrouvé et fermeture normale ; retrait de ce dernier profil, aucune instance Ma Capture active. Empreintes des deux bases témoins toujours identiques. Anciennes livraisons conservées. Aucune donnée personnelle, aucun journal brut ni binaire publié.

Un écran réel à 100 % ; géométries 125/150 %, origines négatives et portrait testées par Codex sur banc simulé. David conserve la validation sur les trois écrans physiques de Zenith Ice. Aucun lancement de MC-017.
