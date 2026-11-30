# LOT-1L — Contrats techniques à vérifier avant tout mandat exécutable

> **Note de publication LOT-1L (29 novembre 2026) :** copie du dossier préparatoire, proposée dans une **PR documentaire brouillon** par autorisation distincte du propriétaire. Les mentions « hors dépôt » et « publication non autorisée » décrivent l’état **au moment de la rédaction source**, non l’autorisation documentaire ultérieure. Les contrats, interfaces et modèles techniques ci-dessous **restent des propositions à vérifier**, non des décisions d’architecture ni un mandat d’implémentation. MEC-0005 demeure globalement `MODIFICATION-PROPOSEE`, décision `reportée`, état `non commencé`.


**Statut : PROPOSITIONS TECHNIQUES publiées pour revue, non validées.** Les exigences de comportement ici citées sont héritées de MEC-0005/QO/A/B ; les types, interfaces, algorithmes et erreurs proposés ci-dessous **ne sont pas des décisions du propriétaire**. Aucune implémentation autorisée.

## Mode de lecture

- **Acquis fonctionnel** : règle tirée du registre ou de la validation restreinte du 29 novembre 2026.
- **Contrat proposé** : solution technique candidate pour satisfaire l'acquis, modifiable après relecture.
- **Preuve attendue** : contrôle à réaliser plus tard sous mandat indépendant et, pour les tests exécutables, sous mandat d'implémentation explicite. Aucun résultat n'est ici présumé.

### CT-01 — Frontière de simulation et état de bataille

**Acquis fonctionnel :** un état de bataille séparé du `TurnState` de MEC-0004 ; trois camps, unités à identifiants uniques, quatre états tactiques, ressources individuelles, emprises, relations configurées (QO-01/08/10/11/14/15).

**Contrat proposé :** un objet de données `BattleState` autonome dans `Bastion.Simulation` et des commandes/résultats typés, sans référence à Godot ; identifiants stables, états des unités localisés par ID, phase/cycle, version explicite des données connues, et objet de configuration du scénario. Préserver `TurnState` et `MovementModel` existants. L'immuabilité ou la mutabilité internes restent un **choix d'architecture**, non une règle de gameplay. Les relations entre camps doivent rester stables pendant ce premier incrément (QO-14) : proposition technique de ne pas exposer de mutation en cours de bataille, ou de la refuser explicitement ; cela ne tranche pas un format d’erreur ni une API publique.

**Preuve attendue :** comparaison des interfaces actuelles, liste des invariants, test de compatibilité avec `TurnState` et refus de tout mélange entre état de la bataille et projection propre au camp ; couvrir explicitement `T1K-47` (tentative de modification des relations en cours de bataille : stabilité QO-14).

### CT-02 — Prévalidation atomique de la création

**Acquis :** A-10.6/B-5, validation complète avant création, refus explicite sans réparation ni état partiel ; états sans unité apte admissibles ; contacts permis, chevauchements conscients interdits, corps inertes traités selon ARB-B.

**Contrat proposé :** validateurs séparant erreurs structurelles, ressources, positions/emprises/occupations et connaissances initiales ; rapport d'erreurs sans divulguer de données privées de camp ; création seulement si aucun défaut. Les **noms** des codes d'erreur, l'ordre d'énumération et le format de réponse ne sont pas encore fixés.

**Preuve attendue :** cas d'IDs dupliqués, cas `TJ-15` de deux états de marche identiques avec **identifiants distincts** (occupation validée indépendamment), camps manquants, ressource hors plafond, géométrie invalidée, contact exact admis, chevauchement conscient refusé, import G2 refusé ; vérifier qu'aucun état partiel n'existe après échec. Contrôles : TJ-15/TJ-17/TJ-22/TJ-27, T1K-34/T1K-81/T1K-82..85/T1K-95/T1K-100.

### CT-03 — Automate de phases, récupération et suspensions

**Acquis :** QO-01..06/09/12 ; A-2/A-9/A-10.1..3 ; B-3/B-6. Récupération des conscients du camp une fois à l'entrée de sa phase ; début phase Joueur au tour 1 ; pas de nouvelle phase si suspension ; aucun résultat de mission.

**Contrat proposé :** état de phase explicite ; traiter une entrée de phase en quatre temps (camp, récupération, aptitude, contrôleur/passage). Les événements d'entrée ne doivent pas être rejoués deux fois. Deux motifs de suspension **distincts**, sans imposer un libellé technique non validé. Établir une trace d'opérations sans générer une nouvelle règle de progression.

**Séquence fonctionnelle à respecter (A-9/A-10.6/A-10.2) :** (1) valider intégralement les entrées, **sans écrêter** un solde invalide ; (2) créer la bataille au tour 1, phase Joueur, **sans récupération à la création** ; (3) lors de la **première entrée effective** en phase Joueur, appliquer une seule récupération plafonnée de ses unités conscientes, puis vérifier l’aptitude et décider du contrôle ou du passage. L’**exposition publique d’un état intermédiaire** entre création et première entrée en phase reste un choix d’API à préciser : cette séquence ne la décide pas. Aucun événement de récupération ne doit être rejoué deux fois.

**Preuve attendue :** premier tour, cycle suivant, zéro apte partout, Joueur sans apte et autre camp avec apte, apte à 0 TU, consciente inapte récupérant, mort/inconscient ne récupérant pas, compteur inchangé après suspension, récupération non appliquée au camp suivant avant son entrée. TJ-01..04/TJ-08..10/TJ-19/TJ-28, T1K-29/T1K-55/T1K-61/T1K-62/T1K-75/T1K-76/T1K-78/T1K-91/T1K-97..99 selon leur portée.

**Attention :** MEC-0004 récupère à `EndTurn`, tandis que MEC-0005 récupère à l'entrée de la phase du camp. Les comportements sont différents et doivent coexister sans altérer MEC-0004.

### CT-04 — Ordres, sélection et refus hors phase

**Acquis :** QO-03/05/08, B-8, aucune action tactique active des unités inaptes, inconscientes, mortes, adverses ; refus sans coût de marche pour une apte non debout.

**Contrat proposé :** commandement toujours associé au camp actif et à une unité identifiée ; échec typé pour camp ou unité non autorisé, ordre hors phase, posture non debout ou destination inaccessible. Ne pas confondre « unité apte » et « ressources suffisantes ». Source de vérité pour la sélection (UI ou simulation) à choisir techniquement.

**Preuve attendue :** refus stable sans changement d'état ni débit, sélection libre sans renouvellement, changement d'unité puis retour sans modification implicite des ressources. TJ-05/06/07/23/24, T1K-96/99.

### CT-05 — Paramètres de ressources et profils

**Acquis :** maxima strictement positifs, récupérations non négatives, soldes bornés (MEC-0004 §3.2) ; valeurs individuelles configurables, profil de type *possible* (QO-10), sans valeurs finales d'équilibrage décidées.

**Contrat proposé pour éviter une priorité inventée :** exiger que les **valeurs effectivement résolues par unité soient explicites** au moment de la création. Une éventuelle étape technique de résolution de profils, si utilisée, doit fournir ces valeurs complètes avant validation ; elle ne choisit pas silencieusement entre deux valeurs contradictoires. Aucun défaut de profil, priorité ou héritage « champ par champ » n'est déclaré validé.

**Preuve attendue :** protocole d'absence de paramètre, doublon contradictoire, récupération supérieure au plafond, soldes aux bornes, configuration pouvant produire un pas à **0 TU** refusée **à la validation de la configuration** (B-4/MEC-0003 A4(d) ; `T1K-92`) ; ce cas relève du barème de marche, pas d’un refus improvisé en cours de pas. T1K-32/T1K-34/T1K-92, TJ-08.

### CT-06 — Carte statique et préconditions de connaissance

**Acquis :** A-4/B-7, carte plate stable, terrain et obstacles fixes entièrement connus ; occupants potentiellement cachés ; S6–S9 du corpus général conservées.

**Contrat proposé :** s'appuyer sur `TacticalMap` existante sans y ajouter de mutation en production ; faire contrôler à l'entrée le caractère connu des cellules, murs et obstacles fixes pour chaque camp autorisé. Si un scénario fournit une connaissance fixe incomplète, refuser **la création du premier incrément** comme conséquence d'A-10.6/B-7, sans auto-révélation.

**Preuve attendue :** deux variantes du T1K-100, terrain fixe incomplet refusé, occupant caché admissible ; aucune mutation de carte hors cas de tests B-4(g). Le validateur de connaissance ne doit pas lire l'état physique caché pour remplir les prévisions.

### CT-07 — Trois niveaux d'information et provenance des vues

**Acquis :** A-10.4/B-2/C ; QO-13/16 ; S9/S11 : vues de camp autorisées, mémoires d'unités non synchronisées automatiquement ; rencontre d'un occupant caché par une unité du Joueur révélée au Joueur **sans condition supplémentaire** ; pas de perception/LoS/radio générale imposée.

**Contrat proposé :** distinguer une **source de connaissance de scénario déclarée et traçable**, une projection **autorisée au camp** et la **vérité physique** exclusivement utilisée lors de la validation des pas. Les fixtures de tests peuvent déclarer une connaissance autorisée ; leur schéma et preuve de provenance nécessitent une spécification. Ne pas implémenter un modèle de radio ni une union implicite de toutes les mémoires individuelles.

**Preuve attendue :** même état physique avec différentes vues autorisées → chemins prévisionnels propres à chaque vue, état réel constant ; S11 à la rencontre du Joueur ; pas de révélation à une autre unité par synchronisation implicite ; deux exécutants identiques et graine identique → même résultat. T1K-40/41/79/81/90.

**Frontière :** avant décision du propriétaire sur `PA-1` (RI-14), le **déclencheur d’une rencontre non bloquante** d’une unité cachée en l’absence de perception complète et la **durée de visibilité/connaissance après révélation** (S12) sont indéterminés. `T1K-40` ne peut recevoir d’assertion exécutable de révélation non bloquante sans ce déclencheur ou sans événement d’essai expressément autorisé. Les critères `T1K-41`, `T1K-79`, `T1K-90` et un ordre après blocage sont également à revoir sous cette réserve. S9/S11 **restent inconditionnels dans leur domaine** ; aucun filtre de radio, partage ou perception supplémentaire n’est introduit ici. Les algorithmes de vision et la mémoire persistante ne sont **pas décidés**. Toute règle visible nouvelle exige PA-1.

**Addendum de statut, 30 novembre 2026 — PA-1 (postérieur au constat historique CT-07).** Les **huit arbitrages fonctionnels** PA-1a, PA-1b, R1, R3, R5, R2, R4 et PA-α ont été tranchés pour le seul premier incrément ; voir [PA-1](../PA-1/01-DECISIONS-FONCTIONNELLES.md) et les [38 cas prévisionnels](../PA-1/02-CAS-PREVISIONNELS.md). La mention ci-dessus « avant décision » décrit l'état **antérieur** de la revue RI-14 ; elle ne représente plus un point d'arrêt fonctionnel. **CT-07, CT-08, CT-10 et les autres contrats restent non validés**, aucun prédicat de contact exact ni règle technique de visibilité/atomicité n'est démontré, aucune assertion MEC-0005 n'est exécutable au titre de cet addendum. La condition de contact statique d'une autre unité du Joueur non impliquée est non tranchée et ne doit pas être décidée ici.

### CT-08 — Prédicats géométriques : exactitude et contacts

**Acquis :** MEC-0003 A1/A2/A5/A7/A8, A-5/A-10.5, Q4.2 : rectangle orienté réel, volume balayé en rotation/translation, contact permis, chevauchement intérieur interdit entre conscients, pas de marge physique de gameplay.

**Sources techniques constatées :** `Rational` basé sur `BigInteger`, `Surd` de la forme `a+b√2`, `Collision.ConvexOverlapsBox` et `SectorOverlapsBox` **contre des boîtes axis-alignées** dans MEC-0003. `StepGeometry` construit les obstacles fixes et vérifie rotations/translations. Ceci **ne prouve pas** le cas des rectangles d'unités orientées ; aucun test n'a été exécuté ici.

**Hypothèse technique à démontrer :** étendre les prédicats à une paire de rectangles orientés fixes, puis à l'intersection d'un rectangle fixe orienté et d'un volume balayé par l'autre ; utiliser des comparaisons exactes si le domaine des opérations reste fermé. **Ne pas annoncer qu'une tolérance nulle est suffisante** sans preuve complète pour les rotations continues et les états possibles. Si un calcul non exact s'impose, soumettre explicitement son unité, sa tolérance et ses tests limites avant implémentation.

**Hypothèses candidates de démonstration — non validées comme algorithme (RI-12) :** centre au centre de la case, dimensions et largeur de case entières en millimètres, huit orientations, un seul mobile et autres unités immobiles, rotations décomposées en huitièmes et ensembles élémentaires convexes. Étudier le théorème des axes séparateurs avec **toutes les normales des formes convexes**, y compris celles des arêtes de raccord de l’enveloppe balayée en translation. **Piège de non-transfert :** `Collision.ConvexOverlapsBox` complète les axes du polygone par les axes X/Y de l’obstacle **aligné sur les axes** ; reprendre seulement les normales des rectangles orientés omettrait les normales des arêtes de raccord, avec risque de collision fictive et refus d’un pas légal dans une branche diagonale en L. Les pré-filtres spatiaux et la construction de `StepGeometry` sont également spécifiques aux obstacles statiques : une généralisation directe n’est pas démontrée. La fermeture des calculs dans ℚ(√2), les secteurs des huitièmes et l’identité des deux balayages de demi-tour sont des **pistes de preuve**, non des résultats validés.

**Preuve attendue :** contact bord/bord et coin/bord (y compris à 45°), secteur tangent à un bord (distance² égale au rayon²), secteur colinéaire à une arête, rotation 45°/90°/135°/180°, orientations différentes, corps inerte traversable, conscient inapte bloquant, rectangle étroit devant large, passage diagonal en L avec autre unité orientée en diagonale et vérification de toutes les normales de séparation, ordre de passage diagonal, tests de symétrie et de proximité arbitrairement faible. TJ-26, T1K-49/53/68..71 ; MEC-0003 T24..29 en non-régression. Aucun disque circonscrit ne doit remplacer le volume réel.

### CT-09 — Planification sur vue autorisée et verrouillage du passage diagonal

**Acquis :** QO-16/17, A-3/A-6, G4, Q4.16, MEC-0003 A2/A3 : chemin selon TU puis énergie puis suite de directions ; passage de diagonal en L choisi par connaissance autorisée avec priorité N/E/S/W, sans repli automatique si bloqué physiquement avant pas.

**Contrat proposé :** résultat de planification portant l'identité du **passage diagonal choisi** et une référence à la vue autorisée ayant servi au calcul ; l'exécution vérifie **ce passage**, et non un passage recalculé sur le monde réel. Les optimisations/mémoires caches d'une carte fixe ne doivent pas rendre périmée la projection d'occupation/connaissance dynamique.

**Preuve attendue :** deux passages connus ouverts dont l'un réellement occupé ; refus sans essai de l'autre ; cas où le passage choisi est physiquement possible ; zone fondée sur ressources de l'unité active ; comparateur lexicographique identique à MEC-0003. TJ-26, T1K-50/68/69/86.

### CT-10 — Contrôle pré-pas et résultat atomique

**Acquis :** MEC-0003 A9/A4(e), B-4, Q3.4/M-05/Q4.21, A-6 : aucun mouvement ni débit sur un pas **non commencé** et impossible ; pas antérieurs conservés, arrêt de l'ordre sans replanification. Les événements sur un pas **déjà engagé** sont hors premier incrément.

**Contrat proposé :** séparer `PlannedStep`/vérification réelle/`AcceptedStep` ou `Refusal` avec état avant/après ; représenter le résultat sans simuler une durée ou une collision pendant un pas engagé. Ce vocabulaire est un **exemple d'API**, pas une interface approuvée.

**Preuve attendue :** refus de rotation, collision sur translation, manque de TU/énergie, occupant caché absent de la vue du camp lors de la planification, ou modification d’obstacle fixe **uniquement en banc de test** (B-4(g)), deux pas réussis puis troisième refusé, pas diagonal sans repli. Cas où révélation seule ne bloque rien. TJ-26, T1K-40/68/69.

### CT-11 — Déterminisme et contrôleurs provisoires

**Acquis :** QO-12/13, QO-14, EN-10 par renvoi pertinent : même état/entrées/graine → résultat reproductible ; Hostile et Neutre sans ordres actifs au premier incrément.

**Contrat proposé :** ordre canonique des événements et itération stable des unités, isoler les données de chaque camp ; graine injectable si l'API en a besoin, sans hasard ajouté artificiellement. **Ne pas** exiger que des graines différentes donnent des résultats différents.

**Preuve attendue :** jeux de données répétés avec état/entrées/graine **identiques** → mêmes sorties (QO-13) ; **test supplémentaire proposé**, non imposé par QO-13 : varier l’ordre de sérialisation des unités à données sémantiquement égales → mêmes sorties ; vérifier les frontières d'information. T1K-45 reste un cas `O` **non affirmé comme positif**.

### CT-12 — Parité MEC-0003 et non-régression MEC-0004/Godot

**Acquis :** A-3/QO-15 ; préservation des contrats et du scénario 4 ; comportement solo identique dans des situations **comparables**.

**Contrat proposé :** adaptateur de déplacement pour MEC-0005 réutilisant les règles existantes sans modifier le **contrat public ni le comportement** de MEC-0003/4 ; la permission de refactoriser leurs détails **internes** doit être explicitement fixée par le futur mandat, elle n’est pas accordée ici ; série de données de référence issues des tests déjà présents, à comparer sur coûts, trajectoires, sens de rotation et motifs de refus, tout en séparant la récupération propre aux phases.

**Preuve attendue :** tests historiques .NET/Godot/harnais exécutés **ultérieurement**, avec sorties et codes de retour ; parité solo dans le périmètre comparable ; début phase MEC-0005 différent par décision A-9 sans altérer `TurnRules.EndTurn`. TJ-14/TJ-20, T1K-56/86/87.

### CT-13 — Exclusions et matrice de vérification

**Acquis :** les 100 critères sont **prévisionnels** (`69 V`, `21 C`, `2 O`, `7 X`, `1 P`), sans tests MEC-0005 exécutés. Les sept `X` ne sont pas à transformer en scénarios exécutables du premier incrément ; les `O` ne deviennent pas des assertions positives par convenance.

**Contrat proposé :** faire le lien entre chaque critère et une règle, le contrat technique qui le rend testable, la limite de périmètre, et son résultat **ultérieur**. Conserver les identifiants historiques et documenter les recouvrements de couverture ; ne pas forcer un test par ID s'il y a doublon réel.

**Preuve attendue :** couverture explicite des 21 `C`, disposition des deux `O`, exclusion des sept `X`, traitement de `P`, preuve automatisée des invariants lors du futur mandat exécutable.

## Conditions d'arrêt technique avant implémentation

1. Toute nécessité d'une **nouvelle règle visible de gameplay** (par exemple révélation/partage, événement pendant un pas engagé, comportement d'une unité non debout, reprise de suspension) → arbitrage propriétaire distinct.
2. Impossibilité de démontrer la **géométrie exacte** pour les volumes requis → présenter les prédicats manquants et la valeur/unité de tolérance candidate, sans l'insérer silencieusement.
3. Une implémentation exigerait un changement du contrat public ou du comportement MEC-0003/4, du scénario Godot 4 ou du harnais → arrêter et solliciter un mandat distinct. Une **refactorisation interne sans changement de comportement** n’est pas autorisée implicitement : le futur mandat devra en définir explicitement la portée et les preuves de non-régression.
4. Aucune de ces propositions n'habilite à coder : fiche et autorisation de mandat exécutable distinctes requises.
