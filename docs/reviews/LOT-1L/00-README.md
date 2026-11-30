# BASTION — LOT-1L — Publication documentaire de la validation fonctionnelle restreinte

**Historique de publication :** pièces proposées initialement dans la PR GitHub **brouillon** #31, sous `docs/reviews/LOT-1L/`. La fusion éventuelle nécessite une décision **distincte** du propriétaire ; ce README ne préjuge pas de son état ultérieur.

**Décision du propriétaire — 29 novembre 2026 :** validation **fonctionnelle du seul premier incrément de MEC-0005**, dans le périmètre du cadrage LOT-1L. Publication documentaire séparément autorisée dans une branche dédiée ; **aucune fusion ni implémentation autorisée** par le mandat de publication.

**Statut inchangé de MEC-0005 global :** `MODIFICATION-PROPOSEE` ; décision **`reportée`** ; implémentation **`non commencé`**. Seule la sous-décision fonctionnelle restreinte est consignée. Le contenu fonctionnel exclu, les solutions techniques proposées et l'acceptation globale ne sont **pas** validés.

## Pièces comprises dans cette publication

- [`01-FICHE-ACCEPTATION-RESTREINTE-PROPOSEE.md`](01-FICHE-ACCEPTATION-RESTREINTE-PROPOSEE.md) : formulation de la validation et limites fonctionnelles, **projet d'addendum**.
- [`02-CONTRATS-TECHNIQUES-A-VERIFIER.md`](02-CONTRATS-TECHNIQUES-A-VERIFIER.md) : **13 contrats candidats**, non acceptés.
- [`03-TRACABILITE-100-CRITERES.md`](03-TRACABILITE-100-CRITERES.md) : **100 critères documentaires** (69 V / 21 C / 2 O / 7 X / 1 P), **aucun test exécuté**.
- [`04-RISQUES-ET-POINTS-OUVERTS.md`](04-RISQUES-ET-POINTS-OUVERTS.md) : points à démontrer et sujets exclus.
- [`05-MANDAT-REVUE-INDEPENDANTE-PROPOSE.md`](05-MANDAT-REVUE-INDEPENDANTE-PROPOSE.md) : texte du **mandat initialement proposé** ; une relecture distincte de la PR #31 a ensuite été réalisée le 29 novembre 2026 (rapport indépendant hors dépôt, SHA-256 `ee22b6eea9d973bf92f11d74823b60e6b7a95a4daf96207633cf370d67ca6e42`).
- [`06-AUTOCONTROLE-ET-PROVENANCE.md`](06-AUTOCONTROLE-ET-PROVENANCE.md) : autocontrôles **historiques du dossier source**, non tests du moteur.
- [`SHA256SUMS-LOT-1L.txt`](SHA256SUMS-LOT-1L.txt) : empreintes des copies documentaires proposées pour publication.

La sous-décision est proposée comme [addendum MEC-0005 dans le registre](../../gameplay/GAMEPLAY-DECISIONS.md). Elle ne remplace aucune disposition préexistante et ne change pas les statuts globaux.

## Provenance et restrictions de diffusion

Le dossier initial `BASTION-LOT-1L-ACCEPTATION-RESTREINTE-HORS-DEPOT.zip` (SHA-256 `51ba55eb0f22d8f69c5073cc6dfbd7b3efbc53f2440d772d6cb73fae7d49e225`) fut préparé **hors dépôt**. Les copies de cette publication portent un bandeau explicatif et certaines corrections purement éditoriales qui ne changent pas les règles. Les sources brutes, les archives ZIP, `sources/` et les transcriptions privées ne sont **pas** publiées.

Les références vers des sources privées ou historiques dans ces documents sont des indications de provenance, pas des liens publics ni des preuves primaires reconstituées. `docs/reviews/LOT-1K/` documente les arbitrages précédents ; son historique reste inchangé.

**Ce dossier ne contient aucune modification de code, de tests exécutables, de MEC-0003/MEC-0004 ou du harnais. L’autorisation de publication documentaire **n’autorise pas la fusion ni l’implémentation** ; toute fusion est une décision séparée.**
 
## Publication complémentaire du 30 novembre 2026 — PA-1

Les huit arbitrages fonctionnels PA-1 ont été préparés dans un [dossier documentaire distinct](../PA-1/00-README.md), **postérieur à la livraison historique PR #31**. Ils ne modifient ni la portée fonctionnelle limitée de LOT-1L, ni les statuts globaux MEC-0005, ni les contrats CT-07/08/10 encore non démontrés.

**Manifestes :** `SHA256SUMS-LOT-1L.txt` reste le témoin historique **des fichiers tels qu'ils étaient dans `main` au commit `f038c603a2280374e79795f9d2d81dab983146ef`**. Il n'est **pas** un manifeste valide des copies courantes de `00-`, `02-` et `03-` après cette PR. Pour le contenu documentaire courant, consulter [SHA256SUMS-CURRENT-PA1.txt](SHA256SUMS-CURRENT-PA1.txt) et effectuer son contrôle dans ce répertoire. Ne pas modifier le manifeste historique ni les fiches de provenance d'origine.
