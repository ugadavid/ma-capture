# MC-010 — Recette indépendante Dot

**GO pour MC-011**. CODEX_VM exclusivement, profil fictif distinct dot-mc010, alpha-0.1.10.0. Construction ab1329d7beb04d47e00ec188b05458bcf8d2c395 (F1 vérifiée), rapport Codex 97bae18682a1e5ace29625611f038c356a1f85a5, blob 3af484ecae8ec191d379fb9ab8afae2da924f071. Distant et empreintes vérifiés : EXE 169C3925556AA351F4FF950293F12039F95BDBC290D8988C338B01B58131D5C7 ; DLL EC64A317A98CE173218406C662CD0780A1AE1EDA0D04FA33FCD4BA9ABFBD50C2.

## Travail réel et sorties

Mire entièrement fictive « Dot : petit poisson », capture mode Fenêtre 540 × 330, comparée pixel par pixel à son témoin. Titre **Bord : flèche ?**, commentaire documentaire distinct « Document seulement, pas dans le dessin », texte dessiné « Petit poisson ! ».

| Parcours | Constat vérifié |
| --- | --- |
| Avant tout archivage, export avec texte encore en cours | Vrai dialogue Windows, nom « Bord flèche.png », titre intact ; texte finalisé, PNG originel et JSON protégés, tables vides. |
| Sauvegarde du texte, nouvelle ouverture et flèche près du bord inférieur droit | Export PNG à 100 %, flèche (455,248) → (525,308), sélection visible uniquement dans l’éditeur. |
| Zoom augmenté et fenêtre 800×540, défilement horizontal/vertical à 0 % opposé au bord | PNG et JPEG en définition originale, flèche hors viewport mais présente dans les sorties. PNG initial, défilé et DIB identiques pixel pour pixel. |
| Annuler le sélecteur | cancelled, message, aucune création. |
| Refus d’écraser un fichier témoin puis Échap | cancelled, ancien inchangé. |
| Destination verrouillée après apparition de la confirmation | error, message non confirmé, ancien inchangé ; réessai confirmé remplace par un PNG exact. |
| Copie depuis le menu Exporter | success, message ; relecture DIB sous verrou et propriétaire vérifié (fenêtre fictive uniquement), égalité au PNG. |
| Abandon explicite | JSON de travail supprimé, fiche entière, miniature et BLOB identiques à leur état enregistré (texte seul). PNG et JPEG restent lisibles. |

Les deux bases intègres et seule paire ID 1 ont été relues, aucun provisoire. Le SHA-256 du PNG original est 8370582ed4c48cea1d3237b6e8c4b31bfb6a836dc21c74fce1ebfe4dd83daed5 ; celui du PNG annoté 4eae80406af36a5dc3e2c83801189246bf8cb1a1e45b1e7bf489031bbeec45d8. Comparaison exacte sur 178 200 pixels. Delta du texte (92,178)–(236,200), de la flèche (453,246)–(527,310), aucun autre élément d’interface ni commentaire. JPEG décodé à 540 × 330, écart absolu moyen R/V/B 1,195/0,437/1,522 sur 255, luminance moyenne 0,046 sur 255. Les seuils de la mire sont respectés.

## Paint : manipulation directe indépendante, après autorisation

Relance de Ma Capture, réouverture de la fiche (texte seul, constat visuel), redessin manuel d’une flèche près du même bord avec le pointeur, puis clic sur Copier l’image annotée. Message de succès. **Ctrl+V dans une vraie fenêtre Paint neuve** : l’objet collé mesure 540 × 330 à 100 %, texte et flèche visibles, aucun panneau ni poignée de Ma Capture. Rogner à la sélection dans Paint élimine seulement le canevas blanc qui préexistait, puis enregistrer [paint.png](MC-010/Dot/paint.png). Taille de l’objet et du canevas 540 × 330. Le PNG sauvé par Paint diffère légèrement du précédent export (flèche redessinée manuellement et petites variations de l’encodage externe) ; écart moyen RGB 0,061/0,021/0,030 sur 255 par rapport au PNG précédent. Les différences significatives par rapport au texte seul restent dans le rectangle (453,245)–(527,310). Ne pas assimiler cette comparaison de deux gestes distincts à une preuve d’égalité stricte du collage ; celle-ci est établie pour le DIB relu et le PNG du banc. Le collage externe est réellement observé.

J’ai également ouvert les deux véritables fichiers bord.png et bord.jpg dans Paint, chacun affiché à 540 × 330 et montrant la flèche et le texte. Paint fermé sans modifier ces exports. Ma Capture fermée sans enregistrer la nouvelle flèche ; relecture SQLite et fichiers finale réussie. Aucun contenu tiers collecté ou transmis.

## Rendu, preuves et limites

[G03 comparée visuellement](MC-010/G03-comparaison.png), mêmes dimensions utiles 1198 × 726, thème clair et illustration. Commandes copie/export, chevron et panneau préservés, zoom ajusté 81 % versus 100 % illustratif, quelques différences de métriques typographiques déjà documentées ; aucun écart graphique bloquant. Contrôle du format réduit dans le vrai parcours. 150 % système physique non testé. Les pannes de presse-papiers occupé et de substitution silencieuse sont établies par Codex ; notre échec indépendant porte sur le fichier verrouillé.

Preuves fictives indépendantes : [original](MC-010/Dot/original.png), [texte seul](MC-010/Dot/texte.png), [PNG complet](MC-010/Dot/bord.png), [JPEG complet](MC-010/Dot/bord.jpg), [éditeur défilé](MC-010/Dot/decale-editeur.png), [sélection](MC-010/Dot/selection.png), [nom PNG](MC-010/Dot/nom-png.png), [nom JPEG](MC-010/Dot/nom-jpg.png), [collage Paint](MC-010/Dot/paint.png), [après abandon](MC-010/Dot/abandon.png).

## Environnement de développement

Banc distinct MireDot.ps1 -Export, test Python/Pillow/SQLite et manipulation directe. Correction du seul banc lors du premier passage : son nom de preuve coïncidait avec le nom d’export, provoquant une confirmation de remplacement non attendue. Après arrêt, le brouillon de flèche a effectivement été repris intact, le nom de preuve séparé et le second parcours terminé exit 0. Aucun changement de code. Autorisation Paint initialement expirée, accord de David puis accès effectif confirmé. Fenêtres test, Ma Capture et Paint fermés, fichiers fictifs conservés, aucun provisoire ou verrou résiduel. Aucune intervention sur ZI.

**GO MC-011.** Reprise et contrôle au démarrage : compléter avec les témoins MC-007 et MC-003, ainsi que l’interruption réelle de cette recette.
