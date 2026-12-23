BASTION — MANDAT LOT-1W-T1b v1.0

Base de référence : main, 43f1a4b.
Branche proposée : claude/lot-1w-t1b.

1. PÉRIMÈTRE

Implémenter exclusivement les règles M8-C15,
M8-C16 et M8-C23 de MEC-0008.

Respecter les sections 13 à 17 du registre
ainsi que le projet de mandat T1b existant.

2. PRÉCISION

- Profils de distance par arme et mode de tir.
- Fusil : +25 points en tir visé et +15
  en tir instantané jusqu'à 3 cases.
- Décroissance linéaire jusqu'à 0 à 6 cases.
- Borne à 100 avant le facteur d'exposition.
- Arrondi unique et calcul exact.
- Aperçu et résolution strictement concordants.
- Profil vide neutre et valeurs prolongées
  avant le premier point, conformément au
  projet de mandat.

3. MÉMOIRE

- Mémoire de phase symétrique.
- Conservation du dernier état observé.
- Aucun suivi omniscient.
- Aucune divulgation d'une mort non observée.
- Ciblage soumis à une ligne de tir dégagée.
- Distinction visuelle des unités mémorisées.
- Expiration en fin de phase, sans
  réévaluation générale de la perception.

4. RELECTURE

Appliquer M8-C23 à tous les scénarios.

- Commande clavier valide : exécution unique
  après la fin de la relecture.
- Clic sur le plateau ou un bouton :
  fin de la relecture, sans exécution,
  avec indication explicite.
- Répétitions automatiques ignorées.
- Autres comportements conservés selon M8-C23.

5. MÉTHODE

Suivre CLAUDE.md.
Paralléliser simulation, client et tests
lorsque leurs contrats le permettent.

Confier les tests d'acceptation et la relecture
indépendante à des agents distincts du développeur.

Respecter tous les critères de la section 17,
notamment les tests jumeaux de non-fuite,
les conditions d'obtention de 100 % et la
non-régression des anciens scénarios.

6. LIVRABLES

- Implémentation et tests automatisés.
- Guide de réception manuelle actualisé.
- Scénarios de vérification des trois fonctions.
- Rapport de relecture indépendante.
- Rapport de fin de lot.
- PR en brouillon avec CI verte.

7. INTERDICTIONS

Aucune modification non autorisée du gameplay,
de l'équilibrage ou du harnais.

Ne pas implémenter T4a, P-1 à P-5, T2,
la surveillance active, la caractéristique
Réactions ou le réglage de vitesse d'animation.

Aucune fusion sans autorisation distincte.

Arrêt à la livraison de T1b.
