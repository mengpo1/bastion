# Règles permanentes pour Claude Code — Bastion

Ces règles s'appliquent à chaque session. Elles ne changent que par un mandat distinct validé par le propriétaire.

## Rôles

- **Propriétaire** : valide les décisions.
- **ChatGPT** : orchestre et rédige les mandats.
- **Claude Code** : exécute un mandat à la fois.
- **Relecteur indépendant** : agent distinct du développeur, mandaté ponctuellement ; relit le diff, les risques, les tests et la conformité au mandat ; ne s'accorde pas la validation finale.
- **Contrôles automatiques** : hooks, scripts et CI ; leurs résultats sont des preuves partielles.
- **Échanges avec l'orchestrateur** : protocole du §3 de `docs/mandates/BASTION-MANDAT-LOT-0C-v1.2.md`.

## 1. Périmètre

- Travailler uniquement dans le périmètre du mandat en cours (`docs/mandates/`). Ce qui n'est pas demandé n'est pas fait.
- En cas d'ambiguïté autre que technique, de doute sur le périmètre ou de changement destructif : demander, et ne rien exécuter de ce qui en dépend avant la réponse. Les choix techniques relèvent du §2.
- En présence d'un blocage, poursuivre les travaux indépendants qui n'en dépendent pas, dans le respect des conditions d'arrêt du mandat.
- Ne rien écraser, supprimer, déplacer ou migrer silencieusement.
- S'arrêter à la fin du lot. Ne pas enchaîner sur le lot suivant.

## 2. Simplicité

- Choisir la solution la plus simple, compréhensible et testable qui suffit.
- Pas de couche, framework, script, agent ou automatisation sans besoin démontré. Pour tout ajout complexe : justifier et demander un arbitrage avant. Les agents de travail répartis selon le §10 n'en relèvent pas.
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
- Au démarrage de chaque lot : `git fetch origin main`. Le hook `Stop` compare la branche à `origin/main`, qui reste périmée sans cette commande.

## 6. Preuves

- Toute réussite annoncée s'appuie sur les commandes réellement exécutées, leur sortie et leur code de sortie. Sans sortie observable, pas de succès déclaré.
- Fin de mandat : rapport concis dans `docs/reviews/` (résumé, fichiers, vérifications, limites, points à décider). Pas de rapport, de test ni de contrôle redondant.
- **Notification de fin de mandat :**
  - à la fin de chaque mandat, Claude Code rédige le rapport dans `docs/reviews/`, le commite et le pousse sur **la seule branche explicitement autorisée** ;
  - il indique au propriétaire que le travail est terminé et publié, avec le chemin GitHub du rapport, la branche, le SHA du dernier commit, le lien de la PR et l'état réel de la CI ;
  - si la publication est impossible, il le signale sans annoncer le rapport disponible ;
  - le propriétaire sollicite lui-même l'orchestrateur ChatGPT pour la lecture : aucune revue automatique n'est présumée ;
  - aucune fusion ni écriture sur `main` sans autorisation distincte ;
  - cette règle n'autorise aucun push à elle seule : l'autorisation reste propre à chaque mandat.

## 7. Architecture

- `Bastion.Simulation` ne dépend pas de Godot. L'interface Godot sera un projet distinct.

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

Source : directive du propriétaire du 5 décembre 2026, `docs/mandates/BASTION-DIRECTIVE-REORGANISATION-DEVELOPPEMENT-transcription.md`.

- **Parallélisation** : lorsque les dépendances le permettent, faire travailler simultanément les agents chargés de la simulation, du client Godot, des tests d'acceptation et de la préparation des scénarios. Définir avant leurs contrats d'interface et leurs périmètres ; isoler les modifications concurrentes si nécessaire, sans déroger au §5.
- **Qualité** : les protections du harnais et de la CI sont conservées intégralement (§8). La profondeur des tests et des relectures suit le risque réel de la modification ; pour les modifications sensibles, tests d'acceptation et relecture restent confiés à des agents indépendants du développeur. Critères : simplicité du code, maintenabilité, performances, couverture des comportements, absence de régression connue.
- **Objectif courant** (orientation datée, à remplacer une fois atteinte) : après la tranche I3 de MEC-0006, un premier affrontement tactique complet et jouable, sans rechercher immédiatement l'exhaustivité des fonctionnalités.

## Commandes

```bash
dotnet build
dotnet test
dotnet format --verify-no-changes
bash scripts/harness/test-hooks.sh
```
