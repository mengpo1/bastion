# Bastion — LOT-1K v0.8 — Autocontrôle local (hors dépôt)

> **Copie documentaire publiée sur une branche de proposition, non fusionnée dans `main`.** Ce fichier conserve les constats et décisions tels que préparés dans la v0.8 hors dépôt. Les références à `sources/`, `historique-*`, `temoin-v0.4/`, et aux fichiers absents du présent répertoire désignent des pièces **conservées hors dépôt et non publiées** ; aucune attestation primaire n’est déduite de ces références. La fiche MEC-0005 est proposée au registre avec décision globale **`reportée`** ; aucune implémentation n’est autorisée.


**Nature :** validations syntaxiques et textuelles de l'archive préparée, **sans indépendance de revue** et **sans lancer de test exécutable**.

- Matrice : **100 identifiants uniques et continus** (`TJ-01..TJ-28`, `T1K-29..T1K-100`) ; comptage statuts : **V=69, C=21, O=2, P=1, X=7**. Aucun de ces statuts n'est un verdict d'exécution.
- Les **17 lignes QO**, les **15 lignes A** et les **8 lignes du tableau B** du dossier v0.7 sont conservées **à l'octet** dans la v0.8 (hors notes explicatives autour de ces lignes).
- La transcription du propriétaire B et les archives sources v0.2/v0.3/v0.4 sont copiées **à l'octet** ; les six fichiers historiques v0.1 et les témoins v0.4 sont également inchangés.
- `T1K-32` passé de **V à C** : précisions techniques manquantes reconnues. Les **100 numéros** de la matrice sont conservés.
- Les fichiers v0.8 disposent d'un manifeste `SHA256SUMS.txt` calculé localement pour tous leurs fichiers ordinaires ; intégrité du ZIP et fidélité des octets ZIP ↔ dossier doivent être vérifiées après création du ZIP.
- Aucun appel GitHub avec écriture, aucune création de branche, aucun commit/push/PR, aucun test .NET/Godot ni modification de dépôt.

**Portée de la preuve :** le compte rendu utilisateur de relecture ciblée v0.7 est une source disponible dans la conversation, **pas** le fichier primaire de 224 lignes dont le SHA-256 abrégé est communiqué. Les limites E-1/E-2 restent inchangées. MEC-0005 : **reportée**.

**Archive source v0.7 (SHA-256 calculé localement) :** `d676b802f3af692a79de7f449c79e04796f16a82517bec8d657560c33f91048e`.
