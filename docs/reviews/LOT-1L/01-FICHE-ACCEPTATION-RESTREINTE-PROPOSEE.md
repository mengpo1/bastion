# BASTION — MEC-0005 — Projet d'addendum de validation fonctionnelle du premier incrément

> **Note de publication LOT-1L (29 novembre 2026) :** copie du dossier préparatoire, proposée dans une **PR documentaire brouillon** par autorisation distincte du propriétaire. Les mentions « hors dépôt » et « publication non autorisée » décrivent l’état **au moment de la rédaction source**, non l’autorisation documentaire ultérieure. Les contrats, interfaces et modèles techniques ci-dessous **restent des propositions à vérifier**, non des décisions d’architecture ni un mandat d’implémentation. MEC-0005 demeure globalement `MODIFICATION-PROPOSEE`, décision `reportée`, état `non commencé`.


**Source préparatoire publiée pour traçabilité.** La sous-décision fonctionnelle restreinte est **proposée comme addendum** dans `docs/gameplay/GAMEPLAY-DECISIONS.md` sur la branche de la PR LOT-1L. La fiche globale MEC-0005 conserve tous ses statuts et cette publication n’autorise aucune implémentation.

## 1. Décision et preuve

| Champ | Situation |
|---|---|
| Mécanique | MEC-0005 — Plusieurs unités et alternance des camps |
| Classe et décision **globales** dans le registre `main` | `MODIFICATION-PROPOSEE` ; **`reportée`** |
| Décision du propriétaire, **restreinte** | **Validation fonctionnelle du seul premier incrément**, le **29 novembre 2026**, dans la conversation du propriétaire avec l’orchestrateur du 29 novembre 2026 (échange privé, non publié) |
| Contenu de la validation | « Je valide fonctionnellement le seul périmètre restreint du premier incrément décrit dans le cadrage LOT-1L, sans accepter les fonctionnalités exclues. Prépare automatiquement la fiche d'acceptation restreinte et les contrats techniques à vérifier, hors dépôt. Aucune modification GitHub ni implémentation n'est autorisée par cette décision. » |
| Définition documentaire publiée | **§2 et §3 de cette fiche**, à lire avec les décisions QO/A/B du LOT-1K dans le registre. Le cadrage préparatoire hors dépôt (SHA-256 `fb190ffc317a4ececcadd6cd7065a174fd497e10cdfb4b26de2aab9dc3d611f7`) est une pièce de provenance et non la référence normative publiée. |
| Portée autorisée **par la décision fonctionnelle initiale** | Préparation et vérifications documentaires **hors dépôt** ; autorisation de publication documentaire donnée séparément et ultérieurement |
| Développement et tests exécutables | **Non autorisés ; non commencés au titre de MEC-0005** |
| Publication GitHub et inscription au registre | **Non autorisées par la décision fonctionnelle initiale** ; une autorisation distincte a ensuite permis la création de la PR documentaire #31, sans fusion |
| Acceptation globale MEC-0005 | **Non accordée**, même si un premier incrément fonctionnel est validé |
| Revue de ce projet d'addendum | Relecture indépendante de la PR #31 **effectuée en lecture seule** le 29 novembre 2026 ; rapport de 705 lignes, SHA-256 `ee22b6eea9d973bf92f11d74823b60e6b7a95a4daf96207633cf370d67ca6e42`. Aucun mandat exécutable accordé. |

**Règle d'interprétation :** la validation fonctionnelle restreinte ne convertit **ni en tout ni en partie** MEC-0005 en `MODIFICATION-VALIDEE` et ne vaut pas décision de statut « acceptée » au sens du registre et de `CLAUDE.md` §3. L'inscription éventuelle de cette sous-décision ne devra pas laisser croire que l'intégralité du système ou qu'un mandat de réalisation est accepté.

## 2. Périmètre de la validation fonctionnelle restreinte du premier incrément

1. **Bataille et unités.** Trois camps `Joueur → Hostile → Neutre` ; une phase par camp et un tour par cycle complet. Un état de bataille distinct de `TurnState`, avec identifiants d'unités uniques, camp, état tactique (consciente apte, consciente inapte, inconsciente, morte), ressources propres à chaque unité, position/orientation et emprise par type et posture. Relations entre camps configurées et fixes dans cet incrément (QO-01/02/08/10/11/14/15).
2. **Initialisation atomique.** Un état initial invalide est refusé intégralement, sans réparation silencieuse ni bataille partielle. Les occupants conscients ne peuvent présenter un chevauchement intérieur interdit, même si l'état importé invoque G2. Les corps morts et inconscients conservent la portée d'ARB-B. Une bataille dont aucun camp n'a d'unité apte peut être créée (A-10.6, B-5).
3. **Phases et ressources.** Départ tour 1 phase Joueur ; première entrée et entrées suivantes de chaque camp : récupération plafonnée de ses unités conscientes, y compris inaptes, puis évaluation de l'aptitude et contrôle ou passage automatique. Les inconscientes et mortes ne récupèrent pas. L'aptitude ne dépend pas des soldes TU/énergie ; 0 TU ou énergie n'autorise pas une fin automatique de la phase Joueur si une unité demeure apte. Les contrôleurs Hostile/Neutre sont provisoirement sans action tactique (QO-03 à QO-06, QO-09/10/12/13 ; A-2, A-9, A-10.1/10.2).
4. **Sélection.** Pendant la phase Joueur, sélection et changement d'unité parmi ses unités aptes, sans coût ni renouvellement déclenché par la sélection. Aucune unité d'un autre camp ni aucune unité inapte, inconsciente ou morte ne reçoit d'ordre tactique du Joueur (QO-03/05/08).
5. **Suspensions sans issue de bataille.** Si les trois camps n'ont aucune unité apte, les phases restantes sont traitées et la bataille est suspendue avec le motif `aucun camp apte`. Si le Joueur n'a aucune unité apte, qu'un autre camp en a au moins une et que les contrôleurs Hostile et Neutre restent provisoirement sans action, une suspension **distincte** intervient à la clôture du cycle. Dans les deux cas, le compteur conserve le numéro du cycle achevé, sans nouvelle phase Joueur. Aucune victoire/défaite/nul ni reprise automatique ne sont décidés (A-10.3 ; B-3/B-6).
6. **Marche multi-unités.** Une seule carte plate, un seul niveau, sol stable et terrains normal/difficile/très difficile ; murs fixes pleins, cases infranchissables et limites ; **terrain et obstacles fixes entièrement connus** mais occupants possiblement cachés. Marche active uniquement debout, avec refus sans débit ni changement d'état d'un ordre de marche à une unité apte non debout (A-4, B-7/B-8).
7. **Géométrie et obstacles vivants.** Volumes rectangulaires orientés réels, leur balayage sur rotations préparatoires et translations orthogonales/diagonales en L ; contact permis, chevauchement intérieur avec un conscient interdit. Les conscients inaptes bloquent ; corps morts/inconscients sont traversables pendant la marche ordinaire (MEC-0003 A1–A3/A5–A9 ; QO-07/11/17 ; A-3/A-5/A-10.5 ; ARB-B). B-4 reprend expressément MEC-0003 A4(d/e/g), **pas** toutes les autres restrictions de son A4.
8. **Planification et vérité physique.** Prévisions fondées sur la seule connaissance autorisée du camp ; avant chaque pas, validation contre le monde physique réel. Un passage diagonal est choisi par connaissance et priorité MEC-0003 A3 ; si ce passage est réellement bloqué avant engagement, refus sans coût pour le pas non commencé, conservation des pas précédents, pas de repli vers l'autre passage ni de nouveau calcul automatique. Une révélation seule ne provoque pas d'arrêt. Pour le Joueur, S9 (obstacle inconnu) et S11 (unité cachée) s'appliquent sans condition supplémentaire lors de toute rencontre pendant le déplacement d'une unité du Joueur, sans diffusion automatique à la mémoire des autres unités (QO-13/16/17 ; A-6/A-10.4 ; B-2 ; Q4.20/21).
9. **Déterminisme et compatibilité.** À état/entrées/graine identiques, contrôleurs reproductibles. MEC-0003, MEC-0004, leurs tests et le scénario Godot 4 ne sont pas modifiés. Dans des conditions mono-unité comparables, MEC-0005 doit retrouver le résultat et les coûts de MEC-0003 ; la récupération change d'instant dans MEC-0005 **sans** changer le contrat MEC-0004 (QO-13/15 ; A-3/A-9).

## 3. Exclusions de cette validation

Les exclusions du §6 de la fiche MEC-0005 du registre demeurent applicables. Elles incluent les **événements physiques pendant un pas déjà engagé** (`T1K-67`, `X`), qui ne reçoivent aucun arbitrage de coût ou de réaction dans le premier incrément.

- Combat, ciblage, tirs, IA hostile/neutre active, réactions/Overwatch, esquives, blessures, dégâts, sauts, chutes, collisions d'impact, repoussements.
- Réveil, repositionnement G2 actif, transitions d'aptitude/incapacité et de posture ; marche couchée/agenouillée, portes, ascenseurs, échelles, rampes, connexions d'étages, ressauts, altitude.
- Surcharge, encombrement, diplomatie dynamique, issue de mission, victoire/défaite, mécanisme de reprise d'une bataille suspendue, persistance/mémoire/communication et visibilité complètes.
- Toute extension du périmètre de MEC-0001/MEC-0002 et toute revendication de fidélité testée à OXCE.

Ces exclusions valent **pour le premier incrément seulement** : elles ne suppriment pas les règles préexistantes ni ne constituent leur rejet définitif.

## 4. Réserves techniques : ne pas confondre validation et implémentabilité

La décision fonctionnelle est prise, mais les détails décrits dans `02-CONTRATS-TECHNIQUES-A-VERIFIER.md` sont des **propositions de contrats**, non une validation de l'architecture. Sont notamment à démontrer : précision géométrique sans marge physique, schéma/erreurs de validation atomique, contrat d'informations initiales autorisées, refus de commandes illégales, paramètres individuels/profils, déterminisme technique, traçabilité des pas et tests de non-régression.

Les **100 critères de tests du LOT-1K** restent prévisionnels : `69 V`, `21 C`, `2 O`, `7 X`, `1 P`. `V` signifie **principe issu d’une décision déclarée ou inscrite**, notamment la ratification documentaire B-1, et jamais test réussi ni preuve primaire rétroactive. Il n'existe aucune autorisation de produire ou lancer les tests exécutables MEC-0005 au titre de cette décision.

## 5. Formulation préparatoire reprise par l’addendum proposé dans la PR

La rédaction préparatoire proposait la formulation suivante. Le propriétaire a **depuis autorisé séparément une publication documentaire**, sans validation technique ni mandat de développement :

> Sous-décision du 29 novembre 2026 : **premier incrément MEC-0005 validé fonctionnellement**, dans les limites de la section « Périmètre » du dossier LOT-1L. **MEC-0005 reste globalement `MODIFICATION-PROPOSEE`, décision `reportée`, implémentation `non commencé`.** Les contrats techniques devront être vérifiés ; aucun développement, aucune modification de MEC-0003/MEC-0004 et aucune fusion n'est autorisé par cette sous-décision.

Ce paragraphe est une **formulation préparatoire**. Seul l’addendum délimité présenté dans la PR LOT-1L constitue la proposition de modification du registre ; aucun mandat d’implémentation n’en découle.
