BASTION — LOT-1Q — Autorisation définitive d'implémentation I1
1. Autorisation
Je valide le projet de mandat I1 v1.1 du LOT-1P :
`docs/reviews/LOT-1P/05-PROJET-MANDAT-I1.md`
Version de référence :
https://github.com/mengpo1/bastion/blob/7a5996ea4f7a69bf393f961b1d93f9452b65ba16/docs/reviews/LOT-1P/05-PROJET-MANDAT-I1.md
Le présent mandat adopte ce document par référence et le complète. Il prévaut sur ses formulations incompatibles.
J'autorise le LOT-1Q et l'implémentation effective de la tranche I1 de MEC-0006.
La PR nº 36 a été fusionnée par l'orchestrateur ChatGPT.
Commit de fusion :
`7ddab28d25702a8de69292b2a68ce2117177f2ac`
MEC-0006 est désormais présente dans `main`.
Les autorisations AN-1 à AN-5 du mandat I1 sont accordées.
AN-6, concernant la fusion de la future PR d'implémentation, reste exclue.
2. Décisions complémentaires du propriétaire
T-1 — Changement de posture
Confirmer Q4.18 pour le périmètre multi-unités de Bastion.
Un ordre de marche ne provoque aucun changement automatique de posture.
Le redressement constitue une action distincte, soumise aux conditions physiques et aux ressources nécessaires.
Cette décision ne nécessite aucune implémentation du changement de posture en I1.
T-2 — Contact initial
Conserver provisoirement le comportement prévu par R5 et Q10.
Reporter son réexamen à l'intégration de la perception visuelle.
Ne pas considérer cette exception comme une règle définitive du système général de perception.
Aucun nouvel arbitrage sur ce sujet n'est nécessaire pour I1.
A-10.3 — Messages de suspension
Conserver les deux motifs techniques de suspension A-10.3 et B-3.
Utiliser pour les deux le même message destiné au joueur :
« Bataille suspendue : aucune unité jouable. »
Ne pas communiquer le motif interne de manière à révéler l'état ou l'existence d'unités adverses inconnues.
Appliquer cette décision aux vues publiques, aux événements visibles, au journal du joueur, aux tests et aux scénarios de validation manuelle.
Le moteur peut conserver les deux motifs distincts dans son état interne.
QF-1 — Ressources insuffisantes
Aligner l'énergie sur les TU.
Un pas refusé faute de TU ou d'énergie ne provoque aucune révélation par blocage.
Cette décision modifie explicitement le comportement correspondant de R1.
Consigner cette modification dans les documents normatifs applicables.
Son implémentation relève de la tranche I3, et non de I1.
3. Principes directeurs permanents
Le propriétaire a validé une approche plus globale du développement.
OXCE et Kowlting constituent les références fondamentales de Bastion et ont déjà fait l'objet d'études.
Réutiliser les études, analyses, décisions et enseignements existants.
Ne pas reprendre leurs études générales.
Effectuer une consultation complémentaire ciblée uniquement lorsqu'une information nécessaire manque.
Considérer les interactions entre les mécaniques dans leur ensemble.
Privilégier les situations courantes, les choix tactiquement significatifs, la simplicité et les incréments jouables.
Éviter les arbitrages techniques disproportionnés et les nouvelles études sans nécessité démontrée.
Les exigences de qualité, de traçabilité, de non-régression et de relecture indépendante restent applicables.
Les restrictions de propriété intellectuelle restent inchangées.
L'orchestrateur a publié ces principes dans une PR documentaire distincte :
https://github.com/mengpo1/bastion/pull/37
Ne pas modifier cette PR ni CLAUDE.md dans le LOT-1Q.
Ne pas faire de la fusion de cette PR un préalable bloquant au développement : les principes s'appliquent immédiatement par le présent mandat.
4. Préparation du mandat
Vérifier origin/main et la présence de MEC-0006 acceptée dans le registre.
Créer la branche dédiée :
`claude/lot-1q-i1-bataille-phases-selection`
Archiver le mandat I1 définitif en version 1.2 sous `docs/mandates/`.
Intégrer les décisions complémentaires ci-dessus dans le mandat et consigner leur validation explicite par le propriétaire.
L'archivage, l'indexation et les modifications normatives strictement nécessaires à ces décisions sont expressément autorisés, en complément du périmètre documentaire initial.
Préserver les versions historiques.
Ne pas ouvrir de nouveau lot préparatoire.
5. Implémentation I1
Exécuter le mandat I1 validé, conformément à MEC-0006.
Périmètre :

* état de bataille multi-unités ;
* création et validation atomiques des scénarios ;
* intégration de la classe 1 du noyau géométrique exact ;
* validation des emprises et des obstacles ;
* gestion des trois camps ;
* phases et tours ;
* récupération des TU et de l'énergie ;
* suspensions ;
* sélection des unités ;
* vues des camps et protection des informations cachées ;
* nouvelle scène Godot de bataille.

Conserver les exclusions du mandat I1 v1.1.
Ne pas implémenter la marche multi-unités, les changements de posture, les révélations physiques, la perception visuelle, les combats ou l'IA dans cette tranche.
6. Qualité et proportionnalité
Respecter les critères d'acceptation du mandat I1, adaptés aux nouvelles décisions.
Conserver les tests indépendants, les oracles existants et les contrôles du harnais.
Ne pas multiplier les tests redondants lorsque plusieurs critères peuvent être couverts par un même scénario correctement tracé.
Les détails purement techniques peuvent être résolus par les agents dans le périmètre autorisé, avec justification au rapport.
Ne pas solliciter le propriétaire pour des choix techniques sans conséquence fonctionnelle significative.
En revanche, arrêter les travaux en cas de contradiction normative non résolue, de modification de gameplay non autorisée ou de dépassement du périmètre.
7. Publication et validation
Appliquer les dispositions de publication du mandat I1.
J'autorise :

* les modifications prévues par le présent mandat ;
* les commits sur la branche dédiée ;
* le push sur cette branche ;
* l'ouverture d'une PR en brouillon.

Aucune modification directe de main.
Aucune fusion.
Aucune suppression de branche.
Aucune modification du harnais ou des workflows.
Faire procéder à une relecture indépendante et relever les résultats effectifs de la CI.
Fournir le rapport de fin de lot, le lien de la PR, le SHA du commit, les résultats des contrôles et les instructions de lancement permettant au propriétaire de tester la scène Godot.
Arrêter les travaux après publication.
Ne pas enchaîner sur I2 sans mandat distinct.
8. Objectif général
I1 doit constituer une fondation stable pour parvenir rapidement à I2, premier prototype tactique multi-unités permettant de sélectionner et déplacer plusieurs soldats.
Le développement doit désormais privilégier les résultats jouables plutôt que l'accumulation de documents préparatoires.
Commencer l'implémentation dès que les vérifications préalables sont satisfaites.
