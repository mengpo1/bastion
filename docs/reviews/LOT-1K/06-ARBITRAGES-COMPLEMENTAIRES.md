# Bastion — LOT-1K v0.8 — Journal des arbitrages complémentaires (formulations ratifiées conservées)

> **Copie documentaire publiée sur une branche de proposition, non fusionnée dans `main`.** Ce fichier conserve les constats et décisions tels que préparés dans la v0.8 hors dépôt. Les références à `sources/`, `historique-*`, `temoin-v0.4/`, et aux fichiers absents du présent répertoire désignent des pièces **conservées hors dépôt et non publiées** ; aucune attestation primaire n’est déduite de ces références. La fiche MEC-0005 est proposée au registre avec décision globale **`reportée`** ; aucune implémentation n’est autorisée.


**Statut :** synthèse de décisions de conception acceptées dans les conversations Bastion. Ce journal ne constitue ni une citation exhaustive des messages d'origine ni un mandat d'exécution GitHub. **Date de ratification A-1 : 28 novembre 2026, selon la déclaration de l’orchestrateur ; source primaire antérieure incomplète. B-1 (29 novembre 2026) a ratifié comme nouvel acte documentaire les formulations correspondantes figurant dans la v0.4, sans établir rétroactivement leur origine historique.**

| ID | Choix | Décision acceptée / limite de portée |
|---|---|---|
| **A-1** | B | Ratification documentaire déclarée, au 28 novembre 2026, des décisions QO-01 à QO-17. **Formulation exactement ratifiée à préciser en B-1.** Ne pas inventer de pièces, dates ou citations historiques antérieures. |
| **A-2** | A | Aptitude tactique indépendante du solde courant : 0 TU et/ou 0 énergie ne rend pas inapte. Une incapacité explicite est nécessaire pour interdire les ordres actifs. |
| **A-3** | A | Réemploi des règles applicables MEC-0003 A1–A3 et A5–A9 ; pas de reprise automatique des restrictions A4. Équivalence stricte du comportement de marche en scénario mono-unité comparable ; MEC-0003/MEC-0004 inchangées. |
| **A-4** | A | Premier incrément : un niveau, sol plat et stable, trois terrains normaux/difficiles/très difficiles, murs fixes pleins, cases impraticables et limites de carte. Marche active seulement debout ; autres postures possibles comme états initiaux d'occupants avec leurs volumes. Hors périmètre : portes, connexions de niveaux, ressauts/altitude, changements de posture, encombrement. |
| **A-5** | A | Collision des volumes physiques d'unités conscientes pour translations orthogonales et diagonales, rotations préparatoires et positions stables ; volumes réels balayés, contact admis, chevauchement intérieur interdit ; conscients inaptes bloquants ; ARB-B pour morts/inconscients, y compris rotations préparatoires ; exception G2 inchangée. |
| **A-6** | A | Passage diagonal choisi d'après connaissance autorisée et priorité N→E→S→W (MEC-0003 A3). Obstacle inconnu bloquant le passage retenu : pas non commencé refusé sans débit, interruption, actualisation des connaissances autorisées, aucun essai automatique de l'autre passage. Pas antérieurs conservés. Événement intervenant pendant un pas engagé : autre arbitrage. |
| **A-7** | A | Unités initialement inconscientes représentables, non commandables et traversables en marche ordinaire ; aucune transition inconscient→conscient, aucun repositionnement G2 ni réveil simultané **dans le premier incrément**. G2/Q4.19 maintenus pour la suite. |
| **A-8** | A | Fiche MEC-0005 à préparer au format du registre : `MODIFICATION-PROPOSEE`, décision globale `reportée`, périmètre `aucun changement de gameplay`, état `non commencé`. Archivage futur proposé `docs/reviews/LOT-1K/` après autorisation distincte. |
| **A-9** | A | Départ au tour 1 phase Joueur ; soldes initiaux configurés/validés par unité ; récupération QO-04 dès la première phase de chaque camp, sans récupération supplémentaire à la création. |
| **A-10.1** | B | Récupération TU/énergie des unités **conscientes aptes ou inaptes**. Aucune récupération pour les inconscientes ou mortes. Y compris lorsqu'une phase est ensuite passée automatiquement ; aucun changement d'état provoqué. |
| **A-10.2** | A | Début de phase : établir camp actif → récupération une seule fois → évaluation d'aptitude → contrôle normal ou phase passée selon QO-09. |
| **A-10.3** | A | Si aucun des trois camps n'a d'unité apte : exécuter les phases restantes et les passer automatiquement, puis suspendre après la fin du cycle dans l'état `aucun camp apte`, **sans ouvrir de nouvelle phase** ; aucune issue victoire/défaite/nul ne découle de cette suspension. |
| **A-10.4** | A | Connaissances fondées sur observations et mécanismes de partage autorisés ; pas de transfert automatique entre unités d'un même camp ni entre camps. Scénarios de test à connaissances initiales déclarées autorisées ; visibilité, communication et mémoire complètes reportées. |
| **A-10.5** | A | Volumes rectangulaires orientés et balayés suivant MEC-0003 A2, A5, A7, A8 ; contact permis, chevauchement interdit (exceptions ARB-B/G2). Une tolérance **seulement numérique** peut corriger les erreurs d'arrondi, jamais modifier la règle physique ; valeur/unité/méthode/tests à définir avant implémentation, cohérence R-5. |
| **A-10.6** | A | Validation intégrale et **atomique** de l'état initial avant création de bataille : identités uniques, camps, statuts, paramètres/soldes, positions, volumes, occupation, connaissances autorisées ; refus explicite sans correction silencieuse ni état partiel. Aucun camp apte est un cas valide, soumis à A-10.3. |

## Compléments ratifiés B-1 à B-8 (29 novembre 2026)

Voir la formulation des choix adoptés dans `11-ARBITRAGES-B1-B8-VALIDES.md` et la transcription attribuée au propriétaire `sources/VALIDATION-B1-B8-2026-11-29.md`. **La relecture indépendante v0.6, puis la relecture ciblée v0.7, rapportent une confirmation expresse du propriétaire reçue dans la session Claude Code le 29 novembre 2026 à 11:23:38 UTC.** La vérification des anciens échanges QO/A et le rattachement exact du message aux octets du ZIP v0.6 restent limités ; ne pas confondre ces réserves avec l’absence de confirmation B. La validation reste **de conception** ; MEC-0005 reste globalement `reportée`.

## Dépendances techniques et fonctionnelles encore ouvertes après B-1 à B-8

**Paramètres ou spécifications techniques encore à définir avant toute implémentation :**

- Valeurs de ressources initiales par défaut, si un défaut est nécessaire ; formats exacts et messages d'erreur du validateur ; provenance vérifiable des connaissances initiales.
- Valeur/unité/méthode de tolérance numérique, prédicats géométriques robustes et jeu de tests aux limites (A-10.5).
- Détail des observations, des mémoires et des communications ; événements et instant exact de révélation pour tous les camps (A-10.4/B-2). La vue du camp agrège uniquement les connaissances **autorisées** ; pas de mémoire d’unité automatiquement synchronisée. Les tests peuvent être pilotés par connaissances déclarées, pas par omniscience.
- Moment d'engagement et règles de coût d'un pas pendant lequel survient un événement physique ; A-6 ne tranche que les **pas non commencés**.
- Sort de la suspension et conditions de reprise ; deux motifs connus (A-10.3/B-3) et numéro de cycle conservé (B-6) ; issues de mission et fins de bataille ; comportement futur des transitions d'états et réveils (A-7/A-10.3).
- État sélectionné en simulation ou UI, contrat d'erreur pour ordres hors phase, interopérabilité future avec événements/réactions/combats, valeurs et effets des relations entre camps.
- Le numéro de tour en suspension est **tranché par B-6** : le cycle achevé conserve son numéro jusqu’à éventuel retour effectif au Joueur selon une reprise future ; le contrat de reprise reste ouvert.
- Rapport RK-01..RK-24 original à joindre pour vérification des 24 points, puis relecture indépendante des corrections ; non-régression MEC-0003/4 à démontrer seulement lors d'un mandat exécutable distinct.

**Exclusions initiales :** IA active, combats, tirs, réactions, blessures, sauts, chutes, esquives et repoussements (MEC-0002), réveil, transitions de posture, portes et changements d'étage, altitude, surcharge/encombrement, diplomatie dynamique. Ces exclusions ne suppriment ni les règles existantes ni leur application dans de futurs périmètres approuvés.

## Note non normative sur la portée de B-1 (RW-03 et RW-05)

La ligne **A-1 ci-dessus est conservée à l’octet** telle que dans la v0.4 ratifiée. B-1 vise les **formulations QO-01..17 et A-1..A-10.6 figurant dans le dossier v0.4** : l’usage des fichiers `01-` et `06-` comme localisateurs documentaires est une **interprétation du rédacteur**, non une restriction de la validation par le propriétaire. Les témoins originaux v0.2/v0.3/v0.4 sont joints avec leurs empreintes. Aucune origine ou date historique n’est déduite de cette ratification.
