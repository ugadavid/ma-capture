# MC-011 — Reprendre après une interruption

**Cible proposée** `alpha-0.1.11.0` · Windows `0.1.11.0` · **Entrée** GO de Dot sur [MC-010](MC-010-export-et-presse-papiers.md).

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

Compléter les protections livrées en MC-002/003/007. S’appuyer sur les témoins d’écriture interrompue et de suppression incomplète. Le démarrage doit savoir distinguer un brouillon récupérable, un reliquat après succès et un orphelin ordinaire.

[002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [003 · Stockage](../docs/conception/003-architecture-et-modele-de-donnees.md) · [004 · Intégrité](../docs/conception/004-integrite-sauvegardes-et-cas-limites.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-01](../docs/graphisme/01-splash.png) · [G-02](../docs/graphisme/02-bandeau.png) · [G-03](../docs/graphisme/03-editeur.png) · [G-03P](../docs/graphisme/03-editeur-popup.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

1. Au lancement, sous instance unique, examiner le provisoire **avant** tout nettoyage. Distinguer PNG neuf et JSON de modification d’une fiche existante par `capture_id`. Prendre le dernier JSON valablement écrit. Une écriture interrompue ou un fichier illisible ne justifie jamais d’écraser une prise récupérable.
2. Confirmer l’ouverture des deux bases et la lecture fiable des identifiants. Une base inaccessible ne vaut pas une base vide. Pour le PNG, vérifier en priorité l’ID provisoire et la correspondance de contenu, puis le SHA-256 parmi les seuls BLOB orphelins. Ni parcours du disque, ni relecture ou hachage général des originaux. En cas d’égalité ou d’ID réutilisé, ne jamais rattacher le brouillon à une autre fiche sur la seule foi d’un SHA ou d’un ID douteux.
3. Protéger l’image correspondante et la réutiliser à la validation. Si la fiche a été entièrement enregistrée avant l’arrêt, le vérifier puis retirer le seul reliquat sans doublon. Une modification plus récente encore en attente reste récupérable. Pour une ancienne fiche, recharger son original et appliquer uniquement les valeurs de travail.
4. Supprimer silencieusement les images réellement orphelines non protégées, les fiches sans image et leurs liens, en conservant les valeurs partagées. Aucune purge sur diagnostic incertain. Refaire le contrôle pour montrer la stabilité. Raccorder le splash aux vraies étapes, sans bouton, pause ni résultat inventé.
5. Présenter l’image récupérée derrière G-03P. Enregistrer finalise une seule fois, Ne pas enregistrer abandonne le travail concerné, Annuler laisse l’image ouverte avec ses moyens de reprise. Après un lancement ordinaire, afficher le bandeau automatiquement.

## Recette sur Windows

**Repères du document 005** · EX-40 à EX-52, EX-61, EX-65 · UX-09, 10 et 17, INT-01 à 10 et 14, REC-09 à 11 et 14. Vérifier ici la partie livrée des critères transversaux, puis leur totalité en MC-014.

- **Codex** couvre INT-01 à 10 et 14 sur profils jetables. Interrompre le processus avant et après chaque écriture durable, entre BLOB et fiche, après validation avant purge, pendant édition d’une fiche et entre suppressions. Refaire chaque reprise puis une seconde relance. Inclure ID absent, SHA identiques, JSON tronqué, échec de lecture d’une base et orphelins mixtes. Vérifier ce qui survit, ce qui disparaît et le volume de lectures.
- **Dot** produit sa propre nouvelle prise puis une modification archivée. Interrompre uniquement son processus de test après écriture du provisoire. Vérifier la réouverture visible, les trois choix sur des essais distincts et la relance suivante. Réutiliser ensuite un jeu de panne contrôlé pour le cas entre inserts. Distinguer arrêt réel, panne injectée et lecture du rapport.

**Preuve attendue.** Matrice interruption / fichiers et enregistrements avant / décision / après deux relances. Fournir un visuel de reprise, une preuve du nettoyage silencieux et la dernière étape vérifiée lors d’un défaut d’accès.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer `.\MaCapture.ps1` sur le profil de recette. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-011.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-011_recette_Dot.md`, contrôle son SHA distant et décide de la correction ou du passage à [MC-012](MC-012-sauvegarde-et-restauration-zip.md). Aucune intervention sur ZI.
