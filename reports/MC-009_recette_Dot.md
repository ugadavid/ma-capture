# MC-009 — Recette indépendante Dot

**GO pour MC-010**, alpha-0.1.9.0. CODEX_VM exclusivement, profil fictif distinct dot-mc009. Construction cc95d0b4feee7db874bf7749f31e92a698ac4ede (F1 vérifiée), rapport Codex 574b72afdf97795bfe5779a3d323e556d0a7ea34, blob 945fa7395cd37950d74e548a13a5d1ad4373ae7d. Distant et empreintes vérifiés : EXE 59643D21650B06C3466F90FCFE99017A4BD8DEACC9A03F5059BFAF3C70A26E2D ; DLL C3BD7F0893B8EBD154FB49EAA09205688E2CE76C396FA527513124DC330D15A7. Aucun changement de code.

## Témoins indépendants et résultats

Deux véritables prises mode Fenêtre, comparées pixel par pixel aux mires entièrement fictives. ID/image 1 verte (540 × 330) et ID/image 2 violette (460 × 380), même titre Carnet du lundi. Création catégorie Carnets et tag Commun depuis la bibliothèque ; ID 1 classée avec description Édelweiss ; ID 2 non classée, commentaire Rhododendron. Les deux portent Commun et Montagne, doublon volontaire de Commun dédoublonné.

| Requête ou filtre | Attendus | Mosaïque | Liste |
| --- | --- | --- | --- |
| Catalogue complet, date récente | 2,1 | 2,1 | 2,1 |
| Deux espaces, CARNET du LUNDI, deux espaces | 2,1 | 2,1 | 2,1 |
| ÉDELWEISS (description) | 1 | 1 | 1 |
| rhododendron (commentaire) | 2 | 2 | 2 |
| edelweiss sans accent, commun (tag seul) | ∅ | ∅ | ∅ |
| À classer | 2 | 2 | 2 |
| À classer + Commun | 2 | 2 | 2 |
| Carnets + Commun | 1 | 1 | 1 |
| Alpes après renommage de Commun | 2,1 | 2,1 | 2,1 |
| Journal (Carnets renommée) + Alpes | 1 | 1 | 1 |
| Favoris après retrait de l’étoile 2 | 1 | 1 | 1 |

À chaque changement de vue, identifiants des boutons étoile, compteur et nombre de résultats contrôlés ; capture/image jamais dupliquées et aucuns doublons par jointures.

- Deux étoiles en mosaïque, booléens par ID 1,2 : 00 → 11 ; en liste sous Favoris retrait de 2 → 10, compteur 2 → 1, sans ouverture parasite.
- Écriture de favori ignorée silencieusement pour ID 2 : diagnostic error et état 10 conservé, message visible ; deux fiches, quatre relations et les deux BLOB intacts.
- Collision Commun → Montagne refusée sans fusion. Renommage Commun → Alpes conserve tag ID 1 et les quatre liens ; filtre actif suit le nom. Carnets → Journal conserve catégorie ID 1. Le second tag Montagne demeure.
- Enregistrement ultérieur de la fiche 1 avec description « Édelweiss sauvé » n’écrase pas l’étoile. SQLite : deux paires, favori 10, catégories et tags renommés, tous liens, BLOB originaux et deux miniatures vérifiés octet à octet, aucune annotation ni provisoire.
- **Relance directe hors banc** : ouverture bibliothèque, Favoris en mosaïque puis en liste, seule fiche verte ID 1 étoilée ; À classer seule fiche violette ID 2 avec les deux tags renommés, sans étoile. Fermeture, relecture SQLite finale confirmée.

## Rendu et limites

Comparaisons [G04](MC-009/G04-comparaison.png) et [G05](MC-009/G05-comparaison.png) observées côte à côte sur dix exemples à 96 DPI, mêmes dimensions utiles, thème clair. Structure, proportions, badges, étoiles et colonnes conservés. Le libellé recherche reflète exactement les trois champs, flèche de tri ajoutée, petits écarts de graisse et ombres déjà documentés. Les contrôles visibles utilisés directement réagissent correctement. Preuves fictives indépendantes : [À classer](MC-009/Dot/a-classer.png), [deux étoiles](MC-009/Dot/deux-etoiles.png), [retrait](MC-009/Dot/retrait.png), [panne](MC-009/Dot/erreur.png), [collision](MC-009/Dot/collision.png), [renommage](MC-009/Dot/renomme.png), [final](MC-009/Dot/final.png). Le scénario Codex couvre les égalités de tri, le format réduit, 64 fiches et le zéro lecture BLOB en consultation ; la recette indépendante se concentre sur le parcours humain et la persistance. 150 % physique non éprouvé.

## Environnement de développement

Banc distinct MireDot.ps1 -Classement, observateur SQLite indépendant et manipulation directe au redémarrage. Exit 0, trigger retiré, mires closes, aucun processus Ma Capture restant, aucun provisoire. Données fictives conservées pour preuve. Aucune intervention sur ZI. Le kit Iris a été synchronisé séparément depuis le commit 8d0b0210f520a0343f3cbf13665b7c6c2368dda7, qui ne modifie que installer/Iris/. Ses 29 empreintes et les dix résolutions ICO ont été contrôlées ; intégré seulement en MC-014, logo bleu et écrans existants maintenus.

**GO MC-010.**
