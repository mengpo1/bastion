# BASTION — LOT CT08-1 — Rapport de livraison préparatoire

**Date :** 30 novembre 2026  
**Base :** `main` à `6b5fb1a25e242908c29406fe6675d5631d9bc00f`  
**Branche :** `claude/ct08-1-noyau-geometrie-exacte`  
**Mandat :** `BASTION-CT08-MANDAT-LOT1-GEOMETRIE-EXACTE-v1.0-PROPOSE.md`, expressément autorisé par le propriétaire dans la conversation.  
**Portée :** infrastructure CT-08 interne et tests ; aucun gameplay, aucune implémentation générale MEC-0005.

## 1. Fichiers et frontières

Fichiers **ajoutés**, sans modification de fichiers existants :

- `src/Bastion.Simulation/Movement/Geometry/Footprint.cs` : représentation interne d'une emprise rectangulaire orientée, sans API publique.
- `src/Bastion.Simulation/Movement/Geometry/FootprintContact.cs` : relations statiques, intervalles exacts de translation, balayage et rencontre lors des rotations, résultats explicitement partiels.
- `src/Bastion.Simulation/GeometryInternals.cs` : **autorisation nommée** `InternalsVisibleTo("Bastion.Simulation.Tests")` pour le seul projet de tests existant.
- `tests/Bastion.Simulation.Tests/Movement/FootprintGeometryTests.cs` : cas frontières et comparaisons d'oracles existants.
- Le présent rapport.

**Inchangés :** `Collision.cs`, `StepGeometry.cs`, `MovementModel.cs`, `PathSearch.cs`, `StepResults.cs`, MEC-0003/4, `src/Bastion.Client.Godot/**`, tous les tests préexistants, `.claude/**`, `scripts/harness/**`, workflows, `CLAUDE.md` et registres de décisions.

## 2. Couverture et frontières des calculs

| Sujet | Proposition technique et preuve visée | Limite |
|---|---|---|
| Repos | SAT sur les quatre directions de normales `X,Y,(1,1),(1,-1)`, projection exacte `Surd`; trois résultats (séparation/contact/chevauchement intérieur). | Rectangles et huit orientations seulement. |
| Translation | Intersections d'inégalités affines en `t` calculées exactement dans ℚ(√2), fenêtres fermées de contact et ouvertes aux bornes strictes de chevauchement, restreintes à `[0,1]`. | Déplacement rectiligne à orientation constante. |
| Enveloppe de translation | Normales des rectangles plus raccord orthogonal ; comparaison D-4 et avec `Collision.ConvexOverlapsBox` dans le domaine équivalent. | Aucun extrapolation aux balayages angulaires. |
| Rotation | Décomposition en huitièmes, rectangles extrêmes et quatre secteurs de coins ; recherche exacte d'intersection des surfaces balayées avec un autre rectangle convexe. Un contact établi est signalé **sans angle exact**. | Preuve D-2 à corroborer ; instant exact du contact non calculé. |
| Rotation avec contact initial O-1 | `IndeterminateInitialContact`, sans faux verdict d'absence. | O-1 non démontré. |
| Choix de plusieurs bloqueurs O-2 | Aucune implémentation. | Politique PA1-48/RI-10 non arbitrée. |

Le noyau ne dispose d'aucune donnée de camp, mémoire, visibilité, ordre, TU, énergie ou événement de gameplay. Aucune tolérance ni epsilon n'a été ajouté.

**Attention :** l'affirmation générale « toute géométrie des rotations continues appartient à ℚ(√2) » n'est **pas revendiquée**. Le noyau calcule des prédicats d'existence de contact et de chevauchement ; il ne prétend pas résoudre les angles et instants de contact exacts.

## 3. Scénarios de test ajoutés

- D-4 : séparation de la branche diagonale grâce à l'axe de raccord, malgré les projections diagonales non séparatrices.
- D-8(b) : `T_c=[0,2/5]` ; D-8(c) : `T_c={0}` ; cas de fin `t=1` et bornes ouvertes de chevauchement.
- D-8(a) / D-9 : deux contacts tangents sur un demi-tour sans chevauchement, à la limite du rayon.
- D-8(d) : contact unique à la jonction rotation/translation.
- D-3 : résultat géométrique identique dans les deux sens du demi-tour sur des constructions nommées.
- O-1 : résultat indéterminé sur rotation partant d'un contact initial.
- D-7 : énumération de 43 200 configurations avec au moins une orientation diagonale et décalage sur grille de −2 à +2 cases, à la recherche d'un contre-exemple.
- 28 800 configurations : symétrie des relations et parité des **chevauchements** avec `Collision.ConvexOverlapsBox` contre des obstacles alignés ; parité des balayages de translation et des huitièmes de rotation dans leur domaine équivalent.

La recherche exploratoire **hors .NET** de D-7 a été exécutée dans l'environnement de préparation sur 43 200 configurations (calculs flottants de repérage, **non preuve exacte**), sans candidat détecté. Le test `Surd` C# est l'exigence effective ; tout contre-exemple valide oblige à **arrêter** et à déclarer le lemme réfuté.

## 4. Contrôles effectués et impossibles

- Lecture en GET de `main` et des fichiers originaux de simulation, tests et CI via GitHub : effectuée.
- Vérification de l'absence de contre-exemple exploratoire D-7, 43 200 essais : effectuée dans Python, **non substituable aux tests C#**.
- Vérification exploratoire du contre-exemple D-4 et des positions D-8(a) : effectuée avec un calcul flottant d'appoint, **non une preuve exacte**.
- `git fetch origin main` : **non exécuté** ; environnement local sans résolution DNS vers GitHub. La base a été lue par l'API GitHub en GET.
- `dotnet build`, `dotnet test`, `dotnet format --verify-no-changes` : **non exécutés localement**, car le SDK .NET est absent.
- `bash scripts/harness/test-hooks.sh` : **non exécuté localement**, faute d'une copie intégrale du dépôt/harnas ; prévu dans le job de CI.
- CI sur le commit publié : **à vérifier après ouverture de la PR brouillon**. Aucune réussite n'est anticipée.

## 5. Conditions d'arrêt et bilan

Si D-7 ou la parité géométrique échoue dans les tests C#/CI, **ne pas annoncer CT08-1 conforme** et conserver l'échec pour diagnostic. Si le comportement demandé exige de modifier un fichier existant MEC-0003/4 ou d'introduire une approximation silencieuse, arrêter le lot.

**Fonctionnel déjà arbitré :** contact sans chevauchement, PA-1 et MEC-0003 restent inchangés.  
**Prouvé mathématiquement ici :** fermeture des calculs linéaires de projection/translation dans ℚ(√2), sous les hypothèses indiquées ; ceci ne vaut pas preuve exhaustive des rotations.  
**Confirmé par tests .NET :** en attente de CI ; aucun succès déclaré à cette étape.  
**Hypothèses conservées :** décomposition des rotations en secteurs D-2, lemme D-7.  
**Non décidé / hors lot :** O-1, O-2, CT-07, CT-10, vision, politique de blocage et restitution R2.

La publication ne change pas `MEC-0005 = MODIFICATION-PROPOSEE`, décision `reportée`, état d'implémentation générale `non commencé`. PR brouillon, aucune fusion autorisée par le mandat.
