# Bastion — LOT-1V v1.0 : inscription de `MEC-0008` et clôture de `MEC-0009`

**Date :** 14 décembre 2026. **Mandat :** LOT-1V v1.0 du propriétaire, message du 14 décembre 2026 à 14:01:03 UTC (`docs/mandates/BASTION-MANDAT-LOT-1V-v1.0-transcription.md`). **Base :** `origin/main` = `e0660e4ca72caaa4783190958ad89e9c597e57bc`, vérifiée après `git fetch origin main`. **Branche :** `claude/lot-1v-inscription-mec-0008`. **Nature :** strictement documentaire ; ni moteur, ni client, ni tests, ni harnais, ni `CLAUDE.md`.

## En bref

- **`MEC-0009` est close** : annotation définitive de son état d'implémentation (U1 et U2 intégrées et validées), dans un commit isolé ; texte historique conservé ; U3 reste hors périmètre.
- **`MEC-0008` — Premier affrontement tactique est inscrite**, `MODIFICATION-VALIDEE`, décision acceptée du 14 décembre 2026, périmètre T1 et T2, un mandat d'implémentation par tranche. Elle consigne CB1 à CB8 avec les amendements CB2 (Dextérité et Perception), CB3 (chance bornée à 0 et 100 %, 18 points d'exposition) et CB6 (révélation du tireur jusqu'à son premier déplacement ou la fin de la prochaine phase du camp visé).
- **Les huit modifications du §4.9** sont annotées à leur place dans `MEC-0006`, `MEC-0007` et `MEC-0009`, limitées aux scénarios de combat, mécanismes provisoires compris (une neuvième, M8-Q3, est ajoutée par la v1.1).
- **À soumettre au propriétaire avant T1** : les tables expérimentales de conversion de la Dextérité et de la Perception (§5) et trois questions fonctionnelles que les décisions ne tranchent pas (§7).
- **Mise à jour LOT-1V v1.1 (§12)** : le propriétaire a accepté les tables, les profils et les paramètres du fusil comme paramètres expérimentaux de T1, et tranché M8-Q1 à M8-Q3. Plus rien n'est en attente de décision pour `MEC-0008`.

## 1. Fichiers et commits

| Fichier | Changement |
|---|---|
| `docs/mandates/BASTION-MANDAT-LOT-1V-v1.0-transcription.md` | transcription du mandat (SHA-256 `83fbd2e236145d5551ebb17379cd54e1fe03728f55b3180db302564c8df39fa7`) |
| `docs/mandates/README.md` | ligne d'index du mandat |
| `docs/gameplay/GAMEPLAY-DECISIONS.md` | clôture de `MEC-0009` ; fiche `MEC-0008` ; annotations du §4.9 ; en-tête du registre |
| `docs/reviews/LOT-1V-INSCRIPTION-MEC-0008.md` | le présent rapport |
| `docs/reviews/LOT-1V-INSCRIPTION-MEC-0008-RELECTURE.md` | relecture indépendante |

Commits, dans l'ordre : archivage du mandat ; annotation de `MEC-0009` seule (commit isolé, §4 du mandat) ; fiche `MEC-0008` et annotations ; rapports. Les identifiants figurent dans la PR.

## 2. Clôture de `MEC-0009`

Annotation du champ « État d'implémentation » (intégrée) et section 11 nouvelle : U1 (PR nº 45, `b4e6b103c037e950018f6a165704bf1335790cc4`, cinq critères satisfaisants) ; U2 (PR nº 47, `e0660e4ca72caaa4783190958ad89e9c597e57bc`, sept critères satisfaisants, emprise diagonale et message générique des jambes conservés). Aucun texte antérieur supprimé. U3 et la préparation de l'IA restent hors de `MEC-0009`.

## 3. Fiche `MEC-0008`

Insérée entre `MEC-0007` et `MEC-0009`, sur le gabarit du registre et le modèle de `MEC-0009`.

| Section | Contenu | Source |
|---|---|---|
| 2 | les huit décisions, en extraits exacts du mandat | mandat §6, §7 |
| 3 | M8-C01 à M8-C13 | CB1 à CB8 et règles rattachées de la synthèse |
| 4 | révélation du tireur dans le cycle Joueur, Hostile, Neutre ; tests R1 à R9 | CB6 amendée ; mandat §6 |
| 5 | invariants M8-I01 à M8-I05 | `MEC-0006`, `MEC-0007` |
| 6 | les huit modifications du §4.9, avec leur lieu d'annotation | mandat §7 |
| 7 | valeurs acceptées ; propositions de travail non acceptées (acceptées depuis comme paramètres expérimentaux de T1, mandat v1.1) | mandat §8 |
| 8, 9 | mécanismes provisoires et échéances envisagées ; exclusions | mandat §9 ; synthèse §6.2 |
| 10 | questions ouvertes M8-Q1 à M8-Q3 (closes depuis, mandat v1.1) | §7 du présent rapport |
| 11, 12 | critères d'acceptation de T1 et T2 ; traçabilité | mandat §10 |

**Traitement des amendements.**
- **CB2** : la caractéristique « Tir » de la synthèse n'apparaît plus que comme obsolète ; la Perception est déclarée sans effet sur la vision dans M8-C01, M8-I05, la section 1 et les exclusions.
- **CB3** : la formule à Dextérité et Perception ; bornes de 0 et 100 % sans 5 et 95 % ; grille de 18 points comme dispositif accepté pour T1 ; refus sur exposition nulle ; ligne de tir dégagée.
- **CB6** : seule la forme amendée est inscrite. L'option initiale de la synthèse (suivi jusqu'au premier pas dans une phase ultérieure du camp du tireur, renouvellement, fin à la neutralisation, état courant suivi) n'est reprise nulle part.

**Règles « rattachées ».** Le mandat reprend les options A « et leurs règles rattachées » pour CB4, CB5 et CB7, et cite la synthèse pour le départage des rotations, les motifs de refus, les contraintes de chute et les critères de l'IA. Ces règles sont inscrites avec la marque « Rattaché » et leur source. Les points que la synthèse laissait au mandat de T1 sont dits tels quels (ordre des contrôles d'un tir, placement exact des trois points sur la largeur), sans être tranchés ici.

## 4. Annotations des règles acceptées (§4.9)

Format commun : « *(Annotation ajoutée le 14 décembre 2026 par le LOT-1V v1.0 : texte historique conservé. …)* », ajoutée en fin de règle, sans suppression.

| Modification autorisée | Annotations |
|---|---|
| Exclusions de `MEC-0006` §9 et de `MEC-0007` §7 | `MEC-0006` §9, première puce ; `MEC-0007` §7 |
| M7-C09, moments : la mort | M7-C09 (1) |
| M7-C09, sources : révélation du tireur et expiration | M7-C09 (2) |
| Locomotion des Hostiles en T2 | M6-C09, M9-C01, M6-C12, M6-C13, M7-C08 |
| Rotation de tir des Hostiles dès T1, posture en T2 | M7-C04, M7-C03 |
| Fin de l'inactivité des Hostiles dès T1 | M6-C03 (QO-12 dans la même mesure) ; `MEC-0006` §10, « Contrôleurs Hostile et Neutre sans action » ; `MEC-0007` §5, « Maintenus » |
| B-3 remplacée par l'issue | M6-C06 ; 1Q-A10.3 (`MEC-0006` §12) ; `MEC-0006` §10, « Suspension sans reprise ni issue » ; `MEC-0007` §5, « Maintenus » |
| Exception de non-fuite | M6-C16, M7-C10 |

Annotations de cohérence, sans changement de règle : en-tête du registre (neuf fiches) ; en-tête de `MEC-0009` et sa puce « Combat » (section 7), qui disaient `MEC-0008` non créée et D1 à D21 ouvertes. QO-12 figure dans un document de revue du LOT-1K, non modifié : sa modification est consignée à M6-C03 et dans la section 6 de la fiche.

Chaque annotation dit « dans les seuls scénarios de combat » et la tranche ; les anciens scénarios techniques gardent leurs comportements (M8-I01).

## 5. Paramètres expérimentaux : proposition unique (acceptée par le mandat v1.1 ; voir le §12 du présent rapport)

*(Texte de la v1.0 ; depuis la v1.1, ces tables, profils et paramètres sont des paramètres expérimentaux acceptés pour T1, fiche section 7.)* Distinction tenue dans la fiche (section 7) : sont **acceptés** l'échelle de 1 à 6, les bornes de 0 et 100 %, les 18 points d'exposition, l'intensité de 50 à 150 %, ainsi que le tirage de 1 à 100 (CB3) et l'absence de dépense d'énergie (CB4) ; sont **proposés** les points de vie, le fusil, les coûts, les portées et les munitions du §8 du mandat. Le §8 range aussi « Énergie des actions de combat : 0 » parmi les propositions : la fiche l'y garde pour mémoire en notant que CB4 l'impose. Les tables ci-dessous sont nouvelles, **non inscrites au registre**, et soumises au propriétaire.

### 5.1 Tables proposées

**Dextérité → précision de base** (36 + 8 × DEX) :

| DEX | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---:|---:|---:|---:|---:|---:|
| Précision de base | 44 | 52 | 60 | 68 | 76 | 84 |

**Perception → pente de la perte à distance.** La perte vaut une pente, fonction de la Perception, multipliée par le nombre de cases au-delà de la portée efficace de l'arme ; portées efficace et maximale de l'arme inchangées. Pente = (9 − PER) / 2 points par case :

| PER | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---:|---:|---:|---:|---:|---:|
| Points perdus par case au-delà de la portée efficace | 4 | 3,5 | 3 | 2,5 | 2 | 1,5 |

Perte = pente(PER) × max(0, distance − portée efficace), la distance étant celle de CB3, éventuellement irrationnelle en diagonale. Chance = (base + mode − perte) × exposition, arrondie une fois au plus proche (moitié vers le haut), puis bornée entre 0 et 100.

**Profils d'essai proposés :** soldat DEX 3, PER 3 ; Hostile DEX 2, PER 3. Profils des exemples : faible DEX 2, PER 2 ; moyen DEX 3, PER 3 ; élevé DEX 5, PER 5.

**Raisons.**
- Un profil moyen (DEX 3, PER 3) retrouve exactement la formule de la synthèse : précision de base 60, 3 points de perte par case au-delà de 10 cases.
- La Perception module la pente sans déplacer la portée efficace de l'arme : CB3 demande de « respecter les portées efficace et maximale de l'arme ». Une première version de ce rapport décalait plutôt la portée efficace selon la Perception (de 6 à 16 cases) ; la relecture a jugé que cela pouvait se lire comme contraire à CB3, d'où la forme retenue ici.
- Deux tables à six entrées ; la pente est rationnelle (demi-points), ce que l'arithmétique exacte admet (M8-I02).
- Le terme avant exposition ne dépasse jamais 99 (DEX 6, 84, et tir visé, + 15) : aucun profil n'atteint 100 % ; la table de Dextérité et le modificateur en sont la cause. Il peut être négatif à longue distance (jusqu'à − 16 : DEX 1, PER 1, 25 cases) ; la borne finale le ramène à 0.
- La Perception n'agit que sur la précision à distance : ni portée visuelle, ni champ, ni yeux, ni découverte (CB2).

### 5.2 Exemples chiffrés

Chances en %, tir instantané / tir visé (+ 15). Exposition complète 18/18 ; partielle 9/18 (cible debout derrière le muret, §2.2 de la synthèse) et 3/18 (cible à genou derrière le muret). Distances orthogonales en cases. Calculs refaits par un script jetable, hors dépôt, en fractions exactes.

| Profil | Distance | 18/18 | 9/18 | 3/18 |
|---|---|---|---|---|
| faible (52 ; 3,5 par case) | 6 | 52 / 67 | 26 / 34 | 9 / 11 |
| | 12 | 45 / 60 | 23 / 30 | 8 / 10 |
| | 20 | 17 / 32 | 9 / 16 | 3 / 5 |
| | 25 | 0 / 15 | 0 / 7 | 0 / 2 |
| moyen (60 ; 3 par case) | 6 | 60 / 75 | 30 / 38 | 10 / 13 |
| | 12 | 54 / 69 | 27 / 35 | 9 / 12 |
| | 20 | 30 / 45 | 15 / 23 | 5 / 8 |
| | 25 | 15 / 30 | 8 / 15 | 3 / 5 |
| élevé (76 ; 2 par case) | 6 | 76 / 91 | 38 / 46 | 13 / 15 |
| | 12 | 72 / 87 | 36 / 44 | 12 / 15 |
| | 20 | 56 / 71 | 28 / 36 | 9 / 12 |
| | 25 | 46 / 61 | 23 / 31 | 8 / 10 |

- **Diagonale**, profil moyen, cible à 15 cases sur chaque axe : distance 15√2 ≈ 21,21 ; perte ≈ 33,64 ; chances 26 / 41 à découvert, 13 / 21 à 9/18. L'arrondi unique se fait par un encadrement entier exact.
- **Comparaison avec la synthèse** (« Tir 3 » et « Tir 2 », bornes 5 et 95 %). Le profil moyen donne les mêmes valeurs que « Tir 3 » tant que la chance reste entre 5 et 95 % ; en dessous, la nouvelle borne de 0 % les abaisse (moyen, 25 cases, 3/18 : 3 / 5 contre 5 / 5). Un Hostile DEX 2, PER 3 a 52 au lieu de 50 de précision de base, avec la même pente. La létalité de la synthèse (§5.2) est inchangée, puisque les points de vie (30) et la puissance (12) le sont : deux à cinq coups au but, trois en moyenne.
- **Chance nulle.** Une chance de 0 % apparaît à longue distance pour un profil faible, même à découvert (25 cases, tir instantané) ; le tir reste permis (CB3), voir le §6, point 5.

## 6. Interactions critiques pour les mandats de T1 et T2

Constats, sans règle nouvelle ; ils relèvent des mandats (choix techniques, `CLAUDE.md` §2) ou de l'essai.

1. **Ordre des contrôles d'un tir et non-fuite.** La chance, l'exposition et les refus lisent la vue du camp ; seule la rotation se contrôle sur l'état réel, avec révélation par obstruction. Le mandat de T1 fixe l'ordre des contrôles. Par exemple, contrôler les TU (rotation comprise) avant le volume balayé, comme M7-C04, pour qu'un manque de TU ne révèle rien.
2. **Rotation de tir et perception.** Une rotation acceptée est un moment de réévaluation (M7-C09) : elle peut révéler de nouveaux ennemis avant le tir. Aucune règle n'interrompt un tir pour autant.
3. **Mort.** Séquence à fixer par le mandat : dégâts, mort, chute, réévaluation de la perception, puis vérification de l'issue. Un guetteur tué cesse d'informer son camp, et des cibles peuvent disparaître sans trace (S12). Un corps tombé derrière un abri bas peut sortir de la vue.
4. **CB6 et Hostiles postés (T1).** Un soldat qui tire puis se déplace hors de la vue n'est plus connu des Hostiles, qui n'ont pas de mémoire (S12). C'est l'effet voulu de l'amendement : « aucun suivi automatique ». La passivité apparente des Hostiles postés est à juger à l'essai ; T2 la corrige en partie.
5. **IA et chance nulle.** La doctrine de CB7 fait tirer un Hostile tant qu'il a une cible exposée et à portée, et une chance de 0 % n'est pas un refus. Un Hostile peut donc dépenser ses cartouches sans aucune chance de toucher. C'est un levier de doctrine à observer à l'essai de T1. La fiche ne le tranche pas.
6. **Obstruction lors d'une rotation de tir Hostile (T1).** Une unité du Joueur révélée par obstruction reste connue du camp Hostile jusqu'au premier pas accepté de l'Hostile (M6-C12 (c)). En T1, ce pas n'arrive jamais : c'est un suivi durable, à observer à l'essai. Le cas est rare : un bloqueur aussi proche est en général déjà au contact (M7-C07).
7. **Hasard.** C'est le premier aléa de la simulation. L'ordre des tirages (touché, puis intensité) et l'ordre canonique d'activation des Hostiles sont fixés par le mandat de T1. Les tests imposent les tirages.
8. **Performance.** Une évaluation d'exposition coûte 18 lignes par paire d'unités, contre 9 dans la synthèse du LOT-1T. L'IA de T2 la multiplie par les destinations, les postures et les ennemis. Cela se mesure dès T1 ; le cache relève du mandat de T2 (L3, CB7).
9. **Issue et scénarios.** L'issue n'est vérifiée qu'après une mort. Un scénario de combat créé sans unité apte dans un camp devrait être refusé par sa propre définition ; c'est un choix du mandat de T1, sans règle nouvelle.
10. **Œil nominal (CB7, D18).** L'IA calcule l'exposition des ennemis avec l'œil nominal de leur posture, puisque la vue ne donne pas leur profil. Avec les données actuelles, l'œil nominal et l'œil réel coïncident.
11. **Rechargement.** Le chargeur engagé est remplacé par le plus plein de la réserve, même s'il l'est moins que celui retiré (CB4) ; le joueur choisit donc le moment de recharger. L'IA ne recharge en fin d'activation que si la réserve contient un chargeur plus plein (M8-C10).
12. **Œil décalé.** Avec les données actuelles, la rotation de tir ne déplace pas l'œil (décalages nuls debout et à genou, œil couché au centre de la case de référence). Si un profil futur décalait l'œil, l'exposition devrait se calculer après la rotation : à fixer par le mandat de T1.
13. **Client.** U2 étant fusionnée, T1 peut toucher `BattleBoard` et `BattleScene` sans conflit de séquencement avec la locomotion.

## 7. Ambiguïtés fonctionnelles signalées par la version 1.0 (résolues par le mandat v1.1 ; voir le §12 du présent rapport)

Le mandat demandait d'examiner trois points de CB6.
- **Renouvellement par un nouveau tir.** Lecture de la v1.0 : chaque tir accepté crée une révélation, avec ses propres échéances. Remplacée par la décision M8-Q1 de la v1.1 : « Chaque nouveau tir accepté renouvelle la révélation » (§12) ; l'effet est le même dans T1 et T2.
- **Calendrier des phases.** Il est entièrement défini dans T1 et T2 (fiche, section 4) :
  - un tir a toujours lieu hors des phases du camp visé ;
  - la phase Neutre ne clôt aucune révélation ;
  - une phase du camp visé ne peut pas être sautée sans que l'issue soit acquise.
  - Le seul cas non couvert est un tir pendant la phase du camp visé : le tir de réaction, en T4, hors périmètre.
- **Neutralisation du tireur.** C'est une ambiguïté réelle (M8-Q2 ci-dessous).

Restent trois questions pour le propriétaire :
- **M8-Q1 — « Premier déplacement accepté du tireur ».** Est-ce le premier pas accepté, comme pour l'obstruction, ou l'acceptation de l'ordre ? Une rotation ou un changement de posture comptent-ils comme un déplacement ?
- **M8-Q2 — Tireur tué pendant sa révélation.** Son corps reste-t-il connu du camp visé jusqu'à l'échéance, ou la révélation cesse-t-elle à la mort ?
- **M8-Q3 — Connaissances déclarées (M6-C08, 1P-Q6 a).** Elles durent « tant que la situation reste inchangée ». Un Hostile déclaré qui pivote, tire, recharge ou meurt perd-il sa déclaration ? Cette règle n'est pas parmi les huit modifications autorisées.

## 8. Vérifications

| Contrôle | Commande | Résultat |
|---|---|---|
| Base | `git fetch origin main` ; `git rev-parse origin/main` | `e0660e4ca72caaa4783190958ad89e9c597e57bc`, conforme au mandat |
| Empreinte du mandat | `sha256sum docs/mandates/BASTION-MANDAT-LOT-1V-v1.0-transcription.md` | `83fbd2e2…8df39fa7`, reportée à l'index |
| Périmètre du diff | `git diff --name-only origin/main...HEAD` | les cinq fichiers du §1, tous autorisés par le §12 du mandat |
| Texte historique | script de la relecture : chaque ligne retirée du registre est retrouvée intacte en tête d'une ligne ajoutée | conforme (annotations en fin de ligne seulement) ; `git diff --check` propre |
| Contrôle de traçabilité | logique de `scripts/harness/check-simulation-trace.sh` appliquée à `MEC-0008` | décision lue « acceptée » ; une première rédaction citait « restent reportées » dans la cellule, ce qui aurait fait échouer la future ligne « Traçabilité simulation : MEC-0008 » : corrigée |
| Harnais | `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec, code 0 |
| CI de la PR | GitHub Actions | voir la PR |

`dotnet build`, `dotnet test` et `dotnet format` ne sont pas exécutés localement : aucun fichier de code ni de test n'est modifié. La CI les exécute sur la PR.

## 9. Limites

- Aucune exécution du moteur. Les exemples du §5 sont calculés hors moteur, par un script jetable non versé ; l'exposition de 3/18 et de 9/18 reprend la coupe plane de la synthèse (§2.2), non certifiée par l'oracle du dépôt.
- Le texte des amendements CB2, CB3 et CB6 n'est connu que par le mandat ; aucune autre trace dans le dépôt.
- Kowlting et OXCE n'ont pas été relus (mandat §3) ; leurs apports sont ceux des documents cités.

## 10. Points soumis au propriétaire (version 1.0 ; tranchés par le mandat v1.1 ; voir le §12 du présent rapport)

1. Les tables expérimentales du §5.1 (Dextérité, pente selon la Perception) et les profils d'essai, à valider ou corriger avant l'autorisation de T1.
2. Les questions M8-Q1 à M8-Q3 du §7.

## 11. Relecture indépendante

Agent distinct du rédacteur, en lecture seule sur le dépôt : `docs/reviews/LOT-1V-INSCRIPTION-MEC-0008-RELECTURE.md`. Verdict : **conforme avec réserves** ; aucun point bloquant ni majeur, treize mineurs, six suggestions. Traitement :
- **Corrigés dans le registre** : m1 (source de la clôture de U2), m2 (énergie et tirage : classement expliqué), m3 (condition de la déduction sur les phases), m4 (R3 scindé en R3a et R3b), m5 (choix de la posture avant le déplacement, D19 étendue ; « reprend » D17 et D19), m6 (marche non debout des Hostiles dans les exclusions levées), m7 (connaissances déclarées et absence de reprise dans « Maintenus »), m8 (B-3, document de revue non modifié), m9 (marques « déduit » pour la non-fuite), m10 (point au milieu de chaque tranche), m11 (désignation de la cible, rattachée à CB3), s3 (R1 et R2 complétés), s4 (mention d'effet de M7-C10).
- **m12** : la forme du seuil décalé par la Perception est remplacée par une pente selon la Perception, à portée efficace fixe (§5.1) ; le choix final reste au propriétaire avec les tables.
- **m13** : comparaison avec la synthèse et origine du maximum de 99 corrigées ; terme négatif mentionné (§5.1, §5.2).
- **s1, s2, s5** : ajoutés aux interactions (§6, points 6, 11 et 12). **s6** : sans changement ; M6-C15 et M7-C10 se lisent pour le camp Hostile par l'annotation générale « lues pour leur camp » de la section 6 de la fiche.

## 12. Mandat LOT-1V v1.1 : clôture de `MEC-0008`

**Mandat :** message du propriétaire du 14 décembre 2026 à 14:46:53 UTC (`docs/mandates/BASTION-MANDAT-LOT-1V-v1.1-transcription.md`, SHA-256 `3dbd3967d0b779501bdeb01d52b9d3decf60b8fd4a188c3d9b5e331c0e8727a4`). **Départ vérifié :** branche `claude/lot-1v-inscription-mec-0008` à `54fcb6cab2a2fccd4b50cc947815d2ca73edaf0a`, `origin/main` à `e0660e4ca72caaa4783190958ad89e9c597e57bc`, CI de la PR nº 48 réussie sur ce commit (push et pull_request).

**Inscrit dans `MEC-0008`** (texte non encore publié dans `main`, mis à jour en place, provenance complétée) :
- **Section 7** : tables de la Dextérité et de la Perception, formules, profils (Joueur 3/3, Hostile 2/3) et paramètres du fusil et de la santé, dont « 2 chargeurs de réserve, pleins au départ », comme paramètres expérimentaux acceptés pour T1, non comme équilibrage ; M8-C01, M8-C02 et M8-C05 y renvoient.
- **M8-Q1 et M8-Q2** : M8-C09 et la section 4 ont trois événements d'expiration (premier pas physiquement exécuté et accepté, quel que soit le mode ; mort du tireur ; fin de la prochaine phase complète du camp visé) ; ni un ordre refusé ou bloqué, ni une rotation, ni un changement de posture, ni un rechargement ne l'interrompent ; chaque nouveau tir accepté la renouvelle ; tests R2, R3a, R3b et R7 adaptés, R10 ajouté (mort du tireur).
- **M8-Q3** : nouvelle règle M8-C14 (expiration des connaissances déclarées dans les seuls scénarios de combat), nouvelle ligne de la section 6, annotations de M6-C08 et de la source « déclaration du scénario » de M6-C14, point (3) de l'annotation de M7-C09, renvoi de la ligne « Maintenus » de `MEC-0007`. Les scénarios techniques gardent la règle historique.
- **Section 10** : questions closes, avec leur décision et leur lieu d'inscription. **Section 11** : critères de T1 complétés (R1 à R10, connaissances déclarées, paramètres).
- Aucun autre arbitrage du combat n'est modifié.

**Lecture retenue, à confirmer par la relecture.** « Changement effectif d'orientation » (M8-Q3) comprend toute rotation exécutée : volontaire, nécessaire au tir ou préparatoire d'un pas ; c'est la lecture de « effectif » et de « un tir sans rotation effective », marquée « déduit » dans M8-C14. Une déclaration expirée ne renaît pas (« expire »).

**Relecture indépendante de la v1.1** (section ajoutée à `docs/reviews/LOT-1V-INSCRIPTION-MEC-0008-RELECTURE.md`) : **conforme avec réserves** ; aucun bloquant, un majeur, dix mineurs, six suggestions. Corrigés : M1 (exclusion « Perception » de la section 9 alignée sur M8-C14), m1 (section 1 : M6-C08 et M6-C14), m2 (titre et introduction de la section 6), m3 (annotations M7-C09 et « Maintenus » datées aussi v1.1), m4 (reste du modèle v1.0 retiré de la section 4), m5 (obstruction ajoutée à R10), m6, s2 et s3 (déductions de M8-C14 marquées, redondance retirée), m7 et m8 (passages v1.0 du rapport signalés comme tels, renvois corrigés), m9 (contrôles ci-dessous), m10 (section 12 alignée sur le §3 du mandat), s1 sans objet (libellés seulement développés), s4 (exposition imposée dans les critères de T1). Laissés au mandat de T1 : s5 (la limite « les déclarations ne s'usent jamais » de `MEC-0006` §10 et la ligne 1P-Q6 a ne sont pas annotées, hors de la liste du §6 du mandat v1.1 ; M6-C08 et M6-C14 annotées suffisent à l'effet) et s6 (atomicité de la rotation de tir et de la révélation, à tester). Point signalé : le mandat accepte les paramètres « pour T1 » ; la section 7 le dit, et leur reprise pour T2 relève du mandat de T2.

**Contrôles de la v1.1.**

| Contrôle | Résultat |
|---|---|
| Références de départ | `origin/main` = `e0660e4`, branche = `54fcb6c`, CI réussie sur `54fcb6c` (push et pull_request) |
| Empreinte du mandat v1.1 | `3dbd3967…0c8727a4`, reportée à l'index |
| Texte historique de `main` | chaque ligne retirée par la PR se retrouve en tête d'une ligne ajoutée (annotation en fin de ligne seulement) ; `git diff --check` propre |
| Contrôle de traçabilité appliqué à `MEC-0008` | décision lue « acceptée », sans « refusée » ni « reportée » |
| `bash scripts/harness/test-hooks.sh` | 75 tests, 0 échec, code 0 |
| Exemples numériques | 72 chances et diagonale recalculées par la relecture, identiques |
| CI sur le commit final | voir la PR nº 48 |
