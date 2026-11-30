# BASTION — PA-1 — Rapport de publication documentaire (30 novembre 2026)

**Lot :** publication documentaire PA-1, premier incrément MEC-0005 uniquement. **Branche dédiée :** `docs/pa-1-publication-2026-11-30`, créée sur `main` `f038c603a2280374e79795f9d2d81dab983146ef`. **État :** proposition à soumettre en PR **brouillon**, **aucune fusion autorisée**.

## Autorisation

Le propriétaire a explicitement autorisé, dans la conversation du 30 novembre 2026, la création d'une branche dédiée, les commits et la publication d'une PR brouillon documentaire, en réponse au mandat préparatoire PA-1. Cette autorisation **n'englobe ni la fusion ni l'implémentation**.

## Source de transcription et vérifications

- Consolidation privée préparatoire v1.8.1 (non jointe au dépôt) : ZIP SHA-256 `2d421e2bbe5ce4ea941af1239db4521aef82b40fd18e485b6cc8f7e7533b633c` ; consolidation Markdown SHA-256 `74f12b73d47b57a221171f3c1c70695cab4d96bb59c24db33ec0d7d1082b3637`.
- Relecture indépendante de v1.8 : « conforme sous réserves », sans anomalie bloquante/majeure. v1.8.1 contient des retouches éditoriales contrôlées localement, **non relues indépendamment**.
- Lecture de `main` avant écriture : `f038c603a2280374e79795f9d2d81dab983146ef` ; registre et deux documents LOT-1L vérifiés. Précomparaison de la branche : **9 commits, 9 chemins**, sans retard sur `main` ; HEAD avant le présent rapport : `a9ab39e563b3f03ddd23820182884240b82c6fa2`.
- Huit arbitrages présents dans la fiche publiée ; **38 identifiants prévisionnels PA1-12..PA1-49**, sans trou ni doublon ; rapport de précontrôle positif. Aucun scénario exécutable MEC-0005 créé ou exécuté.
- L'ancien `docs/reviews/LOT-1L/SHA256SUMS-LOT-1L.txt` est **strictement conservé**, blob Git `53fc2d77c19d65ae8bd881b678c102ae5ec08ec4`. Il se rapporte aux fichiers historiques sur `main` à `f038c603a2280374e79795f9d2d81dab983146ef`. Un manifeste courant séparé `SHA256SUMS-CURRENT-PA1.txt` énumère les 7 Markdown courants du LOT-1L. Le calcul SHA-256 a été vérifié sur une valeur témoin et les empreintes historiques de `00-` et `01-` avant mise à jour.
- La matrice du LOT-1L et le CT-07 reçoivent **des addenda datés** ; les mentions « en attente » y sont conservées comme **historique**, pas comme statut fonctionnel présent. Les critères historiques et leurs comptes `69 V / 21 C / 2 O / 7 X / 1 P` demeurent des prévisions, non des tests réussis.

## Chemins de la proposition

Modifiés :

1. `docs/gameplay/GAMEPLAY-DECISIONS.md` (seul §9 PA-1 ajouté).
2. `docs/reviews/LOT-1L/00-README.md` (renvoi et distinction des manifestes).
3. `docs/reviews/LOT-1L/02-CONTRATS-TECHNIQUES-A-VERIFIER.md` (addendum CT-07).
4. `docs/reviews/LOT-1L/03-TRACABILITE-100-CRITERES.md` (addendum RI-14/T1K-40).

Ajoutés : `docs/reviews/LOT-1L/SHA256SUMS-CURRENT-PA1.txt`, et dans `docs/reviews/PA-1/` : `00-README.md`, `01-DECISIONS-FONCTIONNELLES.md`, `02-CAS-PREVISIONNELS.md`, `03-TRACE-ET-RESERVES.md` et le présent `04-RAPPORT-PUBLICATION.md`.

**Périmètre interdit et non modifié :** `src/`, `tests/`, `.github/`, `.claude/`, harnais, `CLAUDE.md`, MEC-0003, MEC-0004, statut global MEC-0005.

## Réserves et arrêt

- Aucun algorithme de collision, prédicat exact de contact ni ordonnanceur d'événements n'est validé. CT-07/08/10 restent à démontrer.
- Le contact statique d'une seconde unité du Joueur jamais impliquée dans une rencontre en mouvement n'est pas tranché par PA-α.
- Ce rapport décrit les contrôles de préparation. **La PR et les résultats de CI doivent être vérifiés séparément après ouverture ; leur succès n'est pas revendiqué ici.** Les contrôles locaux du dépôt par `git status` ou `git fetch` n'ont pas été exécutés : la publication passe par l'API GitHub et des vérifications de blobs/diff.
- **Arrêt à la PR brouillon.** Tout passage en revue technique, acceptation de contrat, développement ou fusion réclame une nouvelle autorisation du propriétaire.

**MEC-0005 reste globalement `MODIFICATION-PROPOSEE`, décision `reportée`, implémentation `non commencé`.**
