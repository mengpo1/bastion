# BASTION — LOT-1P — Rapport de relecture indépendante

## En-tête

| Champ | Valeur |
|---|---|
| Relecteur | agent relecteur indépendant (Claude Code), distinct du producteur des livrables ; il n'a écrit aucune ligne des livrables relus |
| Objet | livrables 1 à 5 du LOT-1P, version 1.0 du 1er décembre 2026 (tableau ci-dessous), au regard du §7 du mandat et du §8 de l'addendum |
| Base | dépôt `97143eeac514ea0a7e575c35fd8cbc1d9c30938e`, branche `claude/lot-1p-adoption-perimetre-multi-unites` ; arbre de travail : `docs/mandates/README.md` modifié (deux lignes d'index), deux transcriptions non suivies |
| Textes qui font autorité | mandat LOT-1P (transcription SHA-256 `b227b9e8f10bafb8a8bd8455ca59882998e705aeef6bd264ea64f0069ba4c798`) ; addendum (transcription SHA-256 `cec16e6873d473d16bb1f8a067b220c972a4c286156f8fcacfce623afd129692`), qui prévaut ; principes directeurs permanents du propriétaire ; `CLAUDE.md` |
| Matériaux d'origine | livrables v2.1 du LOT-1O (SHA-256 `ac7f31948ccdb1f1bea9cbf614700f91ee312afaf153df932dbab32e1d79a4a2`) et leur relecture, hors dépôt |
| Date | 1er décembre 2026 |

**Ce rapport ne valide ni le commit ni la publication.** Le relecteur ne s'accorde aucune validation finale : elle revient au propriétaire. Aucune écriture n'a été faite dans le dépôt, et aucune commande Git n'en a modifié l'état.

Livrables relus :

| N° | Fichier | SHA-256 (vérifié) |
|---|---|---|
| 1 | `01-REGISTRE-ARBITRAGES-LOT-1O.md` | `9b2dd32edf07bc7ea0943ec12524d937350677db9a176256ce7c325f08ce667a` |
| 2 | `02-MATRICE-NORMATIVE.md` | `7d1566466bc36777f87d8c3974f0bd14f6a6881cfa5414be0b75024cc97f7828` |
| 3 | `03-FICHE-MEC-0006.md` | `c70243610a43b797945b749db4d9eded3240e34c995554e6c57fa66fac315e10` |
| 4 | `04-DECOUPAGE-I1-I3.md` | `27dfcb95e9bde14a6de8a59bdb5faf557a828822d640d5ea08cb780f11287e0c` |
| 5 | `05-PROJET-MANDAT-I1.md` | `6c30aebc48883fec35142928c70033b85a3b7297577c8068e89e7bf2daa5245e` |

## 1. Conventions

- **Vérifié** : contrôle que j'ai exécuté moi-même ; sortie et code de sortie observés.
- **Inspecté seulement** : lecture du texte ou du code, sans exécution.
- **Non vérifié** : ni exécuté ni lu, ou hors de ma portée.
- Notation : « Lnnn » seul renvoie au registre `docs/gameplay/GAMEPLAY-DECISIONS.md` à `97143ee` ; « 1O Lnnn » aux livrables v2.1 du LOT-1O ; « livrable N, Lnnn » à une ligne d'un livrable du LOT-1P. Les décisions du LOT-1P sont citées avec le préfixe du producteur (1P-Q0…, 1P-C-1…).
- Conformément au mandat, je n'ai engagé **aucune contre-expertise mathématique** : les énoncés géométriques (lemme L, C1, C3, D-8 a) sont pris tels que la consolidation et la contre-expertise les établissent.

## 2. Vérifications exécutées

Toutes ces commandes ont été lancées hors dépôt ou en lecture seule. « Ma copie hors dépôt » désigne un répertoire de travail du relecteur, extérieur au dépôt.

| N° | Commande (résumé) | Code | Résultat | Statut |
|---|---|---|---|---|
| V-1 | `sha256sum` des cinq livrables | 0 | empreintes identiques à celles du mandat de relecture (tableau d'en-tête) | vérifié |
| V-2 | `git rev-parse HEAD` ; `git branch --show-current` ; `git status --short` | 0 | `97143ee…` ; branche attendue ; ` M docs/mandates/README.md` et deux transcriptions `??` | vérifié |
| V-3 | `git ls-files -z \| xargs -0 sha256sum`, puis `diff` avec le témoin de base du lot | 1 | une seule différence : `docs/mandates/README.md` (les deux lignes d'index annoncées, `git diff --stat` : 2 insertions) ; même différence dans le témoin de fin du producteur. Aucun autre fichier suivi n'est modifié | vérifié |
| V-4 | `sha256sum` des deux transcriptions ; `diff` avec les messages du propriétaire | 0 / 1 | empreintes égales à celles que citent les livrables ; seule différence : le saut de ligne final | vérifié |
| V-5 | script Python (`-I`) : chaque citation en bloc (« > ») du livrable 1 cherchée ligne à ligne dans le mandat ; chaque extrait « … » de la colonne 2 du bloc 3 de la fiche cherché dans le mandat | 0 | livrable 1 : 65 citations, **toutes mot pour mot** ; fiche : 41 extraits, 40 retrouvés tels quels, 1 écart dû à l'outil (citation de Q5 sur deux lignes, guillemets imbriqués), contenu identique à la lecture | vérifié |
| V-6 | `grep -rIl MEC-0006` dans l'arbre ; `git log --all --oneline -S MEC-0006` ; `git grep -q MEC-0006` sur chacune des 68 références (`git for-each-ref`) | 1 / 0 / 1 | aucune occurrence : **MEC-0006 est libre** | vérifié |
| V-7 | extraction mécanique des trois blocs du livrable 3 (§3, entre « ````markdown » et « ```` ») ; registre lu dans l'objet Git de `97143ee` ; application des trois écritures par un script Python (annotation en fin de L5 après une espace ; ligne vide et bloc 2 après L982 ; ligne vide et bloc 3) ; `diff`, `wc -l`, `grep -n '^### '` | 0 | blocs de 1, 16 et 195 lignes ; une ligne modifiée (L5), 213 ajoutées, rien d'autre ; 1 195 lignes, saut de ligne final ; section 10 de MEC-0005 en L984, fiche MEC-0006 en L1001 ; registre obtenu **identique octet pour octet** à celui de l'essai du producteur (`cmp` : 0) | vérifié |
| V-8 | script **du dépôt** `scripts/harness/check-simulation-trace.sh` (SHA-256 `91f91b1f…a038`, identique à `HEAD`), lancé dans un dépôt Git temporaire de ma copie hors dépôt : registre modifié et fichier `src/Bastion.Simulation/A.cs` sur `main`, branche qui modifie ce fichier | voir §2.1 | quatorze essais, tous au code attendu | vérifié |
| V-9 | commandes mêmes du script (L52 à L54 : `awk`, `grep`, `head -n 1`, `cut -d'\|' -f3`) sur le registre modifié | 0 | voir §2.2 | vérifié |
| V-10 | lecture de `MovementModel.cs` (L65–L93, L132–L142, L160–L172), `StepGeometry.cs`, `Footprint.cs`, `ContactGeometry.cs`, `ExactOracles.cs`, `InternalsVisibleToTests.cs`, du `.csproj` du client, de `ci.yml`, de `pre-tool-use.sh` | — | ordre du code : case d'arrivée, rotation, passage, puis TU (L75), puis énergie (L80), arrêt au premier échec ; `Footprint`, `ContactGeometry`, `StepGeometry` internes ; oracles O1 `AlignedFrameRelation`, O2 `ClipRelation` présents ; internes visibles des seuls tests ; le client référence la simulation sans être ami de l'assembly | inspecté seulement |
| V-11 | `grep` de `Q4.18`, `Q1.1`, `Q1.6`, `Q2.6` dans MEC-0005 (L849–L982), `LOT-1K/`, `LOT-1L/`, `PA-1/` | 1 | **aucune occurrence** : ces quatre renvois ne figurent ni dans la table des renvois de MEC-0005 ni dans les pièces du premier incrément | vérifié |
| V-12 | lecture des lignes citées du registre (échantillon : L5, L45, L76–L82, L122, L141–L142, L166, L171, L224, L236–L237, L255–L256, L296, L308–L311, L371–L391, L475–L476, L494, L511–L571, L610, L849–L982), de `PA-1/01` L1–L23, de `LOT-1K/11`, `LOT-1K/06`, `LOT-1L/02` (L6, L86–L88, L112, L118, L134–L135), de `LOT-1M-CLOTURE.md` et du rapport LOT-1M (L61–L68) | — | références exactes sur tout l'échantillon | inspecté seulement |
| V-13 | reprise de V-3 en fin de relecture | 1 | même unique différence (`docs/mandates/README.md`) : le dépôt n'a pas bougé pendant la relecture | vérifié |

### 2.1 Essais du contrôle de traçabilité (V-8)

| Essai | Description de la PR | Attendu | Obtenu | Dernière ligne du script |
|---|---|---|---|---|
| T1 | ligne MEC-0006 du projet de mandat I1 (§14, L370, extraite du fichier et comparée octet pour octet), entre deux paragraphes | 0 | 0 | « Déclaration MEC-0006 reconnue (fiche présente, décision « acceptée ») » |
| T2 | `MEC-0005 — essai` | 1 | 1 | « la décision du propriétaire n'est pas « acceptée » » |
| T3 | `MEC-0007 — essai` | 1 | 1 | « fiche absente » |
| T4 | ligne MEC-0006 précédée d'une puce | 1 | 1 | « déclaration mal formée » |
| T5 | ligne MEC-0006 en gras | 1 | 1 | « déclaration mal formée » |
| T6 | `MEC-0006 — <tranche>` | 1 | 1 | « justification à compléter » |
| T7 | ligne MEC-0006 et ligne MEC-0005 | 1 | 1 | MEC-0005 refusée |
| T8 | `MEC-0003 — essai` (non-régression) | 0 | 0 | reconnue |
| T9 | `MEC-0004 — essai` (non-régression) | 0 | 0 | reconnue |
| T10 | ligne MEC-0006 et ligne `TECHNIQUE` | 0 | 0 | acceptée : **limite connue du script**, d'où l'interdiction écrite au mandat I1 |
| T11 | description vide | 1 | 1 | « déclaration absente » |
| T12 | **témoin** : registre de base, sans MEC-0006, ligne MEC-0006 | 1 | 1 | « fiche absente » : confirme la nécessité du préalable P-1 |
| T13 | **forme de la CI** : `main` porte le registre modifié (fusion simulée du LOT-1P), branche I1 qui ajoute `src/Bastion.Simulation/Battle/BattleRules.cs`, `main` qui avance, commit de fusion de test détaché (`HEAD^2` présent), base `HEAD^1`, ligne MEC-0006 | 0 | 0 | fichier listé, déclaration reconnue |
| T14 | même forme de CI, ligne MEC-0005 | 1 | 1 | MEC-0005 refusée |

La ligne de traçabilité du mandat I1 ne contient aucune espace insécable (`grep -c` : 0).

### 2.2 Cellules « Décision du propriétaire » (V-9)

| Fiche | Lignes du bloc | Lignes « Décision du propriétaire » | « reportée » ou « refusée » dans la cellule | Début de la cellule |
|---|---|---|---|---|
| MEC-0003 | 182 | 1 | non | « acceptée — pour le seul périmètre de ce… » |
| MEC-0004 | 219 | 1 | non | « acceptée le 23 novembre 2026… » |
| MEC-0005 | 150 (section 10 comprise) | 1 | **oui** | « **reportée** — les sous-décisions… » |
| MEC-0006 | 194 | 1 | **non** (recherche tolérante `reporté\|refusé` : code 1) | « acceptée — pour le seul périmètre de ce… » |

La cellule de MEC-0006 compte quatre champs « | » (aucune barre parasite). Les blocs 2 et 3 ne contiennent aucun titre de niveau 3 hormis celui de la fiche ; les titres « #### » ne sont pas reconnus par le motif `^### ` du script. Le mot « refusée » apparaît deux fois dans le bloc MEC-0006 (M6-C09, attendu de CT-08), hors de la cellule : sans effet.

## 3. Constats

### 3.1 Bloquants

Aucun.

### 3.2 Majeurs

Aucun.

### 3.3 Mineurs

**m-1 — Donnée erronée de la variante 6 du projet de mandat I1.**
- *Localisation :* livrable 5, L134 (« toutes les unités du Joueur non aptes (P1 et P2 inaptes) ») ; tableau L122 (P3 « apte », agenouillé) ; livrable 4, L75 (scénario manuel 6) ; livrable 5, L298 (contrôle fumée des touches 6 et 7).
- *Constat :* P3 est apte. Si seules P1 et P2 deviennent inaptes, le Joueur garde une unité apte : la variante ne produit ni le passage automatique ni la suspension B-3 attendus, et le contrôle fumée échouerait. La clause de correction des données (L134) ne vise que les données « invalides » ; celle-ci est valide mais fausse, ce qui piège une exécution autonome.
- *Correction minimale :* écrire « (P1, P2 et P3 inaptes) », avant la validation P-2.

**m-2 — Disposition L978 non identifiée parmi celles que restreint 1P-C-2 b1.**
- *Localisation :* livrable 1, L91 ; livrable 2, L98 (§2.3, « Modifiées ») et L320 (§3.1 c) ; livrable 3, L93 (section 10 de MEC-0005, premier tiret).
- *Constat :* le registre redit R1 en termes absolus dans la section 9 de MEC-0005 : « un **vrai bloqueur** est révélé même sans contact » (L978). Le mandat demande d'« identifier précisément la disposition concernée ». Les livrables citent R1 (PA-1/01 L9), son résumé L974 et L905, mais pas cette phrase, la plus lisible du registre.
- *Correction minimale :* ajouter « L978, phrase « un vrai bloqueur est révélé même sans contact » » aux dispositions restreintes, dans les trois livrables. La section 10 de MEC-0005 peut écrire « section 9, R1, y compris la phrase de L978 ». Aucune réécriture de L978.

**m-3 — Renvoi à Q4.18 dans le bloc 2 de MEC-0006, malgré l'addendum §1 et hors de la table des renvois de MEC-0005.**
- *Localisation :* livrable 3, L147 (bloc 2, ligne `MEC-0001`) ; livrable 2, L427 (§4.1), L525 (dépendance « pas de redressement automatique (Q4.18) ») et L542 (T-1).
- *Constat :*
  - la ligne du bloc 2 cite Q1.1, Q1.6, Q2.6 et **Q4.18** « dans la portée de la table des renvois de MEC-0005 », alors qu'aucun de ces quatre renvois n'y figure (V-11). Pour Q1.1, Q1.6 et Q2.6, l'ajout est justifié par 1P-Q2, 1P-Q3 et 1P-C-1, mais la qualification est inexacte ;
  - pour Q4.18, l'addendum, qui prévaut, demande de « ne pas décider implicitement si un ordre de marche entraîne automatiquement un redressement ». Rien ne crée de règle nouvelle, puisque Q4.18 est déjà une sous-décision acceptée. Mais l'inscrire par renvoi dans une fiche « acceptée » qui exclut tout changement de posture n'apporte rien au premier incrément, où B-8 suffit : l'ordre d'une unité non debout est refusé. Elle donne seulement prise à la lecture d'une confirmation implicite ;
  - T-1 omet deux éléments utiles au propriétaire : Q4.18 est de provenance [CIT], c'est-à-dire un « résumé de l'orchestrateur, que les pièces ne permettent pas de vérifier mot pour mot » (bloc des 19 et 20 novembre 2026), et MEC-0001 reste `reportée` dans son ensemble (L51).
- *Correction minimale :*
  - retirer Q4.18 du bloc 2 ;
  - remplacer « dans la portée de la table des renvois de `MEC-0005` » par « dans la portée de la table des renvois de `MEC-0005`, et, pour la géométrie, Q1.1, Q1.6 et Q2.6 (1P-Q2, 1P-Q3, 1P-C-1) » ;
  - au livrable 2, L525, écrire « (B-8) » au lieu de « (Q4.18) » ;
  - compléter T-1 par la provenance [CIT] et le statut de MEC-0001.

**m-4 — Q5 : la lecture compatible est préférable à « nom de code technique ».**
- *Localisation :* livrable 1, L177–L179 et L295 ; livrable 2, L189 et L544 (T-3) ; livrable 3, M6-C06 (L187) ; livrable 5, L86 et L207.
- *Constat :* il n'y a **pas de conflit**.
  - La question Q5 portait sur le « libellé technique » du motif, laissé « à fixer » en L894 et dont le « nom technique […] demeure à définir » en L949. L'option B le fixe : `joueur sans unité apte, contrôleurs inactifs`.
  - Le propriétaire y ajoute le texte affiché : « Bataille suspendue : aucune unité jouable. »
  - Les deux se cumulent sans contradiction, sur le modèle d'A-10.3 : le motif s'appelle `aucun camp apte` et le mandat I1 en tire un message.
  - En qualifiant le nom du motif de « détail technique », le producteur laisse ouvert ce que L949 demandait de fixer et que la lettre « Option B » a fixé.
- *Correction minimale :* consigner, dans M6-C06 et au mandat I1, « motif de B-3 `joueur sans unité apte, contrôleurs inactifs` (option B), affiché exactement : « Bataille suspendue : aucune unité jouable. » ». Requalifier T-3 en « lecture compatible ». L'identifiant de code (`PlayerWithoutFitUnit`) reste libre.

**m-5 — OA-1 n'est pas strictement indispensable (proportionnalité).**
- *Localisation :* livrable 2, L335–L336 et L514 ; livrable 3, L277 (bloc 9) ; livrable 4, L133.
- *Constat :*
  - 1P-C-2 b1 restreint R1 pour les seules TU, et le propriétaire interdit de l'étendre. Pour l'énergie, les règles adoptées s'appliquent donc telles quelles : R1, L905, L978 et l'ordre L561–L564. Un bloqueur caché d'un pas refusé faute d'énergie est révélé selon M6-C12 (b).
  - Le LOT-1O classait cette lecture « [DOC] », comme reprise de règles existantes (1O L191 : « les ressources sont contrôlées après la rotation et le passage, et ne sont pas un obstacle physique »).
  - Le comportement est donc défini sans arbitrage. Le cas ne survient qu'en essai B-4 (g) : c'est un cas limite technique, sans incidence de jeu (principes : « ne pas multiplier les arbitrages »).
  - La prudence du producteur reste défendable. Le « non » du propriétaire visait une proposition qui couvrait les TU **ou** l'énergie, puis il n'a tranché que les TU. Ce n'est donc pas une erreur, mais une question de mesure.
  - Si l'on garde OA-1, sa place est **au mandat I3 seulement**, comme question facultative assortie d'un comportement par défaut. Elle n'a aucun effet sur I1 ni sur I2.
- *Correction minimale :* au bloc 9 de MEC-0006, remplacer « Non défini par la présente fiche […] Le mandat de la tranche I3 exige un arbitrage préalable » par « Énergie : 1P-C-2 b1 n'est pas étendue ; R1 s'applique (M6-C12 (b)). Cas limité aux essais B-4 (g). Le propriétaire peut aligner l'énergie sur les TU par une décision distincte. » Requalifier OA-1, au livrable 2, en point d'information du mandat I3. À défaut, laisser le texte tel quel : il ne bloque ni I1 ni I2.

**m-6 — La garde d'incrément de I2 dépend de l'état réel caché.**
- *Localisation :* livrable 4, L92 ; confronté au livrable 3, M6-C16 (L213) et M6-I09 (L225).
- *Constat :* refuser tout ordre de marche « si la bataille contient une unité que le Joueur ne connaît pas » fait dépendre la réponse à une commande d'unités cachées. Cela contredit M6-I09, invariant de toutes les tranches, et la non-fuite. Sans effet sur I1, et sans effet en pratique en I2, dont les scénarios déclarent toutes les unités.
- *Correction minimale :* au mandat I2, fonder la garde sur une donnée connue (par exemple un test du scénario de I2 qui vérifie qu'il ne contient aucune unité cachée), ou consigner explicitement la garde comme exception technique temporaire à M6-I09, qui disparaît en I3.

**m-7 — Chemins absolus dans des livrables destinés au dépôt.**
- *Localisation :* livrable 2, L472 (chemin absolu vers un fichier du dépôt Kowlting) ; livrable 3, L327 (chemin absolu du script).
- *Correction minimale :* « dépôt Kowlting, `docs/CHRONIQUE.md` L1187–L1188 » ; « `scripts/harness/check-simulation-trace.sh` du dépôt ».

### 3.4 Observations

- **o-1 — Motif communiqué en I3** (livrable 2, L321 et L411).
  - La formule « carte, unités connues, puis TU » simplifie l'ordre des contrôles, qui va par portion : rotation, puis passage, puis ressources ; et le code de MEC-0003 teste la case d'arrivée avant la rotation (`MovementModel` L166 contre L171–L195).
  - Dans l'exemple du §3.5, une case d'arrivée infranchissable et une unité cachée dans la rotation, l'unité est révélée tandis que le motif de code serait `ArrivalBlocked`.
  - Le critère de M6-C12 (a) est l'insuffisance de TU, indépendamment du motif rendu. Le mandat I3 devra donc évaluer les TU même quand la carte refuse déjà le pas, ce qu'A9 permet (« tous les contrôles […] sont effectués avant de modifier l'état »).
  - Ces cas ne surviennent qu'en essai. Le mandat I3 doit les préciser ; aucune décision n'est requise.
- **o-2 — Clause (iii) de C-2** (livrable 1, L94 ; livrable 2, L339).
  - Formellement, la lettre « Option B » de b1 couvrait aussi (iii).
  - Elle ne peut pas se lire comme « l'ordre du code fixe la règle » : ce serait contraire au texte même de b1, puisque le code teste la carte avant les TU, et au mot « physiquement » de b2 et de Q8.
  - Plutôt que « sans objet », écrire « réglée en substance par 1P-C-2 b1, b2 et 1P-Q8 ». Une ligne au rapport de fin de lot suffit.
- **o-3 — Message A-10.3 et non-fuite** (livrable 5, L89, L104, L258).
  - Le message « Bataille suspendue : aucun camp apte. » n'est décidé par personne ; le producteur le dit.
  - Le distinguer à l'écran du message de B-3 révèle au Joueur que toutes les unités non-Joueur cachées sont inaptes. Cette fuite vient du **choix d'affichage**, et non des seules règles adoptées : A-10.3 et B-3 exigent des motifs distincts, pas des messages distincts. INV-8 la présente un peu vite comme une conséquence des règles.
  - Elle est sans effet de jeu en I1 à I3 : la bataille s'arrête et ne reprend pas. À soumettre au propriétaire à la validation P-2, sans en faire un arbitrage.
- **o-4 — Homonymies.**
  - AN-1 désigne la prise d'acte du LOT-1M (livrable 2, L82) et une autorisation nommée du mandat I1 (livrable 5, L36).
  - Les critères C1 à C13 du mandat I1 (livrable 5, §10) ont les mêmes noms que C1 et C3 de la consolidation et du LOT-1M.
  - « Bloc N » désigne tantôt une écriture du §3 du livrable 3 (L71 : « Après le bloc 2 »), tantôt une section de la fiche.
  - Deux titres « #### 10. » coexistent dans le registre modifié : section 10 de MEC-0005 et bloc 10 de MEC-0006.
  - Suggestion : critères « CA-1 » à « CA-13 », autorisations « AU-1 » à « AU-6 », et « écriture 1 à 3 » au §3 du livrable 3.
- **o-5 — Essai « chevauchement de 1 mm »** (livrable 5, L280). Avec deux emprises de 1 502 mm, le chevauchement est de 2 mm ; avec une seule, de 1 mm. Le mandat doit préciser laquelle.
- **o-6 — Écriture du registre.**
  - Le hook `pre-tool-use.sh` demandera l'accord du propriétaire à l'écriture du registre, chemin protégé `docs/gameplay/`. C'est normal et conforme à `CLAUDE.md` §3.
  - La cellule de décision de MEC-0006 cite les deux transcriptions, aujourd'hui non suivies : elles doivent être commitées avec le registre.
- **o-7 — T-4, vocabulaire « ennemi » : lecture confirmée.**
  - S11 (L81), PA-1/01 et B-7 visent toute « unité cachée », sans distinction de camp. Les questions du LOT-1O, auxquelles répondent les décisions, employaient « ennemi » pour l'occupant caché (1O, §5 : « *Rencontre* : […] une unité cachée »).
  - La lecture étroite créerait une différence entre Hostile et Neutre qu'aucune règle ne fonde.
  - Le fait qu'elle soit inscrite à la fin du bloc 3 de la fiche doit être signalé au propriétaire comme une lecture.
- **o-8 — Acceptation de MEC-0006.**
  - Le §4 du mandat autorise d'avance l'enregistrement de la fiche comme « acceptée ». Le texte des blocs 4 à 6 contient néanmoins des formulations d'agents : formule de composition de M6-C14, filtrage du motif de M6-C12 (a), découpage en portions, lecture T-4, M6-C15 et M6-C16.
  - Je n'y trouve aucune règle de jeu nouvelle (§4, point 2).
  - Le rapport de fin de lot devrait les énumérer en quelques lignes, pour que le propriétaire les valide en connaissance de cause lorsqu'il autorise la fusion.

## 4. Avis point par point

**1. Fidélité aux dix-huit décisions — favorable sous réserve de m-4.**
- Les 65 citations du livrable 1 sont exactes (V-5). Le compte de dix-huit est juste : 1P-Q4-bis est une entrée distincte, que le mandat lui-même dit « non un nouvel arbitrage fonctionnel explicite ».
- **Q5 :** **lecture compatible, pas un vrai conflit** (m-4). L'option B fixe le nom technique du motif ; le message cité est le texte affiché.
- **Q2 :** confirmation d'A1 (L511) et de Q1.2 (L166). Le centre est fixé, l'étendue ne l'est pas : M6-C01 admet une emprise qui dépasse sa case, et le mandat I1 en donne un cas concret (H3, 2 400 mm). Aucune restriction de dimension. Conforme.
- **Q6 a :** l'option A du LOT-1O porte « tant que rien ne change physiquement pour elle », c'est-à-dire pour l'unité déclarée. Son exemple (« le calcul de chemin de B le contourne-t-il ? ») éclaire « les autres unités du camp ». La lecture du producteur (livrable 1, §2.11) est la seule conforme à l'option retenue. Conforme.
- **Q7 et Q9 :** la réserve « sauf autre source de visibilité » est reprise dans M6-C12 (c) et M6-C14 et appliquée par la règle de composition. « Aucune mémorisation persistante » figure dans M6-C14 et M6-C15. Conforme.
- **Q10 :** les quatre phrases sont dans M6-C13. R5 est conservée dans sa partie positive (un contact préexistant maintenu au-delà de l'instant initial est une rencontre), ce que Q10 ne contredit pas : il vise le contact « nouveau ».
- **Q11 :** extension consignée en clair. Distinction entre déclenchement et maintien explicite (M6-C14 : « n'en révèle jamais une encore cachée »). Conforme.
- **Q12 :** reformulation au bloc 7, avec ses conditions de validité. `LOT-1L/02` et ses manifestes sont préservés, conformément au §8 du mandat (« préserver les documents historiques »). « Aucune règle de placement, d'orientation ou de collision » n'est modifiée. Conforme.

**2. Aucune réouverture, aucune règle supplémentaire — favorable sous réserve de m-3.** Les trois modifications de règles adoptées (R1 pour les TU, PA-α, D5) et la précision de L881 sont chacune portées par une décision explicite et consignées sans réécriture. Je ne trouve aucune règle de jeu nouvelle dans les blocs 4 à 6 (o-8). Le seul point sensible est le renvoi à Q4.18 (m-3).

**3. Q4-bis — favorable.** Classé « sans objet » comme conséquence technique de 1P-Q4, ainsi que le mandat le dit. Les oracles O1 à O7 sont conservés (bloc 8). Le mandat I1 les emploie : O1 et O2, énumération d'environ 14 400 paires, contrôle de propriété du lemme L.

**4. 1P-C-2 b1 et ordre des contrôles — favorable sous réserves de m-2 et m-5.**
- L'analyse du producteur est juste. Lus ensemble, R1, L905 et l'ordre L561–L564, avec A9, révéleraient le bloqueur caché d'un pas impayable en TU : une modification est donc nécessaire. Elle porte sur la révélation, non sur l'ordre des contrôles.
- **MEC-0003 n'est pas modifiée :** elle ne connaît pas d'unité cachée.
- **L'ordre des motifs de refus de MEC-0003 est conservé :** pour la carte et les unités connues, rien ne change. Le filtrage d'une unité cachée dans le motif est une conséquence de la non-fuite (MEC-0005 §5, L931).
- **La parité A-3 est intacte :** une bataille mono-unité ne contient aucune unité cachée.
- **Aucune extension à l'énergie ni à d'autres causes :** M6-C12 (a) ne vise que les TU, le bloc 9 le dit, et le refus hors zone de M6-C09 est fondé sur la portée de R1, non sur b1.
- **OA-1 :** il n'est pas strictement nécessaire. Si on le garde, c'est au mandat I3 seulement (m-5).
- Précision utile pour I3 : o-1.

**5. Levée circonscrite de D5 — favorable.**
- La fiche propre est MEC-0006 ; la décision propre est chaque mandat de tranche, qui nomme les fonctions intégrées (bloc 6 ; mandat I1, AN-2 : `Footprint`, `ConvexPolygon`, `ContactGeometry.Classify`, « et d'aucune autre »).
- La classe 5 est exclue (bloc 9).
- Le noyau reste interne (V-10).
- Toute autre intégration reste couverte par D5 (livrable 2, §3.2).

**6. Première portion physiquement bloquée — favorable (o-2).**
- Définition explicite (M6-C12 (b) ; livrable 2, §3.5) :
  - portions dans l'ordre physique d'A2 et A5 : rotation, puis translation ou première branche du passage retenu, puis seconde branche ;
  - blocage par chevauchement d'un obstacle fixe ou d'une unité consciente ;
  - demi-tour selon A7 ;
  - indépendance de l'ordre interne du code.
- Elle est cohérente avec b2 (« au-delà de la première portion ») et Q8 (« tous les bloqueurs de la première portion », sans classement). Elle n'exige aucun calcul de classe 5. Un bloqueur caché de la première portion est révélé même si la carte la bloque aussi, ce qui est conforme à Q8.

**7. Extension de PA-α — favorable.** Elle est consignée trois fois : bloc 3 de la fiche (« extension de PA-α »), section 10 de MEC-0005 (deuxième tiret) et livrable 2, §2.18, avec le texte exact de PA-α et de L974 et L978. Le déclenchement et le maintien sont distingués.

**8. Composition des sources — favorable.**
- Les sources sont nommées dans M6-C14 et au livrable 2, §3.4, chacune avec son apparition et sa disparition : déclaration, obstruction, rencontre, contact maintenu.
- La disparition d'une source n'annule pas les autres.
- La perte de perception est distinguée de la perte de connaissance : la déclaration survit à la fin des perceptions ; aucune mémoire n'est créée (S12, Q7) ; une mémoire future modifierait S12 et exigerait une décision.
- J'ai éprouvé la formule sur sept cas, par raisonnement seulement (inspecté) :
  - obstruction par A, puis contact d'une seconde unité B, puis pas accepté de A : visible ;
  - contact statique initial de B, puis obstruction par A, puis pas accepté de A : visible (C-γ) ;
  - rencontre en cours de pas sans contact final : visible pendant la restitution, puis cachée (R2, S12) ;
  - corps chevauché, puis seulement touché : visible (Q7, Q11, addendum §3) ;
  - unité déclarée : jamais cachée par la fin d'une perception ;
  - contact statique dès la création, sans mouvement : jamais révélée (R5, mécanisme provisoire) ;
  - obstruction de A sur H1, puis nouveau refus de A sur H2 : H1 et H2 visibles jusqu'au premier pas accepté de A (Q9).
- Aucun résultat n'est contraire aux décisions.

**9. Addendum.**
- **§1, posture (T-1) — favorable sous réserve de m-3.**
  - J'ai vérifié Q4.18 (L237) : « se coucher, s'agenouiller et se relever sont des actions distinctes, à coûts configurables, soumises à la validité physique ; la recherche et l'exécution d'une marche ne changent pas automatiquement la posture. Ouvert : coûts ; seuils de ressaut et marche des autres postures. »
  - Sa portée :
    - sous-décision acceptée de MEC-0001, les 19 et 20 novembre 2026 ;
    - MEC-0001 reste `reportée` dans son ensemble, sans gameplay autorisé (L51) ;
    - provenance [CIT], c'est-à-dire un résumé de l'orchestrateur ;
    - absente de la table des renvois de MEC-0005 et des pièces du premier incrément (V-11) ;
    - sans effet en I1 à I3, où B-8 refuse l'ordre et où tout changement de posture est exclu.
  - La tension est réelle mais non bloquante. Le LOT-1P a raison de ne rien décider ; il doit la porter à la connaissance du propriétaire et ne pas s'appuyer sur Q4.18 dans la fiche.
- **§5, contact initial (T-2) — favorable.**
  - R5, que PA-1/01 L11 cite en entier, exclut le déclenchement par l'initialisation ou l'immobilité. 1P-Q10 le confirme.
  - L'addendum parle de « révélation par contact ou blocage » : c'est un événement, compatible avec R5.
  - La seule source initiale est la déclaration (1P-Q6 b).
  - La limite provisoire est consignée au bloc 10. Aucune règle de détection initiale n'est adoptée.
- **§6, table de visibilité — favorable.** Échantillon contrôlé : L76–L77 (S6, S7), L256 (« Conditions détaillées de visibilité » encore ouvertes), L308–L311 (SA-04, SA-05, SA-07, principes acceptés d'une fiche reportée, dans le contexte des sauts), L371, L374, L382, L391, `PA-1/01` L19, `PA-1/02` L14 (PA1-17, prévisionnel), `LOT-2G-ARBITRAGES-MEC-0001.md` L349 (option non arbitrée), `LOT-2A` L133 et L137, `LOT-1K/11` L11 et L25–L31. L'adopté et le proposé sont correctement distingués. SA-07 (« ne sont révélés qu'à leur rencontre ») ne contredit pas l'addendum §3 : il vaut pour le vol d'un saut.
- **§7, mécanismes provisoires — favorable.** Le bloc 10 énumère sept mécanismes et leurs limites et dispose qu'« aucun ne devient une règle définitive ». Le découpage n'est révisé que sur un point, des sources de connaissance distinguées dès I1. L'incrément n'est pas élargi à la visibilité.

**10. Cohérence des statuts — favorable.**
- **MEC-0005 :** sa cellule de décision, inchangée, commence par « **reportée** ». Elle reste refusée par le contrôle (T2, T14). Sa section 10 réaffirme `MODIFICATION-PROPOSEE`, `reportée`, `non commencé` et « aucun changement de gameplay ».
- **MEC-0006 :**
  - classe `MODIFICATION-VALIDEE` ; décision « acceptée — pour le seul périmètre de cette fiche » ; état « non commencé » ;
  - périmètre autorisé : blocs 4 à 6, chaque tranche sous mandat distinct ; « l'acceptation de la fiche n'autorise à elle seule aucune implémentation » ;
  - le livrable 3, §4, lève toute ambiguïté entre MEC-0003, MEC-0004, MEC-0005 et MEC-0006 ;
  - l'identifiant est disponible (V-6).
- **Annotation de L5 :** « six fiches » est exact après l'inscription.

**11. Compatibilité avec le harnais — favorable.**
- J'ai rejoué le script du dépôt, sans modification, contre le registre modifié (V-7, V-8). La ligne « Traçabilité simulation : MEC-0006 — … » du mandat I1 est acceptée (T1, T13, code 0) ; MEC-0005 reste refusée (T2, T7, T14, code 1).
- La cellule de MEC-0006 ne contient ni « reportée » ni « refusée » (V-9).
- L'insertion aux lignes indiquées (fin de L5, puis après L982) ne casse pas l'extraction. Le bloc de MEC-0005 s'arrête au titre de MEC-0006, et celui de MEC-0006 s'étend jusqu'à la fin du fichier, sans titre de niveau 3 interne. MEC-0003 et MEC-0004 restent reconnues (T8, T9).
- Limite : la copie n'est pas le registre que le coordinateur écrira. Une fois l'écriture faite, il faudra refaire `cmp` contre le registre de ma copie ou contre celui de l'essai du producteur, qui sont identiques.

**12. Faisabilité de I1 — favorable sous réserves de m-1 et m-4.**
- **Taille :** de l'ordre de 800 à 1 000 lignes de simulation, autant de tests et 400 lignes de client. C'est raisonnable, dans le haut de la fourchette. I1 n'est pas jouable par lui-même, mais il est le socle direct de I2, qui l'est.
- **Précision :**
  - fichiers autorisés et limites (§4) ;
  - signatures, avec des API du noyau existantes et correctement nommées (V-10) ;
  - codes d'erreur ;
  - tests par fichier ;
  - non-régression (diff vide sur `Movement/`, `Turns/` et les tests existants ; relevés avant et après) ;
  - rôles distincts ;
  - dix conditions d'arrêt, dont une voie de repli pour le contrôle fumée ;
  - publication sur une branche dédiée, en PR brouillon, sans fusion ;
  - notification conforme à `CLAUDE.md` §6.
- **Conformité :**
  - `CLAUDE.md` §7 (INV-1) et QO-15 (espace de noms `Battle`, état distinct de `TurnState`, `TurnRules` non réemployé mais parité des formules testée) ;
  - noyau interne, INV-3 testé par réflexion ;
  - types publics justifiés par le client, qui n'est pas ami de l'assembly (V-10).
- **Pas de complexité prématurée notable.** `UnknownFixedTerrain` n'existe que pour être refusé, mais T1K-100 A demande précisément ce refus.
- **CI :** le contrôle de traçabilité acceptera la PR I1 une fois MEC-0006 dans `main` (T13), et la refusera avant (T12). Les autres étapes de la CI (compilation, format, tests, contrôle fumée Godot) dépendent de l'implémentation : non vérifié.
- **Risque identifié et encadré :** l'enchaînement du contrôle fumée après un changement de scène (`SmokeTest.RunAsync` attend des signaux de la scène du prototype, qui sera libérée), avec voie de repli et condition d'arrêt.

**13. Verdict « I1 peut commencer, sans arbitrage de gameplay préalable, sous trois conditions » — juste.**
- La formule ne figure pas dans les livrables. Je l'identifie aux préalables P-1 (fusion de la PR du LOT-1P, MEC-0006 dans `main`), P-2 (validation explicite du mandat I1 par le propriétaire) et P-4 (relecture favorable ou corrections appliquées) du livrable 5 ; P-3 n'est qu'un relevé technique.
- Aucune décision de gameplay n'est requise pour I1 :
  - OA-1 ne concerne que I3 (m-5) ;
  - T-1 n'a pas d'effet sur le premier incrément ;
  - le message A-10.3 (o-3) relève de la validation P-2, non d'un arbitrage.
- Je recommande d'appliquer m-1 et m-4 au projet de mandat avant la validation P-2.

## 5. Ce qui n'a pas été vérifié

- `dotnet build`, `dotnet test`, `dotnet format`, `bash scripts/harness/test-hooks.sh` et le contrôle fumée Godot : non lancés, puisque le LOT-1P ne touche pas au code. Les nombres de base, 144 tests .NET et 75 tests des hooks, sont lus dans les rapports LOT-1M et LOT-1N, non mesurés.
- La consolidation et la contre-expertise du LOT-1M, hors dépôt, n'ont pas été lues. Les énoncés du lemme L, de C1, de C3, de D-8 a, de R-1 et les hypothèses H3 et H4 repris par le bloc 7 n'ont pas été revérifiés, conformément au mandat. Leur seule cohérence apparente avec l'option A du LOT-1O (1O L432) a été inspectée.
- Les références de lignes ne sont contrôlées que par échantillon (V-12). Les numéros « 1O Lnnn » n'ont été recoupés que pour §1.5, §2.5, §2.6 et §5.
- Les données de la scène I1 ont été contrôlées de tête pour les chevauchements entre conscients et contre les obstacles, sans calcul exact. Seule l'erreur m-1 a été trouvée.
- L'écriture réelle du registre, les commits, la PR du LOT-1P et sa CI n'existent pas encore.
- La faisabilité du contrôle fumée après un changement de scène en mode headless n'a été qu'inspectée.
- Le compte de « 37 références » du producteur (livrable 3, §1) n'a pas été reproduit tel quel : j'ai examiné les 68 références que rend `git for-each-ref`, toutes sans occurrence.

## 6. Avis final

**Favorable sous réserves.** Aucun constat bloquant ni majeur. La consolidation est fidèle aux dix-huit décisions et à l'addendum ; les modifications de règles adoptées sont identifiées et consignées sans réécriture ; MEC-0006 est compatible avec le harnais, rejoué ; les statuts sont cohérents ; le premier incrément est faisable.

Réserves à lever :
- **avant l'inscription dans le registre :**
  - m-2 : identifier L978 ;
  - m-3 : retirer le renvoi à Q4.18, corriger la qualification du bloc 2, compléter T-1 ;
  - m-4 : nom technique du motif B-3 selon l'option B ;
  - m-7 : chemins absolus ;
- **avant la validation P-2 du mandat I1 :** m-1 (variante 6) et m-4 ;
- **à traiter aux mandats I2 et I3, sans effet sur I1 :**
  - m-5 : requalification d'OA-1, ou maintien comme question facultative du mandat I3 ;
  - m-6 : garde d'incrément de I2.

Les observations o-1 à o-8 sont des précisions utiles et n'appellent aucune décision.
