#!/usr/bin/env bash
# Exécute les expériences de l'étude « Prise d'angle et exposition tactique » dans un arbre de travail jetable du code de
# T1 (PR nº 49), sans toucher au dépôt courant. Résultats bruts : resultats.txt, à côté de ce script.
# Usage : bash docs/reviews/ETUDE-PRISE-ANGLE-EXPOSITION-EXPERIENCES/run.sh   (SDK .NET 10 requis)
set -euo pipefail
here=$(cd "$(dirname "$0")" && pwd)
repo=$(git -C "$here" rev-parse --show-toplevel)
commit=${BASTION_T1_COMMIT:-35b60accbdf9f2d00c3cb10e879a6a19bf85e325}
work=$(mktemp -d)
git -C "$repo" cat-file -e "$commit^{commit}" 2>/dev/null || git -C "$repo" fetch -q origin "$commit"
git -C "$repo" worktree add -q --detach "$work/t1" "$commit"
cleanup() { git -C "$repo" worktree remove --force "$work/t1" || true; rm -rf "$work"; }
trap cleanup EXIT
mkdir -p "$work/t1/tests/Bastion.Simulation.Tests/Experiences"
cp "$here/LeanExperiments.cs" "$work/t1/tests/Bastion.Simulation.Tests/Experiences/"
out="$here/resultats.txt"
printf "# Code de T1 : %s ; SDK .NET : %s. L'ordre des sections suit l'ordre d'exécution de xUnit, qui peut varier.\n" "$commit" "$(dotnet --version)" > "$out"
log="$work/dotnet-test.log"
status=0
BASTION_EXPERIENCES_OUT="$out" dotnet test "$work/t1/tests/Bastion.Simulation.Tests" \
  --filter "FullyQualifiedName~Bastion.Simulation.Tests.Experiences" -p:TreatWarningsAsErrors=false > "$log" 2>&1 || status=$?
cat "$log"
grep -E '^(Passed|Failed)!' "$log" | sed 's/, Duration: .*//; s/^/# Synthèse de dotnet test : /' >> "$out" || true
exit "$status"
