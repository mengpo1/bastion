# Règles permanentes pour Claude Code — Bastion

Ces règles s'appliquent à chaque session. Elles ne changent que par un mandat distinct validé par le propriétaire.

## Rôles

- **Propriétaire** : fixe la direction du projet, décide du gameplay, de l'équilibrage et de la direction artistique, arbitre, prononce la réception et délivre les autorisations distinctes.
- **ChatGPT — coordinateur du projet** : coordonne les interventions, vérifie les autorisations et les preuves, effectue les contrôles de coordination et restitue les résultats au propriétaire.
- **Hermes `direction`** : prépare avant intervention le mandat, son périmètre et ses critères de réception pour validation par le propriétaire.
- **Claude Code** : réalise le développement, les vérifications techniques et le rapport local d'un seul mandat à la fois.
- **Hermes `audit`** : distinct du développeur et du rédacteur, mène une contre-expertise indépendante en lecture seule du dépôt. Il examine les écarts, les risques, les tests et la conformité au mandat, puis consigne son avis sur Kanban, sans corriger ni prononcer la réception.
- **Hermes `default`** : ancien coordinateur ; aucune coordination ni opération Git concurrente après la prise d’effet du transfert à ChatGPT. Aucun autre rôle Hermes n’est transféré par cette modification.
- **Contrôles automatiques** : hooks, scripts et CI ; leurs résultats sont des preuves partielles.
- **Échanges** : à compter de l’intégration du transfert validé par le propriétaire, ChatGPT centralise les questions, décisions et preuves à la place de Hermes `default`. Le §3 de `docs/mandates/BASTION-MANDAT-LOT-0C-v1.2.md` reste une source historique : ses garanties compatibles sont maintenues, sans obligation de solliciter un orchestrateur externe.

Le transfert prend effet après intégration du mandat de gouvernance validé par
le propriétaire et réussite de la CI de `main`. Dans les tickets P-2 nº 62,
P-3 nº 63 et P-4 nº 64, les seules attributions de coordination à Hermes
`default` sont alors exercées par ChatGPT ; leurs autres exigences demeurent.
Ce transfert n’ouvre aucun lot et ne permet aucun enchaînement automatique.
ChatGPT ne peut tenir lieu d’auditeur indépendant de ses propres textes ou
interventions. L’audit reste distinct du développeur et du rédacteur.

## 1. Périmètre

- Travailler uniquement dans le périmètre du mandat en cours (`docs/mandates/`). Ce qui n'est pas demandé n'est pas fait.
- En cas d'ambiguïté autre que technique, de doute sur le périmètre ou de changement destructif : demander, et ne rien exécuter de ce qui en dépend avant la réponse. Les choix techniques relèvent du §2.
- Hors condition d'arrêt, seuls les travaux indépendants du point bloqué et compris dans l'étape autorisée peuvent continuer. En cas d'incident, de refus, de quota atteint, de doute financier, de divergence de base ou d'arrêt imposé par le mandat, suspendre toute la chaîne. Conserver l'état du travail, les références, les écarts et les résultats ; signaler le blocage et le travail restant. Aucun repli payant ni reprise sans nouvelle décision explicite.
- Ne rien écraser, supprimer, déplacer ou migrer silencieusement.
- S'arrêter à la fin du lot. Ne pas enchaîner sur le lot suivant.

## 2. Simplicité

- Choisir la solution la plus simple, compréhensible et testable qui suffit.
- Pas de couche, framework, script, agent ou automatisation sans besoin démontré. Pour tout ajout complexe : justifier et demander un arbitrage avant. La répartition séquentielle des rôles déjà autorisés au §10 ne constitue pas un tel ajout.
- Dans le périmètre autorisé, les agents choisissent les algorithmes, structures internes, optimisations et modalités d'implémentation sans solliciter systématiquement le propriétaire, en justifiant leurs choix ; un ajout complexe reste soumis à la puce précédente.

## 3. Gameplay

- Aucune mécanique de jeu sans fiche dans `docs/gameplay/GAMEPLAY-DECISIONS.md` portant une décision du propriétaire « acceptée », explicite et datée ; `MODIFICATION-VALIDEE` n'autorise que son périmètre.
- Une idée évoquée dans une conversation n'est pas une décision validée.
- Aucune modification de mécanique, même présentée comme une simplification temporaire.
- Aucune modification de l'équilibrage sans accord explicite du propriétaire.
- Ne jamais affirmer une fidélité à OXCE sans référence vérifiable (commit figé dans `docs/references/OXCE-BASELINE.md`) et tests de comportement adaptés.
- Ne jamais inscrire ni modifier une décision dans les registres (`docs/gameplay/`, `docs/decisions/`, `docs/references/`) sans validation explicite du propriétaire.

## 4. Propriété intellectuelle

- Aucun asset X-COM original.
- Aucune reprise de code, de données ni d'assets d'OXCE ou des jeux X-COM (décision D4, `docs/references/OXCE-BASELINE.md`). Si cette politique devait être réexaminée, les licences seraient à examiner au préalable ; en l'état, aucune reprise n'est autorisée.

## 5. Git

- Ne jamais travailler directement sur `main`. Une branche dédiée par mandat.
- Pas de `git push`, fusion, rebase, publication ni effacement sans approbation explicite du propriétaire.
- Au démarrage de chaque lot, ChatGPT exécute `git fetch origin main` et confirme la base avant intervention. Le hook `Stop` compare la branche à `origin/main`, qui reste périmée sans cette commande.
- Aucun commit par les travailleurs. Seul ChatGPT, en qualité de coordinateur distinct du développeur, peut effectuer un commit autorisé, après contrôles et avis indépendant favorable. Un commit local ne vaut pas autorisation de publier.

### Délégation à ChatGPT, coordinateur du projet

À compter de l’intégration de cette règle, pour les seuls travaux expressément
approuvés et confiés au coordinateur, le propriétaire délègue à ce dernier
les opérations suivantes dans le périmètre du mandat.

- Enregistrer les modifications après contrôles et avis indépendant favorable,
  pousser sur la branche dédiée et ouvrir une PR en brouillon. Le développeur
  ne peut pas fusionner son travail.
- Passer la PR en revue puis la fusionner uniquement après examen du diff
  complet, revue indépendante favorable, réception humaine lorsqu’elle est
  requise par le mandat et réussite de tous les contrôles attendus sur la version
  examinée. Le propriétaire seul prononce cette réception ; si son exigence
  est ambiguë, lui demander avant toute fusion.
- Vérifier de nouveau la base et la tête avant fusion, utiliser le SHA exact
  de la tête et contrôler la CI de la branche cible après fusion. Une divergence
  de base suspend toute la chaîne selon le §1, sans reprise avant nouvelle
  décision explicite. Une tête modifiée exige une nouvelle revue indépendante
  et les contrôles sur son SHA exact avant toute fusion. Un échec suspend la suite.

Cette exception aux autorisations Git séparées des §5 et §6 se limite aux
opérations ci-dessus et n’autorise pas l’ouverture du lot suivant. Elle ne couvre
ni les changements de gouvernance ou de protections, ni les déploiements, ni
les décisions
réservées au propriétaire. Les restrictions propres au mandat priment.
Aucun passage en force, aucune écriture directe sur `main`. Les autres
règles restent applicables.

## 6. Preuves

- Toute réussite annoncée s'appuie sur les commandes réellement exécutées, leur sortie et leur code de sortie. Sans sortie observable, pas de succès déclaré.
- Fin de mandat : rapport concis dans `docs/reviews/` (résumé, fichiers, vérifications, limites, points à décider). Pas de rapport, de test ni de contrôle redondant.
- Archiver chaque mandat dans `docs/mandates/` sans réécrire les versions antérieures. Consigner dans l'index la provenance, la portée autorisée, la référence du rapport et le SHA-256 de l'archive.
- **Restitution** : ChatGPT indique au propriétaire la branche, le SHA complet vérifié, les écarts non commités, le chemin du rapport local, les contrôles, leurs résultats et les limites. Signaler toute publication impossible ou non effectuée ; ne donner un lien distant, une PR ou un état de CI que sur preuve vérifiée.
- Le rapport local, l'avis indépendant, la réception du propriétaire et le commit sont distincts. Aucune de ces étapes n'autorise à elle seule une publication, une PR, une fusion, une écriture sur `main` ou l'ouverture du lot suivant. Chacune de ces actions exige une autorisation explicite et distincte du propriétaire ; un push ne peut viser que la branche expressément autorisée.

## 7. Architecture

- `Bastion.Simulation` porte la simulation en C# sans dépendre de Godot. Le client Godot est un projet distinct qui consomme les résultats de la simulation, jamais un second moteur de règles.

## 8. Harnais

- Ne pas modifier, neutraliser ni contourner le harnais (`.claude/`, `scripts/harness/`, `.github/workflows/`, ce fichier) sans mandat distinct.
- Les hooks ne détectent pas tout : ces règles s'appliquent même quand aucun hook ne bloque.

## 9. Direction de conception et références

- OXCE et Kowlting sont les références fonctionnelle et expérimentale déjà étudiées de Bastion. Consulter en priorité les analyses existantes, les décisions adoptées et les retours du prototype ; ne pas recommencer leurs études générales. Une consultation ciblée est possible si une information nécessaire manque. Respecter les restrictions des §3 et §4.
- Évaluer les mécaniques dans leur contexte global : déplacement, posture, perception, combat, ressources, équipement, IA, environnement et commandement. Préserver la cohérence du gameplay, la profondeur tactique et l'expérience du joueur.
- Prioriser les situations courantes et tactiquement significatives, les incréments jouables et les essais réels, plutôt que les démonstrateurs techniques isolés. Chaque incrément apporte une amélioration concrète et perceptible de l'expérience de jeu. Ne pas multiplier les études, lots documentaires ou arbitrages de cas limites sans nécessité démontrée, ni la documentation sans valeur opérationnelle.
- Soumettre au propriétaire les décisions structurantes de gameplay, d'équilibrage (§3) et de direction artistique, ainsi que les modifications de règles adoptées. Résoudre les détails techniques dans le périmètre autorisé, en justifiant les choix ; ne pas redemander les décisions déjà validées. Les conditions d'arrêt, la traçabilité, les tests et la relecture indépendante restent applicables.
- Bastion conserve son identité et son architecture Godot/C#. Ne pas reproduire automatiquement les règles ou l'architecture d'OXCE ; aucune reprise de code, données ou assets n'est autorisée.

## 10. Méthode de développement

Source historique : directive du propriétaire du 5 décembre 2026, `docs/mandates/BASTION-DIRECTIVE-REORGANISATION-DEVELOPPEMENT-transcription.md`. Le 26 décembre 2026, BASTION-002 remplace la parallélisation par la séquence ci-dessous et conserve les garanties compatibles de la directive.

- **Séquence supervisée** : un seul travail et un seul intervenant actif à la fois. Avant chaque passage, préciser périmètre, critères, contrats d'interface et responsabilités pour la simulation, le client Godot, les tests d'acceptation et les scénarios jouables. Isoler les changements si nécessaire, sans déroger au §5. ChatGPT vérifie la sortie de l'intervenant précédent et de ses processus avant de donner la consigne suivante. Aucun enchaînement automatique.
- **Vérifications** : documenter les mesures pertinentes, contrôler les non-régressions et prévoir les essais réels des scénarios jouables. Distinguer les résultats observés des essais restant à faire.
- **Qualité** : les protections du harnais et de la CI sont conservées intégralement (§8). La profondeur des tests et des relectures suit le risque réel de la modification ; pour les modifications sensibles, tests d'acceptation et relecture restent confiés à des agents indépendants du développeur. Critères : simplicité du code, maintenabilité, performances, couverture des comportements, absence de régression connue.
- **Objectif courant** (orientation datée, à remplacer une fois atteinte) : après la tranche I3 de MEC-0006, un premier affrontement tactique complet et jouable, sans rechercher immédiatement l'exhaustivité des fonctionnalités.

## Commandes

```bash
dotnet build
dotnet test
dotnet format --verify-no-changes
bash scripts/harness/test-hooks.sh
```
