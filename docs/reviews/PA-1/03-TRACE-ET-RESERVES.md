# BASTION — PA-1 — Traçabilité et points techniques non tranchés

**État au 30 novembre 2026 :** huit arbitrages fonctionnels PA-1 confirmés, aucun contrat technique validé, aucune implémentation MEC-0005 commencée. Voir le [registre](../../gameplay/GAMEPLAY-DECISIONS.md) et les [décisions](01-DECISIONS-FONCTIONNELLES.md).

## Correspondances avec LOT-1L

| Référence documentaire | Scénarios PA-1 prévisionnels | Statut |
|---|---|---|
| T1K-40 | PA1-12, 13, 20, 23, 24, 32 | Scénarios descriptifs ; PA1-23 constructibilité à établir |
| T1K-41 | PA1-32, 40 | Révélation au Joueur sans synchronisation des mémoires des autres unités |
| T1K-79 | PA1-40, 46 | Vue de camp et observations individuelles à distinguer |
| T1K-90 | PA1-40, 46 | Aucune diffusion implicite aux mémoires privées |
| CT-07 | PA1-12 à 49 (selon cas) | Déclenchement, maintien et perte d'observation ; provenance des informations |
| CT-08 | PA1-12, 20, 21, 23, 24, 41–43, 49, etc. | Prédicats géométriques de contact orienté, tangences et volumes balayés |
| CT-09 / CT-10 | PA1-14 à 16, 25, 30, 33, 38, 41–43, 48, etc. | Diagonales en L, pas atomique, refus et restitution |
| CT-13 | PA1-12 à 49 | Traçabilité documentaire, sans assertion de test exécuté |

## Réserves ouvertes, à démontrer avant tout développement

1. **RI-01 :** qualifier une rencontre non bloquante comme donnée d'un résultat de pas sans introduire un événement d'interruption en cours de pas, exclu du premier incrément.
2. **RI-02/03, CT-08 :** l'enveloppe balayée qui comprend la position initiale n'établit pas à elle seule que le contact a été effectivement maintenu pendant le mouvement. La trichotomie contact à t=0 seul / maintenu / nouveau exige un prédicat et des preuves.
3. **RI-04/11 :** constructibilité de PA1-23 et limites de contact avec un corps inerte traversable, sans inventer de collision bloquante.
4. **RI-05, R4 :** inventaire des événements physiques réellement possibles au premier incrément, instants de réévaluation S11/S12, pas de scrutation permanente.
5. **RI-10 :** plusieurs bloqueurs et ordre causal du premier obstacle atteint ; l'ordre documentaire MEC-0003 étape 1 doit être confirmé pour MEC-0005. La politique n'est pas encore arbitrée.
6. **PA-α :** ne pas étendre au contact statique d'une seconde unité du Joueur jamais impliquée dans la rencontre ; sujet non tranché, hors assertions décidées.
7. **R2 :** instant et position dans la restitution du pas atomique, sans durée arbitraire ni dernière position persistante.
8. **CT-07/08/10 :** étude technique distincte à mener sur futur mandat. Les propositions CT-01..CT-13 du LOT-1L ne sont pas ratifiées.

## Historique de relecture

Relecture v1.5 : 15 constats RI-01..15 (2 majeurs, 9 mineurs, 4 observations), aucun bloquant. Relecture v1.7 : 6 mineures RJ-01..06 et 5 observations RJ-07..11, aucune bloquante/majeure. Relecture différentielle v1.8 : verdict « conforme sous réserves », une anomalie mineure RK-01 et quatre observations RK-02..05. La consolidation v1.8.1 apporte des retouches éditoriales contrôlées localement et **n'a pas fait l'objet d'une nouvelle relecture indépendante**.

Aucun test exécutable MEC-0005 n'a été exécuté au titre de PA-1. L'inscription sur GitHub n'étend pas l'acceptation fonctionnelle restreinte de LOT-1L.
