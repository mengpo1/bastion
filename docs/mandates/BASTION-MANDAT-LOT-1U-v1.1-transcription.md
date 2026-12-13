# BASTION — MANDAT LOT-1U v1.1 — Inscription des décisions de locomotion tactique

## 1. Configuration IA

Coordinateur principal : Sonnet, effort Medium.

| Mission | Modèle | Effort |
|---|---|---|
| Coordination | sonnet | medium |
| Inscription des règles | sonnet | medium |
| Vérification de cohérence fonctionnelle | sonnet | high |
| Relecture indépendante | sonnet | high |
| Opérations Git | sonnet | low |

Employer les paramètres natifs model et effort lorsqu'ils sont disponibles.

Vérifier leur disponibilité et signaler les substitutions éventuelles dans le bilan de session.

Ne pas prétendre avoir vérifié un effort qui n'est pas observable.

Respecter les instructions permanentes du projet concernant les informations relatives aux modèles IA.

## 2. Base de travail

La PR nº 43 est fusionnée.

Commit de référence de main :

`2cfc403c6aa456ce2d1fc8f4527ce6cee9fbd54c`

Exécuter `git fetch origin main` et vérifier la référence.

L'étude LOT-1U et sa relecture sont désormais intégrées dans main.

Le propriétaire a validé sans observation les décisions L1 à L4 le 13 décembre 2026.

Le présent mandat autorise leur inscription dans le registre, sans implémentation.

## 3. Sources normatives

- `docs/reviews/LOT-1U-ETUDE-DEPLACEMENTS-POSTURES.md`
- `docs/reviews/LOT-1U-ETUDE-DEPLACEMENTS-POSTURES-DEMONSTRATIONS.md`
- `docs/reviews/LOT-1U-ETUDE-DEPLACEMENTS-POSTURES-RELECTURE.md`
- Décisions L1 à L4 du propriétaire.
- Décisions et règles précédemment acceptées dans `docs/gameplay/GAMEPLAY-DECISIONS.md`.

Ne pas refaire l'étude.

## 4. Décisions validées

### L1 — Modèle de locomotion

Option A acceptée.

Un seul ordre de déplacement, exécuté dans la posture courante.

Debout :
- marche actuelle inchangée ;
- orientation automatique vers la direction du pas.

Agenouillé :
- marche basse correspondant à une locomotion accroupie ;
- même emprise physique que celle déjà validée ;
- orientation automatique vers le pas ;
- aucune quatrième posture.

Couché :
- reptation dans les huit directions ;
- conservation de l'orientation pendant tout l'ordre ;
- rotations explicites et payantes selon les règles actuelles ;
- ancrage par la tête inchangé ;
- diagonales en L.

Dans les trois modes :
- aucun changement automatique de posture ;
- collisions fondées sur les volumes physiques réels ;
- corps morts et inconscients traversables ;
- aucune réservation exclusive de cases ;
- application des règles existantes de perception, de contact, d'obstruction, d'interruption et de non-fuite.

Les déplacements à orientation fixe debout et à genou restent reportés après l'essai de T2.

Les diagonales en ligne droite ne sont pas autorisées.

### L2 — Coûts expérimentaux

Option A acceptée.

Reprendre intégralement le tableau du §5.1 de l'étude.

| Mode | Direction relative | TU orth. | E orth. | TU diag. | E diag. |
|---|---|---:|---:|---:|---:|
| Marche | Avant | 4 | 2 | 6 | 3 |
| Marche basse | Avant | 6 | 3 | 9 | 5 |
| Reptation | Avant et avant-oblique | 8 | 4 | 12 | 6 |
| Reptation | Latéral, arrière-oblique et arrière | 10 | 5 | 15 | 8 |

Coûts configurables par profil.

Conserver les facteurs de terrain et les règles existantes de calcul et d'arrondi des diagonales.

Ces valeurs ne constituent pas un équilibrage définitif.

### L3 — Calendrier

Option A acceptée.

- U1 : marche basse et aperçu du trajet et du coût avant T1.
- U2 : reptation, coordonnée avec T1 et achevée avant T2.
- Préparation des adaptations nécessaires à l'IA lors de T2.
- U3 : éventuels déplacements à orientation fixe debout et agenouillé, reportés après l'essai de T2.

Ne pas engager les optimisations de l'IA avant qu'elles soient nécessaires.

Les arbitrages du combat MEC-0008 restent ouverts.

### L4 — Inscription

Option A acceptée.

Créer une fiche distincte :

`MEC-0009 — Locomotion tactique dans les différentes postures`

Vérifier la disponibilité de cet identifiant avant inscription.

Conserver MEC-0008 pour le futur combat.

La nouvelle fiche couvre les tranches U1 et U2 uniquement.

L'acceptation de cette fiche n'autorise pas leur implémentation sans mandat correspondant.

## 5. Règles de vision

Le propriétaire a explicitement décidé de ne rien modifier à la perception visuelle selon la posture.

Conserver notamment :
- les hauteurs d'observation existantes ;
- la portée nominale ;
- le champ de vision ;
- la géométrie des obstacles ;
- le recalcul après chaque pas accepté ;
- le partage des connaissances au sein du camp ;
- l'absence de bonus artificiel de furtivité ou de malus forfaitaire de vision.

Ne pas ajouter de nouvelle règle de perception.

## 6. Inscription et traçabilité

Inscrire MEC-0009 avec une décision du propriétaire acceptée, explicite et datée, pour son seul périmètre.

Reprendre les modifications nécessaires du §6 de l'étude.

Préserver les formulations historiques des règles remplacées ou précisées, en les annotant.

Distinguer :
- règles acceptées ;
- paramètres expérimentaux ;
- choix techniques ;
- fonctionnalités reportées.

Définir les critères d'acceptation séparés de U1 et U2.

Consigner les limites géométriques identifiées, notamment les refus à tort des diagonales directes, sans entreprendre leur correction.

Ne pas présenter les visibilités estimées du scénario comme des résultats vérifiés.

Ne pas accepter dans son ensemble une fiche précédemment reportée.

## 7. Relecture

Confier à un agent indépendant la vérification :

- de la conformité aux décisions L1 à L4 ;
- de la cohérence avec MEC-0003, MEC-0006 et MEC-0007 ;
- de la conservation des règles de perception ;
- du périmètre des tranches ;
- de l'absence d'autorisation implicite de nouvelles mécaniques ;
- de la traçabilité des décisions.

Corriger les écarts documentaires dans le périmètre autorisé.

## 8. Publication

Créer une branche dédiée :

`claude/lot-1u-inscription-mec-0009`

Autorisation de commit et de push sur cette seule branche.

Fichiers autorisés :
- registre `docs/gameplay/GAMEPLAY-DECISIONS.md` ;
- transcription et indexation du mandat dans `docs/mandates/` ;
- rapport concis et relecture dans `docs/reviews/`.

Ouvrir une nouvelle PR en brouillon.

Vérifier les contrôles applicables et les résultats effectifs de la CI.

## 9. Restrictions

- Aucun changement du moteur.
- Aucun changement du client Godot.
- Aucune implémentation de U1 ou U2.
- Aucun développement du combat.
- Aucun nouvel arbitrage fonctionnel pris à la place du propriétaire.
- Aucune modification du harnais ou de CLAUDE.md.
- Aucune fusion.
- Aucune modification directe de main.

## 10. Condition d'arrêt

S'arrêter après publication de la fiche, de la relecture et des résultats de la CI.

Fournir le lien de la PR, le commit final, les résultats des contrôles et les éventuels écarts.

Le mandat d'implémentation U1 sera distinct.
