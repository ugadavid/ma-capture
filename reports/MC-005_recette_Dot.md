# MC-005 — Recette indépendante Dot

**21 décembre 2026 — GO MC-006.** Réédition et historique contrôlés en vraie fenêtre, coordonnées et intégrité vérifiées. Profil dot-mc005 et copie séparée dot-mc005-mbolo de ma fiche MC-004. CODEX_VM exclusivement.

Construction f011677d6d36b0b64ae84f33639632721b48b9c7, [rapport Codex](MC-005.md) sur a7d887d495f77b257e5e811dd92653011ee3b721, blob rapport 7216a82379cc394238ee13869cbf97e99ef798f5 conforme distant/local. F1 alpha-0.1.5.0. EXE 20E49724B69665DA59389733885DF0AB6CDEBEE7321B414335EA14A94A750EBD ; DLL 325E7FD09F9245888F7F8CCFB10A22122EC1AE948456E6C59A1D6657D91C2711, avant/après. Aucune recompilation.

## Tests réels et intégrité

J'ai repris et adapté le banc de recette Windows au profil dot-mc005, nouvelle prise réelle (mire du banc) et stockage neuf, même construction. Les trois parcours normal, démo et relance sont terminés code 0.

- [Taille réelle](MC-005/Dot/reel.png) : les 178 200 pixels de l'image 540 × 330 correspondent à l'original à 100 %. Repères exacts avant/après : rectangle (25,25)→(515,305) puis (45,40)→(525,310) violet ; ellipse (400,130)→(305,60) puis (400,140)→(293,60) ; flèche (270,165)→(165,225) puis (260,180)→(167,235) ; ligne (25,305)→(515,25) puis (35,272)→(515,7). Tolérance d'arrondi 1 px, écart constaté nul.
- [Poignées](MC-005/Dot/poignees.png), clic seul, aller-retour, même couleur et Échap sans modification. Déplacement entier en une annulation, sélection intermédiaire et rétablissement sûr ; Suppr enlève un objet, Ctrl+Z le restaure, Ctrl+Y l'enlève de nouveau, nouvelle action change la branche. Objet superposé le plus récent déplacé sans altérer la flèche. Taille de texte 20 px persistée et relue. Historique réinitialisé à l'ouverture, égalité avec dernier enregistrement rétablit l'état propre.
- [Saisie](MC-005/Dot/saisie.png) puis [texte](MC-005/Dot/texte.png) : Suppr et Ctrl+Z natifs dans le champ, Échap conserve l'objet, Entrée valide une seule action. F1 puis retour au champ. Emprises du texte identiques à un pixel près (330–773 vs 329–773, y538–560). Longue chaîne conservée dans le champ à 800 × 540.
- [Zoom molette](MC-005/Dot/molette.png), [160 % avec défilement](MC-005/Dot/decale.png), déplacement vers (42,28 ; 269,41) lu exact à la tolérance. [Adaptation fenêtre étroite](MC-005/Dot/etroit.png) 60 %, rectangle borné par bord droit à X=60 / 540, Y=59,94 ; écart inférieur à un pixel, retour à l'état enregistré, alerte sur brouillon effectivement modifié et Échap préserve.
- Échec UPDATE silencieux injecté sur profil fictif : résultat error, ancien catalogue et miniature, JSON exact préservés ; retry success ; relance [rendu identique](MC-005/Dot/relance.png). Original BLOB SHA 73d87fedd64b00d293ab622eaf3655eccd9e5784a2eeaa465136bbd9f5f6f4d8, égal aux octets acquis. Démo et relance ne modifient aucune des deux bases.

### Manipulation supplémentaire réelle du dessin MBolo

J'ai copié les deux bases identifiées de dot-mc004 (schéma inchangé) dans dot-mc005-mbolo, sans migration ni modification du témoin initial. Ouverture bibliothèque, cinq objets retrouvés, double-clic dans « MBolo, où est passé le café ? », Suppr puis Ctrl+Z dans le texte restitue exactement la phrase. Remplacement de café par thé, Entrée, statut réellement modifié. Ctrl+Z ramène café et état propre ; clic sur le cadre rouge puis Ctrl+Y ramène thé. Suppr sur la ligne seule puis Ctrl+Z la restaure. Ctrl+S, sélection seule du rectangle laisse propre, sortie sans dialogue, réouverture et Ctrl+Z/Y n'altèrent rien. Cinq objets relus dans SQLite, seule la légende changée, miniature différente et BLOB inchangé sur les deux profils, SHA 04a0aaad3fa85d3b21ab8ae13b59cfc74608619a5bb6ad973d7dbdbde3d84140. Aucun travail en cours.

## Graphisme, limites et environnement

Comparé visuellement G-03, G-03P et preuves des états réels à 1198 × 726, palette, ordre, structure, poignée discrète, champ de réédition à l'endroit du texte et proportions préservés. Affichage du zoom maintenant réel, 119 % adapté sur image 540 × 330 ; 100 % rend exactement les pixels source. 800 × 540 fonctionne par défilement des panneaux. Texte dépassant la largeur d'image reste éditable et intégral en JSON mais rendu limité au cadre ; à considérer ultérieurement si usage réel l'exige. 150 % DPI physique et multimoniteur non vérifiés, ne pas confondre avec zoom applicatif 160 % réel.

Banc local tests/obj/dot-mc005/MireDot.ps1 -Edition, -Edition -Demo et -Edition -Relance, copie Edition.ps1 et edition.py. Journal des actions confirmé dans les essais success/info, cancelled/info, error/error. Relance effective puis fermeture, aucun processus ni travail actif, témoins fictifs conservés, aucune modification source, aucun autre projet ou ZI touché.

**GO MC-006 alpha-0.1.6.0.**
