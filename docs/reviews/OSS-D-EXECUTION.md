# OSS-D — préparation locale du 26 décembre 2026

[Mandat](../mandates/BASTION-MANDAT-OSS-D-v1.0-transcription.md) · Carte `t_84a1e332` · `studio/oss-ci`

## État observé avant préparation

Origine conforme au mandat (comparaison silencieuse, codes 0/0). `git branch --show-current` et `git rev-parse HEAD origin/main` (codes 0) : branche attendue, les deux références locales à `9d358e14d6a1dfd6b09488a6dbab5bd5839d99ff`. `git status --porcelain=v1 -uall` et `git diff --check HEAD` : sorties vides, codes 0.

## Proposition non appliquée

Dans `.github/workflows/ci.yml`, épingler les deux seules actions présentes : `actions/checkout@v7` à `3d3c42e5aac5ba805825da76410c181273ba90b1` et `actions/setup-dotnet@v6` à `0f4a354dd5547a28c70b7853dbd95d5b67886e73`. Correspondances fournies par le mandat, sans vérification distante lors de ce passage.

Ajouter `persist-credentials: false` sous `fetch-depth: 2` : les vérifications Git visibles après extraction portent sur les parents locaux, sans opération distante authentifiée apparente. Conserver `contents: read` déjà présent, les événements push et pull_request, le runner, les étapes .NET, les hooks, la traçabilité et les contrôles Godot, y compris SHA-512, délai et codes de sortie.

## Étape de préparation initiale — limites et suite

Seuls l’archive, son [index](../mandates/README.md) et ce rapport sont préparés sur disque. Le diff proposé est destiné à `default` sur Kanban. Aucun changement applicatif ni workflow appliqué : pas d’exécution .NET, hooks, Godot ou CI à ce stade documentaire. La compatibilité reste une appréciation statique. Approbation interactive, application, contrôle du diff réel et audit indépendant restent nécessaires avant tout commit. Aucune réception ni publication.

## Application locale avant audit

Le coordinateur a appliqué le diff proposé sur `studio/oss-ci`. Comparaison exacte du workflow avec la base après les seules substitutions prévues : conforme. `git diff --check HEAD` : code 0. `bash scripts/harness/test-hooks.sh` : 75 tests, aucun échec. Aucun lancement .NET, Godot ou GitHub Actions. L’audit indépendant est consigné séparément dans le Kanban ; la validation en CI reste à effectuer après autorisation de publication.