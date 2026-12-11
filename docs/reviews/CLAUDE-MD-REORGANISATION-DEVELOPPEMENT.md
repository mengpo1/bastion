# Modification ciblée de CLAUDE.md — réorganisation du développement

Date : 5 décembre 2026. Branche : `claude/new-session-mgfohp`, partie de `main` (`9226cf8`). PR distincte de celle d'I3.

## 1. Résumé

Directive du propriétaire « BASTION — Réorganisation du développement » (5 décembre 2026, 22:15:42 UTC), §5 : « Préparer une modification ciblée de CLAUDE.md pour inscrire ces principes permanents et résoudre les éventuelles contradictions avec les consignes antérieures. Préserver les protections Git, les règles de gameplay adoptées et les restrictions de propriété intellectuelle. Ne modifier aucun script du harnais. Soumettre cette modification dans une PR distincte, sans bloquer la préparation du prochain incrément jouable. »

La directive est archivée et indexée ; `CLAUDE.md` est amendé aux §1, §2, §6 et §9, et un §10 est ajouté. Le §9 existant couvrait déjà une partie des principes (réutilisation des études, contexte global, incréments jouables) : il est complété plutôt que répété.

## 2. Fichiers

| Fichier | Modification |
|---|---|
| `docs/mandates/BASTION-DIRECTIVE-REORGANISATION-DEVELOPPEMENT-transcription.md` | nouveau : transcription extraite mécaniquement du journal de session, un saut de ligne final ajouté ; SHA-256 `639abc04e77721ed13741d950429b53bef129ad56f4092d322cc98c1e8934ed5` |
| `docs/mandates/README.md` | une ligne d'index ajoutée en fin de tableau |
| `CLAUDE.md` | §1, §2, §6, §9 amendés ; §10 ajouté |
| `docs/reviews/CLAUDE-MD-REORGANISATION-DEVELOPPEMENT.md` | ce rapport |

## 3. Correspondance directive → CLAUDE.md

| Directive | CLAUDE.md |
|---|---|
| 1. Incréments jouables plutôt que démonstrateurs isolés ; réduire la documentation sans valeur opérationnelle | §9, 3e puce, complétée |
| 1. Réutiliser les études ; simplicité ; contexte global | déjà au §9 (1re et 2e puces) et au §2 ; inchangé |
| 2. Choix techniques internes sans solliciter systématiquement le propriétaire | §2, nouvelle puce |
| 2. Gameplay, équilibrage et direction artistique soumis au propriétaire | §9, 4e puce : « d'équilibrage (§3) et de direction artistique » ajoutés |
| 2. En cas de blocage, poursuivre les travaux indépendants | §1, nouvelle puce |
| 3. Parallélisation, contrats d'interface, isolation | §10 « Parallélisation » |
| 4. Harnais et CI conservés ; profondeur proportionnée au risque ; indépendance pour les modifications sensibles ; critères de qualité | §10 « Qualité » |
| 4. Pas de tests, rapports ou contrôles redondants | §6, 2e puce |
| 6. Premier affrontement tactique complet après I3 ; amélioration perceptible à chaque incrément | §10 « Objectif courant » ; §9, 3e puce |

## 4. Contradictions résolues

1. **§1, « s'arrêter et demander » en cas d'ambiguïté**, contre l'autonomie technique et la poursuite des travaux indépendants. Désormais : l'ambiguïté autre que technique, le doute sur le périmètre et le changement destructif restent soumis au propriétaire ; les choix techniques relèvent du §2 ; en cas de blocage, l'agent poursuit ce qui n'en dépend pas, dans le respect des conditions d'arrêt du mandat.
2. **§2, « pas d'agent sans besoin démontré »**, contre la parallélisation des agents demandée par le propriétaire. Les agents de travail du §10 sont exclus de cette restriction ; elle continue de s'appliquer aux couches, frameworks, scripts et automatisations. La création d'agents permanents (`.claude/`) reste couverte par le §8. L'autonomie technique reprend la formule de la directive (« sans solliciter systématiquement ») et laisse l'ajout complexe soumis à arbitrage.
3. **§6, rapport de fin de mandat**, contre la réduction des rapports redondants. Le rapport reste obligatoire (le hook `Stop` l'exige) mais doit être concis ; pas de rapport, de test ni de contrôle redondant.

## 5. Inchangé

En-tête, Rôles, §3 (gameplay), §4 (propriété intellectuelle), §5 (Git), §7 (architecture), §8 (harnais), « Commandes », la notification de fin de mandat et la règle « S'arrêter à la fin du lot ». Aucun fichier de `scripts/harness/`, `.claude/` ni `.github/workflows/` n'est modifié.

## 6. Vérifications

- `bash scripts/harness/test-hooks.sh` : « 75 tests, 0 échec(s) », code de sortie 0, avant et après les corrections. Ce test ne lit pas le contenu de `CLAUDE.md` : il montre seulement que les hooks n'ont pas régressé.
- `git diff --check` : code de sortie 0.
- Aucun code modifié : la compilation et les tests .NET sont laissés à la CI.

## 7. Relecture indépendante

Relecteur distinct, en lecture seule. Verdict : **conforme avec réserves**, aucun bloquant. Vérifié par le relecteur : sections préservées identiques à `origin/main`, aucun fichier du harnais touché, empreinte de la transcription égale à celle de l'index et texte identique au message du journal, test des hooks à 0 échec.

| Constat | Traitement |
|---|---|
| **M1** (majeur) : « systématiquement » omis ; l'autonomie devenait absolue et contredisait l'arbitrage des ajouts complexes | corrigé : formule de la directive rétablie, renvoi à la puce précédente |
| m1 : « ambiguïté fonctionnelle » laissait sans règle les ambiguïtés de processus, Git ou propriété intellectuelle | corrigé : « ambiguïté autre que technique » |
| m2 : principe de blocage repris seulement pour une question posée | corrigé : puce propre au §1 |
| m3 : « Objectif courant » daté, « immédiatement » perdu | « immédiatement » rétabli ; mention « orientation datée, à remplacer une fois atteinte » ; maintenu, point à décider (§8) |
| m4 : redondances (risque cité deux fois, autonomie trois fois, « Critères » séparé) | corrigé en partie : ajout aux Rôles retiré, critères fondus dans « Qualité », §1 renvoyant au §2 ; le §9 garde sa phrase antérieure sur les détails techniques, cohérente avec le §2. Le texte passe de 830 à environ 1 100 mots. |
| r1 : isolation des modifications concurrentes et §5 | « sans déroger au §5 » |
| r2 : « d'équilibrage » moins strict que le §3 | renvoi « (§3) » ajouté |
| r3 : primauté des conditions d'arrêt implicite | explicite au §1 |
| r6 : suffixe « v1.0 » attribué à une directive non versionnée | retiré du nom de fichier (précédent : `BASTION-MANDAT-LOT-0B-FUSION-transcription.md`) |
| r7 : citation tronquée dans ce rapport | citation complétée (§1) |
| r8 : branche non nommée par la directive | `claude/new-session-mgfohp` est la branche de développement assignée à la session ; la directive demande explicitement de « soumettre cette modification dans une PR distincte », ce qui vaut autorisation du push de cette seule branche et d'une PR en brouillon, sans fusion |
| r4, r5, r9 | sans suite : « concis » sans dommage ; préparer des scénarios n'est pas exécuter un second mandat ; portée du test des hooks rappelée au §6 |

**Contre-relecture** des corrections, par le même relecteur : conforme, réserves mineures. Un défaut nouveau, N1 : le §1 ne disait plus d'attendre la réponse avant d'agir ; corrigé (« demander, et ne rien exécuter de ce qui en dépend avant la réponse »). La remarque N2 sur m4 est reprise ci-dessus.

## 8. Limites et points à décider

- **« Objectif courant »** (§10) est une orientation datée, pas un principe permanent. Alternative : la retirer de `CLAUDE.md` et la laisser aux mandats.
- **« Modifications sensibles »** n'est pas défini par la directive ni ici ; l'agent en juge selon le risque réel et le justifie dans le rapport.
- **Conflit attendu** : la PR d'I3 ajoute aussi des lignes en fin de `docs/mandates/README.md` ; conflit trivial à la seconde fusion (garder toutes les lignes).
