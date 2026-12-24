BASTION — LOT-1W-T4a-R1 — v1.0
1. Références

* PR : nº 56.
* Commit de référence : `6f5b9b4fea672188977e35140b453385bbee66a9`.
* Réception manuelle : 11 essais conformes sur 13.
* Écarts R1 et VIS : identification insuffisante des ripostes.

2. Correction fonctionnelle du client
Améliorer la lisibilité des échanges de tirs :

* Distinguer clairement le tir initial des ripostes.
* Identifier le tireur et la cible de chaque tir.
* Présenter les événements selon leur ordre réel de résolution.
* Rendre les ripostes identifiables pendant les animations, sans imposer la consultation du journal.
* Conserver la confidentialité des probabilités de tir ennemies.
* Préserver les comportements existants des commandes pendant les relectures.

Privilégier une solution simple, sans refonte de l'interface.
3. Inscription normative dans MEC-0008
Archiver la décision du propriétaire :

* Dans le fonctionnement définitif de Bastion, seules les unités placées en overwatch peuvent riposter.
* Cette condition s'applique aux deux camps.
* Le déclenchement de la riposte demeure automatique lorsque les conditions sont réunies.
* Les ripostes sans overwatch de T4a constituent un mécanisme provisoire destiné aux essais.
* L'activation, les coûts, la durée et les autres conditions de l'overwatch seront définis dans un mandat distinct.

Conserver le texte historique et tracer les modifications.
4. Exclusions

* Aucun changement des règles actuelles de simulation.
* Aucun rééquilibrage.
* Aucune implémentation de l'overwatch.
* Aucun changement du harnais.
* Aucun lancement de P-1 ou de T2.

5. Vérifications et livraison

* Tests de non-régression.
* Contrôle fumée du client.
* Relecture indépendante et contre-vérification des corrections éventuelles.
* Captures illustrant le nouvel affichage.
* Guide de réception actualisé pour R1 et VIS.
* Actualisation de la PR 56, maintenue en brouillon.
* CI verte sur le commit final.
* Rapport de livraison et archivage du mandat.

Arrêt après livraison, en attente de réception du propriétaire.
Aucune fusion autorisée.
