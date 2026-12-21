# MC-006 — Recette indépendante Dot

**GO pour MC-007**, alpha-0.1.6.0. CODEX_VM exclusivement, profil fictif distinct `dot-mc006`. Construction e8b396fcb11c7d31e88505f1c927d7f51101576c (F1 vérifié à chaque lancement), rapport Codex c2016c3b8bc2dc615c1e2ebe7d7226159e57ea5c. EXE SHA-256 A511EDF88E78D599E4A44194887B8B08B35B41DB9907F50736F26F84D9A202D6 ; DLL 83B0085ADFA8169EA996C0F9B4D216724592F9C96FBB22FEC6C62E5A82A2002B. Empreintes contrôlées avant essais. Aucun changement de code.

## Parcours et contrôles

| Essai réel Windows (banc indépendant sur mire fictive) | Constat relu dans les fichiers et bases |
|---|---|
| Prise réelle, enregistrement en un clic, titre automatique, titre vidé | Une fiche et un original, titre initial rétabli, aucun classement obligatoire |
| Éclair à Grenoble ; description « Deux tasses à Grenoble / À l'heure du goûter » ; commentaire « L'avis de Dot / Cafés » ; annotation dessinée « Dot : à déguster ! » | Textes distincts, multilignes intacts ; dernier s saisi et sauvegardé aussitôt après détour par F1 ; focus revenu au champ |
| Catégorie L'été et tags L'été, Éclair | Réutilisation des IDs et dédoublonnage des espaces ; éclair et Eclair créés comme valeurs distinctes, sans fusion |
| Changement, retrait de catégorie ; retrait/réassociation de tag, relance | Associations seules changées ; date de prise non éditable, ID fiche/image 1, favori 1 (témoin injecté, pas fonctionnalité favoris), annotation et miniature inchangés |
| Panne explicite ABORT et silencieuse IGNORE lors de la deuxième association | Dernière fiche intégralement préservée, y compris les catégories/tags nouveaux non validés ; JSON reprenable, aucun second PNG ; messages erreur et diagnostics conformes |
| Changement Isère seul, arrêt du processus, redémarrage, annulation puis abandon | Brouillon de la catégorie retrouvé ; Annuler conserve le travail ; abandon explicite retrouve L'été, les deux bases restent identiques octet pour octet ; aucun provisoire résiduel |
| Panneau étroit 740 × 540 et séparateur déplacé +80 px | Champs accessibles via Tab et défilement, commentaire éditable |

**Manipulation directe hors banc** : lancement normal via MaCapture.ps1 -Profil dot-mc006 ; ouverture Bibliothèque puis Éclair à Grenoble ; sélection de la catégorie Isère existante par le menu, Ctrl+S, fermeture. Relu ensuite directement en SQLite : catégorie 2 seule, tags 1 et 2, favori 1, textes et annotations conservés. Les deux contrôles d'intégrité SQLite passent, sans provisoire. Date 2026-12-21T15:31:02.3347820+01:00, original SHA-256 73d87fedd64b00d293ab622eaf3655eccd9e5784a2eeaa465136bbd9f5f6f4d8, miniature 0cbd03565d8b1601040a5637f973483660b2e92d397b478f14750f6f3fbc0912, original et miniature comparés octet à octet aux témoins.

## Graphisme et limites

Comparaison visuelle de la fenêtre WPF réellement ouverte à G-03 (surface utile 1198 × 726, 96 DPI, thème clair). Colonnes, bandeau, outils, onglets, champs et pied conservés ; la zone tags s'étend pour rendre lisibles les pastilles, le contenu réel se distingue de la maquette fictive. Le panneau étroit défile sans rendre le commentaire inaccessible. Aucun écart bloquant constaté. Pas de test physique 150 % ici. Le nombre « 1 captures » visible en bibliothèque reste à corriger en MC-008 ; les actions non livrées restent désactivées. MC-007 doit vérifier que le toast d'enregistrement n'intercepte pas le bouton Supprimer désormais actif.

Preuves fictives : [Fiche](MC-006/Dot/fiche.png), [Infos](MC-006/Dot/infos.png), [Panneau étroit](MC-006/Dot/etroit.png), [Échec conservant le travail](MC-006/Dot/bloquer.png), [Relance](MC-006/Dot/relance.png), [Miniature](MC-006/Dot/miniature.png).

## Environnement de développement

Banc indépendant MireDot.ps1 -Fiche et -Relance, assertions SQLite et vérification manuelle directe. Les deux parcours du banc sont terminés sans erreur, triggers d'injection retirés, aucune instance de recette Ma Capture ne reste ouverte. Origine et bases fictives conservées pour preuve, aucun fichier privé, aucune intervention sur ZI. Le seul profil de recette est séparé du profil Codex. Aucun nouvel installateur.

**Décision : GO MC-007.**
