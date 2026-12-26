# BAS-001 — À un pixel près · Recette indépendante Dot

26 décembre 2026 · CODEX_VM · **Iris : couverture accrue, une famille de défauts du validateur confirmée, aucune correction produit. Basile : à mieux guider ; gain de temps non établi.**

**Meilleur cas Basile : B06.** Depuis (60,40), sortir à gauche et en bas (-10,120) d'un écran 100×100 doit donner (0,40,60,60). Un seul bord correctement borné donnerait 70 de large ou 80 de haut. **Erreur instructive : E04**, le modèle calcule correctement le rognage mais accepte à tort le déplacement d'une fenêtre. Codex a prolongé cette idée par une reproduction distincte ; mon témoin D2 avait isolé indépendamment le même risque avant tout appel à Basile. Ne pas attribuer le défaut au modèle ni compter cette coïncidence pour deux bogues.

| Mesure | Verdict |
| --- | --- |
| Délégation | 7 appels en série, 5 lots terminés (30/30), 2 échecs terminaux de B puis clarification ; 5 réponses `review`, aucune manquante. |
| Tri | 6 retenues telles quelles, 16 retouchées (y compris complétées), 6 couvertes/doublons, 2 rejetées. 22 nouveaux cas actifs sur 30, plus 1 calibration et 1 reproduction isolée Codex. |
| Iris | 132 OK au banc normal, 132 après nettoyage ; défaut d'égalité des portions rognées répliqué par deux entrées distinctes ; réel 1 écran : capture et annulation/refus contrôlés. |
| Basile | Aide à énumérer les risques, notamment le raccord triple et le franchissement des deux axes ; 20 % des propositions directement exploitables, pas un oracle de test. |
| Temps | 986,4 s service cumulées, 270 s de génération des 5 réponses abouties ; 21 min 44 jusqu'à la vérification distante Codex ; activité Codex estimée à 7 min 35, non mesurée au chronomètre par tâche. |
| Décision | **À mieux guider**. Tests à entrées numériques typées, 3–6 cas courts, calcul et verdict séparés ; validation humaine/automatisée avant intégration. Gain non établi ; aucune économie en coût/crédit revendiquée. |

## Environnement de développement et contrôle des sources

Entrée du mandat : `95d624b3aa895854ee9b59f52ea67922db305992` après fetch/avance rapide de `dfdc3d5`. Remise CodeX : [`f3cce273afc8ea9a9b13e9dc8147dfc18b8526b7`](https://github.com/ugadavid/ma-capture/commit/f3cce273afc8ea9a9b13e9dc8147dfc18b8526b7), `HEAD`, `origin/main` et `git ls-remote origin refs/heads/main` concordants, copie propre. Diff : trois fichiers seulement (`tests/Bas001.cs`, `tests/Recette.cs`, `reports/BAS-001.md`), 244 insertions, aucune assertion existante supprimée. `git diff --check` sans erreur ; aucun diff `src`, installateur, global.json ou lanceur. Base produit identique au SHA d'entrée. Windows 11 / CODEX_VM, SDK .NET 10.0.404, écran physique VM DISPLAY1 1920×1080, DPI 96 confirmé dans le banc ; version réelle alpha-0.1.16.1, F1 SHA de construction `6bc54d6b0e2cf070f389680337a9a7d344ea119c`. Pas d'installation, pas de migration, pas de configuration d'affichage, système ou réseau, aucun accès Zenith Ice.

## Rejeu et témoins réservés

Depuis la racine :

```powershell
dotnet run --project tests -c Release -p:UseSharedCompilation=false
dotnet run --project tests -c Release -p:UseSharedCompilation=false -- --bas001-deplacement
```

Normal : sortie 0, 29,98 s ; toutes les nouvelles assertions A/B/C/D/E et calibration passent. Reproduction : sortie 1 attendue (6,15 s), fenêtre stable acceptée puis déplacement d'un pixel également accepté à tort, rectangle `0;50;1600;100` inchangé. Le code de production est strictement le même que sur la base de départ : la reproduction concerne le validateur préexistant, pas une régression BAS-001.

Témoins calculés à l'écart de Codex avant les réponses, 20:32:09–20:32:23 UTC (14 s écoulées de calcul/préparation manuelle, hors lecture préalable, transcription et exécution). Vérifiés dans un petit projet temporaire hors dépôt, assembly `Recette` avec référence au vrai `src/MaCapture.csproj`, pas de recopie des algorithmes. Rejeu 7,06 s ; 9 contrôles OK, 1 écart volontairement visible :

| Témoin | Attendu calculé | Constat |
| --- | --- | --- |
| D1 : A (-1301,-901,1301,901) à 150 %, B (-1301,0,1301,701) à 100 % ; départ (-1298,-897), arrivée (-1293,20) | (-1298,-897,5,897), cadre (2,8/3,10/3,598) : frontière y=0, largeur 5 | `At`, `Region`, `Zone`, `Frame`, `Validate` concordent ; tolérance 10^-9 DIP. Rectangle décalé à x=-1297 avec même taille distinct de l'attendu. |
| D2 : A (-800,100,800,600) à 125 % ; B (0,100,1200,900) 100 % ; clic (-20,160), fenêtre (-30,150,100,40), handle 42 ; après redimensionnement à largeur 120 | portion (-30,150,30,40), cadre (616,40,24,32). Stable : accepte. Modifiée : refus EX-01 même si portion identique. | Stable conforme, mais `Validate` accepte aussi le redimensionnement et renvoie la même portion. Même mécanisme que déplacement Codex, pas deuxième défaut indépendant. |
| D3 : A (-701,-200,701,500) à 200 %, B (0,100,801,600) à 150 % | (0,99) vide ; (0,100) B ; (-1,99) A. | Trois décisions exactes. |

D2 code minimal de reproduction (dans un assembly ami `Recette` WPF, `using static MaCapture.ScreenCapture; using System.Windows;`) :

```csharp
Display a = new(11, new(-800,100,800,600),1.25);
Display b = new(12, new(0,100,1200,900),1);
Display[] s = [a,b]; Pixel p = new(-20,160);
Int32Rect avant = new(-30,150,100,40), apres = new(-30,150,120,40);
var sel = new Selection(s,p,a.Zone(2,p,p,avant),42);
Console.WriteLine(sel.Validate(s,42,avant)); // portion attendue
Console.WriteLine(sel.Validate(s,42,apres)); // même portion, aurait dû refuser
```

Le validateur compare la portion clippée et le handle, pas les bornes intégrales de la fenêtre. La sélection compare également le cadre rogné lors de la confirmation. EX-01 dit de refuser une cible modifiée. Si la règle devait en réalité ne concerner que la portion visible, il faudrait l'arbitrer explicitement ; le déplacement de 1 px est important puisque le contenu lui-même peut se décaler. Aucun PNG erroné d'une fenêtre déplacée n'a été observé matériellement ; le défaut est confirmé avant lecture, pas une preuve de perte de données réelle. Aucun correctif dans cette mission.

## Contrôle des propositions et tri

J'ai relu les cinq réponses brutes locales (bonsai b13681, `review`, non tronquées), ainsi que les deux réponses terminales B (`error`, service 152 et 151,1 s). Pas de resoumission de succès, pas de code généré exécuté. Les détails et requêtes restent hors Git. Les quatre catégories exclusives du rapport Codex concordent avec les données et le diff. Recalculs indépendants des points litigieux, sans reprendre les sorties du moteur :

- A01 : x=0 exclut G, y=0 exclut H ; P contient (0,0). A04 : x=1600 exclut P et H, D commence à y=100, donc (1600,0) vide. A03/A05/A06 déjà couverts ; leur réponse n'est pas fausse pour autant.
- B01 : différences absolues 60 dans les deux axes. B02–B05 : un axe nul, donc vide malgré la largeur/hauteur calculée par Basile. Les décalages de 10 introduits par Codex produisent exactement (0,50,50,10), (50,50,50,10), (50,0,10,50), (50,50,10,50). B06 sans corrections est exact mais le lot simplifié n'éprouve plus un raccord entre deux moniteurs : ne pas survendre son apport.
- C02/C03 : zéro sur un axe, refus ; C04 : (100,100) vers (101,101), un pixel intérieur. C05 : dernier pixel (1599,899) est dans la zone demi-ouverte 1600×900 ; contrôle physique distinct d'un geste. C06 : son rectangle physique de l'avant-dernier pixel est valide en soi, mais pas de positions de souris ; rejet de la proposition de geste, pas de son arithmétique. Aucun test qui fige une convention non donnée. C01 déjà couvert.
- D01 : départ physique décalé localement d'un pixel, division par 1,25 donne (0,8;0,8;959,2;1279,2). D03 : 2/3 local sur chaque axe, 1798/3×1066 DIP. D04 : derniers pixels inclus, 900/1,5=600, 1600/1,5=3200/3 ; les extrémités ont été ajoutées par Codex. D05 : 1/2,1/2,799,5,449,5. D02 : impossible d'atteindre les deux bords y=-100 et 1499 du portrait G dans un geste qui finit sur P (y=0..899) ; rejet du geste, non du calcul de taille. D06 vide, déjà couvert. D01/D03/D05 restent des tests de rectangles physiques, pas des gestes inventés.
- E01/E02 : fenêtre [-100,1600[ en X, [0,500[ en Y : sur G largeur 100, sur P largeur 1600. Le modèle a mis la fenêtre entière dans le champ pixels bien que le calcul d'intersection soit correct. E03 : H plein écran physique (0,-900,1600,900), pas 800×450. E04 : après x=1 il reste 1599 colonnes sur P, mais la règle exige un refus, non le recalage. E05 : retrait d'écran = configuration différente. E06 : échelle seule change la conversion DIP, pas les pixels physiques ni leur étendue ; refus correct pour une justification à corriger.

Les 6 T sont A01/A02/A04/B01/B06/E03. Les 16 C ne sont pas 16 erreurs arithmétiques : elles comprennent les entrées absentes ou mal typées. Le modèle fournit des pistes exploitables mais la majorité requiert un contrôle et une transformation. E04 a alimenté la réflexion de Codex, sans produire le cas de déplacement invisible correct. D2 prouve aussi qu'une réflexion manuelle retrouve ce mécanisme sans Basile. 986,4 s ≈ 16 min 26 de service, dont 270 s ≈ 4 min 30 de génération aboutie. Temps actif estimé Codex et attente se chevauchent avec le tri/intégration ; ne pas additionner. 14 s de préparation des trois témoins: échantillon beaucoup trop petit, difficulté et phases différentes des 30 propositions. Ma recette indépendante a duré plusieurs minutes, incluant la lecture des réponses, des tests, les essais de mire et le nettoyage ; aucun chrono actif exhaustif isolé. **Gain non établi.**

## Geste réel, diagnostic, limites

J'ai utilisé le véritable EXE de développement 16.1 ouvert dans un profil normal jetable et des fenêtres WinForms uniquement fictives. Clic/relâchement natifs et clés Windows, pas seulement invocation de méthodes. Recette ciblée dérivée des aides du banc Mire.ps1, indépendante des cas Basile : départ (109,191), arrivée (651,523), PNG 542×332. Croisement d'une fenêtre fictive (110,192,540,330) et sa bordure extérieure de 1 px. Compare l'ensemble des 179 944 pixels RGB à la mire attendue ; concordance exacte, puis comparaison à l'attendu décalé d'un pixel (110,191,542,332) : divergence constatée à dimensions égales. Échap : bandeau seul, ni PNG ni JSON. Clic immobile : vrai refus, pas de PNG ni JSON. Éditeur et PNG protégé après vraie capture. Profil normal et logs concordants (lecture externe depuis le dossier local) :

| Geste / action | État observé | Diagnostic |
| --- | --- | --- |
| Échap | Aucun provisoire | capture Rectangle / cancelled / info / bandeau seul, aucun PNG |
| Clic immobile | Refus sans création | capture Rectangle / error / error / Zone vide ou hors écran |
| Rectangle 542×332 | PNG exact + éditeur | capture Rectangle / success / info / PNG relu, image affichée |
| F1, 4, signalement, Annuler | Formulaire accessible, retour aux outils | annulation signalement / cancelled / info / outils visibles, aucun envoi |

F1 4 a bien présenté le journal technique et ses résultats cohérents ; lecture du dossier du profil normal hors application confirmée. Limite de l'outil : premier essai de copie des détails interrompu sans événement de copie, puis clic réel sur « Ouvrir le dossier des logs » exécuté mais la fenêtre Explorateur exacte n'a pas été confirmée (ancienne fenêtre encore listée). Je ne revendique donc ni copie expurgée vérifiée ni ouverture graphique confirmée ; aucune donnée transmise. Ce n'est pas un défaut d'Iris établi. La fermeture normale et l'abandon sans résidu ont été contrôlés au dernier essai. 20 contrôles positifs du script ciblé, sortie 0.

Transparence : deux premiers essais de PNG 542×332 divergeaient, 178 200 pixels (exactement l'intérieur de la petite mire de 540×330), car le clic de préparation sur le fond avait couvert la mire précédente. Après correction du clic de préparation et preuve de l'origine via comparaison à taille constante, les trois passages de la capture ont été exacts ; aucune correction de produit. La préparation du script a également nécessité la correction d'un guillemet PowerShell. Les essais de diagnostic interrompus ou non confirmés sont distincts du rejeu final.

Nettoyage : cinq profils BAS-001 jetables identifiés et supprimés, aucune instance MaCapture/Recette de l'essai laissée active, pointeur restauré par le script final ; traces utiles et témoins temporaires hors Git, aucun journal/PNG brut publié. Rejeu après nettoyage : 132 OK, code 0, 29,24 s, copie propre avant ce rapport. Aucun changement de paramètres Windows. Matériel : un écran réel à 100 % uniquement, multi-écrans/DPI mixtes simulés. Les trois écrans physiques de David restent hors recette. Pas de nouveau binaire, pas de livraison ZI ni mission suivante.

**Verdicts séparés** : Iris, tests ajoutés valides avec réserve fonctionnelle sur la cible modifiée à intersection inchangée ; proposer le défaut pour un éventuel futur GO, ne pas corriger maintenant. Basile, à mieux guider : utilité pour diversifier les questions, pas d'autonomie d'oracle ni économie démontrée. **Terminé pour BAS-001**, avec limites explicites du diagnostic graphique et des écrans physiques.
