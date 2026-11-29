# Bastion — LOT-1K v0.8 — Décisions et provenance

> **Copie documentaire publiée sur une branche de proposition, non fusionnée dans `main`.** Ce fichier conserve les constats et décisions tels que préparés dans la v0.8 hors dépôt. Les références à `sources/`, `historique-*`, `temoin-v0.4/`, et aux fichiers absents du présent répertoire désignent des pièces **conservées hors dépôt et non publiées** ; aucune attestation primaire n’est déduite de ces références. La fiche MEC-0005 est proposée au registre avec décision globale **`reportée`** ; aucune implémentation n’est autorisée.


## Provenance et degré de preuve

- **QO-01 à QO-07 :** synthèses issues des décisions en conversation ; leur texte original exact n'est pas disponible dans les pièces téléchargeables examinées. Ne pas les présenter comme des citations directes. Ratification documentaire **A-1 déclarée pour le 28 novembre 2026** : nouvelle validation indiquée par l’orchestrateur, et non preuve rétroactive de la date ou des formulations initiales. **B-1 (29 novembre 2026) ratifie comme nouvelle base les formulations QO/A du dossier v0.4**, et non leur hypothétique verbatim historique. Voir `sources/VALIDATION-B1-B8-2026-11-29.md`.
- **QO-08 à QO-17 :** formulations historiques conservées dans `historique-v0.1-2026-11-27/01-TRACEABILITE-QO01-QO17.md` ; leurs citations ne permettent pas à elles seules de vérifier les messages primaires d’origine. Le présent fichier en reprend le contenu sans prétendre à une citation primaire.
- **A-1 à A-5 :** synthèses attribuées à la conversation de l’orchestrateur ; aucune pièce primaire antérieure vérifiable n’est jointe. Leur contenu, déclaré et non cité comme texte historique littéral, est **ratifié à nouveau par B-1** comme formulation du dossier v0.4.
- **A-6 à A-10.6 :** contenu repris des validations disponibles dans la conversation de l’orchestrateur ; les pièces antérieures ne sont pas intégralement exportées dans le paquet. Leurs formulations **v0.4** ont reçu une **ratification nouvelle B-1** le 29 novembre. La date précise de chacune de leurs validations antérieures demeure **non certifiée** par les journaux accessibles au relecteur (RV-03).
- **Q1-B historique :** validation antérieure revendiquée mais non vérifiée dans LOT-1J. QO-01/A-1 remplacent son rôle de fondement opérationnel de conception, sans certifier la revendication historique ni introduire de fidélité à OXCE.

## QO-01 à QO-17 — sous-décisions acceptées

| Référence | Choix | Portée consolidée | Précisions complémentaires |
|---|---|---|---|
| QO-01 | A | 3 phases Joueur → Hostile → Neutre ; chaque camp possède sa phase ; comportement futur des non-joueurs ouvert. | A-1, QO-12 |
| QO-02 | A | Un tour = cycle complet de trois phases ; incrément au retour au Joueur. | QO-01 |
| QO-03 | A | La sélection d’une unité ne constitue pas une activation formelle ; pas de début/fin d’activation explicite. | QO-05 |
| QO-04 | A | Récupération des TU et de l’énergie au début de chaque phase propre au camp, avec plafonds de MEC-0004. | A-9, A-10.1, A-10.2 |
| QO-05 | A | Sélection et resélection libres des unités aptes du Joueur, sans coût ni restauration des ressources. | QO-03, A-2 |
| QO-06 | A | Fin explicite de phase du Joueur lorsqu’au moins une unité est apte, même à 0 TU/énergie. | QO-09, A-2 |
| QO-07 | A | Conscients bloquants (S10), corps morts ou inconscients traversables pendant marche ordinaire (ARB-B). | A-5 |
| QO-08 | A | Quatre états : consciente apte, consciente inapte, inconsciente, morte ; ordres actifs seulement à apte. | A-2, A-7, A-10.1 |
| QO-09 | A | Sans unité apte : phase comptée et passée automatiquement, y compris Joueur. | A-10.2, A-10.3 |
| QO-10 | C | MaxTu, TuRecovery, MaxEnergy, EnergyRecovery individuels, éventuellement initialisés par profil. | A-9, A-10.6 |
| QO-11 | B | Volumes configurables par type et posture dès le premier incrément. | A-4, A-5 |
| QO-12 | A | Contrôleurs Hostile/Neutre provisoires sans ordre actif ; ce n’est pas l’IA future. | QO-13 |
| QO-13 | A | Contrôleurs distincts, informations autorisées pour chaque camp ; résultats reproductibles à entrées, état et graine identiques. | A-10.4 |
| QO-14 | B | Relations entre camps configurables par scénario et fixes pendant le premier incrément. | QO-01 |
| QO-15 | A | MEC-0004, TurnState, scénario 4 inchangés ; nouvel état de bataille MEC-0005 distinct. | A-3 |
| QO-16 | A | Planification sur connaissance autorisée ; exécution contre état physique réel ; découverte et interruption sans replan. | A-6, A-10.4 |
| QO-17 | A | G1/ARB-A appliqués aux volumes des unités conscientes ; diagonale non interdite par simple voisinage. | A-5, A-10.5 |

## Distinctions obligatoires

1. **État tactique ≠ ressources :** une unité consciente à 0 TU et/ou 0 énergie demeure apte en l'absence de condition explicite d'inaptitude (A-2).
2. **Début de phase MEC-0005 ≠ fin de tour MEC-0004 :** les formules plafonnées sont reprises, non le déclencheur ni le comportement de `TurnState` (QO-15, A-9, A-10.2).
3. **Observations et vue du camp — B-2 option C validée :** S9 impose qu’un obstacle inconnu rencontré lors de la marche devienne connu du joueur ; S11 impose qu’une unité cachée rencontrée soit révélée au joueur. **Pour une rencontre survenant pendant le déplacement d’une unité du Joueur, la vue du joueur est donc mise à jour sans condition supplémentaire.** B-2 distingue ce droit de la mémoire des autres unités : aucune copie automatique de la découverte dans leurs mémoires individuelles. Les droits de transmission hors de ce cas explicite restent à définir. Voir `11-ARBITRAGES-B1-B8-VALIDES.md`.
4. **MEC-0003 A4 n'est pas transposée en bloc :** les règles A1–A3, A5–A9 sont reprises lorsqu'applicables ; le périmètre initial MEC-0005 est défini séparément en A-4/A-7.
5. **Validation de sous-décisions ≠ validation globale de fiche ≠ inscription au registre ≠ autorisation d'implémentation.** MEC-0005 est « reportée » (A-8).

6. **Ratification B-1 (29 novembre 2026) :** la transcription du message du propriétaire dans la conversation de l’orchestrateur est conservée dans `sources/VALIDATION-B1-B8-2026-11-29.md`. **Le relecteur indépendant v0.6 atteste une confirmation expresse reçue dans sa propre session Claude Code à 11:23:38 UTC** ; elle lève sa précédente objection de réception de la validation. **Le rattachement précis de cette confirmation à l’archive v0.6 (SHA-256 `218e1c332125683de4784b5876fde7654aa406ef4990cf3b402ff80d93653ca1`) demeure contextuel**, sans confirmation D-1 : n’en déduire ni identité cryptographique du texte approuvé ni preuve rétroactive de validations QO/A. B-1 vise les formulations QO/A du **dossier v0.4 entier** ; l’usage de `01-` et `06-` comme localisateurs est une interprétation documentaire du rédacteur. Les copies originales v0.2/v0.3/v0.4 et leurs empreintes restent jointes.


## Portée des confirmations C/D mentionnées dans les relectures (note non normative)

- La confirmation C-1 de B-1..B-8 a été reçue dans la session Claude Code (11:23:38 UTC) selon le relecteur v0.6 ; elle lève RW-01 sur la réception de la validation.
- Les questions C-2 et C-3 sont estimées sans objet par le relecteur v0.6 ; aucun nouveau vote n’est supposé. Aucune réponse C-4, aucune autorisation d’exécution LOT-1K v1.0 n'est supposée.
- D-1 (rattachement explicite de la confirmation à l’archive et aux pièces) et D-2 (autorisation d’exécution) sont **facultatives et non données**. Le rédacteur ne peut pas créer ces preuves par inférence.
- Les positions consignées par l’orchestrateur sur C-1..C-4 dans la relecture antérieure sont des **commentaires du rédacteur**, non des constats ni des décisions attribuables au relecteur ou au propriétaire.

### Précision sur les lettres d’options (RK-05)

Les lettres historiques portées dans les lignes QO/A sont des **repères de consolidation** ; les listes d’options originales n’ont pas toutes pu être retrouvées. Leur rattachement à un texte ancien demeure non vérifié. **B-1 ratifie le contenu formulé de la base v0.4**, pas une reconstitution des anciens choix ni des anciens horaires. La matrice QO/A conservée à l’identique sert de référence de conception ; elle ne transforme pas ces lettres en preuves primaires.
