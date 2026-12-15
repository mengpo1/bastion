# Annexe — Relecture indépendante de l'étude « Prise d'angle et exposition tactique » (version 2)

Annexe de `ETUDE-PRISE-ANGLE-EXPOSITION.md`, §18. Demandée par le mandat de nuit du 14 décembre 2026 (`docs/mandates/BASTION-MANDAT-ETUDE-PRISE-ANGLE-RESERVES-NUIT-transcription.md`).

## Relecteur et méthode

- **Relecteur.** Un agent distinct du rédacteur, lancé sans les conclusions du rédacteur. Il disposait des deux mandats, de l'étude, des expériences, de `CLAUDE.md`, du registre et du code de T1 (commit `35b60ac`). Il n'a modifié aucun fichier.
- **Grille.** La relecture couvrait cinq points :
  - la couverture du mandat ;
  - l'exactitude des chiffres et la force des assertions ;
  - la fidélité aux règles et aux références ;
  - le respect des limites ;
  - la clarté des arbitrages.
- **Exécution.** Le relecteur a réexécuté `run.sh` : 7 réussites sur 7, code de sortie 0. Il a obtenu un `resultats.txt` identique octet pour octet à celui qui était livré.
- **Vérifications faites par le relecteur et jugées justes :**
  - les chiffres des §1, §4.1 à §4.3 et d'E-04 à E-06 ;
  - les seuils, recalculés à la main : 561,54, 576,92, 592,31 et 547,6 mm ;
  - les références OXCE (UnitWalkBState l. 240, BattlescapeGame l. 482-497, UnitTurnBState l. 122-134, ProjectileFlyBState l. 640) ;
  - les références Kowlting (tir.lua l. 181-185 et 229, DECISIONS.md l. 6714 et 6761) ;
  - les touches déjà prises dans `BattleScene.cs` ;
  - le périmètre des fichiers modifiés, le SHA-256 de la transcription, l'absence d'arbitrage à la place du propriétaire.
- **Verdict sur la version 2 provisoire.** Conforme avec réserves : 19 constats, dont 7 majeurs et aucun bloquant.

## Constats et traitement

| # | Gravité | Constat (résumé) | Traitement |
|---|---|---|---|
| RL-01 | majeur | §18 et index des mandats renvoient à une annexe de relecture inexistante, et le §18 affirme que les corrections sont intégrées | **Corrigé** : la présente annexe ; §18 réécrit après traitement |
| RL-02 | majeur | Le second calcul des points d'exposition ignorait le couché (grille debout, sans ancrage) : les égalités moteur = oracle des mesures couchées étaient fortuites ; `ExposureOracle` de T1 était cité mais pas utilisé | **Corrigé** : second calcul rebâti sur `ExposureOracle.Points` et `ObservationOracle.Eye` de T1, décalage du penché ajouté dans le repère de l'oracle. Après réexécution, toutes les égalités tiennent, couché compris. Étude §2.2, §13, §14.2 et §14.3 (C1) |
| RL-03 | majeur | E-07 : 15 des 51 cibles gagnées sont hors du champ ou de la portée visuelle ; les moyennes et l'affirmation « aucune cible visée sans riposte » les incluaient | **Corrigé au second cycle** (le premier correctif était faux, SC-01) : les 15 cibles non vues sont toutes dans le champ, au-delà de 18 m, et tirables sans rotation sur connaissance d'un tiers. Statistiques données sur les 51 (17,76 contre 5,10/18) et sur les 36 vues (17,67 contre 4,67/18) ; riposte et tête assertées sur les 51 ; répartition champ/portée assertée. §1.3, §4.3, §11, §14.3, §19, PA-4 |
| RL-04 | majeur | Cas B : mesures reprises de l'annexe de la version 1, sans assertion | **Corrigé** : nouvelle expérience E-08 (0/0 à genou, penché ou non ; 18/6 debout ; 0, 6, 9, 12 et 18/18 selon la hauteur de l'œil), mêmes valeurs que la version 1. §4.2 |
| RL-05 | majeur | Seconde exigence de M8-C04 (« un tireur dont l'œil dépasse d'un abri expose au moins une partie de sa tête ») non citée | **Corrigé** : citée et rattachée aux §4.3 et §5.1, à PA-2, PA-4 et PA-10, et aux critères de P-1. Elle est assertée sur la tranche de la tête dans E-03 (quatre volumes, debout et à genou) et dans E-07 (36 cibles, debout et à genou) |
| RL-06 | majeur | Règles touchées incomplètes et incohérentes entre §11 et §16 ; intériorité de l'œil attribuée à M7-C02 au lieu de M7-C01 | **Corrigé** : liste unique au §16 (M7-C01, M7-C02, M7-C03, M7-C04, M7-C09, M8-C03, M8-C04, M8-C06, M8-C09, M8-C12, M8-C14), renvoi depuis le §11 ; §3 rectifié |
| RL-07 | majeur | État de penché d'une cible connue sans être vue (révélation, déclaration) non traité : fuite ou divergence entre l'aperçu et le tir | **Traité** : nouveau paragraphe du §7 et nouvel arbitrage PA-19 (état réel, dernier état vu, neutre nominal). Constat au code de T1 : `BattleState.ViewOf` décrit déjà toute unité connue dans son état réel courant. Reco. : état réel |
| RL-08 | mineur | Renumérotation des PA par rapport à la version 1, sur laquelle porte l'avis de principe | **Corrigé** : PA-1 à PA-11 reprennent les numéros et objets de la version 1 ; nouveaux arbitrages PA-12 à PA-19 ; table de correspondance avec la version provisoire au §15 |
| RL-09 | mineur | Coût du changement de côté (4 TU) et coût de la rotation composée (rotation seule) incohérents ; rotation composée non traitée comme déclencheur de réaction | **Traité** : écart justifié au §6.2 ; sous-choix PA-5 d (rotation seule ou + 2 TU) ; la rotation composée est ajoutée aux déclencheurs proposés (§8.2, PA-17) |
| RL-10 | mineur | « Double calcul » trop fort : points visés non recalculés par l'oracle ; seuils non croisés | **Corrigé** : §2.2 décrit exactement ce qui est croisé ; en-tête de `LeanExperiments.cs` aligné ; limite ajoutée au §19 |
| RL-11 | mineur | Assertions faibles ou absentes (E-02, E-03, E-04, E-05, E-06 b, E-07) | **Corrigé en partie** : E-02, les 9 couples ; E-03, les 8 mesures et les vues ; E-04, un mur d'arête en orthogonal et deux en diagonale ; E-06 (b), la source exacte « Sight » ; E-07, les totaux. E-05 reste un constat arithmétique : `Footprint.AroundPivot` n'accepte qu'un décalage le long de la face, un pivot latéral n'y est donc pas exprimable, et l'étude le dit (§2.2). Les voisins debout ou à genou d'E-04 restent une vérification de construction. Nombre d'assertions : de 40 à 59 avec le second cycle |
| RL-12 | mineur | E-06 (f) : « cible connue d'un équipier » alors que c'est une déclaration du scénario | **Corrigé** : libellé du §7 et du journal (déclaration, M8-C14, qui tient lieu de la vue d'un équipier) |
| RL-13 | mineur | « Ne dépasse jamais 750 mm » : distance non précisée, à côté du rayon euclidien de 808 mm | **Corrigé** : §5.2 précise « en x comme en y » et renvoie au §6.1 pour le rayon |
| RL-14 | mineur | Exploitation manquante : penché refusé comme sonde gratuite | **Corrigé** : ligne X9 du §8.1 |
| RL-15 | remarque | « M1 » désigne à la fois le jalon de `MEC-0008` et un modèle de l'étude | **Corrigé** : « jalon M1 de `MEC-0008` » aux §10 et §17 ; note au §11 |
| RL-16 | remarque | Trois formulations inexactes (§1.1, §4.2, §4.1) | **Corrigé** : œil à 750 mm au nord du plan de la façade ; l'œil dépasse du muret de 50 mm, la tête de 200 mm ; « H3 est exposé à 8/18 » |
| RL-17 | remarque | Arbitrages pas tous décidables : PA-10 à une seule option, T4 non décidable, coûts groupés, posture absente des fins du penché | **Corrigé** : PA-10 (b) « grille fixe », avec ses conséquences ; PA-17 « orientation, sans décision avant T4 » ; PA-5 en quatre sous-choix ; PA-6 liste les fins du penché, changement de posture compris |
| RL-18 | remarque | `resultats.txt` sans commit ni SDK ; ordre des sections dépendant de xUnit | **Corrigé** : `run.sh` écrit en première ligne le commit de T1 et la version du SDK, et signale l'ordre variable ; il ajoute en dernière ligne la synthèse de `dotnet test` (SC-08). La date n'est pas écrite, pour garder une sortie comparable d'une exécution à l'autre |
| RL-19 | remarque | OXCE déclenche aussi la réaction après un corps à corps et une chute | **Corrigé** : mentionné au §8.2 |

## Second cycle de relecture

**Relecteur.** Un autre agent, distinct du rédacteur et du premier relecteur. Il a vérifié le traitement des 19 constats, les chiffres, le nouvel oracle, E-07, E-08 et PA-19, et a recalculé E-07 indépendamment. Il n'a pas réexécuté `run.sh`, et n'a modifié aucun fichier.

**Verdict.** Conforme avec réserves : 8 constats, dont 1 majeur.

**Vérifications jugées justes :**

- les traitements de RL-01, RL-02, RL-04 à RL-10 et RL-12 à RL-19, avec les références OXCE de RL-19 relues ;
- le nouvel oracle, couché et penché compris ;
- E-08 ;
- l'affirmation de PA-19 sur `BattleState.ViewOf` ;
- la concordance de tous les chiffres avec `resultats.txt` ;
- le compte des assertions ;
- le périmètre.

| # | Gravité | Constat (résumé) | Traitement |
|---|---|---|---|
| SC-01 | majeur | Les 15 cibles « hors du champ » d'E-07 sont toutes dans le champ, au-delà de 18 m ; la rotation vers le sud-est n'avait pas d'objet ; riposte et tête non mesurées sur elles | **Corrigé** : rotation retirée ; champ et portée comptés et assertés (0 hors du champ, 15 au-delà de 18 m) ; riposte et tête assertées sur les 51 ; triplet (36, 51, 36) asserté pour les trois configurations ; étude et RL-03 rectifiés |
| SC-02 | mineur | PA-1 à PA-11 : lettres d'option changées, options de la version 1 abandonnées sans le dire | **Corrigé** : §15 dit « reformulées et relettrées » et liste les options abandonnées avec leur motif |
| SC-03 | mineur | PA-10 (b) : la seconde exigence de M8-C04 ne « tombe » pas, elle serait violée | **Corrigé** : « incompatible avec la seconde exigence acceptée de M8-C04, cette option suppose que le propriétaire modifie M8-C04 » |
| SC-04 | mineur | 548 mm et le coin vu, E-06 (f) 18/18 et 66 %, triplet d'E-07 hors « tête et épaules » debout : non assertés | **Corrigé** : expositions et vues assertées pour chaque L de 547 à 750 ; seul point visé visible à 548 mm asserté (17 700 ; 10 800 ; 1 800) ; 18/18 et 66 % assertés ; triplet asserté partout |
| SC-05 | mineur | « Mêmes chiffres debout et à genou » alors que le buste n'est mesuré que debout ; débord à genou non mesuré | **Corrigé** : §4.3 et §5.2 précisent ce qui est mesuré et ce qui est déduit |
| SC-06 | remarque | `OraclePoints` dépend de l'ordre des points de l'oracle | **Corrigé** : commentaire ; l'égalité des comptes, tranche haute comprise, le contrôle |
| SC-07 | remarque | §18 disait « 19 constats traités » malgré RL-11 partiel | **Corrigé** : §18 aligné |
| SC-08 | remarque | La ligne « Passed! » n'était pas dans `resultats.txt` | **Corrigé** : `run.sh` l'y ajoute |

## Réexécution après traitement

`bash docs/reviews/ETUDE-PRISE-ANGLE-EXPOSITION-EXPERIENCES/run.sh` :

- résultat, après le second cycle : `Passed! - Failed: 0, Passed: 8, Skipped: 0, Total: 8`, ligne reprise à la fin de `resultats.txt` ;
- code de sortie : 0 ;
- SDK .NET : 10.0.116 ;
- code de T1 : `35b60accbdf9f2d00c3cb10e879a6a19bf85e325`.

Les chiffres de l'étude ont été repris de cette sortie.

## Constats restés ouverts

Après le second cycle, aucun constat majeur ne reste ouvert.

- **RL-11, en partie.** E-05 reste arithmétique, et les voisins debout d'E-04 restent une vérification de construction.
- **Pourquoi c'est sans conséquence.** Ces deux points touchent au futur noyau du penché, qui reste à écrire. Ils relèvent des tests d'acceptation de P-1 et P-2, écrits contre l'API réelle par un agent indépendant (§16).
