BASTION — MANDAT CORRECTIF LOT-1W-T1b-R1
Référence : PR 53, commit 6ca25c9.

1. T1B-01-B : Échap pendant une relecture termine uniquement celle-ci. Un nouvel appui exécute la commande habituelle. Inscrire cette exception dans M8-C23.
2. T1B-02-B : afficher « H1 perdu de vue — mémorisé » lors de la transition de la vision directe à la seule mémoire, sans répétition ni fuite d'information. Inscrire ce complément dans MEC-0008.
3. Vérifier la réserve technique relative à WeaponMode.DistanceProfile : reproduire le risque de mutation d'un tableau fourni au profil, puis le corriger par une copie immuable suivant le modèle ValueList. Ajouter un test de non-régression.
4. Archiver le texte intégral du mandat v1.0, à récupérer auprès de l'orchestrateur ou du propriétaire si nécessaire. Ne pas le reconstituer de mémoire.
5. Actualiser le guide de réception. Conserver le contour en tirets lilas jusqu'à réception manuelle.
6. Faire effectuer une contre-relecture indépendante ciblée de l'intégralité des corrections, sur le SHA final. Vérifier la CI et publier le bilan sur la PR 53.

Aucune autre modification fonctionnelle. Publication des corrections sur la branche de la PR 53 autorisée par validation de ce mandat. Aucune fusion. Ne pas lancer T4a.
