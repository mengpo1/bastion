BASTION — Réorganisation du développement

Le propriétaire valide une évolution durable de la méthode de développement afin d'accélérer le projet sans diminuer la qualité du code.

1. Principes

- Privilégier les incréments jouables plutôt que les démonstrateurs techniques isolés.
- Réutiliser les études, décisions et expérimentations existantes.
- Réduire les études préparatoires, les arbitrages et la documentation sans valeur opérationnelle.
- Privilégier systématiquement la simplicité et la maintenabilité.
- Évaluer les mécaniques dans le contexte global du jeu.

2. Autonomie

Les agents disposent d'une autonomie technique élargie dans le périmètre autorisé.

Ils peuvent choisir les algorithmes, structures internes, optimisations et modalités d'implémentation, sans solliciter systématiquement le propriétaire.

Les décisions structurantes de gameplay, d'équilibrage et de direction artistique restent soumises au propriétaire.

En présence d'un blocage, poursuivre les travaux indépendants qui n'en dépendent pas.

3. Parallélisation

Lorsque les dépendances le permettent, faire travailler simultanément les agents chargés :

- de la simulation ;
- du client Godot ;
- des tests d'acceptation ;
- de la préparation des scénarios.

Définir préalablement leurs contrats d'interface et leurs périmètres respectifs.

Isoler les modifications concurrentes lorsque nécessaire.

4. Qualité

Conserver intégralement les protections du harnais et de la CI.

Adapter la profondeur des tests et des relectures aux risques réels des modifications.

Ne pas multiplier les tests, les rapports ou les contrôles redondants.

Maintenir l'indépendance des tests d'acceptation et des relectures pour les modifications sensibles.

Évaluer la qualité par la simplicité du code, sa maintenabilité, les performances, la couverture des comportements et l'absence de régressions connues.

5. Gouvernance

Préparer une modification ciblée de CLAUDE.md pour inscrire ces principes permanents et résoudre les éventuelles contradictions avec les consignes antérieures.

Préserver les protections Git, les règles de gameplay adoptées et les restrictions de propriété intellectuelle.

Ne modifier aucun script du harnais.

Soumettre cette modification dans une PR distincte, sans bloquer la préparation du prochain incrément jouable.

6. Objectif prioritaire

Après I3, orienter le développement vers un premier affrontement tactique complet et jouable.

Ne pas rechercher immédiatement l'exhaustivité des fonctionnalités.

Chaque nouvel incrément doit apporter une amélioration concrète et perceptible de l'expérience de jeu.
