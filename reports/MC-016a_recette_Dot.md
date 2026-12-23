# MC-016a — Recette indépendante Dot

**23 décembre 2026 · Verdict GO pour la recette de David — réserve MC-016 levée sur CODEX_VM.** L'animation de la mosaïque est conservée. Aucun changement de produit par Dot, aucun passage sur Zenith Ice.

## Environnement de développement et construction

CODEX_VM, Windows 11, écran réel 1920 × 1080, DPI 96 (100 %), fenêtre normale 1198 × 730 à (361,151). Jeux exclusivement fictifs. Mission [MC-016a](../missions/MC-016a-survol-mosaique.md) ; entrée `a2a8225067058e55a825164e4d77f90a8468ebaa` ; ancienne construction `111840d40042f61cf92839164b9f0c8733c41c63` ; nouvelle construction **`6bc54d6b0e2cf070f389680337a9a7d344ea119c`**. [Rapport Codex et complément du banc](MC-016a.md) publiés, SHA distant vérifié `3f7fafe7f0462af3b6e2d57dd47748d07db93405`. Le complément ne change que le banc et le rapport, pas le produit ni le Setup.

La correction dans `src/Library.cs` maintient l'emprise de détection fixe et translate le visuel intérieur de deux unités WPF ; marge haute réservée pour éviter le rognage, repères de navigation maintenus. Le diff produit reste ciblé : pas de modification du schéma, pas de migration, pas de journalisation de chaque survol.

## Mesures indépendantes sur le véritable programme installé

J'ai installé 16.0 puis 16.1 et exécuté `tests/Mire.ps1 -Installe -Survol` avec deux profils inédits distincts. Même jeu de 64 fiches, mêmes positions, même écran et même fenêtre, défilement 760, même étoile (1068,655,30,28) ; mesure après stabilisation 1,2 s. Les chiffres indiquent le temps CPU du processus / temps écoulé, pas la charge globale de la machine.

| Situation | 16.0 | 16.1 |
|---|---:|---:|
| Repos (1098,728) | 46,875 / 4008 ms | 93,75 / 4013 ms |
| Intérieur (1098,716) | 0 / 4014 ms | 15,625 / 4013 ms |
| Entrée au bord inférieur (1098,722) | 3812,5 / 4009 ms | 0 / 4000 ms |
| Défilement à pointeur fixe (1098,722) | 3828,125 / 4008 ms | 15,625 / 4015 ms |

Les deux déclenchements consommaient environ 95 % d'un cœur logique ; après correction, aucune augmentation mesurée au bord et environ 0,4 % lors du défilement. Ce sont des mesures locales, pas une promesse de CPU nul en toutes circonstances. 64 fiches retrouvées dans les deux vues ; codes de retour 0.

## Rendu visible et gestes

Captures de la 16.1 installée, même cadrage, sans données personnelles : [repos](MC-016a-Dot/repos.png), [survol au bord](MC-016a-Dot/bas.png), [sortie](MC-016a-Dot/sortie.png), [défilement sous pointe immobile](MC-016a-Dot/defilement.png). Comparaison visuelle et lecture de pixels Pillow : à x=737 dans la capture, la bordure y=571 au repos (#e2e5f0) se déplace à y=569 (#bcb0ec), et revient à y=571 à la sortie. Défilement : y=569 également. Le crop de la grille de repos et de sortie est identique pixel à pixel (0,160,1198,730). Entre 16.0 et 16.1, repos et survol à l'intérieur sont identiques pixel à pixel dans le crop comparable (205,164,1163,649). Pas de rognage ni saut observé. La réduction de CPU n'est pas obtenue en supprimant l'effet.

J'ai rejoué les 30 contrôles de gestes sur le vrai EXE installé, profil différent (64 fiches) : aucun déclenchement dans les débordements haut/bas, l'intervalle ou le coin ; la voisine ouvre uniquement la fiche 9 ; miniature, titre, double-clic en bas, menu et clavier atteignent chacun une seule fois la fiche 26 ; étoile : uniquement la 26 devient favorite, ancre inchangée ; menu de démonstration ouvre une fois la fiche 1. Code 0. Les trois jeux fictifs vérifiés en SQLite : 64 paires et BLOB valides par profil, SHA conformes, contrôles d'intégrité et de clés étrangères sans anomalie, aucun travail provisoire résiduel. Les jeux ont ensuite été supprimés.

## Banc WPF : transparence sur les essais

Premier rejeu indépendant, 66 contrôles, puis échec (zéro entrée/sortie au bord). Les mesures sur l'application installée étaient déjà concluantes. J'ai demandé à Codex d'investiguer le banc sans reconstruire le produit. Il a reproduit la même signature avec un popup interceptant la souris, ainsi qu'un autre faux échec en démarrant déjà au bord ; la cause exacte du premier passage n'est pas prouvée. Le banc renforcé atteste désormais la fenêtre au premier plan et sous la pointe, l'état initial et la stabilité sans supprimer de contrôle. Deux passages Codex à 109 contrôles.

Mon premier rejeu après ce changement a de nouveau échoué après 66 contrôles, cette fois explicitement **la bonne fenêtre n'était ni au premier plan ni sous le pointeur**. J'ai relancé le même exécutable de tests, depuis un nouveau répertoire isolé avec les références graphiques, via un processus Windows séparé : **109 contrôles, code 0**. Fenêtre de test = premier plan = cible au départ ; à (1099,728) repos attesté, à (1099,722) une seule entrée, zéro sortie avant le retrait, puis une seule sortie et retour au repos. Idem lors du défilement avec la pointe fixe. Tests de navigation, 64 fiches et recherche, absence de lecture d'original durant les bascules, échec simulé et contrôles de diagnostic inclus. Aucune modification du produit ou des assertions par Dot. Les deux échecs du banc restent consignés localement ; les journaux bruts ne sont pas publiés.

## Livraison, données et relance

Deux vraies installations silencieuses successives 16.0 puis 16.1, codes 0, aucun lancement automatique, raccourcis Bureau/Démarrer contrôlés. Les deux bases témoins du profil local (catalogue et images) ont conservé exactement leurs SHA-256 avant/après, y compris après nettoyage. Les vrais choix interactifs, installation neuve et mise à jour, sont détaillés dans le rapport Codex ; je n'ai pas rejoué toutes leurs combinaisons puisque le sujet est ciblé. L'application a été relancée après nettoyage dans un quatrième profil fictif inédit : bibliothèque vide opérationnelle, Nouvelle capture visible, les quatre rubriques F1 présentes ; l'aide affiche alpha-0.1.16.1 et SHA de construction exact. Fermeture constatée, dernier profil fictif nettoyé, preuves utiles conservées. Pas de modification des bibliothèques ni de la configuration personnelle.

Livraison privée : `C:\Users\codex\Documents\Livraisons\MaCapture-alpha-0.1.16.1-ZI\`.

- Setup : 65 769 095 octets ; SHA-256 `C6AAED5F8B3FD9F5813124C9550EB3928DC6243D6609BC80E8827DFD3423E896`.
- Exécutable installé : `B9AE4C0D631DDEF4ED84788A82E2A6EEB9947DE1351BF43E02CC4511A12E794D`.
- DLL installée : `232BFCD29F6010144B140F2A2589AB608CD758FDBC344E3D06774CAA5BA42B30`.
- Les quatre entrées de SHA256SUMS.txt et les deux empreintes du manifeste ont été revérifiées. Aucun Setup ni journal brut sur GitHub.

**Limites :** la petite animation, les gestes et le CPU ont été contrôlés à 100 % sur le véritable écran de CODEX_VM, pas aux autres facteurs d'échelle ni aux trois écrans physiques de Zenith Ice. David garde cette recette personnelle. Pas de campagne de non-régression exhaustive sans rapport avec le correctif. Aucune mission suivante lancée.

**Statut : Terminé.**
