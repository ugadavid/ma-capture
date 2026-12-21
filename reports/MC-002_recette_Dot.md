# MC-002 — Recette indépendante Dot

**21 décembre 2026 — GO MC-003.** David a accepté MC-001 et donné le feu vert global. Le défaut du rectangle est corrigé ; trois vraies acquisitions et la protection provisoire sont vérifiées. Pas d'archivage avant MC-003.

## Identité de la construction

- [Rapport Codex](MC-002.md), SHA distant **ab5ead58687e465809996d7637d4d6fb8c5e5e24**, blob du rapport local/distant ae4cc60eef05a30c2339ae8cd5e473187ba8dc27.
- Sources de la construction : **5ace6a34992f36dad00ddc2c10c7509df2e827c4**. F1 et propriétés alpha-0.1.2.0. EXE E13879F8BBDA8F5F4DBF843D96D9BF8DE9FDB51DF16C19708B17A5F1CEDC2329 ; DLL 04DDEB6E6DF04A1A1C777B2F12EF18B7FA08D1A43D84B943FAF8CF5E91922E9F ; empreintes vérifiées avant/après, aucune recompilation.
- Profil distinct dot-mc002, emplacement de travail et journal isolés ; Windows CODEX_VM unique écran 1920 × 1080 à 96 DPI.

## Preuves de capture

J'ai adapté une copie non suivie du banc de recette Windows pour une mire indépendante : deux fenêtres **de même taille 460 × 380**, A bordeaux (angle corail) et B bleue (angle vert vif), texte DOT / A ou B. B déplacée de (740,216) à (900,350) avant le test. Le banc lance le véritable exe avec le script racine, réalise les gestes et lit le PNG persistant. Il compare le dessin attendu et tous les pixels RVB du PNG, pas seulement la taille ; quatre repères de l’éditeur sont lus indépendamment. Le premier essai du banc avait comparé le bureau incluant le bandeau encore visible à un attendu sans bandeau : j'ai corrigé le témoin préalable, sans changer l'application, puis rejoué l'ensemble.

| Parcours | Constat |
| --- | --- |
| [Rectangle A](MC-002/Dot/rectangle.png), 460 × 380, deux sens | Tous pixels identiques, quatre repères corrects deux fois. |
| [Fenêtre B déplacée](MC-002/Dot/fenetre.png) | 460 × 380, pixels de B à son nouvel emplacement ; pas ceux de A malgré leur taille identique. |
| [Plein écran](MC-002/Dot/ecran.png) | 1920 × 1080, tous pixels du bureau fictif et quatre repères corrects. Aucun parasite. |
| [Échap](MC-002/Dot/annulation.png) | Retour au bandeau, Rectangle sélectionné, aucun PNG. |
| [Refus de sortie](MC-002/Dot/refus.png) | Titre modifié conservé, Enregistrer indisponible. SHA PNG intact après Annuler, arrêt forcé du seul PID, reprise et second refus. Abandon explicite retire le PNG, capture suivante possible. |
| Échecs | Zone vide, fenêtre qui disparaît, [chemin PNG bloqué](MC-002/Dot/erreur.png) : erreur sans fiche, réessai après déblocage 400 × 205 conforme. |

Les deux scénarios (normal puis démo) ont terminé avec code 0. J'ai aussi piloté **manuellement** la vraie fenêtre par clic/glissement : bibliothèque, Mon Bureau, clic sur le cadre rouge, statut « Capture enregistrée » inchangé ; déplacement de 57 × 26 px, statut modifié et dialogue de sortie ; Annuler conserve le rectangle déplacé. Le banc vérifie en plus le déplacement de 70 px, clic et aller-retour à géométrie identique propre et déjà modifiée, Undo/Redo (un seul vrai déplacement dans l'historique), et les trois modes démo sans PNG. [Propre](MC-002/Dot/propre.png) et [modifié](MC-002/Dot/modifie.png).

## Graphisme, limites et nettoyage

Comparaison visuelle des captures de la vraie fenêtre avec G-02, G-03, G-03P et les témoins validés MC-001 : bandeau blanc compact 490 × 64 utile, éditeur 1198 × 726, trois panneaux, barre, marges et couleurs maintenus ; dialogue 440 × 148 centré et voile, focus Annuler. Libellés/documents et couleurs atténuées correspondent au vrai mode et aux commandes non encore actives. Les différences mineures WPF déjà signalées en MC-001 subsistent. Aucune simplification. Pas de nouveau test DPI réel 150 % ou multimoniteur, fenêtre masquée/minimisée ou contenu protégé ; la construction vise l'écran principal, la convergence DPI supérieure reste synthétique côté Codex. L'original seul survit à la relance MC-002, le JSON du brouillon relève précisément de MC-003.

## Environnement de développement

Banc adapté conservé localement : tests/obj/dot-mc002/RecetteDot.ps1 (normal et -Demo depuis la racine). Aucun changement source de l'application. Les traces indépendantes contiennent success/info pour les trois modes, cancelled/info pour l'annulation, error/error pour zone vide, cible disparue et écriture bloquée. Les preuves ci-dessus ne contiennent que des mires/images fictives. Témoins fermés, pointeur restauré par banc, dossier de travail vide après abandon, relance finale en démo et fermeture constatées, aucun processus MaCapture restant et empreintes inchangées. Conservé uniquement outils/proofs/journaux de recette ; aucun autre projet ou profil ni ZI touché.

**Décision : GO pour MC-003 (alpha-0.1.3.0).**
