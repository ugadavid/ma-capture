# MC-012 — Sauvegarder et restaurer la bibliothèque

**Cible proposée** `alpha-0.1.12.0` · Windows `0.1.12.0` · **Entrée** GO de Dot sur [MC-011](MC-011-reprise-et-controle-au-demarrage.md).

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

La cohérence de la paire de bases et la reprise ont été éprouvées en MC-011. Ajouter les deux opérations manuelles dans l’interface existante, avec les sélecteurs de fichiers Windows et les confirmations G-03P. Les essais ne touchent que des profils de recette identifiés.

[002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [003 · Stockage](../docs/conception/003-architecture-et-modele-de-donnees.md) · [004 · Intégrité](../docs/conception/004-integrite-sauvegardes-et-cas-limites.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-03P](../docs/graphisme/03-editeur-popup.png) · [G-04](../docs/graphisme/04-bibliotheque-mosaique.png) · [G-05](../docs/graphisme/05-bibliotheque-liste.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

1. Avant sauvegarde ou restauration, résoudre tout travail en cours par les trois choix habituels. Une annulation ou un échec d’enregistrement interrompt la suite. Expliquer qu’une restauration remplace la bibliothèque courante par celle du ZIP. Demander une confirmation explicite avant tout remplacement.
2. **Sauvegarder.** Suspendre les écritures de l’application pendant les deux copies SQLite cohérentes, y compris si un journal est actif. Utiliser une méthode adaptée à SQLite. Le ZIP contient les deux bases stables, sans provisoires, journaux de diagnostic ni historique supplémentaire. Vérifier l’archive terminée et les deux copies rouvertes avant succès. Préserver une archive précédente si création ou contrôle échoue.
3. **Restaurer.** Examiner l’archive dans un espace temporaire isolé. Accepter les deux fichiers attendus sans ambiguïté. Contrôler leur lisibilité, le schéma courant et la cohérence de la paire avant de toucher aux bases actives. Refuser toute archive invalide, incomplète ou contenant des entrées dangereuses. Aucun remplacement partiel, conversion d’ancien schéma, cloud ou planification.
4. Fermer les accès, maîtriser les fichiers auxiliaires SQLite, puis remplacer les deux bases comme un ensemble. Prévoir le minimum nécessaire pour retrouver la paire antérieure si la seconde substitution échoue et éviter tout démarrage sur un mélange après interruption. Résoudre cet état avant la réconciliation. Rouvrir, vérifier, relancer le contrôle ordinaire, rafraîchir la bibliothèque et rétablir les accès même après échec.

## Recette sur Windows

**Repères du document 005** · EX-51 à EX-59, EX-65 · INT-11 à 13, UX-17, REC-14. Vérifier ici la partie livrée des critères transversaux, puis leur totalité en MC-014.

- **Codex** crée deux bibliothèques témoins A et B distinctes. Sauvegarder A, modifier les fiches, restaurer A et comparer les enregistrements, liens, originaux, annotations et favoris. Rejouer depuis B avec ZIP incomplet, dupliqué, corrompu ou paire incohérente. Provoquer un échec de copie puis un arrêt entre substitutions. Vérifier les deux bases actives à la relance et l’absence de nettoyage destructeur sur une paire mixte.
- **Dot** sauvegarde pendant une édition non enregistrée. Essayer les trois choix. Rouvrir l’archive dans un profil de recette distinct, annuler le remplacement puis le confirmer. Vérifier dans l’application une prise annotée et ses tags après redémarrage. Présenter un ZIP invalide et constater que les témoins actuels restent lisibles.

**Preuve attendue.** Tableau A/B des états avant, après et à la relance, contrôles indépendants des deux bases et messages réels. Ne publier ni archive, ni base, ni données binaires de recette.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer `.\MaCapture.ps1` sur le profil de recette. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-012.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-012_recette_Dot.md`, contrôle son SHA distant et décide de la correction ou du passage à [MC-013](MC-013-raccourci-global.md). Aucune intervention sur ZI.
