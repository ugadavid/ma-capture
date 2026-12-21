# MC-011 · Recette indépendante Dot — GO MC-012

**21 décembre 2026, CODEX_VM uniquement.** Version alpha-0.1.11.0, construction [04c1973](https://github.com/ugadavid/ma-capture/commit/04c197322ea653651ace94d1aad172ecc3d36b7e). Rapport Codex [5f953cb](https://github.com/ugadavid/ma-capture/blob/5f953cbcd7aa3ec5dd773bc0db6c86de628acea8/reports/MC-011.md), blob distant 4a10bf4cdea70a34bde7d31b1a202008a4635649. Main distant identique au HEAD avant essai. EXE SHA-256 D2AE76479DBE061613C7CDFDC6D027CFDB0D80407600DAB72AACA531E9478A71 ; DLL D1EB5852750888778311D1588019E7E2A342814FDBACEB8CC5E10D5FA272EE37 ; F1 vérifié à chacune des huit ouvertures.

## Effets constatés indépendamment

Profil neuf dot-mc011, variante du banc Mire (mire violette, titre Iris - onze, flèche ascendante, commentaire Message de Dot). Véritable sélection rectangle Windows 540 × 330, 178 200 pixels identiques à la mire. Six arrêts forcés du seul PID de test, synchronisés **après** lecture indépendante des fichiers durables et des deux SQLite ; aucun arrêt aléatoire pendant un appel SQLite. Huit ouvertures du vrai EXE incluant une seconde relance finale. Tests effectués à 96 DPI, sans données personnelles.

| État durable avant arrêt | Action/observation à la relance | État vérifié |
|---|---|---|
| PNG + JSON, zéro fiche/BLOB | Popup Capture retrouvée, Annuler | Éditeur ouvert, fichiers intacts, cancelled |
| Même travail | Enregistrer, refus catalogue injecté par RAISE(IGNORE) | Échec visible, BLOB 1, image_id 1 dans JSON, aucune fiche |
| BLOB seul lié au provisoire (panne contrôlée), déclencheur retiré | Enregistrer ; verrou de lecture sur le PNG | Fiche 1 / BLOB 1, erreur de nettoyage, aucun faux succès |
| Paire 1/1 + reliquat PNG/JSON, verrou libéré | Relance et retrait automatique du seul reliquat | Paire intacte, aucun doublon, success |
| JSON seul, commentaire nouveau | Ne pas enregistrer sur reprise | Commentaire initial vide, original inchangé, success |
| JSON seul, même modification refaite | Enregistrer | Commentaire enregistré, flèche, paire 1/1 inchangée, success |
| Après fermeture complète et nouveau lancement | Ouverture de la fiche en bibliothèque | Paire et commentaire intacts, aucune trace de travail |

Les contrôles SQLite ont vérifié les octets exacts et SHA-256 de l'original à chaque étape pertinente ; aucun lien FK invalide. Les deux erreurs ont été provoquées sur ce seul profil et non sur les données du développeur. La relecture du journal confirme les trois résultats, sans titre, commentaire ni chemin absolu de test. F1, focus retourné au titre, fermeture sans résidu. Le scénario Relance a ensuite relu les deux bases et rouvert la fiche. SHA-256 de l'original C9E894BBACE7C56A6110E818C66074E6565703BCEC820C0245CF546982C8F3D1 ; journal de la deuxième relance : zéro retrait, zéro lecture SHA seule, zéro original.

## Graphisme

[Reprise réellement affichée](MC-011/Dot/reprise.png) ; [refus](MC-011/Dot/erreur.png) ; [fiche à la relance](MC-011/Dot/relance.png). Comparaison visuelle avec G-03P et les [comparatifs G-01](MC-011/G01-comparaison.png), [G-02](MC-011/G02-comparaison.png), [G-03P](MC-011/G03P-comparaison.png) de Codex : fenêtre 1198 × 726, modal centrée 440 px, fond obscurci, panneau et barre d'outils conservés ; la flèche et le titre de la vraie mire restent visibles. Le focus bleu Annuler et le libellé de reprise sont attendus. G-01 : progression 50 % réelle au lieu de 52 % fictifs, aucune temporisation illustrative ajoutée ; G-02 même géométrie 490 × 64. Aucun écart graphique bloquant observé. G-01/G-02 relus dans les preuves Codex, pas de capture indépendante du splash fugitif ; 150 % non vérifié physiquement.

## Limites et verdict

La matrice Codex couvre les frontières exactes d'écriture du fils de test, fragments tronqués/illisibles, SHA identiques, bases inaccessibles et orphelins mixtes. Ces 30 cas ne sont pas revendiqués comme rejoués indépendamment. Le test Dot vérifie le parcours utilisateur réel, les trois choix, le cas contrôlé entre inserts, le nettoyage après paire durable, l'original et une deuxième ouverture. Aucun résultat bloquant. **GO MC-012** ; aucun changement source, aucune migration, aucun ZI. Déclencheur et verrou retirés, processus et fenêtres de mire fermés, profil fictif et preuves locales conservés pour MC-012.
