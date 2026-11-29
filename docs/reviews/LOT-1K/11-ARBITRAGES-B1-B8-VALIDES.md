# Bastion — LOT-1K v0.8 — B-1 à B-8 validés (formulations conservées)

> **Copie documentaire publiée sur une branche de proposition, non fusionnée dans `main`.** Ce fichier conserve les constats et décisions tels que préparés dans la v0.8 hors dépôt. Les références à `sources/`, `historique-*`, `temoin-v0.4/`, et aux fichiers absents du présent répertoire désignent des pièces **conservées hors dépôt et non publiées** ; aucune attestation primaire n’est déduite de ces références. La fiche MEC-0005 est proposée au registre avec décision globale **`reportée`** ; aucune implémentation n’est autorisée.


**Statut :** huit arbitrages de conception acceptés le 29 novembre 2026. Transcription attribuée au propriétaire : `sources/VALIDATION-B1-B8-2026-11-29.md` ; **confirmation expresse reçue dans la session Claude Code à 11:23:38 UTC**, selon la relecture indépendante v0.6. Le rattachement de cette confirmation à l’archive v0.6 est contextuel et n’atteste pas, à lui seul, l’identité des fichiers ratifiés (voir D-1). **Aucune autorisation de modification GitHub ou d'implémentation** ; MEC-0005 reste globalement `reportée`.

| Décision | Choix | Portée adoptée | Dépendances restant ouvertes |
|---|---|---|---|
| B-1 | A | Ratification **nouvelle** des formulations QO-01..17 et A-1..A-10.6 telles qu'elles figurent dans le dossier **v0.4**, en tant que base documentaire déclarative. Aucune source historique ni date primaire reconstituée. | Un contrôle de provenance ne saurait remplacer les originaux manquants ; conservation du témoin v0.4. |
| B-2 | C | Observations/mémoires éventuellement propres aux unités ; vue Joueur/contrôleur agrégeant **seulement** les informations légitimement connues du camp ; pas d'écriture automatique de cette vue dans la mémoire de chaque unité ; chemin sur connaissance autorisée du camp. | Algorithmes de visibilité, transmission, droits d'accès, synchronisation de vues et mémoires. |
| B-3 | A | Si Joueur n'a **aucune unité apte** et les autres contrôleurs sont dans leur mode provisoire **sans action**, terminer les phases du cycle puis suspendre avec un motif **différent** de `aucun camp apte`, sans issue de bataille. | Reprise, états des futurs contrôleurs actifs ; garder QO-09 et A-10.3. |
| B-4 | A | Reprendre pour le premier incrément **MEC-0003 A4(d), (e) et (g)** : pas configuré à 0 TU refusé ; pas atomique seulement sans événement physique engagé ; changement de carte entre planification et exécution réservé aux **tests**. Les autres restrictions A4 ne sont pas transposées. | Événements en cours de pas, API de mutabilité des cartes. Occupation dynamique connue/inconnue **n'est pas** une mutation des obstacles fixes de la carte. |
| B-5 | A | Refuser dans le premier incrément tout état initial **importé avec cohabitation consciente exceptionnelle issue de G2**, même si son origine historique était légitime. G2 reste valable pour les futurs réveils. | Contrats futurs d'import et de réveil. Ne pas étendre le refus aux corps morts/inconscients sous ARB-B sans autre règle. |
| B-6 | A | Après un cycle suspendu, conserver le numéro du **cycle achevé** ; ne pas incrémenter tant qu'il n'y a pas retour effectif au Joueur lors d'une reprise définie. | Règle de reprise à définir ; aucune ouverture automatique de phase Joueur. |
| B-7 | A | Terrain, murs et obstacles fixes **entièrement connus** pendant le premier incrément ; unités occupantes éventuellement cachées. S6..S9 demeurent dans les principes généraux. | Découverte de terrain pour futur incrément ; visibilité des occupants. |
| B-8 | A | Ordre de marche active donné à une unité apte **non debout** : refus sans débit ni modification d'état. Cette posture ne cause **pas** l'inaptitude ; les autres règles de phase continuent de s'appliquer. | Transitions de posture et marche couchée/agenouillée futures. |

## Coordination des suspensions B-3 et A-10.3

L'état d'une bataille où **les trois camps** sont sans unité apte relève de **A-10.3** (`aucun camp apte`), même si l'absence d'aptitude du Joueur et les contrôleurs sans action réunissent aussi les conditions descriptives de B-3. **B-3 s'applique au cas distinct où le Joueur n'a aucune unité apte et qu'au moins un autre camp en possède une**, mais ses contrôleurs automatiques restent sans action. C'est une distinction de motifs, pas un nouveau déclencheur de gameplay.

Ces suspensions n'incrémentent pas le tour au terme du cycle, car elles n'ouvrent pas la phase Joueur suivante (B-6, QO-02). La récupération de chaque phase traitée reste effectuée avant son passage (A-10.2).

## Connaissance : trois couches à ne pas confondre (commentaire explicatif non normatif)

1. **Observation / mémoire d'unité :** ce qui est acquis par ses observations propres ; capacité de stockage et persistance encore ouvertes.
2. **Vue autorisée du camp :** agrégation des données légitimement disponibles au contrôleur/joueur du camp, par des moyens de partage **autorisés**. Elle n'est pas une union omnisciente de toutes les données privées des unités.
3. **État physique réel :** utilisé pour contrôler chaque pas à l'exécution, jamais pour anticiper par la planification ce que le camp ignore.

**S9 et S11 sont inconditionnels pour une rencontre pendant le déplacement d’une unité du Joueur :** l’obstacle auparavant inconnu devient connu du joueur (S9), et l’unité cachée rencontrée lui est révélée (S11). La rencontre met à jour la vue du Joueur, **sans condition de radio, de partage additionnel ou d’autorisation secondaire** ; le moment technique exact de cette mise à jour et de la révélation n’est pas fixé ici (S9, S11, Q4.21). B-2 option C n’implique **aucune copie automatique dans la mémoire des autres unités**. G4 continue de fonder les chemins sur les connaissances autorisées du camp. Les mécanismes de partage pour les autres situations et les autres camps restent à spécifier.

## Compatibilité et gouvernance

B-1 ratifie les formulations QO/A du dossier v0.4 comme nouvelle base documentaire ; elle **ne valide pas globalement MEC-0005**, n'inscrit aucun texte dans le registre et ne confère aucune permission d'exécution. Les règles de MEC-0001 à MEC-0004 et `TurnState` restent inchangées. La présente v0.8 reprend ces décisions sans les modifier ; elle corrige la rédaction après la relecture indépendante ciblée de v0.7, sans être elle-même relue indépendamment.

### Note de portée (RY-03 ; non normative)

La vue autorisée du camp décrite ci-dessus **ne modifie pas les rencontres expressément couvertes par S9 et S11** : pendant un déplacement d'une unité du Joueur, ces règles font connaître l'obstacle rencontré ou révèlent l'unité cachée au joueur. Hors de ce cas, les modalités de communication et de mémoire restent à définir. Cette note explique B-2 sans ajouter de décision.
