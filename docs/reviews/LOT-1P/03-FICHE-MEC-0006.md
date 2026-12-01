# BASTION — LOT-1P — Livrable 3 : fiche restreinte MEC-0006 et annotations du registre

**Statut :** texte produit par l'agent producteur du LOT-1P, pour relecture indépendante, puis écriture dans le registre par le coordinateur. Version 1.1 du 1er décembre 2026, corrigée après la relecture indépendante (constats m-2 à m-7 ; détail : livrable 2, « Traitement de la relecture »). Rien n'est écrit dans le dépôt par le producteur.

**Destination :** `docs/reviews/LOT-1P/03-FICHE-MEC-0006.md` (le présent document) et `docs/gameplay/GAMEPLAY-DECISIONS.md` (les trois blocs du §3, appliqués tels quels).

**Base :** registre à `97143eeac514ea0a7e575c35fd8cbc1d9c30938e` (982 lignes, `wc -l`). Les numéros « Lnnn » renvoient à ce registre, sauf mention contraire.

**Notation.** Les décisions du propriétaire du LOT-1P sont écrites 1P-Q0 à 1P-Q12, 1P-C-1, 1P-C-2 b1, 1P-C-2 b2 et 1P-C-3. Le préfixe les distingue des sous-décisions Q1 à Q5 de MEC-0001 (par exemple Q1.2 ou Q4.17) et des confirmations C-1 à C-4 du LOT-1K (`docs/reviews/LOT-1K/01-DECISIONS-PROVENANCE.md` L49–L50). Les identifiants M6-… sont propres à la fiche.

---

## 1. Vérification de l'identifiant

| Contrôle | Commande | Résultat |
|---|---|---|
| Fiches du registre | `grep -n "^### " docs/gameplay/GAMEPLAY-DECISIONS.md` | gabarit (L28), MEC-0001 (L49), MEC-0002 (L265), MEC-0003 (L444), MEC-0004 (L628), MEC-0005 (L849) ; aucune MEC-0006 |
| Arbre de travail | `grep -rn "MEC-0006"` sur les `.md`, `.sh`, `.cs`, `.yml` | aucune occurrence |
| Toutes les branches | `git grep -q "MEC-0006" <les 37 références distantes et locales>` | code 1 : aucune occurrence |
| Historique | `git log --all --oneline -S "MEC-0006"` | sortie vide |

**Conclusion : l'identifiant `MEC-0006` est libre.** Le registre impose qu'il ne soit jamais réattribué (L45).

---

## 2. Compatibilité avec le harnais

### 2.1 Ce que contrôle `scripts/harness/check-simulation-trace.sh` [lecture du code]

- Le contrôle ne s'applique qu'à une PR qui ajoute, modifie, renomme ou supprime un fichier de `src/Bastion.Simulation/` (L22–L27).
- Chaque ligne de la description qui commence par « Traçabilité simulation : » doit respecter le motif de L15 : type `TECHNIQUE` ou `MEC-NNNN`, puis un tiret (« — », « – » ou « - ») entouré d'espaces, puis une justification non vide. Une justification de la forme `<…>` est refusée (L44–L46). Toutes les lignes doivent être valides : une seule ligne invalide fait échouer le contrôle.
- Pour `MEC-NNNN`, le script extrait le bloc qui commence par « ### MEC-NNNN » et s'arrête au titre suivant de niveau 3 (L52). Il lit la **première** ligne de ce bloc qui commence par « | Décision du propriétaire | », et en garde le **troisième champ** séparé par « | » (L54).
- Ce champ est refusé s'il contient « refusée » ou « reportée » (L55–L57), et s'il ne commence pas par « acceptée » (L58–L59).
- Le registre lu est celui du **commit de fusion de test** de la PR (`ci.yml` L45–L52 : base `HEAD^1`).

### 2.2 Conséquences pour la rédaction

- La fiche ne contient **aucun titre de niveau 3** après son titre : ses sections sont de niveau 4 (« #### »), comme celles de MEC-0005. Sinon le bloc lu par le script serait tronqué.
- La cellule « Décision du propriétaire » de MEC-0006 commence par « acceptée », ne contient ni « reportée » ni « refusée », et ne contient aucun caractère « | ». Elle est la seule ligne de ce type dans la fiche.
- MEC-0005 n'est pas modifiée dans son tableau : sa cellule de décision (L860) commence toujours par « **reportée** ». L'annotation du §3.2 est une section de niveau 4 ajoutée **à la fin** du bloc MEC-0005, sans toucher à ce tableau. Le mot « acceptée » n'y figure qu'en dehors de toute cellule de tableau.
- La fiche est insérée **à la fin** du registre : son bloc s'étend jusqu'à la fin du fichier, et le bloc de MEC-0005 s'arrête à son titre.

### 2.3 Vérification exécutée (hors dépôt)

Le producteur a reproduit le contrôle dans un dépôt Git temporaire hors dépôt, sur le modèle de `scripts/harness/test-hooks.sh` (L211–L291), avec une copie du registre à `97143ee` à laquelle les trois blocs du §3 ont été appliqués. Le script lancé est celui du dépôt, sans modification. Résultats au §5.

### 2.4 Ligne de traçabilité des PR d'implémentation

Chaque PR de tranche qui touche `src/Bastion.Simulation/` porte **une seule** ligne de traçabilité, **seule sur sa ligne**, sans puce, gras, citation ni backticks, hors de tout bloc de code, avec des espaces ordinaires :

```
Traçabilité simulation : MEC-0006 — tranche I1 : état de bataille, validation initiale (noyau exact, classe 1), phases, suspensions, sélection et vue du Joueur, sans marche
```

Pour I2 et I3, la forme est la même : « Traçabilité simulation : MEC-0006 — tranche I2 : … » ou « … tranche I3 : … », avec un résumé concret. Aucune ligne `TECHNIQUE` ne l'accompagne : la dérogation G-2 du LOT-1M ne vaut que pour ce lot (`docs/reviews/LOT-1M-NOYAU-GEOMETRIQUE-CT08.md` L68 ; `docs/reviews/LOT-1M-CLOTURE.md` L85) et ne s'étend à aucune tranche.

**Limite du harnais, à connaître :** le script vérifie seulement que la fiche existe et que sa décision commence par « acceptée ». Il ne vérifie ni la tranche, ni le mandat, ni le périmètre. Ces points relèvent de la relecture indépendante et du propriétaire (`CLAUDE.md` §8 : « Les hooks ne détectent pas tout »).

**Précondition :** MEC-0006 doit figurer dans `main` avant l'ouverture d'une PR de tranche, donc après la fusion de la PR du LOT-1P, qui demande une autorisation distincte. Techniquement, une PR qui ajouterait elle-même la fiche passerait le contrôle (`test-hooks.sh` L289–L291, cas « LIMITE ») ; cette voie n'est pas retenue, car elle mêlerait l'adoption normative et l'implémentation.

---

## 3. Textes à insérer dans le registre, tels quels

Trois écritures, dans cet ordre. Aucune autre ligne du registre n'est modifiée.

| N° | Où | Nature |
|---|---|---|
| 1 | **L5**, à la fin de la ligne, après « Seuls ces périmètres peuvent être implémentés.** », précédé d'une espace | annotation ajoutée ; texte historique conservé |
| 2 | **Après L982**, dernière ligne du fichier : une ligne vide, puis le bloc du §3.2 | nouvelle section 10 de MEC-0005, à la fin de son bloc |
| 3 | **Après le bloc 2** : une ligne vide, puis le bloc du §3.3 | nouvelle fiche MEC-0006, en fin de fichier |

Le fichier doit se terminer par un saut de ligne, comme aujourd'hui.

### 3.1 Annotation de L5

Texte à ajouter, sur la même ligne que L5, après une espace :

````markdown
*(Annotation ajoutée le 1er décembre 2026 par le LOT-1P : texte historique conservé, antérieur à l'inscription de `MEC-0005` et de `MEC-0006`. Six fiches sont enregistrées. `MEC-0005`, proposée, est sans décision globale « acceptée » et n'autorise aucune implémentation. `MEC-0006` est acceptée pour un périmètre restreint : le premier incrément de la bataille multi-unités, en trois tranches I1 à I3, chacune sous mandat distinct du propriétaire. Seuls les périmètres de `MEC-0003`, `MEC-0004` et `MEC-0006` peuvent être implémentés.)*
````

### 3.2 Annotation de MEC-0005 : nouvelle section 10, après L982

````markdown
#### 10. LOT-1P — Sous-périmètre repris par `MEC-0006` (1er décembre 2026)

*(Annotation ajoutée le 1er décembre 2026 par le LOT-1P : texte historique des sections 1 à 9 conservé.)*

**Sous-périmètre repris.** Le premier incrément de la présente fiche, validé fonctionnellement le 29 novembre 2026 (section 8, LOT-1L) et précisé le 30 novembre 2026 (section 9, PA-1), est repris par la fiche restreinte **`MEC-0006`**, qui le réalise en trois tranches I1 à I3, chacune sous mandat distinct. `MEC-0006` est enregistrée comme acceptée dans le strict périmètre des décisions validées par le propriétaire dans le mandat LOT-1P du 1er décembre 2026 (`docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-transcription.md`) et son addendum. Pour ce sous-périmètre, `MEC-0006` fait foi.

**Dispositions précisées ou modifiées par `MEC-0006`, pour ce seul sous-périmètre, sans réécriture des sections ci-dessus :**
- section 9, R1, y compris la phrase « un **vrai bloqueur** est révélé même sans contact », et section 4, clause « révélation selon S9/S11 » d'une rencontre qui empêche un pas non commencé : un pas refusé alors que les TU manquent ne révèle aucune unité cachée ; plusieurs bloqueurs : tous ceux de la première portion physiquement bloquée, aucun au-delà ; fin de l'obstruction au premier pas accepté de l'unité du Joueur à l'origine de la révélation (1P-C-2 b1, 1P-C-2 b2, 1P-Q8, 1P-Q9) ;
- section 9, PA-α : étendue au contact de toute unité du Joueur avec une unité déjà révélée (1P-Q11) ; la réserve « ne tranche pas » de la section 9 est levée pour ce sous-périmètre ;
- section 9, PA-1a, R3, R5 et R2 : contact d'un instant unique, en rotation, en translation ou à l'arrivée ; corps inertes (1P-Q7, 1P-Q10) ;
- section 2, point 5 : un scénario de test peut déclarer connues tout ou partie des unités non-Joueur ; la scène Godot du prototype est un scénario de test au sens d'A-10.4 ; une connaissance déclarée dure tant que la situation de l'unité reste inchangée (1P-Q6 a à c) ;
- section 3, cas (ii), et section 7, « nom technique du motif B-3 » laissé « à définir » : nom technique `joueur sans unité apte, contrôleurs inactifs` (option B) et texte affiché « Bataille suspendue : aucune unité jouable. » (1P-Q5) ;
- section 4, tolérance, et section 6, « À spécifier » : arithmétique exacte et tolérance numérique nulle (1P-C-1) ; centrage et huit orientations pour toutes les unités (1P-Q2, 1P-Q3) ; intégration progressive du noyau géométrique exact (1P-Q4) ;
- CT-08, attendu de la ligne 88 de `docs/reviews/LOT-1L/02-CONTRATS-TECHNIQUES-A-VERIFIER.md` : reformulé dans `MEC-0006` (1P-Q12) ; le fichier du LOT-1L n'est pas modifié.

**Statut global inchangé.** La présente section n'accepte pas `MEC-0005` dans son ensemble : `MEC-0005` demeure `MODIFICATION-PROPOSEE`, décision `reportée`, état d'implémentation `non commencé`, périmètre autorisé « aucun changement de gameplay ». Les parties de `MEC-0005` extérieures au premier incrément ne sont reprises par aucune fiche acceptée. Détail : `docs/reviews/LOT-1P/`.
````

### 3.3 Fiche MEC-0006, après le bloc 2

````markdown
### MEC-0006 — Bataille multi-unités : premier incrément, tranches I1 à I3

**Fiche de périmètre restreint : `MODIFICATION-VALIDEE`, uniquement pour le périmètre de cette fiche. Elle reprend le premier incrément de `MEC-0005`, validé fonctionnellement le 29 novembre 2026 (LOT-1L) et précisé le 30 novembre 2026 (PA-1), avec les arbitrages du propriétaire du 1er décembre 2026 (LOT-1P). Elle n'accepte pas `MEC-0005` dans son ensemble, qui conserve ses statuts. `MEC-0001` et `MEC-0002` conservent leur statut ; `MEC-0003` et `MEC-0004` sont inchangées. Chaque tranche exige un mandat distinct du propriétaire : l'acceptation de la fiche n'autorise à elle seule aucune implémentation.**

**Provenance :** mandat du propriétaire « BASTION — LOT-1P — Adoption du premier périmètre fonctionnel multi-unités », message du 1er décembre 2026 à 14:52:56 UTC (`docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-transcription.md`), complété par son addendum, message du même jour à 14:49:06 UTC (`docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-ADDENDUM-1-transcription.md`), qui prévaut sur toute formulation incompatible du mandat. Le §2 du mandat porte dix-huit décisions explicites ; son §4 dispose : « La nouvelle fiche pourra être enregistrée comme acceptée dans le strict périmètre des décisions validées par le propriétaire. » Le texte de la fiche a été rédigé par les agents du LOT-1P et soumis à sa relecture indépendante ; il consigne ces décisions, et les sous-décisions antérieures, par renvoi, sans règle supplémentaire. Préparation et justification : `docs/reviews/LOT-1P/`.

**Notation :** les décisions du LOT-1P sont citées 1P-Q0 à 1P-Q12, 1P-C-1, 1P-C-2 b1, 1P-C-2 b2 et 1P-C-3 ; le préfixe les distingue des sous-décisions Q1 à Q5 de `MEC-0001` (par exemple Q1.2) et des confirmations C-1 à C-4 du LOT-1K. Les identifiants M6-… sont propres à cette fiche.

| Champ | Valeur |
|---|---|
| Système | Combat tactique : bataille à plusieurs unités et trois camps, sur une carte plate à un seul niveau dont le terrain fixe est entièrement connu ; phases, ressources individuelles, sélection, marche debout multi-unités, occupants connus ou cachés, rencontres et observation physique minimale. |
| Description | Les camps Joueur, Hostile et Neutre jouent chacun leur phase. Le Joueur sélectionne librement ses unités aptes et les fait marcher selon les règles de `MEC-0003`. Les collisions entre unités portent sur leurs volumes réels, calculés par le noyau géométrique exact. Une unité cachée n'est révélée que par un blocage ou une rencontre physique. Réalisation en trois tranches : I1 (bataille, phases et sélection, sans marche), I2 (marche multi-unités, occupants connus), I3 (unités cachées, rencontres et observation). |
| Classe | `MODIFICATION-VALIDEE`, pour le seul périmètre autorisé ci-dessous. |
| Fonctionnement de référence et preuves | Règles de Bastion : sous-décisions de `MEC-0005` (QO-01 à QO-17, A-1 à A-10.6, B-1 à B-8, LOT-1L, PA-1), de `MEC-0001`, de `MEC-0002` et de `MEC-0003`, citées par renvoi au bloc 2 ; arbitrages du LOT-1P au bloc 3. Aucune fidélité à OXCE n'est revendiquée, et rien n'est repris d'OXCE ni des jeux X-COM : ni code, ni données, ni assets (D4). |
| Changement demandé | Implémenter et tester, dans `Bastion.Simulation` et dans le client Godot, le comportement des blocs 4 à 6, tranche par tranche, et aucun autre. |
| Décision du propriétaire | acceptée — pour le seul périmètre de cette fiche, le 1er décembre 2026 : mandat LOT-1P du propriétaire, message de 14:52:56 UTC (transcription `docs/mandates/BASTION-MANDAT-LOT-1P-v1.0-transcription.md`), dont le §2 porte les dix-huit décisions reprises au bloc 3 et dont le §4 autorise l'enregistrement de cette fiche comme acceptée dans le strict périmètre des décisions validées ; addendum du même jour, message de 14:49:06 UTC. Sous-décisions antérieures reprises : validation fonctionnelle restreinte du premier incrément du 29 novembre 2026 (LOT-1L), arbitrages B-1 à B-8 du 29 novembre 2026, arbitrages PA-1 du 30 novembre 2026. Cette décision n'accepte pas `MEC-0005` dans son ensemble et ne s'étend ni à `MEC-0001` ni à `MEC-0002`. |
| Périmètre autorisé | Les blocs 4 (comportements), 5 (invariants) et 6 (tranches) ci-dessous, et eux seuls, chaque tranche sous mandat distinct du propriétaire. |
| Éléments exclus | Le bloc 9, tout ce que la fiche ne décrit pas, et les parties de `MEC-0005` qu'elle ne reprend pas. |
| Tests de référence | Aucun : aucune fidélité à OXCE n'est revendiquée. `MEC-0003`, `MEC-0004`, leurs tests et les scénarios Godot 1 à 4 servent de références de non-régression. |
| Tests de modification | Critères du bloc 8, instanciés par chaque mandat de tranche à partir de `docs/reviews/LOT-1K/04-MATRICE-TESTS-PREVISIONNELS.md` et de `docs/reviews/PA-1/02-CAS-PREVISIONNELS.md`. Aucun n'est écrit ni exécuté à la date de l'inscription. |
| État d'implémentation | non commencé |

#### 1. Articulation avec les autres fiches

- **`MEC-0003`** gouverne la marche d'une seule unité et le contrat public de `MovementModel`, inchangés. `MEC-0006` applique ses règles A1 à A3 et A5 à A9 par A-3, et l'ordre des contrôles d'un pas de sa section « Exécution d'un ordre ». Dans des conditions mono-unité comparables, `MEC-0006` doit retrouver ses résultats, ses coûts et ses motifs de refus.
- **`MEC-0004`** gouverne `TurnRules`, `TurnState` et le scénario Godot 4, inchangés. `MEC-0006` reprend ses formules de récupération et ses contrôles de paramètres pour chaque unité, mais les déclenche à l'entrée de la phase du camp (QO-04, A-9), jamais par sa fin de tour.
- **`MEC-0005`** reste la fiche de proposition globale. Ses sous-décisions forment la base de `MEC-0006`. Pour le premier incrément, qu'elle reprend, `MEC-0006` fait foi ; les dispositions qu'elle précise ou modifie sont listées au bloc 3 et dans la section 10 de `MEC-0005`. Hors de ce périmètre, rien n'est autorisé.
- **`MEC-0001` et `MEC-0002`** ne s'appliquent que par les renvois du bloc 2.
- **Client Godot :** les scénarios 1 à 4 relèvent de `MEC-0003` et `MEC-0004`. La scène de bataille du prototype relève de `MEC-0006` ; c'est un scénario de test au sens d'A-10.4 (1P-Q6 c).

#### 2. Décisions adoptées applicables, par renvoi

| Référence | Portée dans `MEC-0006` |
|---|---|
| LOT-1L, §2 points 1 à 9 et §3 (`docs/reviews/LOT-1L/01-FICHE-ACCEPTATION-RESTREINTE-PROPOSEE.md` ; section 8 de `MEC-0005`) | périmètre fonctionnel du premier incrément et ses exclusions |
| QO-01 à QO-17 (`docs/reviews/LOT-1K/01-DECISIONS-PROVENANCE.md`) | camps et phases, tour, sélection, récupération, aptitude, états, ressources individuelles, volumes par type et posture (QO-11), contrôleurs provisoires, déterminisme, relations fixes, état distinct de `TurnState` (QO-15), planification sur connaissance autorisée (QO-16), volumes des conscients (QO-17) |
| A-2 à A-10.6 (`docs/reviews/LOT-1K/06-ARBITRAGES-COMPLEMENTAIRES.md`) | aptitude, réemploi de `MEC-0003` (A-3), environnement (A-4), collisions (A-5), passage diagonal (A-6), corps inconscients (A-7), départ (A-9), récupération (A-10.1, A-10.2), suspension (A-10.3), connaissances (A-10.4), volumes et tolérance (A-10.5), validation atomique (A-10.6) |
| B-2 à B-8 (`docs/reviews/LOT-1K/11-ARBITRAGES-B1-B8-VALIDES.md`) | vue du camp et mémoires (B-2), motif distinct de suspension (B-3), A4 (d), (e) et (g) de `MEC-0003` (B-4), import G2 refusé (B-5), numéro du cycle conservé (B-6), terrain fixe connu (B-7), ordre de marche refusé à une unité non debout (B-8) |
| `MEC-0005`, sections 1 à 5 et table des renvois | texte de base du premier incrément |
| PA-1 : PA-1a, PA-1b, R1 à R5, PA-α (section 9 de `MEC-0005` ; `docs/reviews/PA-1/01-DECISIONS-FONCTIONNELLES.md`) | rencontres et observation physique minimale, telles que précisées au bloc 3 |
| `MEC-0001` : S1 à S4, N1, N2, S6 à S12, Z1, ARB-A, ARB-B, ARB-D, G1, G3, G4, Q1.2, Q3.1, Q3.2, Q3.4, Q3.6, Q3.7 à Q3.9, Q3.12, Q3.13, Q4.2, Q4.16, Q4.17, Q4.20, Q4.21, Q5.2, M-05, R-5, R-8, B3 ; et, pour la géométrie, Q1.1, Q1.6 et Q2.6 (1P-Q2, 1P-Q3, 1P-C-1) | règles de marche, d'occupation, de récupération et de connaissance, dans la portée de la table des renvois de `MEC-0005`, où elles figurent ; Q1.1, Q1.6 et Q2.6, qui n'y figurent pas, pour la seule géométrie : largeur de case, emprise de référence et volume réel sans enveloppe substituée |
| `MEC-0003` : A1 à A3, A5 à A9, ordre des contrôles d'un pas, A4 (d), (e) et (g) par B-4 | géométrie et exécution d'un pas |
| `MEC-0004`, §3.1 et §3.2 | formules de récupération et contrôles des paramètres et des soldes, par unité |

#### 3. Arbitrages du propriétaire du 1er décembre 2026 (LOT-1P)

| Décision | Texte du propriétaire (extraits exacts) | Effet dans `MEC-0006` |
|---|---|---|
| 1P-Q0 | « Créer une seule nouvelle fiche MEC restreinte couvrant les tranches I1 à I3, avec un mandat distinct pour chaque tranche. » « Ne pas adopter globalement MEC-0005. » | la présente fiche |
| 1P-C-1 | « Conserver l'arithmétique exacte et la tolérance numérique nulle. » | M6-I04 ; arrête la précision laissée ouverte par la section 4 de `MEC-0005` (tolérance) et sa section 6 |
| 1P-C-2 b1 | « Un ordre de déplacement refusé faute de TU ne révèle aucun ennemi caché. » « Ne pas étendre implicitement cette décision à d'autres causes de refus. » | M6-C12 (a) ; restreint R1, y compris la phrase « un vrai bloqueur est révélé même sans contact » de la section 9 de `MEC-0005`, et la clause de révélation de sa section 4, pour l'insuffisance de TU seulement |
| 1P-C-2 b2 | « Un occupant situé au-delà de la première portion physiquement bloquée d'un déplacement ne doit pas être révélé. » | M6-C12 (b) |
| 1P-C-3 | « Un ordre de marche refusé en raison de la posture ne provoque aucune révélation. » | M6-C09 |
| 1P-Q2 | « Toutes les unités, y compris les corps morts ou inconscients, sont centrées sur une case lorsqu'elles sont au repos. » « Le centrage n'interdit pas à une emprise de dépasser les limites de sa case. » | M6-C01, M6-I05 |
| 1P-Q3 | « Les huit orientations sont autorisées pour toutes les postures, indépendamment de l'état de conscience. » | M6-C01, M6-I05 ; convention A8 |
| 1P-Q4 | « Intégrer progressivement le noyau géométrique exact dans la simulation. » « Lever la restriction D5 dans le seul périmètre de la future intégration autorisée par des mandats spécifiques. » « Ne pas introduire la restriction temporaire des dimensions proposée par la voie A. » « Conserver Q1.2 et QO-11. » | blocs 4 et 6 ; chaque mandat de tranche nomme les fonctions du noyau qu'il intègre |
| 1P-Q4-bis | « Classer la question comme sans objet dans sa formulation initiale, compte tenu du choix Q4-B. » « Ce classement est une conséquence technique proposée, non un nouvel arbitrage fonctionnel explicite. » « Conserver les oracles indépendants pour tester le noyau et ses futures intégrations. » | bloc 8 |
| 1P-Q5 | « Q5 — Option B » ; « Afficher le message suivant : « Bataille suspendue : aucune unité jouable. » » « Cette décision porte uniquement sur le libellé et ne définit aucune nouvelle condition de victoire ou de défaite. » | M6-C06 ; l'option B fixe le nom technique du motif B-3, `joueur sans unité apte, contrôleurs inactifs`, que `MEC-0005` laissait « à définir » ; le message cité est le texte affiché |
| 1P-Q6 a | « Conserver les connaissances initiales déclarées par le scénario tant que la situation de l'unité concernée reste inchangée. » « Les autres unités du camp utilisent cette connaissance dans leurs calculs autorisés. » | M6-C08, M6-C14 |
| 1P-Q6 b | « Autoriser un scénario à déclarer tout ou partie des ennemis connus dès son initialisation. » | M6-C01, M6-C08 ; précise la section 2, point 5, de `MEC-0005` |
| 1P-Q6 c | « Considérer la scène Godot du prototype comme un scénario de test au sens d'A-10.4. » | bloc 1 |
| 1P-Q7 | « Un corps caché est révélé lorsqu'un soldat le rencontre. » « Il reste visible pendant le chevauchement, puis redevient caché lorsque cette relation cesse, en l'absence d'une autre source de visibilité. » « Ne pas introduire de mémorisation persistante des corps découverts. » | M6-C13, M6-C14 |
| 1P-Q8 | « Révéler tous les bloqueurs de la première portion physiquement bloquée. » « Ne révéler aucun bloqueur situé exclusivement dans les portions ultérieures. » « Ne pas imposer un classement chronologique des bloqueurs au sein d'une même portion. » | M6-C12 (b) |
| 1P-Q9 | « Un ennemi révélé par blocage reste visible jusqu'au premier pas accepté du soldat à l'origine de cette révélation, sauf si une autre source de visibilité le maintient visible. » « Les changements de sélection, de phase et de tour n'interrompent pas cette révélation. » | M6-C12 (c) |
| 1P-Q10 | « Tout nouveau contact physique pendant un déplacement accepté constitue une rencontre, même s'il n'existe qu'à un instant unique. » « Le contact peut intervenir en rotation, en translation ou à l'arrivée. » « Un contact au seul instant initial ne déclenche pas de révélation. » « Ne pas assimiler les contacts hypothétiques d'un pas refusé à des rencontres effectives. » | M6-C13 |
| 1P-Q11 | « Une unité ennemie déjà révélée reste visible tant qu'au moins une unité du joueur maintient un contact physique avec elle. » « Consigner explicitement cette extension de PA-α. » « Distinguer le déclenchement d'une révélation de son maintien. » | M6-C14 ; **extension de PA-α** |
| 1P-Q12 | « Reformuler CT-08 L88 pour couvrir les contacts géométriquement constructibles. » « Documenter les configurations impossibles et leurs conditions d'exclusion. » « Ne modifier aucune règle de placement, d'orientation ou de collision à l'occasion de cette correction. » | bloc 7, CT-08 |
| Addendum, §1 à §8 | principes de posture, de sources de perception, de corps, de composition des sources, de contact initial et de périmètre du prototype | M6-C14 ; blocs 9 et 10 ; aucune règle de perception visuelle n'est créée |

Dans ces décisions, « ennemi » désigne une unité non-Joueur cachée au Joueur, Hostile ou Neutre, corps compris, comme dans les questions du LOT-1O auxquelles elles répondent ; S11 et PA-1 ne distinguent pas les camps.

#### 4. Comportements observables

**Bataille (tranche I1)**

- **M6-C01 — Création atomique** (A-10.6, B-5, B-7, 1P-Q2, 1P-Q3, 1P-Q6 b, 1P-C-1). Le scénario donne la carte, les relations entre camps (QO-14) et, pour chaque unité : identifiant unique, camp, état tactique (consciente apte, consciente inapte, inconsciente, morte), posture (debout, agenouillée, couchée), case, orientation, emprise effective en millimètres entiers pour son type et sa posture (QO-11, Q1.2, R-5), plafonds, récupérations et soldes de TU et d'énergie. Il déclare aussi les connaissances initiales de chaque camp (A-10.4). Toute incohérence refuse la création entière, avec explication, sans correction silencieuse ni état partiel. Sont refusés : un identifiant dupliqué ; un camp, un état ou une posture inconnus ; un paramètre ou un solde hors des bornes de `MEC-0004` §3.2 ; une case hors de la carte ou infranchissable ; une emprise au repos qui chevauche un obstacle fixe ; un chevauchement intérieur entre deux unités conscientes, même issu de G2 (B-5) ; un terrain fixe déclaré inconnu (B-7) ; une déclaration qui vise une unité inexistante. Sont admis : le contact sans chevauchement ; le chevauchement d'un corps mort ou inconscient avec une autre unité, faute de règle qui le refuse (section 2 de `MEC-0005`, point 2 ; B-5) ; l'absence d'unité apte (A-10.3) ; une emprise qui dépasse sa case (Q1.2) ; toute orientation parmi les huit, pour toute posture et tout état (1P-Q3) ; la déclaration de tout ou partie des unités non-Joueur (1P-Q6 b) ; des unités cachées (B-7).
- **M6-C02 — Départ.** Tour 1, phase Joueur ; aucune récupération à la création ; la première entrée en phase déclenche la récupération (A-9).
- **M6-C03 — Entrée de phase** (A-10.2). Le camp devient actif ; ses unités conscientes, aptes ou inaptes, récupèrent une seule fois TU et énergie selon les formules plafonnées de `MEC-0004` §3.1 et leurs paramètres propres ; les inconscientes et les mortes ne récupèrent pas (A-10.1). L'aptitude est évaluée selon A-2, indépendamment des soldes. Sans unité apte, la phase est passée automatiquement et comptée (QO-09). Sinon, la phase Hostile ou Neutre est terminée par son contrôleur provisoire, sans action (QO-12), et la phase Joueur attend la commande du Joueur.
- **M6-C04 — Fin de la phase Joueur.** Elle n'a lieu que sur commande explicite, même si toutes ses unités aptes sont à 0 TU ou non debout (QO-06, A-2, B-8).
- **M6-C05 — Cycle et tour.** Ordre fixe Joueur, Hostile, Neutre ; le numéro de tour augmente au retour effectif en phase Joueur (QO-01, QO-02).
- **M6-C06 — Suspensions** (A-10.3, B-3, B-6, 1P-Q5). À la clôture du cycle, si aucun camp n'a d'unité apte, la bataille est suspendue avec le motif `aucun camp apte`, prioritaire. Si le Joueur n'en a aucune et qu'un autre camp en a au moins une, ses contrôleurs restant sans action, elle est suspendue avec le motif distinct de B-3, de nom technique `joueur sans unité apte, contrôleurs inactifs` (1P-Q5, option B), affiché exactement : « Bataille suspendue : aucune unité jouable. » Dans les deux cas, le numéro du cycle achevé est conservé, sans nouvelle phase ni récupération ; il n'y a ni issue de bataille ni reprise. Le message ne définit aucune condition de victoire ou de défaite.
- **M6-C07 — Sélection** (QO-03, QO-05, QO-08, A-2). Pendant la phase Joueur, le Joueur sélectionne et resélectionne librement ses unités aptes, sans coût ni restauration. Une unité adverse, inapte, inconsciente ou morte n'est pas sélectionnable ; le refus est typé et sans effet.
- **M6-C08 — Vue du Joueur** (A-10.4, B-2, QO-13, 1P-Q6 a et b). Elle contient le terrain fixe entier, les unités du Joueur, les unités non-Joueur déclarées connues et, à partir de la tranche I3, les unités révélées. Une unité déclarée connue le reste tant que sa situation reste inchangée, donc pendant toute la bataille dans `MEC-0006`, où les unités non-Joueur n'agissent pas (QO-12, A-7). Toutes les unités du Joueur utilisent cette vue dans leurs calculs autorisés. La vue d'un autre camp contient ses unités et ses propres déclarations.

**Marche multi-unités (tranche I2)**

- **M6-C09 — Ordre de marche** (QO-05, QO-16, Z1, G3, G4, Q4.16, B-8, 1P-C-3). Il vise une unité du Joueur, apte et debout, pendant la phase Joueur, et une destination de sa zone atteignable, calculée avec ses TU et son énergie sur la vue du Joueur : les unités conscientes connues y bloquent selon leurs volumes réels, les corps y sont traversables (S10, ARB-B). Un ordre adressé à une unité apte non debout est refusé sans débit ni modification de l'état (B-8) et ne provoque aucune révélation (1P-C-3). Une destination hors de la zone est refusée sans aucun pas (Z1) ; cet ordre ne révèle rien, aucun pas n'étant tenté.
- **M6-C10 — Exécution des pas** (A2, A3, A5, A7, A9, A-5, A-6, Q3.4, M-05, Q4.21, B-4). Chaque pas est contrôlé sur l'état réel, dans l'ordre des contrôles de `MEC-0003` : rotation préparatoire, passage, puis coût réel et ressources. Le passage diagonal est celui que la planification a retenu, sans repli ni recalcul (A-6). Les volumes réels de toutes les unités conscientes, aptes ou inaptes, sont pris en compte, quelle que soit leur taille (Q1.2) ; le contact est admis et le chevauchement intérieur interdit ; les corps morts ou inconscients sont traversables, rotations comprises (ARB-B, A-5). Un pas refusé ne modifie rien et arrête l'ordre ; les pas précédents gardent leurs effets et leurs coûts.
- **M6-C11 — Parité mono-unité** (A-3, CT-12). Une bataille où une seule unité marche, sans interaction physique ni informationnelle, reproduit les zones, chemins, passages, sens de rotation, coûts et motifs de refus de `MEC-0003`, grandes emprises comprises.

**Unités cachées, rencontres et observation (tranche I3)**

- **M6-C12 — Blocage par une unité cachée** (R1, précisée par 1P-C-2 b1, 1P-C-2 b2, 1P-Q8 et 1P-Q9). Quand un pas d'une unité A du Joueur est refusé lors du contrôle sur l'état réel :
  - (a) si son coût réel en TU dépasse les TU de A, aucune unité cachée n'est révélée, même si l'une d'elles bloquerait aussi le pas ; le motif communiqué au Joueur ne désigne alors aucune unité qu'il ne connaît pas ;
  - (b) sinon, le mouvement prévu est découpé en portions, dans l'ordre physique : rotation préparatoire s'il y en a une, puis translation d'un pas orthogonal, ou première puis seconde branche du passage diagonal retenu. Une portion est physiquement bloquée si le volume réel qu'elle balaie chevauche un obstacle fixe ou le volume d'une unité consciente ; un demi-tour ne l'est que si ses deux sens le sont (A7). Toutes les unités cachées qui bloquent la **première** portion bloquée sont révélées au Joueur, sans ordre entre elles ; aucune unité cachée qui ne bloque que des portions ultérieures ne l'est, même quand la première portion bloquée l'est par la carte ;
  - (c) une unité ainsi révélée reste visible jusqu'au premier pas accepté de A, sauf si une autre source la maintient visible ; ni la sélection, ni la fin d'une phase, ni le changement de tour n'interrompent cette révélation ;
  - si les TU suffisent mais que l'énergie manque, (a) ne s'applique pas : 1P-C-2 b1 ne vise que les TU, et R1 s'applique selon (b) ; ce cas ne survient qu'en essai (B-7, B-4 (g)) ; le propriétaire peut aligner l'énergie sur les TU par une décision distincte ;
  - l'ordre des contrôles et les motifs de refus de `MEC-0003` sont inchangés ; le refus suit Q3.4, Q4.21 et A9.
- **M6-C13 — Rencontre pendant un pas accepté** (S11, PA-1a, R3, R5, R2, Q4.20, 1P-Q7, 1P-Q10). Une unité cachée est révélée au Joueur si, pendant un pas accepté d'une unité du Joueur, le volume de cette unité la touche, ou, s'il s'agit d'un corps mort ou inconscient, la touche ou la recouvre, à un instant du pas autre que son instant initial : en rotation, en translation ou à l'arrivée, même à un instant unique. Un contact qui n'existe qu'à l'instant initial du pas ne révèle rien. Les contacts seulement prévus d'un pas refusé ne révèlent rien. La révélation seule n'interrompt pas la marche. Elle est restituée au moment et au lieu de la portion du pas où elle survient, pour un corps à la première portion où il est touché ; aucune position n'est conservée ensuite (S12).
- **M6-C14 — Composition des sources, maintien et disparition** (PA-1b, R4, S12, PA-α étendue par 1P-Q11, 1P-Q6 a, 1P-Q7, 1P-Q9). Le Joueur connaît une unité non-Joueur U par l'une des sources suivantes, chacune avec son apparition et sa disparition :
  - **déclaration du scénario** (connaissance, et non perception) : dès la création ; elle dure tant que la situation de U reste inchangée ;
  - **obstruction** (M6-C12) : au refus du pas de A ; elle cesse au premier pas accepté de A ;
  - **rencontre** (M6-C13) : déclencheur transitoire, limité au pas où elle survient ;
  - **contact maintenu** : tant qu'au moins une unité du Joueur touche U, ou, pour un corps, le touche ou le recouvre ; cette source **maintient** la visibilité d'une unité déjà révélée et n'en révèle jamais une encore cachée.

  U est visible si une déclaration ou une obstruction est active, ou si U, visible avant l'événement ou rencontrée pendant celui-ci, reste au contact d'une unité du Joueur. La disparition d'une source n'annule pas les autres. Quand aucune source ne subsiste, U redevient cachée, sans marqueur ni dernière position (S12) ; aucune mémoire des unités ou des corps perçus n'est conservée (1P-Q7). La fin d'une perception n'efface pas une connaissance déclarée. Les sources sont réévaluées à chaque pas, accepté ou refusé, d'une unité du Joueur (R4), et jamais par la seule sélection, une fin de phase ou un changement de tour.
- **M6-C15 — Vue du camp et mémoires** (S11, B-2, QO-13, PA-1). Une révélation met à jour la vue du Joueur sans condition de radio ni de partage. Elle n'est copiée dans aucune mémoire d'unité ; aucune mémoire d'unité n'existe dans `MEC-0006`. Une unité révélée devient un obstacle connu pour la planification de toutes les unités du Joueur, tant qu'elle reste visible.
- **M6-C16 — Non-fuite** (QO-13, QO-16, section 5 de `MEC-0005`). Ni la zone, ni le chemin, ni le passage retenu, ni un motif de refus, ni la réponse à une commande ne dépendent d'une unité que le Joueur ne connaît pas, sauf au moment et dans la mesure où une règle de `MEC-0006` la lui révèle. Une commande qui vise une unité cachée reçoit la même réponse qu'une commande qui vise une unité inexistante.

#### 5. Invariants

- **M6-I01** — `Bastion.Simulation` ne dépend pas de Godot ; le client ne contient aucune règle (`CLAUDE.md` §7).
- **M6-I02** — L'état de bataille est distinct de `TurnState` (QO-15).
- **M6-I03** — `MEC-0003`, `MEC-0004`, leurs contrats publics, leurs comportements, leurs tests et les scénarios Godot 1 à 4 restent inchangés (A-3, QO-15).
- **M6-I04** — Arithmétique exacte et tolérance numérique nulle (1P-C-1) : aucune décision de jeu ne dépend d'une virgule flottante ; aucune enveloppe ne remplace le volume réel (Q2.6, B3-04) ; le noyau géométrique reste interne à `Bastion.Simulation`.
- **M6-I05** — Au repos, toute unité occupe une case, y est centrée et est orientée selon l'une des huit directions (1P-Q2, 1P-Q3). Deux unités conscientes ne se chevauchent jamais intérieurement.
- **M6-I06** — Un refus, à la création, sur une commande ou sur un pas, ne modifie rien (A-10.6, A9, B-8).
- **M6-I07** — Mêmes état, entrées et graine donnent les mêmes résultats ; l'ordre des unités est canonique (QO-13).
- **M6-I08** — Pour chaque unité : 0 ≤ solde ≤ plafond ; une seule récupération par entrée de phase de son camp ; le numéro de tour ne change qu'au retour effectif en phase Joueur.
- **M6-I09** — La planification n'utilise que la vue autorisée du camp ; l'état réel caché ne sert qu'au contrôle des pas (QO-16, M6-C16).

#### 6. Tranches

| Tranche | Contenu | Noyau intégré | Comportements |
|---|---|---|---|
| I1 | état de bataille, validation initiale, phases, récupérations, suspensions, sélection, vues des camps, scène de bataille du prototype | relation statique exacte de deux emprises (classe 1) | M6-C01 à M6-C08 |
| I2 | marche multi-unités, occupants connus : zone, chemin, exécution, parité | chevauchement en translation et en rotation (classes 2 et 3) | + M6-C09 à M6-C11 |
| I3 | unités cachées, blocages, rencontres, maintien et disparition | contacts en rotation et instants de contact en translation (classes 2 à 4) | + M6-C12 à M6-C16 |

Chaque mandat de tranche nomme les fonctions du noyau qu'il intègre (1P-Q4) ; D5 n'est levée que pour elles. Une tranche n'implémente que ses comportements ; un comportement d'une tranche ultérieure qu'elle ne réalise pas encore est refusé par une garde explicite, jamais remplacé par un comportement différent ; une telle garde porte sur la définition du scénario, jamais sur une unité que le Joueur ne connaît pas (M6-C16, M6-I09). Aucune tranche ne restreint les dimensions des emprises (1P-Q4).

#### 7. Contrats techniques applicables

Les contrats CT-01 à CT-13 de `docs/reviews/LOT-1L/02-CONTRATS-TECHNIQUES-A-VERIFIER.md` s'appliquent comme contrats de vérification : leur « acquis fonctionnel » est repris par la présente fiche ; leurs « preuves attendues » deviennent des exigences de test de la tranche concernée ; leurs « contrats proposés » restent des propositions techniques, que chaque mandat de tranche arrête. Le mandat LOT-1P cite « CT-01 à CT-12 » ; CT-13 (exclusions et matrice de vérification) s'applique aussi, comme contrat de traçabilité des cent critères.

| CT | Objet | I1 | I2 | I3 |
|---|---|---|---|---|
| CT-01 | frontière de simulation et état de bataille | × | × | × |
| CT-02 | prévalidation atomique | × | | |
| CT-03 | phases, récupérations, suspensions | × | | |
| CT-04 | ordres, sélection, refus | × | × | × |
| CT-05 | paramètres de ressources | × | | |
| CT-06 | carte statique et connaissance du terrain | × | × | |
| CT-07 | niveaux d'information et vues | × | | × |
| CT-08 | prédicats géométriques exacts | × | × | × |
| CT-09 | planification et passage figé | | × | × |
| CT-10 | contrôle d'un pas et résultat atomique | | × | × |
| CT-11 | déterminisme | × | × | × |
| CT-12 | parité `MEC-0003`, non-régression `MEC-0004` et Godot | × | × | × |
| CT-13 | exclusions et traçabilité des critères | × | × | × |

**CT-08, attendu reformulé (1P-Q12).** Pour `MEC-0006`, la phrase « Preuve attendue : contact bord/bord et coin/bord (y compris à 45°) … » de la ligne 88 de ce fichier est remplacée par le texte suivant ; le reste de la ligne est conservé, et le fichier du LOT-1L n'est pas modifié :

> Preuve attendue : contacts bord/bord et coin/bord géométriquement constructibles : au repos et pendant une translation sans chevauchement, entre emprises toutes deux orientées N, E, S ou W (lemme L, C2 ; en translation, C1 : contact glissant sur un intervalle qui contient 0 ou 1, ou contact frontal au seul instant 0 ou 1) ; pour une emprise au cap diagonal, comme contact pur d'une translation qui chevauche par ailleurs, donc refusée (R-1, C3 (c)) ; en rotation, à des angles isolés, y compris intermédiaires (D-8 a, angle de cosinus 3/5 et de sinus 4/5 ; P-CE1). Configurations impossibles, dont l'impossibilité est vérifiée et qui ne sont pas construites : le contact sans chevauchement d'une emprise au cap diagonal avec une autre emprise ou avec un obstacle fixe, au repos ou pendant une translation sans chevauchement (lemme L, C3 (a) et (b)) ; un contact limité au milieu d'une translation entre deux emprises en position de réseau (C1). Ces impossibilités ne valent que sous leurs conditions : centres au centre des cases (1P-Q2), demi-dimensions rationnelles strictement positives, huit orientations (1P-Q3), translations d'un vecteur (±W, 0) ou (0, ±W), un seul mobile, obstacles fixes en pavés alignés à sommets rationnels ; hors de ces conditions, elles ne sont pas affirmées. Secteur tangent à un bord (distance² égale au rayon²), secteur colinéaire à une arête, rotation 45°/90°/135°/180°, orientations différentes, corps inerte traversable, conscient inapte bloquant, rectangle étroit devant large, passage diagonal en L avec autre unité orientée en diagonale et vérification de toutes les normales de séparation, ordre de passage diagonal, tests de symétrie et de proximité arbitrairement faible. TJ-26, T1K-49/53/68..71 ; MEC-0003 T24..29 en non-régression. Aucun disque circonscrit ne doit remplacer le volume réel.

Les règles de placement, d'orientation et de collision ne sont pas modifiées par cette reformulation.

#### 8. Critères d'acceptation

Communs à toutes les tranches :
- les critères prévisionnels attribués à la tranche par `docs/reviews/LOT-1P/04-DECOUPAGE-I1-I3.md`, instanciés en tests exécutables avec des données et des assertions concrètes ; les sept critères `X` restent sans test positif et les deux critères `O` ne deviennent pas des assertions positives (CT-13) ;
- l'intégration du noyau est testée contre des oracles indépendants du noyau, dans les tests seulement (1P-Q4-bis) ;
- `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes` et `bash scripts/harness/test-hooks.sh` réussis, sorties et codes de sortie consignés ; tests existants inchangés et réussis ; contrôle fumée Godot réussi, contrôles des scénarios 1 à 4 inchangés (TJ-20) ;
- CI de la PR réussie, étape « Traçabilité simulation (PR) » comprise, avec la ligne du bloc 11 ;
- relecture indépendante, par un agent distinct du producteur, sans validation finale qu'il s'accorde ;
- rapport de fin de mandat dans `docs/reviews/`.

#### 9. Exclusions

- Toutes les exclusions de la section 6 de `MEC-0005` et de la section 8 (LOT-1L), dont les événements physiques pendant un pas déjà engagé (T1K-67) : combats, ciblage, tirs, réactions, IA active, blessures, dégâts, esquives, sauts, chutes, collisions d'impact, repoussements, réveils et repositionnements G2, transitions d'état, **changements de posture**, marche non debout, verticalité, portes et connexions, surcharge, diplomatie dynamique, issue de mission, reprise d'une suspension. 1P-C-3 n'interdit pas les changements de posture : ils restent hors du premier incrément par A-4, A-7 et la section 6 de `MEC-0005`.
- La perception visuelle et tout ce qui en dépend : champ de vision, ligne de vue, hauteur d'observation, distances, obscurité, fumée, camouflage ; la communication et le partage radio ; les mémoires d'unités ; la découverte de terrain fixe.
- Les calculs hors de ℚ(√2), dont l'ordre des premiers chevauchements dans une rotation (classe 5) ; aucune tolérance.
- Tout effet des relations entre camps ; toute information reçue par les camps Hostile et Neutre du fait des déplacements du Joueur.
- Tout ce que la fiche ne décrit pas.

#### 10. Mécanismes provisoires du prototype

Ces mécanismes valent pour les tranches I1 à I3. **Aucun ne devient une règle définitive du jeu** ; chacun cesse quand la mécanique correspondante est décidée par le propriétaire.

| Mécanisme provisoire | Limite |
|---|---|
| Aucune perception visuelle : le Joueur ne connaît une unité non-Joueur que par déclaration du scénario, blocage ou contact physique | un ennemi ou un corps proche mais non touché reste invisible ; en particulier, une unité au contact d'une unité du Joueur dès la création n'est pas révélée avant un mouvement (R5, 1P-Q10) |
| Connaissances initiales déclarées par le scénario de test | elles tiennent lieu de reconnaissance préalable ; elles ne sont pas une règle de perception |
| Aucune communication ni radio ; aucune mémoire d'unité | la vue du Joueur est la seule connaissance du camp |
| Contrôleurs Hostile et Neutre sans action | les déclarations ne s'usent jamais ; aucun camp non-Joueur n'apprend rien |
| Pas de changement de posture | une unité non debout le reste ; son ordre de marche est refusé (B-8) |
| Disparition sans trace (S12) | aucune dernière position connue n'est affichée |
| Suspension sans reprise ni issue | la bataille s'arrête sur le message de suspension |

#### 11. Traçabilité et gouvernance

- **Ligne de traçabilité** d'une PR de tranche qui touche `src/Bastion.Simulation/`, seule sur sa ligne, sans puce, gras, citation ni backticks, hors de tout bloc de code : « Traçabilité simulation : MEC-0006 — tranche I1 : … » (ou I2, I3), suivie d'un résumé concret. Aucune autre ligne de traçabilité ; la qualification `TECHNIQUE` et la dérogation G-2 du LOT-1M ne s'appliquent pas.
- Chaque tranche : mandat distinct du propriétaire, branche dédiée, PR brouillon, relecture indépendante, rapport dans `docs/reviews/` ; la fusion est une autorisation distincte.
- L'état d'implémentation de la présente fiche est mis à jour, après fusion, par un lot documentaire, sous la forme d'une annotation qui conserve le texte historique, comme pour `MEC-0003` et `MEC-0004`.
- L'identifiant `MEC-0006` est permanent.
````

---

## 4. Ambiguïtés évitées entre les fiches

| Question | Réponse |
|---|---|
| Une PR d'implémentation peut-elle citer MEC-0005 ? | Non : sa décision est `reportée`, la CI échoue. Elle cite MEC-0006. |
| Une PR de tranche peut-elle citer `TECHNIQUE` ? | Non : G-2 ne vaut que pour le LOT-1M. |
| MEC-0006 modifie-t-elle MEC-0003 ? | Non : elle en applique les règles A1–A3, A5–A9 par A-3, sans toucher à `MovementModel`, à ses tests ni aux scénarios 1 à 3 ; parité exigée (M6-C11). |
| MEC-0006 modifie-t-elle MEC-0004 ? | Non : formules reprises par unité, déclenchées à l'entrée de phase ; `TurnRules`, `TurnState`, scénario 4 inchangés. |
| Que reste-t-il dans MEC-0005 ? | Tout ce qui dépasse le premier incrément, non autorisé ; ses sections 1 à 9 restent la trace historique ; la section 10 renvoie à MEC-0006. |
| Si un texte de MEC-0005 et un texte de MEC-0006 divergent sur le premier incrément ? | MEC-0006 fait foi (§10 de MEC-0005, bloc 1 de MEC-0006). Les divergences sont celles qu'énumère la section 10. |
| Le LOT-1L/02 (CT-08) est-il modifié ? | Non : l'attendu reformulé figure au bloc 7 de MEC-0006 ; le fichier et ses manifestes `SHA256SUMS-*.txt` restent intacts. |
| PA-1 est-il modifié ? | Non dans ses fichiers ; R1 et PA-α sont précisés ou étendus dans MEC-0006, ce que signale la section 10 de MEC-0005. |

---

## 5. Vérification exécutée du harnais, hors dépôt

**Méthode.**
1. Extraction mécanique des trois blocs du §3 (entre les clôtures « ````markdown » et « ```` ») : 3 blocs, de 1, 16 et 195 lignes.
2. Copie du registre à `97143ee` hors dépôt, puis application des trois écritures du §3 : annotation ajoutée à la fin de L5, blocs 2 et 3 ajoutés après L982. `diff` contre l'original : une ligne modifiée (L5) et 213 lignes ajoutées après L982, rien d'autre ; le fichier obtenu compte 1 195 lignes et se termine par un saut de ligne. Dans cette copie, la section 10 de MEC-0005 commence en L984 et la fiche MEC-0006 en L1001.
3. Dépôt Git temporaire (`git init`), sur le modèle de `test-hooks.sh` L211–L291 : un fichier `src/Bastion.Simulation/A.cs` et le registre modifié, commités sur `main`, puis une branche qui modifie `A.cs`.
4. Exécution du script **du dépôt**, `scripts/harness/check-simulation-trace.sh`, sans modification, depuis le dépôt temporaire : `bash <chemin du dépôt>/scripts/harness/check-simulation-trace.sh main <description>`.

**Résultats (exécuté et réussi : chaque code obtenu est le code attendu).**

| Description de la PR | Code attendu | Code obtenu | Message |
|---|---|---|---|
| ligne MEC-0006 du mandat I1, seule sur sa ligne, entre deux paragraphes | 0 | 0 | « Déclaration MEC-0006 reconnue (fiche présente, décision « acceptée ») » |
| `MEC-0005 — essai` | 1 | 1 | « la décision du propriétaire n'est pas « acceptée » » |
| `MEC-0007 — essai` | 1 | 1 | « fiche absente » |
| ligne MEC-0006 précédée d'une puce | 1 | 1 | « déclaration mal formée » |
| ligne MEC-0006 et ligne TECHNIQUE | 0 | 0 | acceptée par le script : **limite**, d'où l'interdiction écrite au mandat |
| ligne TECHNIQUE seule | 0 | 0 | acceptée par le script : **limite**, d'où l'interdiction écrite au mandat |

**Cellules de décision**, extraites par les commandes mêmes du script (L52–L54) sur le registre modifié :

| Fiche | Lignes « Décision du propriétaire » dans le bloc | Début de la cellule | « reportée » ou « refusée » |
|---|---|---|---|
| MEC-0003 | 1 | « acceptée — pour le seul périmètre d… » | non |
| MEC-0004 | 1 | « acceptée le 23 novembre 2026… » | non |
| MEC-0005 | 1 | « **reportée** — les sous-décisions QO… » | oui : la fiche reste refusée par le contrôle, comme voulu |
| MEC-0006 | 1 | « acceptée — pour le seul périmètre d… » | non |

Le bloc MEC-0006 ne contient qu'un titre de niveau 3, le sien.

**Version finale des blocs (1.1).** L'essai a été refait sur les trois blocs de la version 1.1, corrigés après la relecture indépendante (m-2 à m-6) : mêmes tailles (1, 16 et 195 lignes ; 1 195 lignes au total, une ligne modifiée et 213 ajoutées), mêmes positions (L984 et L1001), saut de ligne final. Codes obtenus, tous égaux aux attendus : ligne MEC-0006 du mandat I1, extraite du livrable 5 (0) ; MEC-0005 (1) ; MEC-0007 (1) ; ligne MEC-0006 en puce (1) ; MEC-0003 et MEC-0004, non-régression (0 et 0) ; MEC-0006 avec une ligne TECHNIQUE (0, limite connue). Cellules : MEC-0005 commence par « **reportée** », MEC-0006 par « acceptée », sans « reportée » ni « refusée », une seule ligne de décision chacune. Empreintes de l'essai : bloc 1 `46756d3f…1771`, bloc 2 `ee4b0616…760a`, bloc 3 `51a91564…450f`, registre modifié `5c7c3603…19fe3`.

**Limites.** Ce contrôle porte sur une copie hors dépôt, et non sur le registre réellement écrit par le coordinateur. Il ne remplace pas l'étape « Traçabilité simulation (PR) » de la CI, qui ne s'exécutera qu'à la première PR de tranche. Le LOT-1P lui-même ne touche pas `src/Bastion.Simulation/` : son étape de traçabilité affichera « aucune déclaration requise ».
