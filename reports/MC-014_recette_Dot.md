# MC-014 · Recette finale indépendante Dot — GO pour recette personnelle, alpha-0.1.14.1

**21 décembre 2026 · CODEX_VM exclusivement.** Les treize missions MC-002…MC-014 sont réalisées et qualifiées ; MC-001 avait été validée par David. Aucun transfert, installation ni intervention sur Zenith Ice. Verdict technique **GO remise privée pour recette utilisateur**, avec les limites d'environnement et du statut alpha précisées ci-dessous. Pas de MC-015.

## Identité de la remise vérifiée

Rapport [Codex](https://github.com/ugadavid/ma-capture/blob/5024b7269f1982044f78f411ed8164af9bcc199d/reports/MC-014.md), blob f75e52d6c94178e5cb4f97f3e90e3fdf950f9a59 ; [matrice des 112 références](https://github.com/ugadavid/ma-capture/blob/5024b7269f1982044f78f411ed8164af9bcc199d/reports/MC-014/matrice.md), blob 5e8201e65327ee381d2afef7c92c4284ab0ca942 et comptage indépendant 66 EX, 17 UX, 14 INT, 15 REC, sans doublon. Rapport, matrice et main distants contrôlés. Révision source [7dfaab2](https://github.com/ugadavid/ma-capture/commit/7dfaab2bec81531faacbd6b65517b432c716256d) : correction du texte de fin annonçant le Bureau même lorsqu'il était refusé ; version 14.0 écartée, 14.1 effectivement reconstruite et retestée.

Dossier privé **C:/Users/codex/Documents/Livraisons/MaCapture-alpha-0.1.14.1-ZI/**, quatre fichiers exactement ; SHA256SUMS.txt vérifié sur Setup, manifest.json et README_TRANSFERT.md. Le manifeste confirme Windows x64, runtime .NET 10.0.15 embarqué, Inno Setup 7.1.1.

| Élément | SHA-256 |
| --- | --- |
| MaCapture Setup.exe (65 762 064 octets) | A1D15653B5173A30ADD9EF484E3C36D6ED906ECC407FAA0943E8BB6F83C8A503 |
| MaCapture.exe installé | C9DDD18FBE41BA7836780CE9DCD46D7E650FC6D6B036F39544BBEA5F1CCA3CF8 |
| MaCapture.dll installée | 2F5B983B461DB3EE8A1D81B984E6EBAE93ABEFEB8D10C83D217F146BDF4A9749 |
| Setup de qualification 13.0 (non remis à David) | A13E7EB622E766DB5775CFEF7D6708837C5998AA230291AF66CD8732D15C0D18 |

## Installation indépendante du Setup exact

Matériel réel VM Windows 11, 96 DPI, assistant français observable, deux cases indépendantes. Les tests pilotent les vraies fenêtres à la souris/clavier injectés. Séparément de Codex, ouverture du Setup **depuis le dossier de remise**, pas d'une copie intermédiaire, registre HKCU, lien et cible relus, PID et F1 de l'exécutable réellement installé.

| Parcours | Bureau / Lancer | Effet constaté |
|---|---|---|
| Fermeture exemplaire Codex, désinstallation | — | Retrait EXE, raccourcis et clé ; deux bases du témoin conservées. |
| Refus de la notice et annulation avant copie | — | Suivant bloqué / sortie 2, aucune installation. |
| Installation neuve | cochée par défaut → non / oui | Aucun lien Bureau, un lien Démarrer, un seul PID 12268 de la version installée, F1 14.1 et source exacts. [Fin](MC-014/Dot/neuve-fin.png) |
| Réinstallation 14.1 | [non mémorisé](MC-014/Dot/memo-bureau.png) → oui / [oui → non](MC-014/Dot/memo-off.png) | Un lien Bureau, un Démarrer, aucun processus au terme. |
| Désinstallation / installation référence 13.0 silencieuse | sans Bureau / silencieux | Référence réelle, aucun lancement ; données conservées. |
| Création originale indépendante 13.0 | — | Profil dot-mc014-update, titre Dot Iris témoin 13, flèche, étoile, mire 540 × 330 exacte. |
| Annulation mise à jour 13.0 | non préservé | Code 2, version et deux jeux de bases inchangés. |
| Mise à jour 13.0 → 14.1 | [non → oui](MC-014/Dot/maj-change.png) / coché → décoché | Un lien Bureau, un Démarrer, aucun lancement automatique ; relecture manuelle du [témoin et étoile](MC-014/Dot/temoin-apres-maj.png) avec F1 nouveau et vraie application installée. |
| Désinstallation après mise à jour puis réinstallation silencieuse finale | oui par défaut / aucun lancement | Liens et programme retirés puis installés une fois, deux témoins intacts. |

Les deux bases du témoin indépendant restent octet pour octet A84EED1DC8278A24FC10636DD8E1CD6B0B61B7E8B772DE54A3379EDCCC3A848E (catalogue) et 3F563FBF9D49BA558CDFDDF42972222F74DFD6DF86F875F01ECD7B76AC10B435 (images). Témoin Codex 395072BCE56538D5F0C217676BA1D06E42E094BCD4CE5E410EAAA5E49E9F9338 et 8C7EA43B0DF3C1C77CEB3FB01BB44C57B3295448D6D10C2F46F5AC23A0214BC8 inchangés. Un premier lanceur préversion omettait l'argument de profil : uniquement un provisoire fictif créé dans profil-local et aucun changement des bases, identité contrôlée, deux fichiers mis à l'abri dans le dossier d'essai, lanceur corrigé avant création du second témoin. Aucune purge de cache ou d'autres applications.

## Recette fonctionnelle indépendante sur EXE installé 14.1

Six profils neufs distincts dot14-mc005/009/010/011/012/013, vrai chemin installé contrôlé par PID et F1. Variantes du banc de mire de Codex, couleur et libellé de mire propres à Dot ; 11 exécutions initiales/relances terminées avec code 0. En complément, gestes directs indépendants dans l'EXE et Paint.

| Parcours | Constat |
| --- | --- |
| ZIP + relance | Trois choix, sélecteurs natifs, échec et annulation préservent B, retour A réussi : [mosaïque](MC-014/Dot/zip-restaure.png), liens, étoile et miniature. ZIP extrait Windows, CRC et cinq tables exactes. Original 5f67d1214de2bf70504948957b80d6a4ffc1ee09c5863c19acf2d9237f5d9df3. |
| Reprise + relance | Six arrêts réels du PID test après contrôles de fichiers durables ; PNG/JSON, BLOB isolé sur refus, reliquat après commit, abandon puis nouvelle validation du commentaire, [popup](MC-014/Dot/reprise.png). Relance avec une paire et sans travail. |
| Export + relance | PNG à 100 % = PNG agrandi/défilé = DIB, 178 200 pixels. JPEG relu, refus de remplacement, deux verrous (fichier/presse-papiers), annulation, brouillon et original exacts ; copie après relance = rendu archivé seul. |
| Annotation/réédition + relance | 5 formes, déplacement, poignées, couleur, undo/redo, réédition texte, taille réelle, zoom, fenêtre étroite, annulation et stockage. Original f5dddc6664c9a571d9a505af807be8632a4f75f6c7f425335f972b59f1f18a27, [rendu après relance](MC-014/Dot/edition-relance.png). |
| Classement + relance | Trois fiches, homonymes, catégories/tags, favoris ID distincts 101, recherche, accents, filtres combinés, liste/mosaïque et collisions refusées, [réouverture ID 3](MC-014/Dot/classement-relance.png). |
| Raccourci | Conflit réel, manuel OK, libération, démo non réservante, rappels hors focus, instance unique, modales conservées, bibliothèque réduite restaurée, une seule capture explicite, trois choix et focus texte au retour. Win+Maj+S et Bloc-notes contrôlés sur 13.0 dans la recette MC-013. |

**Paint réel sur 14.1 :** reprise du profil Export, ajout direct d'une flèche non archivée, copie depuis l'éditeur et Ctrl+V dans Paint vierge, objet 540 × 330. Rogner à la taille de l'objet puis enregistrer [PNG produit par Paint](MC-014/Dot/paint.png). Relecture indépendante : 540 × 330, texte et flèche parfaitement visibles, sans panneaux de Ma Capture, écart moyen RVB [0,662 ; 0,036 ; 0,118] à l'export du texte seul ; 684 pixels de différence de luminance > 15 limités au rectangle (351,207)–(472,263) de la nouvelle flèche. Ce n'est pas une égalité bit à bit au PNG d'un autre geste. Abandon explicite dans Ma Capture, une seule annotation Texte reste en SQLite, BLOB original exact. Contrôle ultime des sept profils Dot : integrity_check ok, foreign_key_check vide, bijection fiche/image et SHA exacts, aucun provisoire. Aucun processus Ma Capture/Paint/Recette restant.

**Aide et diagnostic réels :** quatre rubriques F1 sur les parcours installés ; outil de signalement ouvert sur la dernière fiche modifiée, aperçu local expurgé, deux minutes de journal activables/désactivables, réactivation visible, annulation réelle journalisée, retour au brouillon sans transmission, puis abandon explicite. Succès, annulation, erreurs provoquées (verrou et conflit, etc.) distincts et vérifiés ; pas de texte/document/path utilisateur envoyé ni de journal brut publié.

## Qualité graphique

Indépendamment des six comparaisons Codex de la construction finale, inspection des vraies fenêtres et données nouvelles, [G01](MC-014/G01-comparaison.png), [G02](MC-014/G02-comparaison.png), [G03](MC-014/G03-comparaison.png), [G03P](MC-014/G03P-comparaison.png), [G04](MC-014/G04-comparaison.png), [G05](MC-014/G05-comparaison.png). Fidélité des dispositions, proportions et palette ; écarts connus du cadrage 81 % vs 100 % fictif, texte du tri/recherche, exemples redessinés par le moteur, focus bleu. Aucune simplification non autorisée. Format étroit testé sur Zip et Edition. Le splash figé dans le comparatif est un aperçu, pas une pause du démarrage normal.

**Iris :** [bienvenue réelle](MC-014/Dot/neuve-debut.png), [fin réelle](MC-014/Dot/neuve-fin.png). Image 202 × 386 extraite du rendu des deux écrans (et de la fin décochée) identique pixel par pixel à Peche-100.png. Photo dans le bec ET poisson dans l'eau visibles. 29 empreintes du kit contrôlées, dix résolutions ICO (16…256), pixels PNG/ICO identiques et ressources présentes dans les trois EXE Setup/app/retrait. L'icône Iris et le logo bleu distinct sont conservés ; portrait intermédiaire reconnaissable ; liens et icônes réels contrôlés, comparatifs Codex clair/sombre et barre des tâches relus.

## Verdict et limites

Les missions successives ont toutes reçu un GO indépendant, avec le corpus complémentaire de Codex. Qualification finale : matrice 112 références documentées, parcours installés par Codex et Dot, injections exactes du banc, preuves antérieures explicitement référencées. Aucun écart critique observé. **GO remise personnelle alpha-0.1.14.1 sur CODEX_VM**, pour transfert/install et recette par David, pas validation personnelle par procuration ni diffusion publique.

Limites : 100 % sur cette VM ; 150 % physiques, clavier physique et configuration multi-écrans ZI restent à éprouver, l'écran principal est la portée V0. Runtime embarqué, indépendant du SDK par construction ; SDK présent sur VM, pas de seconde machine vierge. EX-60 : aucune dépendance réseau décelée dans les sources, parcours exclusivement locaux sans compte/serveur, observation ponctuelle pas de connexion TCP/UDP affichée ; VM non déconnectée physiquement (accès distant, pas d'administration), **essai hors réseau complet non exécuté**. Setup privé non signé. Pour une alpha, commencer par prises sans enjeu et sauvegarder le ZIP original. Le transfert et l'usage de données réelles relèvent de David.

Rapports et captures fictives seulement publiés. Binaires et archives de test restent privés ; aucune donnée personnelle, aucune intervention ZI. Setup privé rehashé après les parcours : empreinte inchangée. Application 14.1 installée, fermée sur VM ; aucun processus résiduel. Fin de campagne MC-014, aucune MC-015.
