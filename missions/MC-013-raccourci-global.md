# MC-013 — Rappeler le bandeau depuis Windows

**Cible proposée** `alpha-0.1.13.0` · Windows `0.1.13.0` · **Entrée** GO de Dot sur [MC-012](MC-012-sauvegarde-et-restauration-zip.md).

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

L’instance unique connaît le bandeau et les travaux non enregistrés. Brancher le rappel global sur le même parcours. Le raccourci doit être utilisable pendant que David travaille dans un autre logiciel Windows.

[001 · Vision](../docs/conception/001-vision-et-perimetre.md) · [002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [004 · Intégrité](../docs/conception/004-integrite-sauvegardes-et-cas-limites.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-01](../docs/graphisme/01-splash.png) · [G-02](../docs/graphisme/02-bandeau.png) · [G-03P](../docs/graphisme/03-editeur-popup.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

1. En mode normal, réserver `Ctrl + Alt + C` tant que l’instance active fonctionne. Libérer à la fermeture. Conserver `Win + Maj + S` et les raccourcis des autres applications. Aucun remplacement d’une réservation existante, démarrage automatique, service ou personnalisation V2.
2. Hors focus, afficher ou rappeler le bandeau compact de l’instance existante sans déclencher de capture. Au premier lancement, Rectangle est proposé. Une répétition ou une seconde invocation ne crée ni fenêtre surnuméraire, ni processus persistant supplémentaire, ni prise fantôme.
3. Préserver l’éditeur, les saisies et la bibliothèque. Montrer le bandeau ne doit pas abandonner le travail. Avant une prise qui remplacerait le brouillon, passer par G-03P. Respecter les dialogues en cours, les opérations de restauration, les sélections et l’instance occupée. Ne jamais contourner une modale.
4. Sur conflit de réservation, avertir discrètement, garder le bandeau manuel et indiquer l’état réel dans F1. Distinguer l’échec de réservation, le rappel réussi et l’annulation de la sélection. Aucun enregistrement de frappes ou de titre de fenêtre. La démo et les outils de recette ne doivent pas bloquer le raccourci du produit.

## Recette sur Windows

**Repères du document 005** · EX-02, EX-10, EX-51, EX-53 à EX-54, EX-60 à EX-62 · UX-05, UX-16, REC-01, 11 et 12. Vérifier ici la partie livrée des critères transversaux, puis leur totalité en MC-014.

- **Codex** reproduit une combinaison déjà réservée avec un outil de test local identifié, constate le refus, ferme cet outil et vérifie la réservation au lancement suivant. Tester répétition, fermeture, deuxième instance, reprise depuis une fenêtre masquée et rappel pendant un dialogue. Mesurer instances, fenêtres, état du brouillon et absence d’écriture de capture.
- **Dot** donne le focus au Bloc-notes, rappelle le bandeau, attend puis choisit explicitement une zone. Recommencer depuis une fiche modifiée, annuler le départ et retrouver le texte intact. Vérifier que `Win + Maj + S` reste disponible sur la VM, quitter son sélecteur sans capture. Refaire le conflit et vérifier l’usage manuel. Signaler toute interception par la session distante.

**Preuve attendue.** Relever les fenêtres et processus avant/après, le résultat de la réservation, la vérification hors focus et le fonctionnement après libération. Distinguer le clavier réel des appels simulés.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer `.\MaCapture.ps1` sur le profil de recette. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-013.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-013_recette_Dot.md`, contrôle son SHA distant et décide de la correction ou du passage à [MC-014](MC-014-installateur-et-recette-finale.md). Aucune intervention sur ZI.
