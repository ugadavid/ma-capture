# MC-015 — Recette indépendante Dot

21 décembre 2026 · CODEX_VM exclusivement · **GO pour la recette personnelle alpha-0.1.15.0**, avec les contrôles matériels de Zenith Ice réservés à David.

[Mission](../missions/MC-015-capture-multi-ecrans-et-reduction.md) · [Rapport Codex](MC-015.md). Entrée `25439567ff246bc5bfe21e32968cf42a3d66b2bb`. Application construite depuis `93d360a5a2e7dd7c047b3e30283b7535128981cf`; rapport Codex `04431758b2c7e42b1405f85046e3e8f48bcd23c9`. Dépôt propre avant ma recette; aucun changement applicatif.

## Remise examinée

Sur la VM, `C:\Users\codex\Documents\Livraisons\MaCapture-alpha-0.1.15.0-ZI\` : cinq fichiers, dont la grille des neuf prises réelles. J'ai recalculé les quatre entrées de SHA256SUMS, concordantes. Setup exact 65 765 699 octets, SHA-256 `7F6C9801B3D31A268C41D64F19C413CFB20B027281B8CC14B13A9C35FC28AE79`. Manifeste, F1/3 (version et source), registre et EXE concordants. EXE installé `99C8FBE2AF0DD5C9D00BCEAF91AC8F9B9D7293C774FBE45B590F552231EA7E1C`, DLL `B2D23C0C683B1472C558AF5095CA6D940DE303CE781C583FC01CAC2D073056BE`, conformément au manifeste. Setup privé non signé, x64, autonome .NET 10.0.15, Inno Setup 7.1.1.

## Vraie installation et conservation

Cycles séparés sur l'installateur remis, pas sur un binaire de développement. Installation neuve après retrait : refus de notice et annulation avant installation (codes 2), Bureau décoché et Lancer coché par défaut, un PID de l'exécutable installé. Réexécution 15.0 : Bureau non mémorisé puis recoché, Lancer coché par défaut puis décoché; aucun PID après Terminer. Retrait : programme, registre et deux liens absents. Réinstallation silencieuse de la livraison privée 14.1 (SHA-256 `A1D15653B5173A30ADD9EF484E3C36D6ED906ECC407FAA0943E8BB6F83C8A503`), Bureau non et aucun lancement.

Véritable 14.1 → 15.0 : annulation confirmée dans le journal Inno, version 14.1 et choix Bureau inchangés (le banc avait perdu le premier plan; après rattachement au PID exact, le code de sortie de cette annulation n'a pas été récupéré, à ne pas confondre avec les deux annulations neuves). Mise à jour ensuite terminée code 0; choix Bureau mémorisé non puis oui, Lancer par défaut oui puis décoché, zéro processus. Relance explicite du profil témoin Dot : F1 et fiche étoilée retrouvées. Retrait puis réinstallation silencieuse finale code 0, liens uniques vers l'EXE installé sans arguments. Deux bibliothèques fictives antérieures (quatre fichiers SQLite), leurs SHA-256 strictement identiques à chaque jalon, et après les essais; aucun schéma modifié.

## Application installée : contrôles propres

Bancs de geste Windows rejoués dans deux nouveaux profils de test Dot, uniquement l'EXE livré. Le banc de mire a terminé code 0 avec 72 assertions positives et celui de rappel code 0 avec 268; il s'agit d'assertions, pas de 340 scénarios distincts. Souris et clavier injectés, contrôle de l'interface et lecture indépendante des PNG.

| Mode, un écran réel à 96 DPI | Taille | Original vérifié en SQLite |
|---|---:|---|
| Rectangle, deux sens | 540 × 330 | `94243F774D211299…` |
| Fenêtre | 460 × 380 | `95CEF463695F039F…` |
| Plein écran immédiat | 1920 × 1080 | `F161E60007ACEEEF…` |

Les couleurs et repères des mires sont établis avant sélection; égalité intégrale des pixels, y compris les bords, contrôle de quatre repères dans l'éditeur. Ctrl+S puis réouverture des trois fiches. Audit SQLite indépendant : integrity_check et foreign_key_check, exactement trois BLOB pour trois fiches, SHA-256 calculé de chaque BLOB égal au PNG d'origine. Deux interruptions du seul processus de test, reprise et refus intacts, abandon volontaire. Échap et clic droit non transmis, zone nulle refusée sans PNG, puis fenêtre disparue refusée sans création et retour au bandeau. Destination volontairement bloquée, Réessayer produit 400 × 205 pixels exacts; abandon explicite sans résidu.

**Réduction réelle :** 11 réductions et 30 rappels consignés dans les diagnostics. Boutons réellement cliqués, Tab et Entrée/Espace, IsIconic, restauration depuis le bouton de la barre des tâches et rappel global depuis la fenêtre témoin; même PID et même handle, état normal/agrandi et focus. Bandeau, mosaïque, liste filtrée (recherche préservée), éditeur normal, éditeur agrandi avec texte non validé, annotations, zoom et historique. Échap ramène la vue et le champ, Ctrl+S sauvegarde; le BLOB d'origine est inchangé, une fiche et deux annotations contrôlées directement. Annulation de départ, Alt+F4, modale et sélecteur ZIP conservés, ni prise ni enregistrement parasite; seconde invocation s'arrête, conflit de réservation et libération réelle contrôlés.

**Plein écran avec vraie barre des tâches visible :** essai complémentaire sur un troisième profil fictif distinct. Bureau de travail 1920 × 1032 entièrement couvert par les mires; PNG 1920 × 1080 dont la zone de travail est pixel-identique à la référence et sans bandeau. Les 48 dernières lignes contiennent la véritable barre des tâches Windows, icônes et horloge visibles (inspection directe du PNG). 74 468/92 160 pixels de cette région correspondent exactement au relevé préalable (80,8 %); le seuil arbitraire de 90 % du banc exploratoire a déclenché son arrêt, les deux relevés n'étant pas simultanés et l'état du shell variant. Il ne valide donc pas une égalité intégrale de la barre, mais sa présence et sa géométrie sont directement constatées. Pas de capture publique du shell. Le profil de cet essai a été retiré après vérification, uniquement données fictives.

**F1/diagnostic :** version/source effectivement lues lors des relances, aide et retour au commentaire, signalement local contient l'incident « La fenêtre a disparu, a bougé ou est masquée » dans les deux minutes; traces retirées, copie volontaire conforme, annulation et aucun envoi. Succès, annulation et échec vérifiés face aux effets constatés.

## Géométrie et fidélité

J'ai relu la sélection (pixels signés, PerMonitorV2, calques par écran et lecture validée), la réduction/rappel et le diff. Rejeu du banc C# dans un répertoire indépendant, code 0, 97 assertions positives. Trois écrans synthétiques (gauche -1920/-180 à 125 %, principal 0/0 à 100 %, portrait 1920/-840 à 150 %), raccords et vides, deux sens et bords, neuf rectangles à la frontière de lecture avec mires distinctes, fenêtre à cheval, refus des cibles/topologie modifiées et reprise; noms d'écran et pixels déterminés séparément du cadre. Ce n'est pas une simulation de pilote ni une validation physique de plusieurs moniteurs. Le banc WPF vérifie également 64 fiches et le retour aux décalages de liste 1800/85 après réduction.

Comparaison visuelle des G02/G03/G03P/G04/G05 ainsi que des états à 680 unités. Les neuf images de comparaison (cinq références et quatre états étroits) que j'ai régénérées sont identiques par SHA-256 à celles du rapport Codex; je les ai lues côte à côte avec les références. Bandeau 522 × 64 contre 490 × 64 du prototype pour la nouvelle commande; le trait de réduction apparaît avant la croix, logo bleu, palette, commandes et composition inchangés. Les libellés se resserrent et les panneaux défilent en largeur étroite. Zoom WPF adapté 81 % plutôt que valeur illustrative 100 %, ancienne nuance de libellé de recherche, focus clavier et tri visibles; aucun appauvrissement graphique constaté. J'ai aussi examiné les captures de l'application installée avec les trois vraies mires, pas de cadre ni de bandeau parasite. Les preuves graphiques de Codex restent disponibles; pas de duplication publique inutile.

## Conclusion et limites

**GO pour remise privée et recette personnelle sur Zenith Ice.** Sur CODEX_VM : un seul écran à 100 %, trois écrans simulés. David doit éprouver les neuf prises de la grille, notamment écran non principal, jonction, fenêtre à cheval, plein écran au clic, passage du pointeur entre moniteurs, DPI mixtes réels et débranchement à chaud si utile. La barre système visible a été observée sur l'écran unique. Ni résultat physique sur ZI, ni garantie sur chaque configuration. La grille de la livraison est vierge pour David.

Environnement : CODEX_VM Windows 11, PowerShell 7 STA, WPF/.NET SDK 10.0.404. Exécution de copies de qualification dans `obj/Dot-MC015` (sans toucher les tests versionnés), deux bancs `Mire.ps1 -Installe` et `Mire.ps1 -Installe -Raccourci`, profils `dot-mc015-11912`, `dot-mc015-r-13800`, et essai complémentaire `dot-mc015-tb-11248`. Rejeu `tests/bin/Release/net10.0-windows/Recette.exe` depuis le répertoire isolé. Contrôles de commit, SHA et fichiers séparés. Les trois profils temporaires et journaux identifiés Dot retirés après audit, captures et relevés techniques utiles conservés localement; tous les autres profils préservés. Ma Capture 15.0 installée, fermée, liens corrects. Aucun changement de système, aucune intervention sur ZI. Arrêt après MC-015.

