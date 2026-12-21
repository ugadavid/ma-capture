# MC-003 — Enregistrer et rouvrir une capture

**Cible proposée** `alpha-0.1.3.0` · Windows `0.1.3.0` · **Entrée** GO de Dot sur [MC-002](MC-002-capture-reelle.md).

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

Partir du PNG protégé en MC-002. Brancher Enregistrer, `Ctrl + S` et un chemin de réouverture depuis les composants actuels de bibliothèque. Le catalogue complet arrive en MC-008. L’utilisateur doit déjà pouvoir retrouver une vraie prise après redémarrage.

[002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [003 · Stockage](../docs/conception/003-architecture-et-modele-de-donnees.md) · [004 · Intégrité](../docs/conception/004-integrite-sauvegardes-et-cas-limites.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-03](../docs/graphisme/03-editeur.png) · [G-03P](../docs/graphisme/03-editeur-popup.png) · [G-04](../docs/graphisme/04-bibliotheque-mosaique.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

1. Implémenter le schéma courant de 003 dans le profil normal local. `catalogue.db` contient `Captures`, `Categories`, `Tags`, `CaptureTags`. `images.db` contient uniquement `Images(id, blob, sha256)`. Identifiants `INTEGER PRIMARY KEY`, `image_id` unique, une image par fiche, booléen `favori` 0/1, JSON courant et miniature en catalogue. Activer et contrôler les relations internes. Aucun `ATTACH`, GUID, partage d’image ou migration. Isoler complètement les profils et la démo.
2. Associer `travail/capture-en-cours.json` au PNG neuf. Pour une ancienne fiche modifiée, conserver le `capture_id` et les changements dans le JSON seul. Écrire après courte temporisation par remplacement sûr, préserver la dernière copie lisible en cas d’échec et empêcher un ancien rappel différé de recréer un provisoire purgé ou de contaminer la fiche suivante.
3. À partir du même bouton et raccourci, accepter le seul titre proposé, sans classement. Insérer les **octets exacts** du PNG et leur SHA-256 binaire de 32 octets dans `images.db`, puis la fiche et ses relations en transaction locale dans `catalogue.db`. Conserver la référence utile pour une reprise. Relire la paire et les données attendues avant de purger le provisoire. Sur modification, mettre à jour le catalogue seul.
4. Autoriser une nouvelle prise après succès. Dès maintenant, appliquer les trois issues de G-03P sur tout trajet pouvant remplacer un travail. Si l’écriture, sa vérification ou le nettoyage échouent, distinguer la dernière étape certaine, garder le travail, ne créer aucun doublon au nouvel essai. Protéger la paire interrompue avant le contrôle complet de MC-011.

## Recette sur Windows

**Repères du document 005** · EX-05 à EX-10, EX-33 à EX-44, EX-52 · UX-01, INT-01 à 04 (écritures), INT-10. Vérifier ici la partie livrée des critères transversaux, puis leur totalité en MC-014.

- **Codex** inspecte les schémas et compare le PNG témoin au BLOB octet par octet. Contrôler SHA, type, longueur, identifiants, miniature, date et relations depuis des connexions rouvertes. Enregistrer deux prises visuellement identiques, retrouver deux paires indépendantes. Simuler échec du second INSERT, JSON verrouillé et validation suivie d’une purge impossible. Vérifier les fichiers survivants, la reprise sûre et l’absence de doublon.
- **Dot** sauvegarde une prise sans saisir de données, la rouvre après arrêt du processus, modifie le titre et utilise `Ctrl + S`. Contrôler la même fiche et la même image. Réaliser une seconde prise avec le bouton. Annuler la sortie pendant une modification et contrôler la conservation du brouillon. Ouvrir la démo séparément, puis revenir au vrai profil.

**Preuve attendue.** Relevé compact avant/après des deux bases et du dossier de travail, échecs compris. Donner le chemin de réouverture et les limites de récupération encore présentes.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer `.\MaCapture.ps1` sur le profil de recette. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-003.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-003_recette_Dot.md`, contrôle son SHA distant et décide de la correction ou du passage à [MC-004](MC-004-dessin-et-texte-libre.md). Aucune intervention sur ZI.
