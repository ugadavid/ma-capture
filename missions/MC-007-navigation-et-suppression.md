# MC-007 — Protéger le travail et confirmer la suppression

**Cible proposée** `alpha-0.1.7.0` · Windows `0.1.7.0` · **Entrée** GO de Dot sur [MC-006](MC-006-fiche-documentaire.md).

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

Consolider les protections déjà actives depuis MC-002/003. Centraliser la décision de quitter un travail en réutilisant la modale G-03P et les contrôles du catalogue. Raccorder les futurs parcours de reprise et ZIP au même mécanisme.

[002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [003 · Stockage](../docs/conception/003-architecture-et-modele-de-donnees.md) · [004 · Intégrité](../docs/conception/004-integrite-sauvegardes-et-cas-limites.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-03](../docs/graphisme/03-editeur.png) · [G-03P](../docs/graphisme/03-editeur-popup.png) · [G-04](../docs/graphisme/04-bibliotheque-mosaique.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

1. Pour toute transition destructive (fermeture, Alt + F4, retour bibliothèque, autre fiche, nouvelle capture), vérifier le travail courant, y compris le dernier champ encore actif. Sans changement, passer directement. Avec changement, garder l’image visible derrière la modale. Respecter ordre, contraste, marges, focus visible et retour clavier de G-03P.
2. **Enregistrer** poursuit exactement une fois après vérification de la fiche et de ses liens. En cas d’échec, garder l’éditeur et le provisoire. **Ne pas enregistrer** abandonne explicitement le travail concerné, conserve la dernière fiche archivée et poursuit. **Annuler** reste sur le travail courant, données, image, zoom et contexte intacts. Échap ou fermeture de la modale sans décision doit être sans perte.
3. Distinguer abandon d’un brouillon et suppression d’une capture archivée. Depuis les commandes prévues, confirmer la suppression d’une seule fiche. Annuler préserve tout. Après confirmation seulement, supprimer l’image puis la fiche avec ses liens `CaptureTags`. Conserver tags et catégories partagés. Traiter un échec intermédiaire honnêtement et préparer le témoin pour MC-011.
4. Empêcher les doubles actions pendant une écriture. Une action de suppression ou un clic répété ne doit pas viser l’élément suivant après rafraîchissement. Les sélecteurs Windows de fichiers restent natifs.

## Recette sur Windows

**Repères du document 005** · EX-10, EX-25 à EX-26, EX-44, EX-49, EX-51 à EX-54, EX-65 · UX-05 à 08 et 17, INT-08 à 10 et 14 (interruption), REC-07, 08 et 14. Vérifier ici la partie livrée des critères transversaux, puis leur totalité en MC-014.

- **Codex** croise nouvelle prise et fiche modifiée avec les trois choix sur les différents départs. Inclure échec d’enregistrement avant fermeture, seconde demande rapide et incident entre les deux suppressions. Contrôler le nombre de transitions, les bases et les provisoires. Maintenir un témoin indépendant qui partage les tags.
- **Dot** provoque la modale depuis une modification textuelle puis graphique. Rejouer les trois choix, dont Annuler pendant une nouvelle prise, puis une sortie sans modification. Demander la suppression, annuler, rouvrir, redemander et confirmer. Vérifier la survivance du témoin et comparer la modale à G-03P.

**Preuve attendue.** Publier un tableau départ / décision / écran obtenu / données restantes. Distinguer les trois issues de navigation, la panne et la suppression. Montrer le focus clavier.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer `.\MaCapture.ps1` sur le profil de recette. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-007.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-007_recette_Dot.md`, contrôle son SHA distant et décide de la correction ou du passage à [MC-008](MC-008-bibliotheque-mosaique-et-liste.md). Aucune intervention sur ZI.
