# LOT-1W — Inscription des arbitrages du retour de réception de T1 (P1 à P6, RA-A1 à RA-D2, IC-01 à IC-11, LF-1 à LF-4)

## Résumé

Inscription documentaire préparée **localement**, sans push ni PR, en trois temps, à la demande du propriétaire :
- **21 décembre 2026, 18:29:12 UTC** : « Préparer localement l'inscription documentaire exhaustive de ces décisions, leurs conséquences sur les règles existantes, les critères d'acceptation et les mandats des futurs lots. » Commit local `d0d4d061b92597d350e18d7783c1475a439bd30e`.
- **21 décembre 2026, 20:13:03 UTC** : « Inscrire les arbitrages complémentaires dans les documents normatifs. » (IC-01 à IC-11). Commit local `9b9a7cd0ca902b80ef984674a613aa5989d6fc5f`.
- **22 décembre 2026, 12:23:27 UTC**, « Clôture documentaire » : « Inscrire ces quatre arbitrages et actualiser les règles, critères d'acceptation et projets de mandats concernés. » (LF-1 à LF-4). Commit local final : voir le bilan de fin de lot (un rapport ne peut pas citer le SHA du commit qui le contient).

Contenu :
- Cinq messages du propriétaire des 21 et 22 décembre 2026 sont archivés et indexés.
- La fiche `MEC-0008` reçoit cinq sections nouvelles (13 à 17) :
  - la réception de T1 et les points P1 à P6 ;
  - les décisions RA-A1 à RA-D2, leurs divergences avec l'étude, les décisions complémentaires IC-01 à IC-11 et les décisions de clôture LF-1 à LF-4 ;
  - neuf règles nouvelles, M8-C15 à M8-C23, et trois invariants, M8-I06 à M8-I08 ;
  - les règles modifiées, les mécanismes provisoires, les exclusions et une évolution future ;
  - les tranches T1b et T4a, l'ordonnancement décidé et les critères d'acceptation.
- 60 annotations conservent le texte historique : 36 dans `MEC-0008`, 12 dans `MEC-0010`, 6 dans `MEC-0007`, 4 dans `MEC-0006`, une dans `MEC-0009` et une dans l'en-tête du registre. Cinq d'entre elles sont complétées le 22 décembre 2026.
- Des projets de mandats non normatifs accompagnent l'inscription (`docs/reviews/LOT-1W-PROJETS-MANDATS-T1B-T4A.md`).

Rien n'est implémenté : ni moteur, ni client, ni tests, ni harnais. Les PR nº 49 et nº 50 restent en brouillon. T1b, T4a, P-1 et T2 ne sont pas lancés.

## Base, branche et publication

- **Branche locale** : `claude/lot-1w-inscription-arbitrages`. Elle n'est pas poussée.
- **Base** : tête de la PR nº 50, `da8268c1e43761ce2fbcd04d770c12ba42ae0927`, qui contient `MEC-0010` ; `origin/main` est à `6fd9e68` (vérifié le 22 décembre 2026).
- **Pourquoi cette base** : l'inscription annote `MEC-0010`, absente de `main`, alors que la PR nº 49 ne touche pas le registre.
- **Publication** : elle demande une autorisation de push et de PR, et en pratique la fusion préalable des PR nº 49 et nº 50. Il faudra aussi résoudre un conflit trivial sur `docs/mandates/README.md` avec la PR nº 49, en gardant toutes les lignes.
- **Mises à jour successives** : les sections 13 à 17 et leurs annotations, non publiées, sont mises à jour en place, comme l'avait été `MEC-0008` par le mandat LOT-1V v1.1 ; leurs versions antérieures restent dans les commits `d0d4d06` et `9b9a7cd`. Une annotation complétée le 22 décembre 2026 le dit dans sa première phrase. Le texte historique antérieur à cette inscription n'est jamais modifié.

## Fichiers

| Fichier | Nature |
|---|---|
| `docs/mandates/BASTION-MANDAT-LOT-1W-RETOUR-RECEPTION-transcription.md` | message du 21 décembre 2026, 15:09:21 UTC |
| `docs/mandates/BASTION-MANDAT-LOT-1W-PUBLICATION-RETOUR-RECEPTION-transcription.md` | message du 21 décembre 2026, 16:20:14 UTC |
| `docs/mandates/BASTION-MANDAT-LOT-1W-VALIDATION-ARBITRAGES-A-D-transcription.md` | message du 21 décembre 2026, 18:29:12 UTC |
| `docs/mandates/BASTION-MANDAT-LOT-1W-ARBITRAGES-COMPLEMENTAIRES-transcription.md` | message du 21 décembre 2026, 20:13:03 UTC |
| `docs/mandates/BASTION-MANDAT-LOT-1W-CLOTURE-DOCUMENTAIRE-transcription.md` | message du 22 décembre 2026, 12:23:27 UTC |
| `docs/mandates/README.md` | cinq lignes d'index, avec leur SHA-256 |
| `docs/gameplay/GAMEPLAY-DECISIONS.md` | `MEC-0008`, sections 13 à 17 ; annotations |
| `docs/reviews/LOT-1W-PROJETS-MANDATS-T1B-T4A.md` | projets de mandats, non normatifs |
| `docs/reviews/LOT-1W-INSCRIPTION-ARBITRAGES-A-D.md` | le présent rapport |

L'étude `docs/reviews/LOT-1W-T1-RETOUR-RECEPTION-ETUDES.md` (PR nº 49) n'est pas modifiée : les décisions prévalent sur ses recommandations.

## Ce qui est inscrit

| Décisions | Inscription dans `MEC-0008` |
|---|---|
| Réception 14/14, P1 à P6 | section 13 |
| RA-A1 à RA-A4 (précision) | M8-C15, paramètres et table des chances (section 15) ; portées par mode en T3 |
| RA-B1 à RA-B9 (riposte) | tranche T4a : M8-C18 à M8-C22, M8-I07, M8-I08 ; dérogation à CB1 |
| RA-C1 à RA-C4 et principes de la mémoire | M8-C16 (T1b), M8-C17 (T2), M8-I06 |
| RA-D1, RA-D2 | évolution future (section 16) ; M8-C23 (règle du client) |
| IC-01 à IC-11 | tableau de la section 14 ; voir ci-dessous |
| LF-1 à LF-4 | tableau de la section 14 ; voir ci-dessous |

## Arbitrages complémentaires IC-01 à IC-11 (21 décembre 2026, 20:13:03 UTC)

| Décision | Inscription |
|---|---|
| IC-01-A — ordonnancement T1b, T4a, P-1 à P-4, puis T2 avec P-5 et C2 | section 17 ; annotations de CB1, de la section 12 et de `MEC-0010` (section 8, ligne P-2) |
| IC-02-A — déclencheurs du penché en P-2, rotation simple exclue, sans double déclenchement | M8-C18, paragraphe « Penché » ; critères de P-2 (section 17 et `MEC-0010`) ; PA-16, PA-17, M10-C06, M10-C11, section 7 de `MEC-0010` annotés |
| IC-03-A — ripostes automatiques à 0 % exclues pour les deux camps | M8-C19 (condition 6) ; divergence RA-B5 |
| IC-04-B — M8-C23 dans toutes les relectures du client, avec non-régression | M8-C23 ; annotations de M8-I01, de la section 9, de M10-I01 et des tests de référence de `MEC-0006` à `MEC-0010` ; critères de T1b, dont l'adaptation des attendus existants sur les entrées pendant une relecture |
| IC-05-A — absence de riposte limitée au pas de découverte | M8-C18 (pas de découverte) : seul le pas est exempté ; complétée par LF-1-A |
| IC-06-A — ripostes automatiques pour les deux camps | M8-C19 |
| IC-07-A — réserve des Hostiles lorsque possible, aucune exception volontaire sans définition et validation préalables | M8-C22 ; complétée par LF-2-A et LF-3-A |
| IC-08-A — mémoire des ennemis observés conscients, sans divulgation d'une mort ou d'une inconscience non observée | M8-C16 (source et fin), M8-C17 ; annotations de M6-C14 et M7-C09 |
| IC-09-A — paramètres conservés hors précision, reconduction en T2 à confirmer dans son mandat | section 13 (P6), annotation de la section 7, section 16, section 17 |
| IC-10-A — réexamen des tirs à faible probabilité lors de T2 | section 13 (P2), annotation de M8-C10, section 17 |
| IC-11-A — appellations T1b et T4a conservées | notation de la section 14 ; en-têtes |

**Correspondance avec l'inscription `d0d4d06`.** Les libellés IC-01 à IC-11 n'apparaissent pas dans ce commit. Ils désignent, par leur contenu, les points soumis et les déductions de son rapport, que reprenait aussi le bilan de fin de lot du même soir (« Points à trancher » 1 à 8). Correspondance établie par le contenu (déduit) ; les options non retenues ne figurent pas dans le dépôt.

| Décision | Point du rapport de `d0d4d06` |
|---|---|
| IC-01 | point soumis 1 : « Ordonnancement : place de T1b, et place de T4a par rapport aux lots P-1 à P-4 » |
| IC-02 | point soumis 2 : « Déclencheurs du penché : leur liste définitive (orientation de PA-17) et le lot qui les intégrera » |
| IC-03 | point soumis 3 : « Portée de l'exclusion des ripostes à 0 % : les deux camps (lecture inscrite) ou les seuls Hostiles » |
| IC-04 | point soumis 4 : « Portée de M8-C23 : scénarios de combat (inscrit) ou toute relecture du client » ; l'option B est la seconde |
| IC-05 | déduction 4 : « Pas de découverte : il couvre le dernier pas d'une marche. Il ne couvre ni un changement de posture, ni un tir, ni un rechargement qui font découvrir un ennemi » |
| IC-06 | déduction 5 : « Les ripostes sont automatiques pour les deux camps » |
| IC-07 | déduction 8 : réserve des Hostiles et son exception |
| IC-08 | déductions 9 et 10 : mémoire limitée aux ennemis conscients ; état mémorisé |
| IC-09 | point soumis 6, première partie : « Lecture de P6 » |
| IC-10 | point soumis 6, seconde partie : « place du réexamen de P2 » |
| IC-11 | point soumis 7 : « Noms de travail T1b et T4a » |

## Arbitrages de clôture LF-1 à LF-4 (22 décembre 2026, 12:23:27 UTC)

| Décision | Inscription | Changement |
|---|---|---|
| LF-1-A — « le penché peut déclencher une riposte lors de la découverte d'un ennemi. L'exemption du pas de découverte ne s'applique pas au penché. » | M8-C18 (pas de découverte) ; critères de P-2 (section 17 et `MEC-0010`) ; PA-17 annotée | la lecture qui était déduite devient une décision |
| LF-2-A — « maintien de la réserve stricte de 15 TU des Hostiles, hors exceptions explicitement autorisées. » | M8-C22 ; section 15 ; section 16 ; critères et projet de T4a ; CB7 et M8-C10 annotées | lecture stricte confirmée ; valeur de 15 TU écrite |
| LF-3-A — « autoriser exceptionnellement le rechargement d'un chargeur vide, même si les TU restantes passent sous la réserve. Aucune attribution de TU supplémentaire. Cette disposition constitue une exception explicite à IC-07. » | M8-C22 (seule exception) ; exclusions de la section 16 ; critères et projet de T4a | exception définie et validée, selon la procédure d'IC-07-A |
| LF-4-B — « un clic sur un bouton d'interface pendant une relecture termine celle-ci sans exécuter le clic, avec indication explicite de la commande non exécutée. » | M8-C23 ; critères et projet de T1b | le clic sur un bouton est traité ; il n'est plus « inchangé » |

**Correspondance avec l'inscription `9b9a7cd`** (établie par le contenu, déduit) : LF-1 répond à la déduction 2 (point soumis 1) ; LF-2 au point soumis 2 (lecture stricte de M8-C22) ; LF-3 au point soumis 3 (exception de rechargement) ; LF-4 au point soumis 4 (clic sur un bouton ; l'option B est la seconde, le signalement). Le point soumis 5 (ordre de publication) reste soumis. Les déductions 1, 3 et 4 n'ont pas reçu de décision explicite ; elles restent des lectures (voir « Déductions restantes »).

Le même message renvoie les questions d'équilibrage non bloquantes aux essais des lots concernés et exclut de rouvrir un arbitrage validé sans contradiction normative ou problème technique démontré. Le présent rapport n'en rouvre aucun.

## Réserve de TU des Hostiles (M8-C22) : historique et texte final

**Texte inscrit dans `d0d4d06`** (ligne 1719 de ce commit) :

> Le contrôleur Hostile (M8-C10, et M8-C11 en T2) garde, lorsque c'est possible, les TU d'un tir instantané de son arme pour la riposte : il ne dépense pas ces TU quand une autre conduite le permet. Déduit de « lorsque possible » : la réserve ne s'impose pas à un Hostile dont les TU, au début de son activation, n'y suffisent pas ; un rechargement sans lequel aucune riposte n'est possible (chargeur vide) n'est pas contraire à la réserve. Les modalités, dont le choix entre tir visé et tir instantané sous cette contrainte et la place d'un rechargement, sont fixées par le mandat de T4a sous ce principe.

**Texte inscrit dans `9b9a7cd`** (IC-07-A) : la clause principale devient « il ne commence aucune action dont le coût le laisserait au-dessous de ce coût » ; l'exception de rechargement est retirée, toute dérogation étant soumise au propriétaire avant implémentation.

**Texte final** (LF-2-A, LF-3-A), en substance :
- **Réserve stricte** : le contrôleur Hostile garde 15 TU, coût d'un tir instantané du fusil (section 7), et ne commence aucune action dont le coût laisserait l'Hostile avec moins de 15 TU. La riposte elle-même dépense cette réserve.
- **Seule exception autorisée** : un Hostile dont le chargeur engagé est vide peut le recharger même si ses TU passent sous 15. Il doit disposer des 12 TU du rechargement, sans aucune TU supplémentaire. Le rechargement d'un chargeur entamé reste soumis à la réserve.
- **Après ce rechargement** (application de la réserve stricte, déduit) : un Hostile passé sous 15 TU par ce rechargement ne commence ensuite aucune action qui dépense des TU dans cette phase.
- **Entrée en phase sous 15 TU** : la conduite n'est pas fixée. La lecture de `d0d4d06` et de `9b9a7cd`, tirée de « lorsque possible » (RA-B6, puis IC-07-A), dispensait l'Hostile de la réserve ; la réserve stricte de LF-2-A lui interdirait toute action qui dépense des TU, sauf le rechargement d'un chargeur vide (LF-3-A). LF-2-A répondait au cas des Hostiles de 15 à 29 TU et ne tranche pas celui-ci : la lecture antérieure n'est donc plus présentée comme acquise. Le cas ne se présente pas en jeu avec les ressources du scénario de combat de T1 (récupération à l'entrée de phase égale au plafond de 60 TU, M6-C03 ; vérifié dans `src/Bastion.Client.Godot/CombatScenario.cs` de la PR nº 49 et dans `PhaseEngine`). Le moteur l'admet toutefois (la validation n'exige qu'un plafond positif, et une récupération inférieure au plafond produirait aussi le cas), et des tests peuvent le construire. Le mandat de T4a soumet donc cette conduite au propriétaire ; à défaut de décision, ses tests s'en tiennent à ce que les deux lectures partagent : aucun tir sous 15 TU ; rechargement d'un chargeur vide permis à partir de 12 TU, jamais en dessous.
- **Aucune autre exception** sans définition explicite et validation préalable (IC-07-A).

**Effets, avec les paramètres de la section 7** (tir instantané 15 TU, tir visé 24 TU, rechargement 12 TU) :
- pendant sa phase, un Hostile ne tire en tir instantané qu'à partir de 30 TU et en tir visé qu'à partir de 39 TU ; avec 15 à 29 TU, il garde sa réserve ;
- exemple de l'exception : un Hostile à 20 TU dont le chargeur est vide recharge et passe à 8 TU ; il n'agit plus dans cette phase et ne pourra pas riposter avant la récupération de sa phase suivante ; un Hostile à 10 TU dont le chargeur est vide ne peut pas recharger (cas d'un Hostile entré dans sa phase sous 15 TU, absent du jeu dans le scénario de combat ; vrai dans les deux lectures, faute de TU supplémentaire).

Ces effets sur le volume de feu des Hostiles relèvent de l'équilibrage : ils sont à observer aux essais de T4a.

## Relecture du client (M8-C23) : effet de chaque entrée

Dans toutes les relectures du client, de combat ou non (IC-04-B) :

| Entrée pendant la relecture | Effet | Source |
|---|---|---|
| Touche associée à une commande dans l'état courant | fin de la relecture, puis commande exécutée une seule fois, avec ses contrôles et refus ordinaires ; répétition automatique sans effet | RA-D2 ; « une seule fois » (déduit pour la répétition) |
| Autre touche | fin de la relecture seulement, comme aujourd'hui | déduit |
| Clic sur le plateau | fin de la relecture, clic non exécuté, signalé dans le bandeau | RA-D2 ; bandeau : déduit |
| Clic sur un bouton de l'interface | fin de la relecture, commande du bouton non exécutée, indiquée explicitement et nommée dans le bandeau | LF-4-B ; bandeau : déduit, comme pour le plateau |
| Clic ailleurs dans l'interface, hors du plateau et de tout bouton | fin de la relecture, sans autre effet ni message, comme aujourd'hui | déduit |
| Touche Alt (Option), molette, gestes, survol | inchangés : Alt ne termine pas la relecture ; les autres restent actifs | déduit |

Le libellé de la commande nommée, le cas d'un bouton désactivé et celui d'un clic droit ou du milieu sur un bouton sont des points techniques laissés au mandat de T1b.

## Cohérence des 19 arbitrages RA, des 11 arbitrages IC et des 4 arbitrages LF

**Méthode.** Chaque arbitrage a été relu dans sa transcription, puis comparé à son inscription et aux arbitrages postérieurs sur le même objet. Les décisions antérieures du 14 décembre (CB1 à CB8, M8-Q1 à M8-Q3), du 15 décembre (`MEC-0010`, PA-1 à PA-19) et de la réception du 21 décembre (P1 à P6) ont été comparées aux mêmes inscriptions.

| Arbitrage | Objet | Inscription | Complété par | Constat |
|---|---|---|---|---|
| RA-A1 A | profil de précision par arme et mode | M8-C15 | — | cohérent |
| RA-A2 A | valeurs expérimentales du profil | section 15 | IC-09-A (paramètres conservés) | cohérent |
| RA-A3 B | borne à 100 avant l'exposition | M8-C15 | — | divergence avec l'étude traitée (section 14) |
| RA-A4 B | portées efficaces par mode en T3 | section 16 ; T3 | — | cohérent |
| RA-B1 A | T4a avant T2, dérogation à CB1 | tranche T4a ; CB1 annotée | IC-01-A (ordre complet) | cohérent |
| RA-B2 B | penché plus tard, selon PA-17 | M8-C18 « Penché » | IC-02-A (P-2), LF-1-A (découverte) | cohérent : « plus tard » devient P-2, après T4a |
| RA-B3 A | vue directe et ligne de tir dégagée | M8-C19 | IC-08-A (la mémoire ne suffit pas) | cohérent |
| RA-B4 B | initiative par la part de TU | M8-C20 | — | cohérent |
| RA-B5 B | tir instantané à coûts ordinaires, ripostes à 0 % exclues | M8-C19 | IC-03-A (deux camps), IC-06-A | cohérent ; divergence avec l'étude traitée |
| RA-B6 A | réserve des Hostiles, lorsque possible | M8-C22 | IC-07-A, LF-2-A, LF-3-A | cohérent : LF-3-A est l'exception explicite qu'IC-07-A exige |
| RA-B7 A + complément | pas de riposte sur le pas de découverte, sauf surveillance active | M8-C18 | IC-05-A, LF-1-A | cohérent : l'exemption ne vaut que pour le pas |
| RA-B8 A | réciprocité entre les camps | M8-C18, M8-C19 | IC-06-A | cohérent |
| RA-B9 A | révélation du réacteur | M8-C21 | — | cohérent |
| RA-C1 A | mémoire de phase symétrique | M8-C16 | IC-08-A | cohérent |
| RA-C2 A | ennemi mémorisé ciblable, ligne de tir et non-fuite | M8-C16 | IC-08-A | cohérent |
| RA-C3 A | présentation distincte | M8-C16 ; M10-C12 annotée | — | cohérent |
| RA-C4 A | dernière position connue non ciblable (T2) | M8-C17 | IC-01-A (T2), IC-08-A | cohérent |
| RA-D1 A | réglage des vitesses d'animation, évolution future | section 16 | — | cohérent |
| RA-D2 D | touche exécutée une fois ; clic sur le plateau signalé | M8-C23 | IC-04-B (toutes les relectures), LF-4-B (boutons) | cohérent |
| IC-01-A à IC-11-A | voir le tableau ci-dessus | sections 13 à 17 | IC-05-A par LF-1-A ; IC-07-A par LF-2-A et LF-3-A | cohérent |
| LF-1-A à LF-4-B | voir le tableau ci-dessus | M8-C18, M8-C22, M8-C23 ; critères | — | cohérent |

**Points de tension examinés, sans contradiction normative :**
1. **LF-3-A et IC-07-A** : IC-07-A exige qu'une exception soit définie explicitement et validée ; LF-3-A le fait (« exception explicite à IC-07 »). C'est la seule exception ; les exclusions de la section 16 le disent.
2. **LF-2-A et RA-B6** : RA-B6 parle des TU « pour un tir instantané », LF-2-A de 15 TU. Les deux valeurs coïncident avec les paramètres de la section 7. Si un lot futur changeait le coût du tir instantané, le lien entre les deux serait une question d'équilibrage de ce lot.
3. **LF-2-A et « lorsque possible » (IC-07-A)** : pour un Hostile qui entre dans sa phase avec moins de 15 TU, les deux formules mènent à des conduites différentes (dispense, ou aucune action sauf le rechargement d'un chargeur vide). Ce n'est pas une contradiction en pratique : le cas ne se présente pas avec les ressources du scénario de combat. La conduite n'est pas fixée ; le mandat de T4a la soumettra, des tests pouvant construire le cas (voir ci-dessus).
4. **LF-1-A, RA-B7 et IC-05-A** : le complément de RA-B7 (surveillance active) ne concerne que le pas ; LF-1-A n'exempte pas le penché, ce qui ne demande aucune exception.
5. **LF-1-A et IC-02-A** : la découverte par une action de penché est un contrôle de cette action, pas un second contrôle ; la règle « un contrôle par événement » reste respectée. Un cas reste à confirmer par le mandat de P-2 : un pas qui redresse implicitement une unité penchée et lui fait découvrir un ennemi. Le registre l'exempte par déduction (déduction 1 : c'est un pas de découverte) ; on peut aussi y voir un redressement, que LF-1-A n'exempte pas. Ce cas ne peut se présenter qu'à partir de P-2.
6. **LF-4-B, RA-D2 et IC-04-B** : RA-D2 traite les touches et les clics sur le plateau, LF-4-B les clics sur un bouton ; les deux valent dans toutes les relectures. Les autres entrées gardent le comportement actuel (déduit).
7. **IC-03-A et P2** : IC-03-A exclut les ripostes automatiques à 0 % ; P2 permet en T1 les tirs à 0 % de l'Hostile pendant sa phase, à réexaminer lors de T2 (IC-10-A). Les objets diffèrent.
8. **IC-08-A, M8-Q2 et les corps** : la mort observée met fin à la mémoire, comme à la révélation (M8-Q2) ; le corps reste soumis aux règles existantes (1P-Q7).
9. **IC-09-A et la section 7** : les paramètres « pour T1 » sont conservés pour les essais de T1b et T4a ; leur reconduction en T2 reste à confirmer par le mandat de T2 (section 7 annotée, section 16).
10. **M8-C23 et les invariants M8-I01 et M10-I01** : l'exception du client est annotée dans les deux invariants et dans les tests de référence de `MEC-0006` à `MEC-0010`.

**Décisions antérieures préservées** : CB1 n'est modifiée que par la dérogation de RA-B1 ; M8-Q1 à M8-Q3 ne sont pas modifiées, la révélation du réacteur (RA-B9, M8-C21) s'y ajoutant comme source distincte ; PA-1 à PA-19 ne sont pas modifiées, sauf PA-17, tranchée par RA-B2, IC-02-A et LF-1-A, PA-16 n'étant qu'annotée pour l'ordre décidé ; P1 à P6 sont inscrits tels que décidés. Le texte historique est intact (voir « Vérifications »).

## Corrections issues de la contre-relecture de `9b9a7cd`

La contre-relecture du 21 décembre a conclu « non conforme en l'état ». Ses constats ont été corrigés avant `9b9a7cd`, sans contre-vérification à ce moment-là :
1. **Majeur** : le critère de non-régression de T1b interdisait d'adapter les attendus existants que M8-C23 change (touche T pendant une relecture dans le contrôle fumée). Les attendus de M8-C23 sont désormais adaptables, avec justification ; condition d'arrêt du projet de T1b alignée.
2. **Mineur** : touche Alt et clics d'interface dans M8-C23. Traités ; le clic sur un bouton est désormais décidé par LF-4-B.
3. **Mineur** : ligne de la section 16 contraire à IC-09-A. Réécrite.
4. **Mineur** : « sa mort » au lieu de « sa mort observée » dans les annotations de M6-C14 et M7-C09. Corrigé.
5. **Mineur** : deux déductions non marquées. Marquées ; celle du penché est désormais décidée par LF-1-A.
6. **Mineur** : correspondance des libellés IC non archivée. Table ajoutée au présent rapport.
7. **Remarque** : formulation ambiguë sur le pas de découverte. Reformulée.
8. **Remarque** : durcissement de la clause principale de M8-C22 non signalé. Signalé, puis tranché par LF-2-A.
9. **Remarque** : clarification du « sabotage ». Emplacement de la mention et nature du test précisés.
10. **Remarque** : tests de référence de `MEC-0006`, `MEC-0007`, `MEC-0009` et `MEC-0010` non annotés ; renvoi à un commit local dans le registre. Annotés ; renvoi remplacé par le présent rapport.

Ces corrections sont incluses dans la contre-vérification ciblée du commit final demandée le 22 décembre.

## Mention « sabotage du contrôle CI détecté » : clarification

**Où figurait la mention.**
- Rapport de `d0d4d06`, section « Vérifications » : « contrôle de traçabilité, avec un sabotage détecté ».
- Bilan de fin de lot transmis le même soir : « sabotage du contrôle CI détecté ».

**Ce qu'elle désigne.** Il s'agit bien d'un **test volontaire du harnais**, plus exactement d'un test de mutation de l'**entrée** du contrôle `scripts/harness/check-simulation-trace.sh` : c'est une copie du registre qui a été modifiée, pas le script. Le mot « sabotage » était impropre.

- **Qui et où** : le relecteur indépendant, sur une copie jetable du registre, hors du dépôt (`/tmp/rev-scripts/`).
- **Ce qu'il a fait** : il a ajouté « RA-A4 reportée » en fin de cellule « Décision du propriétaire » de `MEC-0008`, puis lancé le script sur cette copie.
- **Résultat** : échec (code 1), puis réussite après restauration (code 0).
- **Ce que cela prouve** : le contrôle détecte bien une décision qui n'est pas « acceptée ».
- **Ce que le test n'a pas fait** : il n'a ni modifié, ni neutralisé, ni contourné le harnais ; il n'a touché ni la CI ni GitHub.

**Refait deux fois le 21 décembre**, chaque fois sur une copie jetable, supprimée ensuite :
- par le coordinateur, sur un worktree au commit `d0d4d06` : avant mutation, code 0 ; après mutation, code 1, avec « Traçabilité simulation : MEC-0008 : la décision du propriétaire n'est pas « acceptée ». » ; après restauration, code 0 ;
- par le contre-relecteur, sur un dépôt jetable portant l'état de `9b9a7cd` : codes 0, puis 1, puis 0.

`scripts/`, `.github/`, `.claude/` et `CLAUDE.md` sont identiques à la base, de même que `src/` et `tests/`.

## Divergences avec l'étude

Elles sont traitées dans la section 14, sous « Divergences avec les recommandations initiales de l'étude ».
- **RA-A3 (b)** : la précision est bornée à 100 avant le facteur d'exposition.
  - Une chance de 100 % exige donc une exposition de 18/18.
  - Les profils du scénario (Dextérité 2 et 3) gardent les chances de l'étude.
  - Exemple : Dextérité 6, tir visé à 3 cases et 15/18 donne 83 % au lieu de 100 %.
- **RA-B5 (b)** : les ripostes à 0 % sont exclues pour les deux camps (IC-03-A), et non pour la seule IA comme le prévoyait l'option (b) de l'étude.
- **Complément de RA-B7** : l'exception est réservée à une future surveillance active explicite ; une réserve de TU n'est pas une surveillance. L'absence de riposte ne vaut que pour le pas de découverte (IC-05-A), jamais pour le penché (LF-1-A).
- **Écarts mineurs** :
  - RA-B2 : le lot d'intégration n'était pas fixé, puis IC-02-A le fixe en P-2 ;
  - RA-B9 : le renouvellement de la révélation est déduit ;
  - P6 : IC-09-A retient la lecture de l'étude.

## Conséquences sur les règles existantes (annotations)

- **`MEC-0008`** (36) :
  - en-tête ;
  - cellules Changement demandé, Décision du propriétaire, Périmètre autorisé, Éléments exclus, Tests de référence et Tests de modification ;
  - section 1 ;
  - CB1, CB2, CB3, CB6 et CB7 ;
  - M8-C01, M8-C02, M8-C03, M8-C05, M8-C06, M8-C09, M8-C10, M8-C11 et M8-C12 ;
  - section 4, M8-I01, M8-I05, section 6 (introduction et première ligne) ;
  - section 7 (deux annotations), section 8 (dernière ligne), section 9 (quatre puces), section 11 et section 12.
- **`MEC-0010`** (12) :
  - tests de référence ; PA-16 et PA-17 ;
  - M10-C06, M10-C09, M10-C11, M10-C12 et M10-I01 ;
  - section 7 ; section 8 (ligne P-2 et ordonnancement) ; critère « Événements » de P-2.
- **`MEC-0007`** (6) : tests de référence, B3, M7-C08, M7-C09, section 5 (Maintenus) et section 7.
- **`MEC-0006`** (4) : tests de référence, M6-C14, section 9 et section 10 (Disparition sans trace).
- **`MEC-0009`** (1) : tests de référence.
- **En-tête du registre** (1).

**Complétées le 22 décembre 2026** (5), avec la mention « complétée le 22 décembre 2026 par sa clôture documentaire » : cellule « Décision du propriétaire » de `MEC-0008` (provenance du message de clôture), CB7 et M8-C10 (réserve stricte et rechargement), PA-17 et critère « Événements » de P-2 (LF-1-A).

La cellule « Décision du propriétaire » de `MEC-0008` ne contient aucun des deux mots que refuse le contrôle de traçabilité ; la fiche reste reconnue « acceptée ». `État d'implémentation` n'est pas modifié : il le sera après la fusion de T1 (section 12).

## Déductions restantes

Elles sont marquées « (déduit) » dans le registre. Ce sont des lectures, non des décisions. IC-03 à IC-09, IC-11 et LF-1 à LF-4 ont tranché les autres ; l'ancienne déduction du penché qui fait découvrir un ennemi est désormais LF-1-A.
1. Un contrôle par événement, appliqué aux cas suivants (IC-02-A) :
   - le redressement implicite d'un pas ou d'un changement de posture fait partie de cette action ; un pas qui redresse ainsi une unité penchée et lui fait découvrir un ennemi reste donc un pas de découverte, sans riposte (à confirmer par le mandat de P-2) ;
   - la rotation de tir composée fait partie du tir.
2. Réserve : après le rechargement autorisé par LF-3-A, un Hostile passé sous 15 TU ne commence aucune autre action qui dépense des TU (M8-C22). La conduite d'un Hostile qui entre dans sa phase sous 15 TU n'est pas fixée ; ce cas ne se présente pas en jeu avec les ressources du scénario de combat, et le mandat de T4a la soumettra.
3. Relecture : l'indication d'un clic non exécuté, sur le plateau (RA-D2) ou sur un bouton (LF-4-B), s'affiche dans le bandeau (M8-C23).
4. Mémoire : les Neutres n'en relèvent pas. Une mort non observée ne peut pas se produire dans T1b, T4a et T2 ; une règle future qui la rendrait possible devra fixer la réponse à un tir visant l'unité concernée (M8-C16).
5. Un réacteur ne pivote pas et ne change pas de posture (M8-C19) ; un réacteur penché tire depuis son œil penché.
6. Une nouvelle vérification précède chaque riposte ; les ripostes restantes n'ont pas lieu si l'acteur meurt (M8-C20).
7. L'état mémorisé est l'état réel tant qu'aucune règle ne permet à un ennemi de changer d'état pendant la phase de l'observateur.
8. La mémoire de phase n'est pas une « mémoire d'unité » au sens de B-2 et de M6-C15.
9. Forme du profil de distance : valeur avant le premier point, profil sans point nul (à confirmer par le mandat de T1b).
10. Relecture (M8-C23) : une touche sans commande termine seulement la relecture ; la touche Alt, la molette, les gestes et le survol restent sans effet sur elle ; un clic hors du plateau et de tout bouton la termine sans autre effet ni message, comme aujourd'hui.

## Points d'attention du propriétaire (16:20:14 UTC)

| Point | Traitement |
|---|---|
| Valeurs de précision et conditions de 100 % | M8-C15 ; tables et conditions de la section 15 |
| Caractéristique Réactions et calcul de l'initiative | M8-C20 (part de TU, provisoire) ; CB2 et M8-C01 annotées ; suite de T4 |
| Compatibilité de T4a avec la prise d'angle | M8-C18 (« Penché », IC-02-A, LF-1-A) ; `MEC-0010` annotée |
| Mémoire, visibilité et ciblage | M8-C16, M8-C17 |
| Absence de suivi omniscient | M8-C16, M8-C17, M8-I06 ; tests jumeaux (section 17) |
| Commandes pendant les animations | M8-C23 (toutes les relectures, IC-04-B ; boutons, LF-4-B) ; évolution future RA-D1 |

## Questions d'équilibrage renvoyées aux essais

Conformément au message du 22 décembre, elles ne sont pas soumises maintenant :
- volume de feu des Hostiles sous la réserve stricte de 15 TU et effet de l'exception de rechargement : essais de T4a ;
- lien entre la réserve de 15 TU et le coût du tir instantané, si un lot futur changeait ce coût : essais de ce lot ;
- intérêt tactique des tirs à faible probabilité : essais de T2 (IC-10-A).

## Points soumis au propriétaire

1. **Ordre de publication** : fusion de la PR nº 49, puis de la PR nº 50, puis push et PR de la présente branche, chacun sur autorisation distincte.
2. **Non bloquant pour la présente inscription** : conduite d'un Hostile qui entre dans sa phase avec moins de 15 TU (M8-C22) : dispense de la réserve, ou aucune action qui dépense des TU sauf le rechargement d'un chargeur vide (LF-3-A). Le cas ne se présente pas en jeu dans le scénario de combat, mais des tests peuvent le construire ; le mandat de T4a le soumettra, et ses tests s'en tiendront d'ici là à ce que les deux lectures partagent.

Les déductions ci-dessus restent des lectures, à confirmer par les mandats des lots concernés ; aucune ne demande de décision avant ces mandats.

## Vérifications

- **Contrôle de traçabilité** : `bash scripts/harness/check-simulation-trace.sh origin/claude/lot-1w-t1-combat <description>`, avec une description d'essai par fiche. La base choisie fait voir des fichiers de simulation modifiés, ce qui force la lecture de la fiche. Résultat pour `MEC-0006` à `MEC-0010` : « Déclaration MEC-00NN reconnue (fiche présente, décision « acceptée ») », code de sortie 0.
- **Test de mutation de ce contrôle** : voir la clarification ci-dessus.
- **Harnais** : `bash scripts/harness/test-hooks.sh` : « 75 tests, 0 échec(s) ».
- **Transcriptions** : SHA-256 des cinq transcriptions recalculés, identiques à l'index. L'horodatage du nouvel essai cité par l'index (15:31:30 UTC) a été vérifié sur le message du propriétaire.
- **Préservation** : par rapport à la base `da8268c`, le registre ne reçoit que des insertions (comparaison par blocs de lignes, puis caractère par caractère dans chaque bloc modifié : 0 écart). Par rapport à `9b9a7cd`, seuls changent les sections 13 à 17 et des annotations de la présente inscription.
- **Absence de modification fonctionnelle** : le diff est limité à `docs/`. `src/`, `tests/`, `scripts/`, `.github/`, `.claude/` et `CLAUDE.md` sont inchangés.
- **Relectures indépendantes** (agents distincts du rédacteur, en lecture seule) :
  - première relecture, avant `d0d4d06` : « conforme avec réserves » ; deux constats majeurs et douze mineurs, tous corrigés ;
  - contre-relecture de l'état de `9b9a7cd` : « non conforme en l'état », un constat majeur, cinq mineurs et quatre remarques, tous corrigés (voir ci-dessus) ;
  - contre-vérification ciblée du commit `95ee94a` (LF, corrections précédentes, cohérence, traçabilité) : « conforme avec réserves », aucun constat majeur ; un mineur, « dans le bandeau » attribué à LF-4-B sans marque de déduction ; trois remarques : cas d'un Hostile sous 15 TU et formulation du critère de T4a, « gestes » absents d'un critère de T1b, pas qui redresse implicitement une unité penchée et découvre un ennemi. Tous traités ;
  - contre-vérification de ces corrections (`fb4f93a`) : « conforme avec réserves », aucun constat majeur ; un mineur : la phrase « application littérale » renversait sans le dire la lecture antérieure pour un Hostile qui entre dans sa phase sous 15 TU ; deux remarques : le cas du pas qui redresse implicitement était dit non tranché alors que le registre l'exempte par déduction, et « lecture inscrite » au lieu de « déduit ». Tous traités : le cas de l'entrée en phase est déclaré non fixé, la déduction du pas est écrite au registre, le vocabulaire est aligné ;
  - contre-vérification de la seconde série (`2103cb3`) : « conforme avec réserves », aucun constat majeur ; un mineur : le renvoi au « mandat qui le rendrait possible » ignorait que le moteur admet déjà le cas et que des tests de T4a peuvent le construire ; deux remarques : « la lecture inscrite jusqu'ici » imprécis, « dans cette phase » perdu. Tous traités : le mandat de T4a est désigné, avec un repli de test sur ce que les deux lectures partagent ;
  - contre-vérification des précisions (`755019d`) : « conforme avec réserves », aucun constat majeur ; deux mineurs : la lecture stricte présentée au choix omettait l'exception de LF-3-A, et le renvoi à IC-07-A était inexact pour `d0d4d06`, antérieur à IC-07-A. Corrigés (exception rappelée ; « RA-B6, puis IC-07-A ») ;
  - contre-vérification de ces deux corrections (`4f87a74`) : « conforme, avec une réserve mineure » : la liste de ce que les deux lectures partagent n'incluait pas le rechargement d'un chargeur vide à partir de 12 TU, et l'application de LF-3-A à un Hostile déjà sous 15 TU n'était pas marquée déduite. Corrigé ;
  - vérification de cette dernière correction : voir le bilan de fin de lot.
- **Non exécuté** : compilation, tests, formatage et contrôle fumée, sans objet faute de code modifié ; CI, faute de push.

## Limites

- Les transcriptions recopient les messages tels qu'affichés dans la conversation. Leur identité avec un fichier original n'est pas vérifiée.
- Les correspondances entre les libellés IC ou LF et les points des rapports précédents sont établies par le contenu.
- Les projets de mandats ne sont pas des mandats.
