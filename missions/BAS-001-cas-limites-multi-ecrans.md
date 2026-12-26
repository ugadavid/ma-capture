# BAS-001 — Ma Capture · À un pixel près

**26 décembre 2026 · Mission pilote de délégation locale · Tests et rapports uniquement**  
Base examinée le 26 décembre · [MC-016a](../reports/MC-016a_recette_Dot.md) · [`dfdc3d5`](https://github.com/ugadavid/ma-capture/commit/dfdc3d54615f3e5649a221b5dbc6140b85e9b5b2) · [`alpha-0.1.16.1`](../src/MaCapture.csproj) inchangée.

Coucou Dot ! ❤️ Pour sa première mission sur Iris, Basile va chercher des gestes qui pourraient décaler une capture, lui faire perdre un pixel ou lui faire prendre le mauvais écran. À toi de piloter l’essai et de nous dire si son travail mérite d’entrer dans nos habitudes.

> Je commence un rectangle sur l’écran de gauche, réglé à 125 %. Je relâche la souris sur l’écran central. Est-ce que le cadre annoncé et le rectangle envoyé à la lecture des pixels désignent exactement la même partie de l’écran de gauche ?

**Départ au GO de David.** La publication de cette fiche ne lance rien. Ouvre une seule tâche Codex, transmets-lui le lien de cette fiche et conserve la recette indépendante. Deux questions à trancher séparément à la fin. Qu’avons-nous appris sur Iris ? Quel travail Basile nous a-t-il réellement épargné ?

## 1. Dot prépare la comparaison

- Travailler dans **CODEX_VM**, copie habituelle de `ugadavid/ma-capture`. Lire [AGENTS.md](../AGENTS.md), les [règles communes](README.md#règles-à-appliquer-dans-chaque-fiche), [MC-015](MC-015-capture-multi-ecrans-et-reduction.md), son [rapport](../reports/MC-015.md) et les [critères de réception](../docs/conception/005-exigences-et-criteres-de-validation.md). Un seul intervenant à la fois dans la copie.
- Vérifier origine, branche, `git status` et travaux préexistants. Faire `git fetch origin`, puis sur `main`, si compatible, `git merge --ff-only origin/main`. Relever SHA d’entrée, version effective, SDK, écrans et échelles réellement disponibles. Préserver toute modification tierce.
- **Avant les réponses de Basile**, prépare trois cas témoins inédits sur papier ou en local, avec entrées et résultats calculés à la main. Garde-les pour ta recette. Chronomètre cette préparation pour donner un point de comparaison. Un témoin devrait pouvoir démasquer une prise de bonnes dimensions décalée d’un pixel.
- Confie à Codex les appels à Basile, leur examen et les tests. À toi le rejeu indépendant sur le SHA livré. **Seuls les tests dans `tests/` et les deux rapports BAS-001 sont ouverts en écriture dans Git.** Aucun changement de produit, de version, d’interface, d’installateur, de schéma, d’Aiguillage ou de réseau. Alpha jetable, zéro migration. Pas de livraison ni d’installation sur la machine de David.

## 2. Codex établit le point de départ

Fermer uniquement sa propre instance d’essai. Depuis la racine, sur Windows et .NET 10, rejouer cette commande avant et après intégration. Le banc ouvre ses propres fenêtres et écrit ses comparaisons dans `tests/obj/recette/`.

```powershell
dotnet run --project tests -c Release -p:UseSharedCompilation=false
```

Repérer dans [Recette.cs](../tests/Recette.cs) les trois écrans simulés, les neuf rectangles déjà contrôlés, les mires, les raccords et les refus. Relever les résultats initiaux. Distinguer une anomalie déjà présente d’une régression introduite dans les tests.

Lire [ScreenCapture.cs](../src/ScreenCapture.cs) et [Capture.cs](../src/Capture.cs). Identifier le trajet réel du geste vers la lecture. Cibler selon les cas `At`, `Display.Contains`, `Region`, `Clip`, `Zone`, `Frame` et `Selection.Validate`. Tester ces fonctions de production depuis le banc existant. Ne pas recopier leur algorithme pour fabriquer les attentes.

**Règle métier commune.** Une prise, un écran. Rectangle borné au moniteur de départ, même après franchissement. Fenêtre limitée à sa portion sur l’écran cliqué. Plein écran limité à l’écran choisi. Distinguer les pixels physiques signés du bureau virtuel et les unités WPF locales. Un vide du bureau ne désigne aucun écran. Une cible disparue ou modifiée doit être refusée avant la lecture.

**Exemple de calibration, hors concours.** Écran gauche `(-1920, -180, 1920, 1080)` à 125 %. Départ `(-101, 21)`, arrivée `(15, 73)`. L’intersection va de −101 à 0 en X et de 21 à 73 en Y. On attend `(-101, 21, 101, 52)` en pixels et `(1455.2, 160.8, 80.8, 41.6)` en unités WPF locales. Une largeur seule ne détecterait pas un décalage d’origine.

## 3. Basile propose 30 cas, par petits lots

Demander **cinq lots successifs de six**, un seul appel à la fois. Répartir 100 %, 125 %, 150 % et 200 % sur l’ensemble, dont des écrans voisins à échelles différentes. Chaque cas doit donner une raison de le tester. Écarter l’exemple de calibration des 30 propositions.

| Lot | Risque à explorer |
| --- | --- |
| A · Écran | Moniteur à gauche, au-dessus, en portrait, origines négatives, raccord exact et espace vide. |
| B · Rectangle | Tracés inversés, franchissement sur chaque axe, deux axes à la fois, fin hors bureau. |
| C · Limites | Clic immobile, largeur ou hauteur nulle, très petite zone, dernier pixel et avant-dernier pixel. |
| D · Échelle | Origines décalées, dimensions impaires, cadre WPF fractionnaire, erreur d’arrondi ou de mise à l’échelle répétée. |
| E · Cible | Fenêtre à cheval, clic de chaque côté, plein écran secondaire, cible déplacée, écran retiré ou échelle modifiée avant validation. |

### Appel depuis la VM

Utiliser le client Basile déjà configuré dans la VM. Laisser clés, certificats et paramètres sur place. Vérifier le chemin du client et consulter son aide avant le premier appel. Préparer les requêtes UTF-8 hors du dépôt. Exemple pour le lot A, à adapter pour chaque lot.

```json
{
  "projet": "Ma Capture BAS-001",
  "type": "tests",
  "consigne": "Propose exactement six cas A01 à A06 de choix de moniteur, dont un vide et un raccord. Rends uniquement un tableau JSON. Pour chaque objet donne id, risque, ecrans, point, ecran_attendu (identifiant ou null) et justification par calcul. Aucun code. Si la règle ne tranche pas, signale le doute.",
  "extrait": "Chaque écran fictif est défini par [id,x,y,largeur,hauteur,echelle]. Point en pixels physiques signés [x,y]. Bords gauche et haut inclus, droit et bas exclus. Un point dans un vide ne sélectionne aucun écran. Varie les origines, les échelles et les orientations."
}
```

Pour B à E, adapter les champs aux fonctions. Donner selon le cas mode, départ, arrivée, bornes de fenêtre, état avant et après, écran attendu, rectangle physique `[x,y,largeur,hauteur]`, cadre WPF, résultat vide ou refus motivé. Privilégier la règle métier et les signatures. Limiter l’extrait au strict nécessaire. Quatre champs de requête, avec au plus 80 caractères pour `projet`, 1 600 pour `consigne` et 5 400 pour `extrait`.

Dans PowerShell, depuis le dossier temporaire où le lot a été préparé, exécuter les lignes **une à une**. Utiliser l’interpréteur Python 3 disponible dans la VM.

```powershell
$basile = Join-Path $env:USERPROFILE 'Documents\CODEX_VM\basile.py'
$mission = (Resolve-Path -LiteralPath '.\lot-A.json').Path
python -B -X utf8 $basile --ping
python -B -X utf8 $basile $mission --preview
# Après contrôle du modèle, de la disponibilité et du contenu
python -B -X utf8 $basile $mission
$code = $LASTEXITCODE
```

- Vérifier que la connexion répond, que le service est Aiguillage et que le modèle correspond à Basile (`bonsai`). Respecter les travaux en cours. Examiner l’aperçu de chaque lot. Aucun secret, capture, journal, chemin personnel, dépôt complet ni donnée d’utilisateur dans les demandes.
- Conserver localement l’identifiant et le résultat de chaque appel. En cas d’interruption après soumission, interroger `python -B -X utf8 $basile --status <id>` en remplaçant `<id>` par l’identifiant reçu. Éviter les doubles soumissions. Relever état final, modèle, durées et avertissements. Le code 2 avec `review` appelle une relecture. Le code 1 signale un échec. Contrôler aussi les réponses tronquées ou invalides.
- Si la liaison échoue, documenter la dernière étape confirmée et poursuivre les contrôles indépendants possibles. Ne pas substituer un autre modèle ni attribuer à Basile des cas rédigés par l’équipe. **Les réponses sont des propositions de données.** Ne jamais exécuter de code ou de commande reçu du modèle.

## 4. Codex trie et éprouve les propositions

1. Pour chaque identifiant, recalculer la réponse depuis la règle et les entrées, avant de consulter le résultat du programme. Noter la justification. Pour les derniers pixels, distinguer la règle de sélection du pointeur des bornes d’un rectangle. Signaler toute ambiguïté au lieu de figer un comportement incertain.
2. Affecter à chaque proposition une seule catégorie finale · **retenue telle quelle**, **retenue après correction**, **déjà couverte ou doublon**, **rejetée**. Distinguer une mauvaise attente de Basile d’un défaut reproductible d’Iris. Recenser séparément les réponses manquantes ou illisibles. Ne pas compléter artificiellement les 30 places.
3. Intégrer les cas nouveaux et utiles sous forme de tests déterministes, nommés, reliés aux identifiants. Le rejeu doit fonctionner hors ligne sans Basile, GPU, nouveau paquet ni configuration multi-écrans physique. Comparer écran, origine, taille et refus avec exactitude en pixels. Réserver une tolérance justifiée aux valeurs WPF fractionnaires.
4. Prouver la sensibilité du contrôle en décalant volontairement d’un pixel l’origine d’une donnée témoin à dimensions constantes. Constater l’échec attendu, restaurer le témoin et rejouer. Cette faute injectée ne compte jamais comme bogue produit.
5. Pour chaque défaut suspect, réduire à un exemple minimal, confirmer sur la base de départ et donner la commande de reproduction, l’attendu, le constat et l’impact. Si le défaut est confirmé, garder sa reproduction déclenchable séparément et visible dans le rapport. Conserver les assertions existantes. **Aucune correction du produit sans nouveau GO.**

## 5. Dot refait la recette sur le SHA de Codex

- Vérifier la révision, le diff et l’absence de modifications hors périmètre. Rejouer le banc et les reproductions séparées. Exercer tes trois témoins préparés avant l’essai. Recalculer au moins une proposition par lot reçu et vérifier toutes les anomalies, corrections d’attentes et décisions litigieuses. Expliquer les désaccords.
- Sur le bureau de recette de la VM, avec profil jetable et mire fictive, contrôler une prise volontaire par son contenu et sa position, puis Échap sans nouvelle prise. Pour un refus, vérifier au minimum dans le banc qu’aucune lecture erronée n’est acceptée. Identifier clairement ce qui a été simulé et ce qui a été vu sur Windows. Aucun changement de pilote ou de configuration d’affichage.
- Sur les gestes réels, rapprocher l’effet, le diagnostic et la cible. Dans l’aide F1, appuyer sur 4 pour accéder aux outils, ouvrir le dossier ou copier le diagnostic expurgé. Hors application, consulter `%LOCALAPPDATA%\McSkys\Logs\MaCapture\` puis le profil de test et le mode effectifs. Vérifier la disponibilité de « Quelque chose n’a pas fonctionné » et annuler sans envoi. Succès si l’effet est confirmé, annulation volontaire respectée sans alerte, erreur si la cible ou l’effet est faux. Si l’effet reste inconnu, indiquer ce qui est établi. Ne pas inventer de trace pour une simulation.
- Donner deux verdicts motivés. **Iris** · couverture ajoutée, défauts confirmés et limites matérielles. **Basile** · à réutiliser tel quel, à mieux guider, peu utile ou essai non concluant. La qualification des trois écrans physiques de David reste distincte.

## 6. Ce que David doit pouvoir décider en une minute

Ouvrir la restitution par le meilleur cas proposé et une erreur ou une limite instructive. Si Basile n’a rien apporté, le dire. Faire tenir le bilan dans un tableau.

| Mesure | Preuve attendue |
| --- | --- |
| Délégation | Appels et reprises, lots terminés, propositions réellement reçues sur 30, manques, erreurs de format. |
| Apport net | Répartition des quatre catégories, tests réellement ajoutés, risques nouveaux couverts, défauts produits confirmés et incertitudes. |
| Temps | Temps local indiqué par le service, temps écoulé de bout en bout, temps actif de préparation, tri, correction, intégration et recette. Signaler les chevauchements. |
| Intérêt | Comparer avec les témoins manuels à difficulté comparable. Séparer temps mesuré et estimation. En l’absence de référence suffisante, écrire « gain non établi ». Aucun coût ou crédit économisé inventé. |

### Remise et arrêt

Au GO de David, le mandat couvre les publications suivantes sur `origin/main`, dans cet ordre.

1. **Codex** publie les seuls tests utiles et `reports/BAS-001.md` avec commandes, bilan, tri par identifiant, preuves et limites. Il remet à Dot le SHA vérifié et les liens, puis s’arrête.
2. **Dot** publie `reports/BAS-001_recette_Dot.md` avec SHA testé, résultats indépendants, écarts, mesures et recommandation. Elle remet à David les deux liens et les SHA vérifiés, puis s’arrête.

Chacun inclut **Environnement de développement**, contrôle son diff et l’état Git, arrête ses seuls processus temporaires, nettoie ses essais inutiles, restaure ses réglages et vérifie le rejeu après nettoyage. Les journaux bruts, requêtes privées, fichiers temporaires, binaires et données de connexion restent hors Git.

Pour chacun, **commit, push et vérification sur GitHub du SHA et des liens**, même si le résultat est partiel, négatif ou bloqué et que seul le rapport peut être publié. En cas de blocage Git, préserver les travaux, indiquer le SHA local disponible et l’obstacle. Aucun passage en force. Aucune suite automatique.
