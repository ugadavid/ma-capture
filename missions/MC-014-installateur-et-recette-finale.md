# MC-014 — Qualifier la V0 et préparer la remise privée

**Cible proposée** `alpha-0.1.14.0` · Windows `0.1.14.0` · **Entrée** GO de Dot sur [MC-013](MC-013-raccourci-global.md).

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

Dernière étape de la V0 personnelle. Partir du dernier GO vérifié sur MC-013 et des rapports de campagne. La cible est un **installateur Windows français privé**, éprouvé sur CODEX_VM. Le transfert et l’installation sur Zenith Ice appartiennent à David. Aucun lancement sur ZI, aucune publication de binaire ou distribution publique.

[001 · Vision](../docs/conception/001-vision-et-perimetre.md) · [002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [003 · Stockage](../docs/conception/003-architecture-et-modele-de-donnees.md) · [004 · Intégrité](../docs/conception/004-integrite-sauvegardes-et-cas-limites.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-01](../docs/graphisme/01-splash.png) · [G-02](../docs/graphisme/02-bandeau.png) · [G-03](../docs/graphisme/03-editeur.png) · [G-03P](../docs/graphisme/03-editeur-popup.png) · [G-04](../docs/graphisme/04-bibliotheque-mosaique.png) · [G-05](../docs/graphisme/05-bibliotheque-liste.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

### Préparation et identité

- Dès que possible, Dot vérifie la disponibilité de l’icône et des illustrations **choisies par David**. Conserver le logo et l’interface validés. Si le kit manque, préciser à David et GPTouille les formats requis en une seule demande. Continuer les essais de qualification sur la VM. Garder les ressources provisoires identifiées hors remise et attendre le choix pour figer le Setup final.
- Intégrer le kit fourni sans le redessiner. Contrôler le PNG transparent et l’ICO multi-résolution (16, 20, 24, 32, 40, 48, 64, 96, 128, 256 px). Prévoir illustration verticale de bienvenue et de fin, portrait des étapes intermédiaires et variantes adaptées de 100 % à HD. Vérifier l’exécutable, les fenêtres, la barre des tâches, les raccourcis, le Setup et le retrait sur fond clair et sombre.
- Construire depuis une révision source publiée, sans secret. Fournir scripts de construction, définition Inno Setup, ressources autorisées, prérequis, dépendances et licences. Rendre l’installation utilisable localement sans SDK de développement. Séparer programme et données par utilisateur. Garder l’identité d’installation stable. Exclure les données de démo des profils normaux et les commandes de banc du lancement installé.

### Deux choix indépendants dans l’assistant

1. **Créer un raccourci sur le Bureau** est coché à la première installation. En mise à jour, proposer le dernier choix et permettre de le modifier. Contrôler nombre, icône, cible installée et absence de doublon. Respecter aussi un refus antérieur.
2. **Lancer Ma Capture** est coché par défaut à la dernière page de chaque installation interactive réussie, mise à jour comprise. Avec Terminer, ouvrir une seule fois le véritable exécutable installé si coché. Si décoché, fermer uniquement l’assistant. Aucun lancement silencieux. Pour Inno Setup, viser `[Run]` avec `postinstall nowait skipifsilent`, sans `unchecked` ni argument de recette. Ne pas confondre le souvenir du raccourci avec la case Lancer.

### Qualification et remise

- Contrôler la même version dans les propriétés numériques Windows, F1, le diagnostic, le Setup, les applications installées, le manifeste et la notice. Distinguer révision source, empreinte du Setup, commit des preuves et verdict de Dot.
- Produire sur la VM, après qualification, `C:\Users\codex\Documents\Livraisons\MaCapture-<version>-ZI\` avec `MaCapture Setup.exe`, `manifest.json`, `SHA256SUMS.txt` et `README_TRANSFERT.md`. Remplacer `<version>` par la version alpha réelle. Donner les prérequis, le mode d’installation, les chemins locaux utiles, les limites et le statut des données de test. Vérifier les empreintes des fichiers remis et la correspondance exacte avec le Setup testé. Aucune base, archive utilisateur, capture privée ou clé dans le dossier.

## Recette sur Windows

**Repères du document 005** · EX-01 à EX-66 · UX-01 à 17, INT-01 à 14, REC-01 à 15. Vérifier la totalité des critères de la V0.

- **Codex** tient dans son rapport une ligne par EX-01 à 66, UX-01 à 17, INT-01 à 14 et REC-01 à 15. Associer méthode, témoin, résultat et preuve. Rejouer les parcours sur la version finale, relier les injections au code exact et identifier toute preuve antérieure réutilisée avec justification. Signaler clairement essai impossible ou simulé. Une ligne sans preuve reste non vérifiée.
- **Installation réelle.** Sur profils isolés, qualifier le Setup définitif en installation neuve puis en mise à jour depuis une version de qualification antérieure de même schéma préparée sur la VM. Vérifier choix Bureau oui/non, mémorisation puis changement, Lancer coché/décoché et silencieux dans les deux parcours. Partir application fermée. Croiser notamment Bureau non / Lancer oui et l’inverse. À chaque lancement, relever nombre, chemin du processus et version F1. Contrôler les témoins de même schéma et les réglages, le refus d’installation ou l’annulation, la désinstallation et la réinstallation. Vérifier la disparition des raccourcis gérés et le respect des données. Ne jamais purger les caches Windows pour embellir les résultats.
- **Dot** vérifie lui-même les empreintes et rejoue sur le Setup destiné à David installation, mise à jour, les deux choix, désinstallation puis réinstallation. Refaire le parcours hors ligne sur l’exemplaire installé, depuis une autre application. Rappeler le bandeau, capturer, annoter, modifier le texte, documenter, sauvegarder, relancer, filtrer, exporter et coller. Éprouver aussi annulation, reprise de brouillon, sauvegarde et restauration ZIP sur données fictives.
- **Inspection visuelle.** Comparer les six états au prototype à dimensions utiles équivalentes. Vérifier les écrans du Setup, les icônes réellement affichées, le format étroit, le focus et les quatre rubriques F1. Vérifier le journal et un signalement local expurgé. Observer 100 % et, si disponible, 150 %. Signaler les limites matérielles sans transformer une simulation en essai réel.
- Si une correction change le binaire, les ressources ou le Setup, reconstruire, rejouer les contrôles concernés et refaire la recette de l’installateur remis. Une préversion technique ne peut justifier le GO final.

**Preuve attendue.** Joindre la matrice des 112 références, les résultats du Setup, les comparaisons graphiques sur contenu fictif, les preuves d’intégrité et le chemin privé vérifié. Dot indique précisément les écarts et prononce GO pour remise personnelle uniquement si les critères de 005 §13 sont satisfaits. Sinon, corriger ou déclarer ce qui bloque. Le GO technique ne vaut ni acceptation personnelle ni changement du statut des données.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer la version installée. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-014.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-014_recette_Dot.md`, contrôle son SHA distant et rend son verdict final à David. Arrêt après la remise sur CODEX_VM. Aucune intervention sur ZI.
