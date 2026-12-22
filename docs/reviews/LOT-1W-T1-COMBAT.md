# LOT-1W — T1 : premier échange de tirs (MEC-0008)

**Date :** 14 décembre 2026. **Mandat :** `docs/mandates/BASTION-MANDAT-LOT-1W-v1.0-transcription.md` (message du propriétaire du 14 décembre 2026, 15:18:13 UTC) et son complément `docs/mandates/BASTION-MANDAT-LOT-1W-v1.0-COMPLEMENT-transcription.md` (15:17:38 UTC) ; index : `docs/mandates/README.md`. **Branche :** `claude/lot-1w-t1-combat`. **Base :** `main` = `6fd9e6816822e68f1de1313bfe622119dbd80455` (PR nº 48 fusionnée ; CI post-fusion réussie, exécution 49317790854, vérifiée avant de commencer).

## Résumé

Une première bataille de combat est jouable sur la ferme de la touche 0 (touche A du client). Quatre soldats affrontent quatre Hostiles. Le joueur prévisualise chaque tir en mode tir (exposition n/18, chance exacte, coût en TU), tire en instantané (15 TU) ou en visé (24 TU), recharge (12 TU) et subit la riposte d'un contrôleur Hostile qui ne connaît que ce que son camp a vu ou subi. Les soldats se blessent, meurent et tombent ; la bataille se termine par un bandeau de victoire ou de défaite, après quoi toute commande est refusée. Le couvert, le muret, la caisse et la posture couchée changent réellement les chances. Le client ne calcule aucun résultat de combat. Les effets visuels et le panneau sont provisoires.

## Mandat et périmètre

- **Inclus** : T1 de `MEC-0008` seulement : M8-C01 à M8-C10, M8-C12, partie T1 de M8-C13, M8-C14 demandée par le complément, sections 4 à 8 de la fiche, critères de T1, décisions LOT-1V v1.1, M8-Q1 à M8-Q3.
- **Exclus** : M8-C11, T2, T3, T4, U3, abandon, tir de réaction, rafale, ramassage, inventaire complet, changement des paramètres expérimentaux, registres, harnais, `CLAUDE.md`, refonte graphique, fusion.
- **Paramètres expérimentaux** de la section 7 appliqués tels quels, acceptés pour T1 seulement ; leur reconduction en T2 demande une décision du propriétaire (complément).
- **Traçabilité de la PR** : « Traçabilité simulation : MEC-0008 — T1, premier échange de tirs ».

## Contenu livré

### Simulation (`src/Bastion.Simulation/Battle/Combat/`, nouveau)

- `CombatData.cs` : modes de tir (instantané 15 TU, modificateur 0 ; visé 24 TU, +15), fusil de dotation (puissance 12, portée efficace 10 cases, maximale 25, chargeur 10, rechargement 12 TU), profil de combat, combattant (DEX, PER, PV, cartouches engagées, chargeurs de réserve), tables expérimentales (précision de base 36 + 8 × DEX ; perte en demi-points (9 − PER)), graine, issue.
- `HitChance.cs` : distance au carré, portée, chance exacte (un seul arrondi au plus proche, moitiés vers le haut, puis bornes 0 à 100), dégâts.
- `Exposure.cs` : 18 points d'exposition (6 tranches × 3 points latéraux à −L/3, 0, +L/3 ; couché : le long du corps, à la hauteur des yeux couchés nominale) et leur blocage par le noyau de visibilité de M7-C05.
- `ShotPlanning.cs` : contrôles dans l'ordre, rotation nécessaire (M8-C06), plan (distance, exposition, chance, coûts) sans effet.
- `ShotResolution.cs` : exécution atomique (rotation contrôlée sur le volume réel, débit, cartouche, tirages, dégâts, révélation du tireur, mort).
- `Casualties.cs` : blessure, mort, chute du corps (quatre cas), issue.
- `Reloading.cs` : rechargement (chargeur le plus plein engagé, chargeur partiel conservé).
- `CombatState.cs` : tables, flux aléatoire, révélations de tireur et leur expiration, issue.
- `RandomStream.cs` : SplitMix64 à graine, tirages uniformes par rejet ; flux imposé pour les tests.
- `HostileController.cs` : contrôleur Hostile de T1 (M8-C10, M8-C12).
- `CombatCommands.cs`, `CombatResults.cs`, `CombatText.cs` : commandes du Joueur (aperçu, tir, rechargement), résultats, messages en français.

Fichiers de bataille modifiés : `BattleState.cs` (données de combat des unités, statut `Ended`, issue, source de connaissance `Shot`, expiration M8-C14), `BattleRules.cs` (points d'entrée `PreviewShot`, `OrderShot`, `OrderReload`), `BattleValidation.cs` (validation des données de combat à la création), `PhaseEngine.cs` (phase Hostile, clôtures de phase), `BattleActions.cs` et `BattleWalk.cs` (M8-C14 sur posture, rotation, pas), `BattleResults.cs`, `BattleScenario.cs`, `SideView.cs`, `UnitProfile.cs`.

### Client Godot (`src/Bastion.Client.Godot/`)

- Touche A : scénario de combat. S : mode tir ; I : instantané ; V : visé ; L : recharger (lettres reconnues par étiquette, compatibles AZERTY). Échap, clic droit ou S quittent le mode tir.
- Panneau « Combat » : PV, DEX, PER, arme, chargeur, réserves, aperçu du moteur, escouade, ennemis connus, journal.
- Priorité de la silhouette ennemie en mode tir (M8-C03).
- Effets provisoires : trait du tireur à la cible, étoile pour un tir touché, anneau barré pour un tir manqué, corps allongé.
- Bandeau de victoire ou de défaite ; libellé « tir » de la source de connaissance `Shot`.
- `README.md` du client mis à jour ; contrôle fumée étendu (`BattleSmokeTest.cs`, partie combat, indépendante des placements).
- Le client ne calcule aucun résultat de combat.

### Scénario (`CombatScenario.cs`, copies de test et de client identiques, test de parité)

Ferme de la touche 0 ; carte et abri de P4 inchangés. Soldats P1, P2, P3 debout face E, P4 à genou face E ; Hostiles debout ; N1 civil inactif et non ciblable ; graine 20261214. Au départ, seul H3 est connu (vu par P3 à 10,2 cases : 46 % en instantané, 58 % en visé) et seul H3 voit un soldat (P3).

```
       0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15
   0   .  .  .  .  .  .  .  .  .  .  .  .  .  .  . N1
   1   . P1  .  .  .  .  .  .  .  .  .  .  .  .  .  .
   2   .  .  .  .  .  .  #  #  #  .  .  .  m  m  m  m    m = muret 1,0 m (potager)
   3   .  .  .  .  .  .  #  #  #  .  .  .  .  .  .  .
   4   .  .  .  .  .  .  #  #  #  .  .  .  .  .  .  .
   5   .  . P3  .  .  .  #  #  #  .  .  .  .  . H1  .    H1 face N
   6   .  .  .  .  .  .  .  .  .  . c H4  .  .  .  .    c = caisse 1,3 m ; H4 face O, collé à la caisse
   7   . P4  c  .  .  .  .  .  .  .  .  . H3  .  .  .    P4 à genou derrière sa caisse (abri de la touche 0) ; H3 face O
   8   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
                =  =  =  =  =  =  =  =  =  =             clôture (arêtes sud de (3..12, 8))
   9   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
  10   . P2  .  .  .  .  .  .  .  .  .  .  .  .  . H2    H2 face O
  11   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
```

### Tests (`tests/Bastion.Simulation.Tests/Battle/`)

- Développeur : `CombatDevelopmentTests.cs`.
- Acceptation indépendante : `CombatAcceptanceKit.cs` (oracles indépendants : chance en fractions exactes, 18 points d'exposition recalculés d'après le texte de la règle, visibilité de `ObservationKit`), `CombatPrecisionAcceptanceTests.cs`, `CombatExposureAcceptanceTests.cs`, `CombatOrderAcceptanceTests.cs`, `CombatPerceptionAcceptanceTests.cs` (R1 à R10, M8-Q1 à Q3, M8-C14, atomicité de la rotation de tir), `CombatHostileAcceptanceTests.cs`, `CombatPerformanceTests.cs` (mesures non bloquantes).
- Jouabilité et parité : `CombatScenarioTests.cs` (15 démonstrations) et `CombatScenarioParityTests.cs`.
- Un seul test existant modifié : `BattlePhaseTests.T1K78_T1K98…`, qui fige la liste des statuts de bataille. Elle est complétée par `Ended` (M6-C06 annotée par `MEC-0008`), avec deux assertions ajoutées (bataille hors combat, sans issue). Aucune assertion existante n'est affaiblie.

## Choix techniques

1. **Ordre des contrôles du tir** : sélection, bataille de combat, unité combattante, cible inconnue ou inexistante (même réponse), non ennemie, non consciente, hors portée, exposition nulle, chargeur vide, TU (rotation comprise), rotation connue bloquée, contrôle du volume réel, exécution. Un refus ne coûte rien, ne tire aucun nombre et ne change rien.
2. **Rotation nécessaire** : aucune si un point visé de la cible est dans le champ ; sinon le plus petit nombre de huitièmes, égalité départagée selon la liberté connue (M8-C06). L'exposition est calculée depuis l'œil à l'orientation finale.
3. **Points d'exposition latéraux** à −L/3, 0, +L/3 (choix technique délégué par le mandat) ; vérifié par un oracle indépendant et par un sabotage à L/2 détecté.
4. **Arithmétique exacte** (entiers, racine carrée entière), un seul arrondi.
5. **Révélation du tireur** : chaque tir la crée ou la renouvelle ; elle expire au premier pas exécuté, à la mort, ou à la clôture de la prochaine phase complète du camp visé.
6. **M8-C14** dans les seuls scénarios de combat : déclaration expirée au changement effectif de position, d'orientation (rotation de tir comprise), de posture, ou à la mort.
7. **Restitution atomique d'un tir** (complément) : apparitions et disparitions comparées entre l'avant et l'après de l'ordre entier ; un Hostile déclaré qui pivote puis tire ne disparaît pas.
8. **Contrôleur Hostile** : cible consciente connue de son camp, meilleure chance, puis plus proche, puis ordre canonique ; visé si les TU le permettent, sinon instantané ; recharge si vide ; en fin d'activation, recharge s'il a les TU et un chargeur plus plein. Contre les boucles : un tir refusé par le contrôle réel révèle le bloqueur, la décision est reprise sur cette connaissance accrue, et un refus sans révélation arrête les tirs (borné par le nombre d'unités).
9. **Hasard** : SplitMix64 à graine ; un tirage 1 à 100 par tir, puis un tirage d'intensité 50 à 150 seulement si le tir touche ; aucun tirage sur aperçu ou refus.
10. **Tirs de la phase Hostile** restitués au Joueur sans chance ni tirage, car ils dépendent de caractéristiques Hostiles qu'il ne connaît pas.

## Tests d'acceptation indépendants et sabotages

269 cas écrits par un agent distinct du développeur. Un défaut réel a été trouvé (rechargement de fin d'activation omis après un tir Hostile refusé) et corrigé au commit `dc1e46e`. Sept sabotages ciblés du §18, faits dans des copies jetables, ont tous été détectés ; le moteur publié n'en contient aucun.

| n | Sabotage | Tests en échec |
|---|---|---|
| 1 | Chance résolue différente de la chance affichée (`roll <= chance - 1`) | 8 |
| 2 | Exposition depuis des points incorrects (décalage latéral L/2) | 26 |
| 3 | Tirage consommé sur refus | 17 |
| 4 | Munition rendue sur un tir manqué | 17 |
| 5 | IA omnisciente | 8 |
| 6 | Révélations qui n'expirent jamais | 7 |
| 7 | Mort non prise en compte | 12 |

## Relecture indépendante et suites données

`docs/reviews/LOT-1W-T1-COMBAT-RELECTURE.md` (synthèse en section 0, suites en section 6). Verdict : **conforme avec réserves**, aucun constat bloquant.

- **M-1** (majeur) : le contrôleur Hostile renonçait à une cible redevenue valable après la révélation d'un bloqueur. Traité au commit `d161994`.
- **m-1** (aperçu rendu avec l'ordre) et **m-3** (tests des rencontres pendant la rotation de tir) : traités au même commit, désormais couverts.
- **m-2** (captures à régénérer) : captures régénérées depuis le commit final.
- 17 sabotages du relecteur : 12 détectés, 5 survivants expliqués (deux protections anti-omniscience redondantes ; les trois autres ont conduit à M-1 et m-3, désormais couverts).

## Mesures (§19)

Debug, conteneur partagé, non bloquantes (`CombatPerformanceTests.cs`).

| Mesure | Premier appel | Moyenne ou suite |
|---|---|---|
| Aperçu de tir, ferme (600 appels) | 13,6 ms | 4,6 ms |
| Exposition seule (2 000 appels) | 0,54 ms | 0,32 ms |
| Phase Hostile du scénario | tour 1 : 36,6 ms (2 tirs, premier appel compris) | tours suivants : 0,04 à 8,1 ms |

Aucune optimisation anticipée pour T2.

## Vérifications

Contrôles exécutés localement sur le contenu publié (code identique au commit `d161994` ; les commits suivants ne touchent que la documentation, des commentaires et les captures), dans le conteneur de travail.

| Contrôle | Commande | Résultat |
|---|---|---|
| Compilation de la solution | `dotnet build Bastion.slnx -c Release` | réussie, 0 avertissement, 0 erreur |
| Tests .NET | `dotnet test Bastion.slnx -c Release --no-build` | 1 213 réussis sur 1 213, code 0 (même résultat en Debug) |
| Format | `dotnet format --verify-no-changes` | code 0 |
| Tests du harnais | `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec, code 0 |
| Traçabilité simulation | `bash scripts/harness/check-simulation-trace.sh origin/main <description>` | « Déclaration MEC-0008 reconnue (fiche présente, décision « acceptée ») », code 0 |
| Client : compilation Release et format | `dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj -c Release` ; `dotnet format src/Bastion.Client.Godot/Bastion.Client.Godot.csproj --verify-no-changes` | 0 avertissement, 0 erreur ; format code 0 |
| Contrôle fumée Godot, headless | `Godot --headless --path src/Bastion.Client.Godot -- --smoke-test` (Godot 4.7.2 mono, après compilation Debug du client) | « SMOKE : RÉUSSITE », 483 contrôles, 0 échec, code 0, 146 s (partie combat : 3,5 s) |
| Contrôle fumée en rendu logiciel (Xvfb) avec captures | `xvfb-run … Godot --rendering-driver opengl3 --path src/Bastion.Client.Godot -- --smoke-test --capture=<dossier>` | « SMOKE : RÉUSSITE », code 0 (llvmpipe) |
| CI de la PR | exécution « build-test » de la PR | donnée dans la PR et le bilan de publication (inconnue à l'écriture de ce rapport) |

## Limites

- Aucun essai sur un vrai écran avec clavier et souris : le client est vérifié par le contrôle fumée en mode headless et en rendu logiciel (Xvfb, llvmpipe) avec captures. Ces contrôles sont distincts d'un essai réel.
- Effets visuels et panneau de combat provisoires.
- Les tirs Hostiles n'affichent pas de chance (choix de non-fuite).
- Une révélation par obstruction d'une unité morte persiste (lecture littérale de M6-C12 et M7-C09).
- Mesures de performance prises en Debug sur un conteneur partagé.

## Points soumis au propriétaire

Aucune règle n'est modifiée. À décider ou à juger :

1. **Persistance des révélations par obstruction** (déjà signalée par le mandat) : une telle révélation ne cesse qu'au pas de l'unité révélatrice et dure si elle meurt. Un Hostile ne marchant pas en T1, un soldat qui a bloqué une rotation de tir d'un Hostile couché reste connu de son camp toute la bataille et peut être visé ensuite (sonde du relecteur). Inatteignable dans le scénario livré (Hostiles debout) ; sensible en T2.
2. **Tirs Hostiles à 0 %** (déjà signalés) : la doctrine les permet. Ils sont impossibles dans le scénario livré (minimum observé : 1 % en instantané, 2 % en visé) mais produits par le moteur avec d'autres caractéristiques (test `Hostiles_ShootAtZeroPercent_ObservedBehaviour`).
3. **Aucun tir certain en T1** : avec les tables expérimentales, la chance plafonne à 99 % (DEX 6, visé, exposition complète, portée efficace).
4. **Tactique « se montrer, tirer, se cacher » sans risque en T1** : les Hostiles immobiles ne réagissent qu'en leur phase. Un soldat qui se relève, tire et se rabaisse derrière un couvert (4 + 45 + 4 TU), ou qui avance de deux cases, tire deux fois et recule (la révélation expire à son premier pas), n'est pas riposté. Conséquence du cycle de phases de T1 et des règles acceptées ; à garder en vue pour T2 et l'équilibrage.
5. **Présentation artistique** des effets de tir et du panneau de combat : provisoire, à valider.
6. **Reconduction des paramètres expérimentaux en T2** : décision du propriétaire requise (complément).

## Procédure de validation manuelle (client, scénario de combat)

*Corrigée le 15 décembre 2026 (touche 5 avant A ; chiffres de l'étape 5). Le protocole détaillé de réception, avec les résultats exacts de chaque séquence, est dans `LOT-1W-T1-RECEPTION.md`.*

Lancement : `Godot --path src/Bastion.Client.Godot`, puis touche 5 (scène de bataille), puis touche A. Seul H3 est visible, à l'est de la cour. Chaque tir se prévisualise en mode tir (S, puis survol d'un ennemi connu) : exposition n/18, chance, coût en TU.

1. **Échange à découvert (P3 contre H3).** Sélectionner P3, mode tir, viser H3 (environ 10,2 cases, 14/18, 46 % en instantané, 58 % en visé). Tirer deux fois en instantané, puis fin de phase. À observer : H3 riposte (deux tirs visés dans le journal, sans chance affichée) ; P3 peut mourir si les deux tirs touchent fort.
2. **Instantané ou visé, rechargement (P3).** Comparer les aperçus avec I et V (15 TU et 46 % contre 24 TU et 58 %). Après deux tirs visés, il reste 12 TU : plus aucun tir n'est possible, le rechargement est accepté (L, 12 TU) et le chargeur partiel apparaît en réserve. Un rechargement avec chargeur plein est refusé sans coût.
3. **Sortie du couvert et repli (P4 derrière sa caisse).** À genou, viser H3 : refus, aucune ligne de tir. Se lever (4 TU), tirer une ou deux fois en instantané, se rabaisser (4 TU). Fin de phase : aucun Hostile ne tire sur P4 bien qu'il soit révélé ; seul P3, resté à découvert, est visé. P4 debout fait apparaître H4 derrière sa caisse (6/18, environ 20 % en instantané).
4. **Repli par la marche (P2).** Avancer de deux pas jusqu'en (3,10) : H2 apparaît à 12 cases. Tirer deux fois en instantané, reculer de deux pas jusqu'en (1,10). Fin de phase : H2 ne tire pas (révélation expirée au premier pas). Sans reculer, H2 riposte.
5. **Muret et progression couchée (P1).** Longer la ferme par le nord jusqu'en (12,1) (les marches sont interrompues par les repérages : reprendre l'ordre), orienter le corps le long du muret (face E ou O), se coucher, finir la phase : P1 reste inconnu des Hostiles. Au tour suivant, ramper jusqu'en (14,1), s'agenouiller, se tourner vers le sud, viser H1 et tirer. Comparer les aperçus à genou (9/18 : 30 % en instantané, 38 % en visé) et debout (18/18 : 60 % et 75 %) ; en face, H1 voit P1 à 3/18 à genou et à 9/18 debout. Se recoucher et finir la phase : aucun Hostile ne tire sur P1.
6. **Perte d'un soldat et victoire.** Laisser P3 à découvert plusieurs phases : il meurt (« est mort »), son corps tombe, la bataille continue et P3 n'est plus sélectionnable. Éliminer les quatre Hostiles : bandeau de victoire, toute commande ensuite refusée.

**Comportements à surveiller** : un tir Hostile à 0 % (non attendu dans ce scénario) ; une révélation par obstruction qui persiste ; une unité qui disparaît puis réapparaît sans raison dans la restitution d'un tir ; la lisibilité des effets et du panneau.

**Critères proposés** : lisibilité du ciblage et de l'aperçu ; cohérence des chances avec la position et la posture ; intérêt tactique du muret, de la caisse et de la posture couchée ; riposte Hostile compréhensible ; durée et difficulté de la partie ; présentation des effets.

## Captures

Rendu logiciel (Xvfb, llvmpipe), 1 280 × 900, prises par le contrôle fumée sur le contenu final, réduites à 256 couleurs : `LOT-1W-T1-COMBAT-CAPTURES/`.

- `1-scenario-combat-touche-a.png` : scénario de combat chargé par la touche A.
- `2-apercu-tir-vise-p3-h3.png` : mode tir, aperçu du tir visé de P3 sur H3 (58 %, exposition 14/18, 24 TU) dans le panneau et sous la cible.
- `3-tir-touche-journal.png` : tir accepté, marque « touché », message et journal du moteur.
- `4-riposte-phase-hostile.png` : après la fin de phase, riposte de H3 (un touché, un manqué), source « tir » de H3.
- `5-victoire-petite-bataille.png` et `6-defaite-petite-bataille.png` : bandeaux de victoire et de défaite sur les petites batailles du contrôle fumée.
