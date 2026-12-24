# LOT-1W-T4a-R1 — Lisibilité des ripostes et décision sur l'overwatch

**Date :** 24 décembre 2026. **Départ :** `6f5b9b4`. **Branche :** `claude/project-thread-rb2vjh`, PR nº 56 en brouillon.

**Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1W-T4A-R1-transcription.md`.

**Réception de `6f5b9b4`**, déclarée par le propriétaire dans ce mandat : 11 essais conformes sur 13. Écarts R1 et VIS : ripostes insuffisamment identifiables. Le détail des 13 essais n'a pas été transmis.

## Résumé

- **Affichage.** Sur le plateau, un tir a un trait plein et une riposte un trait en tirets. Chaque trait porte son numéro d'ordre. Un cartouche près de la cible nomme chaque tir : « 2. Riposte H3 → P4, manqué ». Le titre du bandeau annonce les ripostes et leurs auteurs, y compris au pas rejoué d'une marche.
- **Registre.** La décision est inscrite dans `MEC-0008` sous les références T4A-R1-01 à T4A-R1-05 (section 14). IC-06-A, M8-C18, M8-C19 et les sections 16 et 17 sont annotés, texte historique conservé.
- **Simulation inchangée** : aucun fichier de `src/Bastion.Simulation/` ni de `tests/` n'est modifié. L'overwatch n'est pas implémenté.

## Fichiers

- **Client** : `BattleBoard.cs` (traits, numéros, cartouches), `BattleScene.cs` (titres), `BattleSmokeTest.cs`, `README.md`.
- **Registre** : `docs/gameplay/GAMEPLAY-DECISIONS.md`, `MEC-0008` seulement.
- **Documents** : mandat et index, ce rapport, renvoi dans `LOT-1W-T4A-EXECUTION.md`, guide `LOT-1W-T4A-RECEPTION.md` (R1 et VIS), captures 5 à 8.

## Choix techniques

- **Affichage fixe et numéroté**, plutôt qu'une nouvelle animation tir par tir : l'ordre se lit d'un coup, rien n'est ajouté à attendre et les commandes pendant une relecture (M8-C23) ne changent pas. Seule la marche reste animée ; la riposte y apparaît au pas qui la provoque.
- Le cartouche choisit, parmi quatre places autour de la cible, celle qui couvre le moins de cartouches, d'étiquettes, de numéros et de noms ; il reste sous le message en haut à gauche, quel que soit le zoom.
- Le trait d'aperçu du mode tir, lui aussi en tirets, est masqué entre deux unités dont le dernier échange est affiché ; son cartouche reste.

## Vérifications

Exécutées localement sous Linux ; la CI est donnée dans la PR.

| Commande | Sortie | Code |
|---|---|---|
| `dotnet build -c Release` | 0 avertissement, 0 erreur | 0 |
| `dotnet test -c Release` | 1 493 réussis, 0 échec | 0 |
| `dotnet format --verify-no-changes` (solution et client) | aucune sortie | 0 |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec | 0 |
| `dotnet build` du client (Debug et Release) | 0 erreur | 0 |
| contrôle fumée du client, sans écran | réussite, 3 min 46 s | 0 |

La suite de tests a tourné avant les dernières corrections du client, qui n'entre pas dans la solution ; la simulation et les tests n'ont pas changé depuis `6f5b9b4`.

**Contrôle fumée complété** : pour cinq échanges, numéros, traits, cartouches et ordre sont comparés aux tirs du moteur, dont un en vue agrandie ; aucun pourcentage dans les cartouches.

**Relecture indépendante**, par un agent distinct du développeur : conforme avec réserves.

| Constat | Suite |
|---|---|
| Majeur : après un zoom, le message en haut à gauche pouvait masquer un cartouche | corrigé ; contrôle fumée ajouté |
| Mineur : numéros superposés lors d'une phase à 11 tirs | corrigé |
| Mineur : cartouches superposés dans le même cas | corrigé |
| Mineur : numérotation pouvant sauter un rang | documenté |
| Mineur : commentaire de code incomplet | corrigé |

**Contre-vérification**, par un second agent, sur 320 mesures (10 situations, 4 orientations, 8 zooms) : constats levés, aucune régression bloquante, avis favorable. Ses deux compléments de rédaction sont repris dans les limites.

## Limites

- Client contrôlé sous Linux, sans essai sous macOS.
- Quand plusieurs unités sont très proches ou que les tirs sont nombreux, un cartouche peut encore couvrir une silhouette, un nom, un numéro ou un autre cartouche, et des numéros se toucher. L'étiquette de survol peut aussi couvrir un cartouche : déplacer la souris suffit.
- Un tir dont la cible n'est plus dans la vue du Joueur garde son numéro mais n'est pas dessiné : la numérotation peut sauter un rang (rare). Le journal reste complet.
- Les marques disparaissent à la commande suivante, comme avant ; le journal les garde.

## Points soumis au propriétaire

1. **Réception** de R1 et de VIS, selon le guide.
2. **Overwatch, pour le mandat distinct.** Le registre lit l'overwatch comme la « surveillance active » de RA-B7 : à confirmer. Restent à décider le sort de la réserve de 15 TU des Hostiles et de la règle du pas de découverte, et la date de ce mandat par rapport à T2.
3. **État d'implémentation** de T4a dans `MEC-0008` : toujours non annoté, à autoriser.
4. **Fusion** : non autorisée ; la PR reste en brouillon.
