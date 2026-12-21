# MC-002 — Capturer une zone, une fenêtre et un écran

**Cible proposée** `alpha-0.1.2.0` · Windows `0.1.2.0` · **Condition de lancement** MC-001 acceptée par David, puis réception par Dot du feu vert global.

Lire [le mandat et les règles communes](README.md) et [AGENTS.md](../AGENTS.md). Dot confie uniquement cette mission à Codex sur **CODEX_VM** après synchronisation de `origin/main` et vérification de la version et du SHA d’entrée.

## Point de départ

David a validé l’identité graphique de [MC-001](../reports/MC-001_recette_Dot.md) sur `alpha-0.1.1.0`. La [révision de recette](https://github.com/ugadavid/ma-capture/commit/1b591bc3d65222ba43cc917d247fd03d749297dc) sert de témoin. Reprendre le bandeau WPF, `Workshop.cs`, `Editor.cs` et la navigation existante. Le mode normal doit maintenant produire ses propres pixels. Garder `-Demo` isolé avec ses dix exemples.

[001 · Vision](../docs/conception/001-vision-et-perimetre.md) · [002 · Ergonomie](../docs/conception/002-parcours-utilisateurs-et-ergonomie.md) · [003 · Stockage](../docs/conception/003-architecture-et-modele-de-donnees.md) · [004 · Intégrité](../docs/conception/004-integrite-sauvegardes-et-cas-limites.md) · [005 · Recette](../docs/conception/005-exigences-et-criteres-de-validation.md)

[G-02](../docs/graphisme/02-bandeau.png) · [G-03](../docs/graphisme/03-editeur.png) · [G-03P](../docs/graphisme/03-editeur-popup.png) · [Prototype](../docs/graphisme/ma-capture-prototype.html) · [Guide](../docs/graphisme/guide-des-ecrans-ma-capture.md)

## Travail demandé à Codex

1. Au lancement, laisser Rectangle présélectionné. À la demande explicite, permettre un rectangle tracé dans les deux sens, le choix d’une fenêtre et le plein écran. Masquer les surfaces de Ma Capture avant la prise de vue. Respecter les coordonnées physiques, les bords et la mise à l’échelle. Documenter le périmètre réellement éprouvé sur la VM.
2. Restituer l’état de départ sur Échap ou abandon. Une sélection vide, une cible disparue ou une acquisition ratée ne crée aucune fiche. Distinguer annulation volontaire et échec technique. Aucun déclenchement automatique, import, collage entrant ou raccourci global.
3. Écrire et vérifier le PNG original dans un dossier de travail local persistant du profil (`travail/capture-en-cours.png`) **avant toute édition**. Vérifier décodage, dimensions et correspondance à la prise. Ouvrir directement G-03, date de prise et titre automatique modifiable, sans demander un nom de fichier. Signaler toute impossibilité de protéger la prise et garder ce qui est récupérable.
4. Un seul travail en cours. Tant que l’archivage est absent, empêcher une transition qui écraserait le PNG, y compris à la relance. Offrir de rester ou d’abandonner explicitement avec le style G-03P. Si Enregistrer est affiché avant MC-003, l’indiquer indisponible. Aucune sauvegarde fictive en mode normal. Avancer le strict nécessaire de la protection si besoin.
5. **Défaut confirmé par David.** Dans `DemoGestures.cs`, une sélection seule appelle `ChangeMarks` au relâchement. Distinguer sélection et changement effectif de géométrie. Un clic ou un déplacement dont le résultat est identique conserve le statut initial, l’historique et la pile Rétablir. Conserver le statut modifié d’un vrai brouillon. Garder ce contrat pour MC-004/005. Le libellé « Commentaire » reste admis dans la simulation.

## Recette sur Windows

**Repères du document 005** · EX-01 à EX-05, EX-10, EX-32, EX-40, EX-51, EX-60 · UX-01 (capture), REC-01. Vérifier ici la partie livrée des critères transversaux, puis leur totalité en MC-014.

- **Codex** utilise une mire locale fictive aux angles colorés et deux fenêtres identifiables. Contrôler les dimensions et des pixels repères indépendants pour chaque mode, l’absence du bandeau et du cadre de sélection, puis la correspondance PNG/éditeur. Essayer aussi une destination non inscriptible et une relance avec PNG en attente. Tester les conversions à 100 % et 150 % au banc si la VM ne permet qu’une échelle.
- **Dot** déplace sa propre fenêtre témoin et réalise les trois prises depuis le vrai bandeau. Annuler une sélection, tenter une seconde prise avec la première en attente et vérifier les octets conservés. Comparer G-02/G-03. Confirmer l’absence de toute prise en démo.
- **Rectangle rouge** dans `-Demo` → Bibliothèque → Mon Bureau — Commandes → Sélection. Cliquer sur le cadre sans bouger et retourner à la bibliothèque. « Capture enregistrée » doit rester affiché avant de partir, sans dialogue. Déplacer réellement le rectangle, vérifier l’avertissement, annuler la sortie et contrôler l’objet déplacé. Refaire le clic simple après une annulation de déplacement, puis vérifier Rétablir.

**Preuve attendue.** Montrer les trois résultats sur contenu fictif, les dimensions attendues et lues, le témoin d’annulation et les deux états du rectangle. Garder le PNG de travail hors Git.

## Clôture

Actualiser l’aide F1 et le diagnostic concernés. Vérifier l’effet réel, le message et la trace (`success`, `cancelled`, `error` selon le cas). Nettoyer les seuls essais identifiés, restaurer les réglages et relancer `.\MaCapture.ps1` sur le profil de recette. Renseigner « Environnement de développement ».

Codex publie ses livrables et `reports/MC-002.md` par commit et push sur `origin/main`, même en cas de résultat partiel ou négatif. Vérifier le SHA distant et le lien du rapport, puis s’arrêter. Dot teste indépendamment la même construction, publie `reports/MC-002_recette_Dot.md`, contrôle son SHA distant et décide de la correction ou du passage à [MC-003](MC-003-stockage-et-enregistrement.md). Aucune intervention sur ZI.
