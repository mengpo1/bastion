# Bastion — LOT-1V v1.0 : relecture indépendante de l'inscription de `MEC-0008` et de la clôture de `MEC-0009`

**Date :** 14 décembre 2026. **Relecteur :** agent distinct du rédacteur, sans part à la rédaction de la fiche, des annotations ni du rapport. **Mandat :** LOT-1V v1.0, §11 (`docs/mandates/BASTION-MANDAT-LOT-1V-v1.0-transcription.md`). **Branche relue :** `claude/lot-1v-inscription-mec-0008`, `HEAD` = `bb57d93`, base `origin/main` = `e0660e4ca72caaa4783190958ad89e9c597e57bc`.

> Le relecteur ne s'accorde pas la validation finale : elle appartient au propriétaire. Aucun fichier du dépôt n'a été modifié par la relecture, hormis la création du présent rapport ; aucune commande Git en écriture n'a été exécutée.

## 1. Périmètre relu

- `git diff origin/main...HEAD -- docs/gameplay/GAMEPLAY-DECISIONS.md` : fiche `MEC-0008` (l. 1362 à 1584), annotations datées « LOT-1V v1.0 » dans l'en-tête du registre, `MEC-0006`, `MEC-0007` et `MEC-0009`, section 11 de `MEC-0009`.
- `docs/reviews/LOT-1V-INSCRIPTION-MEC-0008.md` (« le rapport »), non encore commité.
- Pour comparaison : le mandat (§3 à §13), la synthèse `docs/reviews/LOT-1U-PREPARATION-COMBAT-MEC-0008.md` (CB1 à CB8, §4.9, §5, §6.2, §7, §9), `docs/reviews/LOT-1T-SYNTHESE-ARBITRAGES-MEC-0008.md` (D15, D17, D18, D19), `docs/reviews/LOT-1U-ETUDE-DEPLACEMENTS-POSTURES.md` (§7), `docs/reviews/LOT-1U-U2-REPTATION.md` (clôture de U2), le mandat LOT-1U v1.5, les fiches `MEC-0006`, `MEC-0007` et `MEC-0009` (lecture par plages), `scripts/harness/check-simulation-trace.sh`.

## 2. Méthode et contrôles exécutés

| Contrôle | Commande ou méthode | Résultat observé |
|---|---|---|
| Base | `git rev-parse origin/main` | `e0660e4ca72caaa4783190958ad89e9c597e57bc`, conforme au mandat |
| Fichiers du diff | `git diff --stat origin/main...HEAD` | registre, transcription du mandat, index des mandats ; rapport non suivi ; tous autorisés par le §12 |
| Texte historique | script Python (`python3 -I`, hors dépôt) : chaque ligne « - » du diff du registre doit être le préfixe exact d'une ligne « + » | **22 lignes supprimées, 22 retrouvées intactes en préfixe** ; seule une annotation est ajoutée en fin de ligne (ou avant le ` |` final d'une cellule) |
| Tableaux | décompte des `|` des lignes annotées et des tableaux de `MEC-0008` | structure conservée (3, 4 ou 5 séparateurs selon le tableau) |
| Espaces | `git diff --check origin/main...HEAD` | code 0, aucun défaut |
| Citations | script : chaque segment « … » des lignes 1377 et 1399 à 1407 (et l. 1502, 1742) recherché dans le mandat normalisé | toutes verbatim ; seule différence, le gras de « **Premier affrontement tactique** » retiré |
| Contrôle CI | reproduction de l'`awk`, du `grep` et du `cut -d'|' -f3` de `check-simulation-trace.sh` sur `MEC-0006` à `MEC-0009` | `MEC-0008` : bloc de 222 lignes, cellule « Décision du propriétaire » sans « refusée » ni « reportée », commence par « acceptée » : **passe** (les titres `####` ne coupent pas le bloc) |
| Harnais | `bash scripts/harness/test-hooks.sh` (dépôts temporaires) | `== 75 tests, 0 échec(s) ==`, code 0 ; arbre de travail inchangé |
| Calculs du §5 du rapport | script en fractions exactes, hors dépôt (§5 ci-dessous) | 72 valeurs sur 72 identiques ; diagonale identique |

Le commit `bb57d93` a remplacé, dans la cellule de décision, la citation « restent reportées » par une paraphrase pour que le contrôle CI passe (le motif `*reportée*` la refuserait) ; la traçabilité est préservée par l'en-tête de la fiche et la référence au §5 du mandat.

## 3. Verdict

**Conforme avec réserves.** Aucun point bloquant ni majeur. Treize points mineurs, dont un relève d'une ambiguïté fonctionnelle à signaler au propriétaire (m12), et six suggestions.

Vérifié conforme :
- **CB1 à CB8** : chaque décision du mandat est reprise, en citations exactes (section 2) et en règles M8-C01 à M8-C13 ; aucun contenu contraire.
- **Amendements** : CB2 (Dextérité et Perception, Perception sans effet sur la vision : M8-C01, M8-I05, section 1, section 9 ; aucune caractéristique « Tir ») ; CB3 (formule, arrondi unique puis bornes 0–100 %, sans 5/95 %, 18 points, refus sans coût si l'exposition est nulle, chance nulle non refusée) ; CB6 (seule la forme amendée : expiration au premier des deux événements, aucune réévaluation générale en fin de phase, aucun suivi jusqu'à une phase ultérieure du camp du tireur ; aucune trace de l'option initiale, ni « état courant suivi », ni renouvellement automatique, ni fin à la neutralisation).
- **Huit annotations du §4.9** : toutes présentes, à la place indiquée par la section 6, mécanismes provisoires de `MEC-0006` (section 10) et de `MEC-0007` (section 5, « Maintenus ») compris ; chacune limitée aux scénarios de combat et à sa tranche ; les anciens scénarios restent inchangés.
- **CB6 dans le cycle Joueur, Hostile, Neutre** (section 4) : échéances exactes compte tenu de M6-C05 (ordre Joueur, Hostile, Neutre ; tour incrémenté au retour en phase Joueur) ; R1, R2, R4 à R9 cohérents avec la règle.
- **Perception** : aucune modification implicite ; les deux seuls ajouts à M7-C09 sont ceux autorisés, et l'annotation précise que « jamais par [...] une fin de phase » reste vrai pour la vue et le contact.
- **Valeurs acceptées et proposées** : les tables de conversion, les profils et la forme de la perte ne sont pas inscrits ; les valeurs du §8 du mandat sont dites « non acceptées ».
- **T3, T4, U3** : présentées comme échéances envisagées, sans autorisation (sections 8, 9, 12 ; section 11 de `MEC-0009`).
- **Questions M8-Q1 à M8-Q3** : bien posées, sources exactes (la citation de M8-Q3 est celle de 1P-Q6 a, registre l. 1061), non tranchées.

## 4. Constats

Catégories : **[R]** écart rédactionnel, de cohérence ou de traçabilité, corrigeable par le rédacteur ; **[F]** ambiguïté fonctionnelle, à signaler au propriétaire sans la trancher.

### Bloquants

Aucun.

### Majeurs

Aucun.

### Mineurs

**m1 [R] — Provenance de la clôture de `MEC-0009`.** *Registre l. 1604 (annotation du champ « État d'implémentation »).* L'annotation cite « mandat LOT-1U v1.5, clôture de U2 ». Le mandat v1.5 est l'autorisation de nuit ; il n'autorise que l'annotation de U1 (sa l. 48) et ne contient aucune décision de clôture de U2. Les décisions de clôture du propriétaire, du 14 décembre 2026, dont « Autoriser l'annotation définitive de l'état d'implémentation de `MEC-0009` après fusion », sont consignées dans `docs/reviews/LOT-1U-U2-REPTATION.md`, section « Validation du propriétaire et clôture U2 ». *Correction :* citer ces décisions et ce rapport, avec le §4 du mandat LOT-1V. La section 11 cite déjà correctement le rapport de U2.

**m2 [R] — Liste des valeurs acceptées.** *Fiche, section 7, l. 1500 ; rapport §5, l. 72.* La fiche range parmi les valeurs acceptées « énergie nulle des actions de combat » et « tirage entier de 1 à 100 ». Le §8 du mandat ne nomme que quatre valeurs acceptées, et classe « Énergie des actions de combat : 0 » parmi les valeurs proposées. Ce classement se défend, car CB4 (« aucune dépense d'énergie ») et CB3 (« Tirage entier uniforme de 1 à 100 ») sont des décisions. Mais il s'écarte sans le dire du tableau du §8, et le rapport, lui, ne cite pas l'énergie parmi les valeurs acceptées. *Correction :* dire dans la section 7 que le §8 range l'énergie parmi les propositions mais que CB4 la décide, et aligner le rapport.

**m3 [R] — Déduction conditionnelle dans la section 4.** *Fiche l. 1453 ; rapport §7.* « Une phase du camp visé ne peut pas être passée faute d'unité apte […] sans que l'issue […] soit déjà acquise » ne vaut que si le scénario de combat commence avec au moins une unité apte au Joueur et chez les Hostiles. L'issue n'est vérifiée qu'après une mort, et c'est au mandat de T1 de refuser un tel scénario (rapport §6, point 9). *Correction :* énoncer cette condition dans la déduction.

**m4 [R] — Le test R3 présuppose en partie M8-Q1.** *Fiche l. 1465.* « Un ordre de déplacement est refusé sans aucun pas accepté » couvre deux cas :
- un ordre refusé d'emblée : la source est maintenue dans les deux lectures ;
- un ordre accepté dont le premier pas est refusé sur l'état réel : la source expire si M8-Q1 retient « l'acceptation de l'ordre ».

*Correction :* scinder R3 en R3a, sans ambiguïté, et R3b, suspendu à M8-Q1.

**m5 [R] — Choix de la posture avant le déplacement (T2), critère rattaché manquant.** *Fiche M8-C11, l. 1439 à 1442 ; annotation de `MEC-0009` section 7, l. 1687.* Le mandat (CB7) demande de « Reprendre les critères de choix, de départage et d'interruption de la synthèse ». Celle-ci intègre D19 (a) étendue aux trois modes (synthèse §7, ligne D19 ; étude §7, l. 320) : « pour chaque posture, le coût de la transition, puis la zone de son mode avec les ressources restantes ; départage de D17 inchangé, le « moindre coût » favorisant la posture actuelle ». M8-C11 admet une posture « prise d'abord », mais ne dit pas comment elle est choisie. Par ailleurs, l'annotation de `MEC-0009` dit que CB7 « remplace les amendements de D17 et de D19 », alors que la synthèse les y **intègre**. *Correction :* ajouter ce critère dans M8-C11, avec la marque « Rattaché » et sa source, et écrire « reprend » au lieu de « remplace ».

**m6 [R] — « Marche non debout » des Hostiles absente des exclusions levées.** *Registre l. 1174 (`MEC-0006` section 9), l. 1346 (`MEC-0007` section 7) ; fiche section 6, l. 1487.* `MEC-0009` n'a levé cette exclusion que « dans son seul périmètre », celui des unités du Joueur, et son annotation de la section 7 précise que rien n'est ajouté à ce périmètre. Pour les Hostiles en T2, la levée résulte de M9-C01 annotée, mais les listes d'exclusions levées ne la mentionnent pas, alors que l'annotation de `MEC-0006` mentionne déjà les « changements de posture des Hostiles (T2) ». *Correction :* ajouter « marche non debout des Hostiles (T2, M9-C01 annotée) » aux deux annotations et à la ligne 1 de la section 6.

**m7 [R] — Annotation de « Maintenus » (`MEC-0007` section 5) incomplète.** *Registre l. 1320.* L'annotation énumère ce qui reste maintenu dans les scénarios de combat, mais omet les « connaissances déclarées », objet de M8-Q3, et la « suspension sans reprise », qui demeure pour A-10.3. *Correction :* compléter l'énumération, avec un renvoi à M8-Q3.

**m8 [R] — B-3 non annotée à sa source, sans explication.** *Fiche section 6, l. 1493 et 1496.* La fiche explique pourquoi QO-12 n'est pas annotée à sa source, un document du LOT-1K, mais elle ne dit rien de B-3. Cet arbitrage figure dans `docs/reviews/LOT-1K/11-ARBITRAGES-B1-B8-VALIDES.md` et dans `MEC-0005`, reportée. *Correction :* ajouter une phrase équivalente pour B-3 : sa modification est consignée à M6-C06, qui l'applique.

**m9 [R] — Marque « Rattaché (synthèse, §9) » impropre.** *Fiche M8-C03, l. 1423 ; M8-C09, l. 1433.* Le §9 de la synthèse réunit des « points techniques, réglés par les mandats sans décision du propriétaire », et non des règles rattachées aux options. Le contenu est juste, et découle directement de M6-C16 et de M7-C10. *Correction :* marquer « (déduit de M6-C16 et M7-C10 ; synthèse §9) ».

**m10 [R] — Position des points d'exposition dans chaque tranche.** *Fiche M8-C04, l. 1424.* La fiche renvoie au mandat de T1 le placement des trois points sur la largeur, mais ne dit pas où se trouve le point dans chaque tranche. La synthèse (§2.2) le place « au milieu de tranches égales », et les valeurs 1/2 et 1/6 en dépendent. *Correction :* ajouter « au milieu de chaque tranche » comme règle rattachée (synthèse §2.2), ou dire que ce placement est lui aussi fixé par le mandat de T1, sous les deux exigences.

**m11 [R] — Règle d'interface rattachée à CB3 omise.** *Fiche M8-C03.* La synthèse (CB3, « Cible », l. 177) prévoit : « On la désigne en cliquant n'importe où sur son corps dessiné ; en mode tir, elle a la priorité (l'arbitrage M2 vaut pour la sélection). » La provenance de la fiche annonce les règles rattachées ; celle-ci manque. *Correction :* l'ajouter en « Rattaché (interface) », ou indiquer explicitement qu'elle est laissée au mandat de T1.

**m12 [F] — Perception et portée efficace dans la table proposée.** *Rapport §5.1, l. 82 à 89.* Dans la proposition, le seuil de perte vaut la portée efficace décalée selon la Perception : de 6 à 16 cases pour un fusil de 10. Or CB3 dispose : « Respecter les portées efficace et maximale de l'arme. » Avec PER ≥ 4, le tireur ne perd rien au-delà de la portée efficace ; avec PER ≤ 2, il perd en deçà. Cela peut se lire comme une manière de respecter la portée efficace (elle sert de base au seuil), ou comme un écart (elle ne marque plus le début de la perte). Une autre forme respecterait la lettre de CB3 : un seuil fixe à la portée efficace et une pente qui dépend de la Perception. La relecture ne tranche pas. *Correction :* présenter explicitement cette lecture au propriétaire avec les tables, et mentionner la forme alternative, sans valeur décidée.

**m13 [R] — Deux formulations inexactes du rapport §5.**
- *l. 119 :* « Le profil moyen donne les mêmes chances qu'un « Tir 3 » à toute distance ». Ce n'est vrai qu'avant les bornes : la synthèse bornait la chance à 5 et 95 %. Profil moyen, 25 cases, 3/18 : 3 % / 5 % maintenant, contre 5 % / 5 % dans la synthèse.
- *l. 96 :* « Avec cette pente, le terme avant exposition ne dépasse jamais 99 ». Ce maximum vient de la table de la Dextérité et du mode (84 + 15), non de la pente.

*Correction :* nuancer ces deux phrases. On peut aussi signaler que le terme avant exposition peut être négatif (jusqu'à −13 : DEX 1, PER 1, à 25 cases) et qu'il est alors ramené à 0 par la borne.

### Suggestions

- **s1 — Rechargement vers un chargeur moins plein** (M8-C02, l. 1414). La règle, telle qu'écrite d'après la synthèse, admet un rechargement qui engage un chargeur moins plein que celui retiré : le refus n'est prévu que si le chargeur engagé est plein, si la réserve est vide ou si les TU manquent. La règle est déterminée ; ce cas mérite d'être cité au rapport, §6, comme point d'essai.
- **s2 — Obstruction persistante pour un Hostile posté** (rapport §6, point 6). En T1, une unité du Joueur révélée par obstruction lors d'une rotation de tir reste connue du camp Hostile jusqu'au premier pas de l'Hostile, qui n'arrive jamais : c'est un suivi durable, alors que CB6 l'exclut pour le tireur. La conséquence découle des règles acceptées (M6-C12 (c), par M7-C04), sans ambiguïté ; elle mérite d'être portée à la connaissance du propriétaire parmi les points d'essai.
- **s3 — Tests de la section 4.** Préciser dans R1 que la source existe dès le tir, dans la phase même du tireur. Ajouter une variante de R2 pour un Hostile de T2 qui change de posture après ses tirs, suspendue à M8-Q1.
- **s4 — Uniformité des annotations.** L'annotation de M7-C10 (l. 1301) n'a pas la mention « (Effet à l'implémentation…) » des autres. Le « format commun » du rapport (§4) diffère aussi de certaines annotations, qui portent « textes antérieurs conservés ».
- **s5 — Œil et rotation de tir.** M7-C02 modifiée fait suivre l'orientation à l'œil, selon les décalages du profil. Avec les données actuelles, ces décalages sont nuls au centre de la case de référence pour les trois postures : la rotation ne change pas l'exposition, et le rapport (§6, point 10) est exact. Si ces décalages devenaient non nuls, il faudrait savoir si l'exposition se calcule avant ou après la rotation de tir. C'est à noter pour le mandat de T1.
- **s6 — Règles « lues pour le camp ».** M6-C15 et la première phrase de M7-C10 restent rédigées pour le Joueur. Leur lecture pour le camp Hostile découle de M6-I09 et des annotations de M6-C09 et M9-C01. Une phrase de la section 6 pourrait le dire, sans nouvelle modification.

## 5. Calculs refaits

Script indépendant, en fractions exactes (`fractions.Fraction`), hors dépôt :
- précision de base = 36 + 8 × DEX ;
- seuil = 10 + 2 × (PER − 3) ;
- perte = 3 × max(0, d − seuil) ;
- chance = ⌊(base + mode − perte) × exposition + ½⌋, bornée à [0, 100] ;
- mode : instantané + 0, visé + 15.

| Profil | d | 18/18 | 9/18 | 3/18 |
|---|---|---|---|---|
| faible (DEX 2, PER 2) | 6 | 52 / 67 | 26 / 34 (33,5) | 9 / 11 |
| | 12 | 40 / 55 | 20 / 28 (27,5) | 7 / 9 |
| | 20 | 16 / 31 | 8 / 16 (15,5) | 3 / 5 |
| | 25 | 1 / 16 | 1 (0,5) / 8 | 0 (0,17) / 3 |
| moyen (DEX 3, PER 3) | 6 | 60 / 75 | 30 / 38 (37,5) | 10 / 13 (12,5) |
| | 12 | 54 / 69 | 27 / 35 (34,5) | 9 / 12 (11,5) |
| | 20 | 30 / 45 | 15 / 23 (22,5) | 5 / 8 (7,5) |
| | 25 | 15 / 30 | 8 (7,5) / 15 | 3 (2,5) / 5 |
| élevé (DEX 5, PER 5) | 6 et 12 | 76 / 91 | 38 / 46 (45,5) | 13 / 15 |
| | 20 | 58 / 73 | 29 / 37 (36,5) | 10 / 12 |
| | 25 | 43 / 58 | 22 (21,5) / 29 | 7 / 10 |

- **Tableau du rapport :** les 72 valeurs sont identiques. Les moitiés sont toutes arrondies vers le haut, comme CB3 l'exige.
- **Diagonale**, profil moyen, 15 cases sur chaque axe : d = 15√2 ≈ 21,21 ; perte ≈ 33,64.
  - Instantané : 26,36 → 26, et 13,18 → 13.
  - Visé : 41,36 → 41, et 20,68 → 21.
  - Les valeurs du rapport sont identiques.
- **Maximum avant exposition :** 84 + 15 = 99, exact.
- **Minimum avant exposition :** il peut être négatif : −13 pour DEX 1 et PER 1 à 25 cases, −1 pour DEX 1 et PER 3. La borne le ramène à 0 (m13).
- **Comparaison avec la synthèse :**
  - le profil moyen est identique à « Tir 3 » hors bornes 5/95 % : 60 et 75 à découvert ; 38 et 30 debout derrière le muret ; 13 et 10 à genou ;
  - l'Hostile DEX 2, PER 3 a 52 de précision de base, au lieu de 50.
- **Exposition 9/18 et 3/18 :** seule l'arithmétique est vérifiée. Ces expositions reprennent la coupe plane de la synthèse (§2.2), où les trois points d'une même tranche se comportent de la même façon ; la géométrie n'a pas été recalculée.

## 6. Limites de la relecture

- Aucune exécution du moteur ni de `dotnet build`, `dotnet test` ou `dotnet format` : aucun fichier de code n'est modifié.
- La CI de la PR n'est pas observée : la PR n'était pas ouverte au moment de la relecture. Le contrôle de traçabilité a été reproduit localement, sans exécuter le script complet, qui n'agit que si `src/Bastion.Simulation/` change.
- L'horodatage « 14:01:03 UTC » du mandat ne figure pas dans la transcription ; il n'est attesté que par l'index des mandats. L'empreinte SHA-256 de la transcription a été recalculée : `83fbd2e2…8df39fa7`, conforme à l'index.
- La proposition du LOT-1T, l'étude du LOT-1U (hormis son §7) et les documents du LOT-1K n'ont été consultés que ponctuellement ; Kowlting et OXCE n'ont pas été relus.
- La géométrie de l'exposition n'a pas été recalculée (§5).
- Le relecteur ne s'accorde pas la validation finale.
