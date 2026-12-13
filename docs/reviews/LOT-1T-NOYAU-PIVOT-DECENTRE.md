# Bastion — LOT-1T : extension du noyau géométrique, rotation à pivot décentré

**Date :** 12 décembre 2026.
**Mandat :** [`BASTION-MANDAT-LOT-1T-NOYAU-PIVOT-DECENTRE-transcription.md`](../mandates/BASTION-MANDAT-LOT-1T-NOYAU-PIVOT-DECENTRE-transcription.md), message du propriétaire du 12 décembre 2026, 19:13:14 UTC.
**Nature :** extension **isolée** du noyau CT-08, sans intégration tactique. Ni `Battle/`, ni `StepGeometry`, ni le client, ni les scénarios, ni les registres ne sont modifiés.
**Démonstration :** [`LOT-1T-NOYAU-PIVOT-DECENTRE-DEMONSTRATION.md`](LOT-1T-NOYAU-PIVOT-DECENTRE-DEMONSTRATION.md).

## 1. Résumé

Le noyau géométrique exact (CT-08) fait maintenant tourner une emprise autour d'un pivot décalé le long de sa face, à condition que ce pivot reste strictement à l'intérieur (|d| < b). C'est ce que demande l'ancrage du couché par la tête : pour le gabarit de 600 × 1 800 mm, le pivot est à 750 mm devant le centre.

- Chaque coin décrit un arc de son propre rayon autour du pivot. Pour le couché, les deux coins de tête tournent à 335 mm et les deux coins de pieds à 1 677 mm, au lieu de 949 mm pour les quatre coins autour du centre.
- Les trois résultats sur lesquels repose le noyau sont étendus et démontrés coin par coin : la surface balayée (D-2), le test d'un secteur (CE-1) et les angles de contact (P-CE1).
- Hors du domaine, l'identité est fausse : la démonstration en donne deux contre-exemples, avec un pivot extérieur. Le constructeur refuse donc tout pivot extérieur ; le pivot sur le bord, qui n'a pas été étudié, est refusé lui aussi.
- Sans décalage, le noyau calcule exactement les mêmes valeurs qu'avant : les 563 tests existants passent sans modification.
- Un agent indépendant a écrit 21 cas de test, dont la recette du tableau de l'étude (§2.4) dans les huit symétries de la grille. Les 13 mutants qui compilent sont tous détectés.
- Rien n'utilise encore l'extension (§6).

## 2. Fichiers

- `src/Bastion.Simulation/Movement/Geometry/Footprint.cs` : constructeur avec décalage du pivot, qui refuse |d| ≥ b ; propriétés `Pivot`, `PivotOffset`, `PivotCornerOffsets` et `PivotRadiiSquared` ; `AroundPivot`, qui construit la pose de même pivot à un autre cap. Le constructeur à quatre arguments délègue avec d = 0.
- `src/Bastion.Simulation/Movement/Geometry/ContactGeometry.cs` : secteurs de sommet le pivot, chacun à son rayon ; candidats de contact calculés depuis le pivot et retenus coin par coin (|w − c|² = R_j²) ; poses intermédiaires de même pivot.
- `tests/Bastion.Simulation.Tests/Movement/Geometry/PivotRotationOracles.cs`, `PivotRotationTests.cs` et `LyingPivotAcceptanceTests.cs` : tests indépendants (§4).
- `docs/reviews/LOT-1T-NOYAU-PIVOT-DECENTRE-DEMONSTRATION.md` (démonstration) et ce rapport.
- `docs/mandates/BASTION-MANDAT-LOT-1T-NOYAU-PIVOT-DECENTRE-transcription.md` et sa ligne dans `docs/mandates/README.md` : votre message de 19:13:14 UTC.
- `docs/mandates/BASTION-MANDAT-LOT-1T-AUTORISATION-NUIT-INTEGRATION-ANCRAGE-transcription.md` et sa ligne d'index : votre autorisation de nuit de 20:45:55 UTC, reçue pendant la relecture, archivée avec ce premier commit fait sous elle.

## 3. Vérifications

Exécutées par moi sur l'arbre final, après les corrections de la relecture :
- `git fetch origin main` au démarrage : `origin/main` = `0b0fcb9`, ancêtre de la branche ;
- `dotnet build` : 0 avertissement, 0 erreur, code 0 ;
- `dotnet test` : 584 réussis sur 584 (563 existants, inchangés, et 21 nouveaux), code 0 ;
- `dotnet format --verify-no-changes` : code 0 ;
- `bash scripts/harness/test-hooks.sh` : « 75 tests, 0 échec(s) », code 0 ;
- harnais et `CLAUDE.md` inchangés depuis `0b0fcb9` (`git diff --quiet`, code 0) ; registres inchangés (`git diff --quiet HEAD`, code 0, aucun fichier non suivi) ;
- mutants : §4.

## 4. Tests indépendants

Ils ont été écrits par un agent distinct du développeur, à partir des énoncés de la démonstration et du §2.4 de l'étude. Aucune formule du noyau n'est reprise : les oracles reconstruisent les décalages des coins et mesurent leurs rayons.

- `PivotRotationOracles.cs` : cinq oracles exacts.
  - P1 : témoin de chevauchement, par la relation statique aux deux poses extrêmes et à des angles intermédiaires exacts. P1 bis : témoin visé pour les chevauchements très minces.
  - P2 : réunion fermée, un secteur par coin à son propre rayon.
  - P3 : liste attendue des contacts.
  - P4 : certificat d'absence de chevauchement, qui ne repose pas sur D-2.
  - P5 : borne du disque de rayon max R_j autour du pivot.
- `PivotRotationTests.cs`, 12 tests :
  - construction dans les huit orientations, et valeurs exactes du gabarit couché ;
  - refus du pivot sur le bord, acceptation juste à l'intérieur ;
  - pour d = 0, égalité membre à membre avec le constructeur à quatre arguments, et mêmes résultats de rotation ;
  - chevauchement aux seuls angles intermédiaires ; zone entre les deux rayons prouvée libre ; zone au-delà du rayon centré détectée ;
  - balayage de décalages, caps, sens, amplitudes et formes ;
  - réunion fermée tangente et juste au-delà ; listes exactes de contacts, coin par coin.
- `LyingPivotAcceptanceTests.cs`, 9 cas : le tableau du §2.4 de l'étude, soit les murs bloquants et les unités debout chevauchées pour chaque rotation du couché, contrôlé dans les huit symétries de la grille. Les cases diagonales ne sont jamais atteintes : 1 200√2 ≈ 1 697 mm > 1 677 mm.

Les premiers échecs de l'agent venaient de ses propres oracles ou de ses cas, et il les a corrigés. Aucun ne venait du noyau, et aucun écart avec l'étude n'a été trouvé.

**Mutants.** J'ai altéré le code une fois par mutant, dans une copie du dépôt, puis lancé les 21 cas. Sans altération, les 21 cas passent.

| Mutant | Altération | Cas en échec |
|---|---|---|
| M1 | sommet des secteurs au centre au lieu du pivot | 14 |
| M2 | rayon unique a² + b² pour les secteurs | 12 |
| M3 | poses intermédiaires tournées autour du centre | 11 |
| M4 | candidats de contact sans filtre par coin | 13 |
| M5 | angles de contact calculés depuis les coins vus du centre | 3 |
| M6 | pivot sur le bord avant accepté | 1 |
| M7 | rayons avant et arrière intervertis | 18 |
| M8 | candidats de contact cherchés depuis le centre | 3 |
| M9 | pivot du mauvais côté du centre | 18 |
| M10 | `AroundPivot` : signe du décalage inversé | 18 |
| M11 | pivot sur le bord arrière accepté | 1 |
| M12 | coins rapportés au pivot avec le mauvais signe | 18 |
| M13 | coins avant au rayon des coins arrière | 18 |

La première forme de M4 (`if (false)`) ne compilait pas, car le code devenait inaccessible ; la forme retenue ajoute une condition toujours fausse.

## 5. Relecture indépendante

Elle a été faite par un agent distinct du développeur et de l'agent de test, sans modification du dépôt, en deux temps. Les versions relues sont identifiées ci-dessous par les 16 premiers caractères hexadécimaux de leur empreinte SHA-256.

| Fichier | Relecture | Contre-vérification |
|---|---|---|
| `Footprint.cs` | `a99fbd745a239b0f` | `b434a8e756b69c4c` |
| `ContactGeometry.cs` | `8fc1c7bec5b23303` | `98a4688da491e3c7` |
| démonstration | `79903877656771fb` | `7972eea70c45b418` |
| ce rapport | `1e6a3b21d61da2d2` | `5650d9488666d4d9` |
| `PivotRotationOracles.cs` | `6bd6d236be565cc0` | inchangé |
| `PivotRotationTests.cs` | `688213b215065e88` | inchangé |
| `LyingPivotAcceptanceTests.cs` | `cd2e804a291ff7cd` | inchangé |

Entre les deux, le code n'a changé que par des lignes `///` (comparaison sans ces lignes, code 0). Après la contre-vérification, seuls ce rapport et la ligne 154 de la démonstration ont changé, pour ses dernières remarques ; le commit du noyau porte ces versions.

**Verdict de la relecture : « CONFORME AVEC RÉSERVES ».** Les réserves sont documentaires ; il n'y a aucun constat bloquant ni important.

- **Démonstration** relue ligne à ligne :
  - lemmes, D-2′ fermée et ouverte, CE-1, les trois étapes de P-CE1′ et NV-4 ;
  - usage de l'hypothèse de domaine et découpage en huitièmes.
- **Contre-exemples** : les deux contre-exemples du §4 ont été recalculés en arithmétique exacte. La validation |d| < b est porteuse : sans elle, le noyau se trompe sur les deux.
- **Recherche de contre-exemple dans le domaine** : 3 000 configurations, avec a/b de 10⁻³ à 10³ et d jusqu'à 10⁻⁹·b du bord. Pour chacune, 40 000 points balayés ; aucun n'est hors de la réunion. Hors du domaine, la même recherche trouve des défauts (74 configurations sur 300).
- **Code** :
  - correspondance exacte aux énoncés, sans virgule flottante ;
  - identité à d = 0 confirmée par un différentiel contre le noyau d'avant : sur 20 000 rotations aléatoires, résultats identiques membre à membre ;
  - surcoût négligeable à d = 0 : environ 500 ms contre 470 ms pour 3 000 rotations.
- **Tests** :
  - les oracles n'utilisent aucun type du noyau ;
  - 4 000 rotations aléatoires du relecteur passent par ces oracles sans échec ;
  - complétude des contacts confirmée par force brute : 438 contacts listés, 438 retrouvés ;
  - 30 sabotages non équivalents, tous détectés. Un 31e, équivalent, ne l'est pas, comme attendu. Sur les 13 sabotages comparables à mes mutants (§4), les nombres d'échecs sont les mêmes.
- **Contrôles rejoués** : compilation, 584 tests, format et 75 tests du harnais, tous réussis. Harnais, registres, `Battle/`, `StepGeometry`, `Collision`, client et scénarios sont inchangés.

**Constats et suites données :**
- Mineur 1, rapport incomplet (§3 et §5 vides) : complété.
- Mineur 2, refus du pivot sur le bord mal justifié au §1 : corrigé. Le bord est refusé faute d'étude, pas à cause d'un contre-exemple.
- Mineur 3, documentation XML périmée (« seul R² sert ») et `Footprint.RadiusSquared` sans consommateur en production : documentation corrigée. La propriété est gardée, car elle décrit le rectangle et des tests la lisent.
- Remarque 8, démonstration : l'oracle de réunion fermée est nommé (O7 et P2) ; le contre-exemple 1 est précisé ; le calcul flottant non conservé et le recalcul exact du relecteur sont mentionnés.
- Remarques 4 à 7, sans correction : voir §6.
- **Non vérifié par la relecture** : l'historique de l'agent de test et mes exécutions de mutants ; une preuve vérifiée par machine ; le pivot sur le bord. Les oracles P2 et P3 reposent sur la même théorie que le noyau ; P1, P1 bis et P4 n'en dépendent pas.

**Contre-vérification** des corrections ci-dessus, par le même agent, dans une copie neuve de l'arbre. **Verdict : « CONFORME AVEC RÉSERVES »** : « Le noyau, la démonstration sur le fond, les tests et le périmètre restent conformes : rien n'y est à reprendre. »
- Rejoués : compilation (0 avertissement), format, 584 tests sur 584, 75 tests du harnais, tous en code 0 ; harnais, registres, `Battle/`, `StepGeometry`, `Collision` et client inchangés ; transcription de l'autorisation de nuit identique au message du journal, au saut de ligne final près.
- Mineur M-A, ce paragraphe annonçait des empreintes absentes : corrigé (tableau ci-dessus).
- Remarque R1, contre-exemple 1 : le carré rencontre aussi le secteur S_2 ; la démonstration dit désormais « au moins » S_0, S_1 et S_2.
- Remarques R2 et R3 : le « non vérifié » ci-dessus est complété ; la remarque 7 est reformulée au §6.

**Confirmation finale** de ces corrections, par le même agent : **« CONFORME »**, sans réserve. Ses deux remarques facultatives sont appliquées sans nouvelle relecture : les empreintes des trois fichiers de test, inchangés, figurent au tableau ; deux points témoins sont écrits à la ligne 154 de la démonstration. Cette consignation n'est pas relue.

## 6. Limites

- La démonstration est humaine et relue, pas vérifiée par machine. Les tests la confrontent sur des cas finis ; ils ne la remplacent pas.
- Le domaine démontré est le pivot strictement intérieur. Le pivot sur le bord n'est pas étudié et il est refusé ; hors du domaine, l'identité est fausse (démonstration, §4).
- Rien n'utilise encore l'extension. En jeu, le couché tourne toujours autour du centre de son corps, et ses rotations restent contrôlées comme avant.
- `StepGeometry` (murs, cases infranchissables, bord de la carte) tourne encore autour du centre, avec un rayon unique.
- La recette de l'étude ne garde pas, à elle seule, les arcs des coins arrière : dans ses neuf rotations, chaque mur et chaque unité gênés le sont déjà par une pose de huitième. Les autres tests les gardent (relecture, remarque 4).
- Quelques chemins ne sont gardés que par un ou deux tests (relecture, remarque 5).
- Le grand balayage de décalages affiche la preuve d'absence de chevauchement sans l'exiger (relecture, remarque 7).
- Aucun test de la suite ne compare le nouveau noyau à l'ancien. L'identité à d = 0 repose sur les 563 tests existants ; le différentiel du relecteur la confirme hors de la suite.

## 7. Suite

Votre autorisation de nuit (20:45:55 UTC) autorise l'intégration du nouvel ancrage si et seulement si l'extension est démontrée, vérifiée et jugée conforme par la relecture indépendante. Elle fera l'objet d'un commit distinct.
- **Moteur** : décalage de 750 mm du volume couché, pose construite depuis le pivot, création, postures, rotations, points visés, contact au repos et marche des autres unités.
- **Obstacles de la carte** : `StepGeometry` étendue de la même façon, avec ses préfiltres portés au plus grand rayon (1 677 mm).
- **Scénarios, client et tests** : scénarios réajustés (C1, étude §3) ; client (dessin et cadre depuis la pose du moteur) ; tests d'acceptation indépendants.
- **Registre (décision 4)** : les décisions modifiées, listées au §3 de l'étude, seront inscrites avec le code qui les applique.
