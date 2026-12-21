# MC-012 · Recette indépendante Dot — GO MC-013

**21 décembre 2026 · CODEX_VM exclusivement · alpha-0.1.12.0.** Main distant vérifié avant essai à [af0f276](https://github.com/ugadavid/ma-capture/blob/af0f2769a0416d05191fd8d1c72810854399fa74/reports/MC-012.md), rapport blob 072be65acc77c6de091da643c0e36f47ad6bebc6. Construction [eb774d1](https://github.com/ugadavid/ma-capture/commit/eb774d158ff4b464541c6fc2e597b630865a4f81), SHA-256 EXE FC15FBB8B08CDB67122020FEDFF37CF589737599148DB5EF0475690CA3F44E2F, DLL 6497E059E1DD08FA87873E9B88ACF10C0CD50EF880273D5881A519B644CAADD0. F1 et révision contrôlés sur trois ouvertures indépendantes.

## Recette réelle : application et deux bases

Banc de mire adapté, profils fictifs dot-mc012 et dot-mc012-b. Premier : nouvelle prise rouge 540 × 330, 178 200 pixels conformes, flèche ascendante, titre Iris A, catégorie Oiseaux, tags Azur et Corail, favori, commentaire Réserve A. Deuxième : copie des seules bases du profil fictif MC-011 (Iris - onze, mire violette, autre original, sans tags ni favori). Aucun accès aux données réelles.

| Action | Résultat et vérification indépendante |
|---|---|
| Sauvegarder pendant modification du commentaire | Échap sur [trois choix](MC-012/Dot/choix.png) : cancelled, JSON reste. |
| Enregistrer avant restaurer, refus UPDATE injecté | error pour enregistrement et restauration, dialogue et brouillon restent. Déclencheur retiré. |
| Enregistrer avant sauvegarder | Vrai sélecteur Windows, success ; ZIP A, commentaire, flèche, deux liens, favori et miniature exacts. |
| Changer titre, retirer favori, nouvelle saisie | Ne pas enregistrer : saisie abandonnée. Échap sur [confirmation explicite](MC-012/Dot/remplacement.png) : B reste lisible. |
| Annuler le sélecteur de sauvegarde, puis échec injecté | cancelled puis error ; aucune sortie en échec. |
| Confirmer fichier non ZIP | [Erreur visible](MC-012/Dot/erreur.png) ; B conservé, original inchangé. |
| Restaurer A dans premier profil | success, [liste](MC-012/Dot/liste.png) et [mosaïque](MC-012/Dot/mosaique.png) rafraîchies, cinq tables identiques à extraction. |
| Autre profil B, bibliothèque issue de MC-011 | [Vraie autre image](MC-012/Dot/avant.png), SHA différent. Recompression sans commentaire refusée, puis annulation de remplacement du ZIP exact : les cinq tables B restent identiques à la source. |
| Confirmer ZIP exact sur B | success, A 1/1, tags, catégorie, favori, miniature et original retrouvés, aucun reliquat. |
| Fermer et relancer B | [Iris A rouverte](MC-012/Dot/autre-relance.png), flèche, tags, commentaire visibles, totalité des cinq tables A identique au ZIP extrait. |

Oracle SQLite séparé : integrity_check = ok, foreign_key_check vide. SHA-256 original A 7A50BA1483F800A09363F191ABC4CE9326DA66362B380992FCB407B23BC35BAE (miniature 933C120B754DD729F7DCE304E142D557BCCB54B61E4D1931F30806FD6B06CF94), B violet C9E894BBACE7C56A6110E818C66074E6565703BCEC820C0245CF546982C8F3D1. Le profil dot-mc011 original a servi uniquement de référence en lecture ; pas de modification.

## Extraction Windows et graphisme

ZIP A 3CF8F636A39FBF69293D7431D2375D7AF4C7173542ABC277F3156C7A5F3CCFC2, deux entrées exactes. Extraction intégrale avec Expand-Archive et, séparément, **le gestionnaire des dossiers compressés Windows (Shell.Application / CopyHere)** : exactement catalogue.db SHA 65974E96D215A99871D23329C3F961F04F830420685EEB1D185C4F42F316A7AA et images.db SHA ED3387ED30791E1D03259DAB224B032B73787EC34F8FD3D5635D5F1C9C7A66BB. Octets identiques entre extractions, CRC et les deux SHA du commentaire contrôlés Python ; bases réouvertes. Ce n'est pas un test manuel du menu contextuel Explorer. Une recompression Windows sans commentaire est volontairement rejetée : garder le ZIP original de Ma Capture.

Comparaison visuelle des prises réelles avec les maquettes G-03P et G-04/G-05 : modal centrée, panneau et commandes intactes, focus Annuler, compteurs, étoile, catégorie, deux tags, carte et liste cohérentes. Le nouveau menu ZIP discret dans l'entête ne change pas la géométrie des autres commandes. À 96 DPI, aucun écart bloquant. 150 % réels non éprouvés. F1, retour de focus au commentaire, diagnostic success/cancelled/error et effet correspondant, pas de chemin ou titre témoin dans les traces du premier scénario.

## Limites et verdict

Codex a couvert les WAL, erreurs de copie et remplacement, ZIP précédents préservés, archives ambiguës/altérées, arrêt synchronisé au premier remplacement et retour intégral de B avant réconciliation. Je n'ai pas rejoué intégralement ce banc ; ma recette a éprouvé les vrais gestes, trois choix, données distinctes, ZIP invalide et recompressé, annulation et restauration dans un autre profil puis relance. La sauvegarde reste synchrone sur gros volumes. Aucun ZIP/base/journal brut publié. Fenêtres et processus fermés, déclencheur retiré ; profils fictifs et archives utiles conservés localement. Un premier lancement du second banc a refusé la mire non intégralement visible juste après l'extraction Windows ; second essai avant démarrage de l'EXE conforme, aucun bug applicatif. **GO MC-013**. Aucun code modifié, aucun ZI.
