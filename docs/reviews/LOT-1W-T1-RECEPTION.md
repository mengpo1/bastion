# LOT-1W — Guide de réception manuelle de T1 (macOS)

Demande du propriétaire du 15 décembre 2026 (14:17 UTC) : commandes pour récupérer et lancer la version à tester sous macOS, protocole exhaustif de réception manuelle de T1, manipulations et résultats attendus pour les six points, distinction entre les anomalies bloquantes de T1 et les limitations couvertes par `MEC-0010`. Aucune fusion, aucune modification du moteur ; T2 reste suspendu.

- **Version à tester** : la tête de la branche `claude/lot-1w-t1-combat` (PR nº 49). Le code est celui du commit `35b60accbdf9f2d00c3cb10e879a6a19bf85e325`, livré et contrôlé par la CI le 14 décembre ; les commits suivants ne touchent que `docs/reviews/` (ce guide et la correction de la procédure du rapport, section 6).
- **« Six points »** : lus comme les six points soumis au propriétaire dans le rapport du lot (`LOT-1W-T1-COMBAT.md`, « Points soumis au propriétaire ») ; ils sont traités à la section 4. Les six situations de la procédure du rapport sont aussi couvertes, avec leurs résultats exacts (section 3).
- **Origine des résultats attendus** : chaque ligne citée entre guillemets est celle du moteur, obtenue en rejouant la séquence décrite sur le scénario livré, avec sa graine, à partir de l'état initial. Ces lignes sont les mêmes dans le client, qui ne calcule rien.

## 1. Récupérer et lancer la version sous macOS

### 1.1 Prérequis

- **git** (outils en ligne de commande de Xcode : `xcode-select --install` s'il manque).
- **SDK .NET 10** : `dotnet --version` doit afficher `10.0.100` ou plus récent en 10.0 (`global.json`). Sinon, installer le SDK .NET 10 depuis le site de Microsoft, dans l'architecture du Mac (Arm64 pour une puce Apple, x64 pour Intel).
- **Godot 4.7.2 stable, édition .NET** (`Godot_mono.app`), la version épinglée par le projet. Si elle est déjà installée pour les essais précédents, passer au 1.3.
- **Accès à nuget.org** à la première compilation.

### 1.2 Installer Godot 4.7.2 .NET (seulement s'il manque)

```bash
mkdir -p ~/Downloads/godot-4.7.2 && cd ~/Downloads/godot-4.7.2
curl -fL -o Godot_v4.7.2-stable_mono_macos.universal.zip \
  https://github.com/godotengine/godot/releases/download/4.7.2-stable/Godot_v4.7.2-stable_mono_macos.universal.zip
shasum -a 512 Godot_v4.7.2-stable_mono_macos.universal.zip
# attendu :
# 0862c53d7158c7a67f745e2e46f90b68cf5343cbe8b95d6d4333c469e42ca104af9c121d1746a50e5d221a99d09d82ef7016495f8e0d09255842884ed0502795
unzip -q Godot_v4.7.2-stable_mono_macos.universal.zip
mv Godot_mono.app /Applications/
```

L'archive contient `Godot_mono.app/Contents/MacOS/Godot` (contenu et empreinte vérifiés sur l'archive officielle). Si macOS refuse d'ouvrir l'application (archive téléchargée par un navigateur) : `xattr -dr com.apple.quarantine /Applications/Godot_mono.app`.

### 1.3 Récupérer la branche et vérifier le commit

Dans un clone existant du dépôt (sinon : `git clone https://github.com/mengpo1/bastion.git ~/bastion`) :

```bash
cd ~/bastion                      # adapter au chemin du clone
git status --short                # doit être vide ; sinon, mettre de côté les modifications locales
git fetch origin
git switch --detach origin/claude/lot-1w-t1-combat
git log -1 --format='%H %s'       # SHA de la tête de la PR nº 49 (donné dans le message de livraison)
git diff --stat 35b60accbdf9f2d00c3cb10e879a6a19bf85e325 HEAD -- src tests   # doit être vide : code identique au livrable contrôlé
```

`--detach` évite tout conflit avec une branche locale du même nom ; rien n'est écrit sur le dépôt distant.

### 1.4 Compiler et lancer

```bash
export GODOT=/Applications/Godot_mono.app/Contents/MacOS/Godot
"$GODOT" --version                # doit commencer par 4.7.2.stable.mono
dotnet --version                  # 10.0.x
dotnet build src/Bastion.Client.Godot/Bastion.Client.Godot.csproj    # compilation Debug, indispensable avant le lancement
"$GODOT" --path src/Bastion.Client.Godot
```

Le prototype s'ouvre sur son scénario 1. **Appuyer sur 5** (touche « ( » d'un clavier AZERTY, sans Maj) : la scène de bataille s'ouvre. **Puis sur A** : le scénario de combat se charge. La touche A n'agit que dans la scène de bataille.

### 1.5 Contrôles automatiques facultatifs

```bash
dotnet test                       # ≈ 1 213 tests, tous réussis (2 à 8 min selon la machine)
"$GODOT" --headless --path src/Bastion.Client.Godot -- --smoke-test  # code de sortie 0, ≈ 150 s
echo $?
```

Ces deux commandes sont vérifiées sous Linux (CI et local), pas sous macOS.

## 2. Repères

### 2.1 Carte et unités au départ (touche A)

```
       0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15
   0   .  .  .  .  .  .  .  .  .  .  .  .  .  .  . N1     potager (lignes 0-1, colonnes 12-15)
   1   . P1  .  .  .  .  .  .  .  .  .  .  .  .  .  .
   2   .  .  .  .  .  .  #  #  #  .  .  .  m  m  m  m     m : muret, 1 000 mm
   3   .  .  .  .  .  .  #  #  #  .  .  .  .  .  .  .     # : ferme, 3 000 mm
   4   .  .  .  .  .  .  #  #  #  .  .  .  .  .  .  .
   5   .  . P3  .  .  .  #  #  #  .  .  .  .  . H1  .
   6   .  .  .  .  .  .  .  .  .  . c H4  .  .  .  .     c : caisse, 1 300 mm
   7   . P4  c  .  .  .  .  .  .  .  .  . H3  .  .  .
   8   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
                =  =  =  =  =  =  =  =  =  =              = : mur de clôture (arêtes sud de (3..12, 8))
   9   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .     chemin (lignes 9-11)
  10   . P2  .  .  .  .  .  .  .  .  .  .  .  .  . H2
  11   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
```

Coordonnées (colonne, ligne) ; la ligne croît vers le sud. Le survol d'une case affiche ses coordonnées.

| Unité | Case | Face | Posture | Remarque |
|---|---|---|---|---|
| P1 | (1,1) | E | debout | au nord-ouest |
| P2 | (1,10) | E | debout | sur le chemin |
| P3 | (2,5) | E | debout | à découvert ; seul à voir H3 |
| P4 | (1,7) | E | à genou | derrière la caisse (2,7) |
| H1 | (14,5) | N | debout | au sud du muret |
| H2 | (15,10) | O | debout | au bout du chemin |
| H3 | (12,7) | O | debout | dans la cour |
| H4 | (11,6) | O | debout | collé à la caisse (10,6) |
| N1 | (15,0) | S | debout | civil, Neutre, inactif, non ciblable |

Soldats : 30 PV, 60 TU, Dextérité 3, Perception 3, chargeur 10/10 et deux chargeurs de réserve de 10. Hostiles : 30 PV, 60 TU, Dextérité 2, Perception 3, mêmes munitions. Coûts : tir instantané 15 TU, tir visé 24 TU, rechargement 12 TU, debout ↔ à genou 4 TU, debout → couché 8 TU, à genou ↔ couché 4 TU, couché → debout 8 TU, un huitième de tour 1 TU, un pas debout 4 TU, un pas en reptation 8 TU. Dégâts d'un coup au but : de 6 à 18 (puissance 12 × intensité de 50 à 150 %).

### 2.2 Commandes utiles

| Commande | Effet |
|---|---|
| clic gauche sur un soldat | sélection |
| clic gauche sur une case verte (hors mode tir) | marche ; couché, reptation |
| **S** | ouvre ou ferme le mode tir du soldat sélectionné |
| **I** / **V** | tir instantané / visé (ouvre le mode tir s'il est fermé) |
| survol d'un ennemi connu, en mode tir | aperçu : panneau de droite et cartouche sous la cible (orange si le tir serait exécuté, gris sinon) |
| clic gauche sur un ennemi connu, en mode tir | tir ; le mode reste ouvert |
| **L** | rechargement |
| **S**, **Échap**, clic droit | quittent le mode tir ; **Échap** hors du mode tir revient au prototype |
| **D** / **G** / **C** | debout / à genou / couché (ferment le mode tir) |
| **Z** / **X** | pivot d'un huitième de tour à gauche / à droite (1 TU) |
| **F** puis clic sur une case | orienter le soldat vers cette case, en une seule rotation |
| **T** ou bouton « Fin de tour » | fin de la phase du Joueur ; les phases Hostile et Neutre passent |
| **R** | recrée le scénario dans son état initial, graine comprise |
| **Q** / **E** | tournent la vue (pas le soldat) ; **R** garde l'orientation de la vue |
| **Alt** (Option) maintenue | ciblage du terrain, pour viser une case masquée |
| bouton **DEBUG** | panneau de débogage |

Les lettres sont lues par leur libellé (AZERTY compris) ; les chiffres par leur position.

### 2.3 Règle de reproductibilité

- **Partir de R** avant chaque situation et suivre l'ordre indiqué.
- Seuls les tirs exécutés consomment des tirages (le jet de 1 à 100, puis l'intensité si le tir touche). Les aperçus, marches, postures, rotations et refus n'en consomment pas. Les deux camps puisent dans la même suite : un tir de plus, ou de moins, d'un côté ou de l'autre, décale tous les résultats suivants ; les lignes attendues ne valent alors plus, sans que ce soit une anomalie.
- Après R, les premiers tirages sont toujours, dans l'ordre : jet 38 (intensité 90 %), jet 1 (intensité 83 %), jet 84, jet 72…
- **Après chaque marche, attendre la fin de la relecture** (0,25 s par pas ; tant qu'elle dure, le bandeau d'événements commence par « Relecture de l'ordre de P1 : pas k sur N », ou du soldat qui marche) avant toute touche ou tout clic. Pendant la relecture, une touche ou un clic ne fait que la terminer : la commande n'est pas envoyée, sans message. *(Ajouté le 21 décembre 2026 après le retour de réception : en S5, un C pressé pendant la relecture laisse P1 debout en (12,1) ; les Hostiles tirent alors huit fois au tour 1 et les deux tirs de P1 au tour 2 touchent : « touché (tirage 17 pour 30 %), 15 de dégâts », « touché (tirage 21 pour 30 %), 11 de dégâts ». Diagnostic : `LOT-1W-T1-RETOUR-RECEPTION-ETUDES.md`, section 1. Signe le plus sûr de cette variante : l'aperçu du tir de P1 au tour 2 donne « TU restantes 31 » au lieu de 23.)*

## 3. Protocole de réception

Durée indicative : 45 à 60 minutes. Noter pour chaque étape « conforme » ou l'écart observé (grille de la section 7).

### 3.0 Non-régression rapide (5 min)

1. Prototype : touches 1 à 4, chacune charge son scénario ; R le réinitialise.
2. Touche 5 : scène de bataille. Touches 5, 6, 7, 8, 9 et 0 : chaque scénario se charge comme avant.
3. Dans le scénario 0 (ferme d'observation) : S, I, V et L ne font rien ; aucun panneau de combat n'apparaît.
4. Échap : retour au prototype ; 5 puis A pour la suite.

### 3.1 Chargement du scénario de combat (touche A)

Attendus :
- « Tour 1 — Phase du Joueur » ; P1 à P4 dessinés aux cases du 2.1 ; **seul H3 est dessiné** parmi les Hostiles, dans la cour ; H1, H2, H4 et N1 ne le sont pas.
- Panneau de combat à droite, sans chevauchement du plateau. Escouade : P1 à P4, 30/30 PV, 60 TU, chargeur 10/10, réserve 10 et 10. Ennemis connus : H3, source « vue ».
- Le survol de H3 donne son identifiant, son camp, son état, sa posture et sa source, **jamais ses points de vie**.

### 3.2 S1 — Échange à découvert (P3 contre H3)

1. **R**. Clic sur **P3**, **S**, **I**, survol de **H3** : « Tir de P3 sur H3 (tir instantané, distance 10,2 cases, exposition 14/18, chance 46 %, coût 15 TU, sans rotation) ; TU restantes 45. » ; cartouche orange.
2. **V**, survol de H3 : « … (tir visé, distance 10,2 cases, exposition 14/18, chance 58 %, coût 24 TU, sans rotation) ; TU restantes 36. » **I** pour revenir à l'instantané.
3. Clic sur H3, deux fois :
   - « P3 tire sur H3 (tir instantané, distance 10,2 cases, exposition 14/18, chance 46 %, coût 15 TU, sans rotation) : touché (tirage 38 pour 46 %), 11 de dégâts (intensité 90 %). »
   - « P3 tire sur H3 (…) : touché (tirage 1 pour 46 %), 10 de dégâts (intensité 83 %). »
   - Effets : trait jaune, étoile rouge-orangé et « touché : 11 », puis « touché : 10 ». P3 : 30 TU, chargeur 8/10. H3 reste debout ; aucun PV d'H3 n'est affiché nulle part.
4. **T**. Journal, après « phase Hostile : début. » : « Tour 1 — H3 tire sur P3 : manqué. » deux fois, sans chance affichée. Tour 2 : P3 à 30/30 PV et 60 TU ; H3 connu « vue, tir ».

### 3.3 S2 — Instantané ou visé, rechargement (P3)

1. **R**. **P3**, **S**, **V**, deux clics sur H3 : « … chance 58 % … : touché (tirage 38 pour 58 %), 11 de dégâts (intensité 90 %). » puis « … touché (tirage 1 pour 58 %), 10 de dégâts (intensité 83 %). » P3 : 12 TU, chargeur 8.
2. **I**, survol de H3 : « Tir de P3 sur H3 impossible : TU insuffisantes (tir instantané, distance 10,2 cases, exposition 14/18, chance 46 %, coût 15 TU, sans rotation). », cartouche gris. Clic sur H3 : « Tir de P3 sur H3 refusé : TU insuffisantes ; aucun coût. » ; TU et chargeur inchangés.
3. **L** : « P3 recharge : 8 → 10 cartouches ; coût : 12 TU. » P3 : 0 TU, chargeur 10/10, réserve 10 et 8.
4. **L** de nouveau : « Rechargement de P3 refusé : chargeur engagé plein ; aucun coût. »

### 3.4 S3 — Sortie du couvert et repli (P4 derrière sa caisse)

1. **R**. **P4** (à genou), **S**, survol de H3 : « Tir de P4 sur H3 impossible : aucune ligne de tir dégagée (exposition nulle) (tir instantané, distance 11,0 cases, exposition 0/18, chance 0 %, coût 15 TU, sans rotation). » Clic sur H3 : « Tir de P4 sur H3 refusé : aucune ligne de tir dégagée (exposition nulle) ; aucun coût. »
2. **D** : « P4 passe en posture debout ; coût : 4 TU, 0 d'énergie. H4 repérée (vue). » H4 apparaît derrière la caisse de la cour.
3. **S**, survol de H3 : exposition 18/18, chance 57 %, 11,0 cases. Survol de H4 : 10,0 cases, exposition 6/18, chance 20 % (25 % avec V).
4. **I**, trois clics sur H3 : touché (tirage 38 pour 57 %) 11 ; touché (tirage 1 pour 57 %) 10 ; « manqué (tirage 84 pour 57 %) ». P4 : 11 TU, chargeur 7.
5. **G** : « P4 passe en posture agenouillée ; coût : 4 TU, 0 d'énergie. H4 n'est plus visible. » P4 : 7 TU.
6. **T** : « Tour 1 — H3 tire sur P3 : manqué. » puis « Tour 1 — H3 tire sur P3 : touché, 7 de dégâts ; il lui reste 23 points de vie. » **Aucun tir sur P4**, révélé par ses tirs mais sans ligne de tir pour les Hostiles.

**Variante S3b (P4 reste debout)** : R, D, S, I, trois tirs sur H3 (mêmes résultats), puis T sans se rabaisser. Six tirs : « H1 tire sur P4 : manqué. » deux fois ; « H3 tire sur P3 : touché, 12 de dégâts ; il lui reste 18 points de vie. » ; « H3 tire sur P3 : manqué. » ; « H4 tire sur P4 : touché, 15 de dégâts ; il lui reste 15 points de vie. » ; « H4 tire sur P4 : touché, 11 de dégâts ; il lui reste 4 points de vie. » Au tour 2, H1, que personne ne voyait, est connu par « tir » ; H4 « vue, tir ».

### 3.5 S4 — Repli par la marche (P2)

1. **R**. **P2**, clic sur **(3,10)** : « P2 : Destination (3,10) atteinte. Pas exécutés : 2 ; coût : 8 TU, 4 d'énergie. Pas 2 : H2 repérée (vue). »
2. **S**, survol de H2 : 12,0 cases, exposition 18/18, 54 % (69 % avec V). **I**, deux clics sur H2 : touché (tirage 38 pour 54 %) 11, touché (tirage 1 pour 54 %) 10.
3. **S** (quitter le mode tir), clic sur **(1,10)** : « P2 : Destination (1,10) atteinte. Pas exécutés : 2 ; coût : 8 TU, 4 d'énergie. Pas 1 : H2 n'est plus visible. » P2 face à l'ouest, 14 TU.
4. **T** : seuls « Tour 1 — H3 tire sur P3 : manqué. » deux fois. **H2 ne tire pas** : la révélation de P2 a pris fin à son premier pas.

**Variante S4b (P2 reste en (3,10))** : R, étapes 1 et 2, puis T. « Tour 1 — H2 tire sur P2 : manqué. » deux fois, « Tour 1 — H3 tire sur P3 : touché, 7 de dégâts ; il lui reste 23 points de vie. », « Tour 1 — H3 tire sur P3 : manqué. »

### 3.6 S5 — Muret et progression couchée (P1, deux tours)

1. **R**. **P1**, clic sur **(12,1)** : « P1 : Marche interrompue après le pas 7 : ennemi repéré (H1). Pas exécutés : 7 ; coût : 28 TU, 14 d'énergie. Pas 2 : N1 repérée (vue). Pas 7 : H1 repérée (vue). »
2. Après la fin de la relecture, clic sur **(12,1)** de nouveau : « P1 : Destination (12,1) atteinte. Pas exécutés : 4 ; coût : 16 TU, 8 d'énergie. Pas 3 : H1 n'est plus visible. » P1 face à l'est, 16 TU.
3. **Après la fin de la relecture**, **C** : « P1 passe en posture couchée ; coût : 8 TU, 0 d'énergie. » P1 : 8 TU. Contrôle : P1 est dessiné couché et le bandeau donne ce message ; sinon, la touche a été absorbée par la relecture.
4. **T** : « Tour 1 — H3 tire sur P3 : touché, 11 de dégâts ; il lui reste 19 points de vie. » puis « … touché, 10 de dégâts ; il lui reste 9 points de vie. » **Aucun tir sur P1.**
5. Tour 2. **P1**, clic sur **(14,1)** (reptation) : « P1 : Destination (14,1) atteinte. Pas exécutés : 2 ; coût : 16 TU, 8 d'énergie. » P1 : 44 TU.
6. **Après la fin de la relecture**, **G** : « P1 passe en posture agenouillée ; coût : 4 TU, 0 d'énergie. » P1 : 40 TU.
7. **F**, puis clic sur **(14,4)** : « P1 tourne vers S, sens horaire ; coût : 2 TU. H1, H2, H4 repérées (vue). N1 n'est plus visible. » P1 : 38 TU. (Avec X deux fois, le même résultat arrive en deux messages de 1 TU.)
8. **S**, survol de H1 : « … distance 4,0 cases, exposition 9/18, chance 30 % … » ; 38 % avec V.
9. **I**, deux clics sur H1 : « manqué (tirage 84 pour 30 %) », « manqué (tirage 72 pour 30 %) ». P1 : 8 TU, chargeur 8.
10. **C** : « P1 passe en posture couchée ; coût : 4 TU, 0 d'énergie. H1, H2, H4 ne sont plus visibles. »
11. **T** : « Tour 2 — H3 tire sur P3 : touché, 7 de dégâts ; il lui reste 2 points de vie. », « Tour 2 — H3 tire sur P3 : manqué. » **Aucun tir sur P1.**

**Variante S5b (P1 reste à genou après ses deux tirs)** : étapes 1 à 9, puis T sans se recoucher. Les Hostiles visent P1 à 3/18 (11 % au visé). Huit tirs : « H1 tire sur P1 : manqué. », « H1 tire sur P1 : touché, 12 de dégâts ; il lui reste 18 points de vie. », « H2 tire sur P1 : manqué. » deux fois, « H3 tire sur P3 : touché, 12 de dégâts ; P3 est mort. », « H3 tire sur P1 : manqué. », « H4 tire sur P1 : touché, 8 de dégâts ; il lui reste 10 points de vie. », « H4 tire sur P1 : manqué. »

**Variante S5c (P1 debout derrière le muret)** : étapes 1 à 5, puis **D** (8 TU depuis le couché) au lieu de G, puis l'étape 7. Survol de H1 : exposition 18/18, 60 % en instantané, 75 % en visé. H1 voit alors P1 à 9/18 (34 % au visé), contre 3/18 (11 %) à genou.

### 3.7 S6 — Perte d'un soldat, fin de bataille

1. **R**, puis **T** quatre fois, sans autre ordre :
   - tour 1 : « H3 tire sur P3 : touché, 11 de dégâts ; il lui reste 19 points de vie. », « … touché, 10 de dégâts ; il lui reste 9 points de vie. » ;
   - tour 2 : « manqué. » deux fois ;
   - tour 3 : « touché, 7 de dégâts ; il lui reste 2 points de vie. », « manqué. » ;
   - tour 4 : « Tour 4 — H3 tire sur P3 : manqué. », « Tour 4 — H3 tire sur P3 : touché, 15 de dégâts ; P3 est mort. »
2. Attendus : le corps de P3 tombe, couché ; la bataille continue (tour 5) ; un clic sur P3 : « Sélection de P3 refusée : unité du Joueur non apte. » ; l'escouade le montre mort. Au tour 5, H3 n'est plus connu que par « tir » ; au tour 6, plus aucun ennemi n'est connu et les fins de phase passent sans tir.
3. **Partie libre jusqu'à l'issue** (facultative, non déterministe dès qu'on s'écarte des séquences) : éliminer les quatre Hostiles. Attendus : bandeau « VICTOIRE » et « Victoire : aucun Hostile n'est plus en état de combattre. » ; ensuite sélection, fin de phase, tir et rechargement refusés avec « la bataille est terminée ». Une défaite donne « DÉFAITE » et « Défaite : aucun soldat n'est plus en état de combattre. » Une piste, de R : P3 en (5,6) par la cour, puis F vers l'est : H1, H3 et H4 apparaissent ; H3 à 7,1 cases, 18/18, 60 % / 75 % ; mais H3 voit aussi P3 en entier.

### 3.8 Contrôles transverses (pendant les situations)

| Contrôle | Attendu |
|---|---|
| Non-fuite | aucune unité inconnue dessinée, nommée ou ciblable ; aucun PV ni chance d'un Hostile affiché ; un tir Hostile n'affiche que « touché » ou « manqué » et les dégâts subis |
| Civil N1 | vu par P1 au pas 2 de S5 ; en mode tir, survol : « Tir de P1 sur N1 impossible : la cible n'est pas un ennemi. » ; un clic est refusé sans coût |
| Refus | un tir ou un rechargement refusé ne change ni les TU, ni le chargeur, ni la position, ni la connaissance |
| Aperçu et résultat | distance, exposition, chance et coût du tir exécuté identiques à ceux de l'aperçu |
| Comptes | TU et chargeur du bandeau, du panneau et de l'escouade toujours égaux ; après un tir, chargeur − 1 |
| Hostiles | jamais de marche ni de changement de posture en T1 ; tirs seulement en leur phase, sur un soldat que leur camp connaît |
| Déterminisme | R, puis S1 : mêmes lignes, mêmes tirages (38, puis 1) |
| Mode tir | S, Échap et clic droit le ferment en gardant la sélection ; un clic sur le sol en mode tir ne fait rien |
| Fenêtre | le panneau ne recouvre pas le plateau ; F11 et le zoom fonctionnent comme avant |

## 4. Les six points soumis au propriétaire

| Point | Manipulation | Résultat attendu | À juger |
|---|---|---|---|
| 1. Persistance des révélations par obstruction | Aucune dans le scénario livré : il faudrait qu'un Hostile couché ait besoin de pivoter pour tirer et en soit empêché par un soldat inconnu ; les Hostiles y sont tous debout. | Non observable en jeu. La règle est vérifiée par les tests du moteur (`EndOfActivationReload_AlsoFollowsARefusedShot`, tests `ARefusedShot_…`) et par la sonde du relecteur. | La lecture littérale de M6-C12 et M7-C09 (révélation qui dure jusqu'au pas de l'unité révélée, même après la mort du révélateur) convient-elle pour T1 ? Point sensible en T2, quand les Hostiles marcheront. |
| 2. Tirs Hostiles à 0 % | Non reproductible : la plus faible chance Hostile du scénario est de 1 % en instantané, 2 % en visé. Pour voir des tirs à faible chance : variante S5b. | S5b : six tirs Hostiles à 11 % sur P1, deux au but (12 et 8 dégâts). Le moteur produit des tirs à 0 % avec d'autres caractéristiques (test `Hostiles_ShootAtZeroPercent_ObservedBehaviour`). | Un Hostile doit-il tirer quand sa chance est nulle ou très faible ? Doctrine actuelle : oui. |
| 3. Aucun tir certain (plafond 99 %) | Variante S5c : P1 debout à 4 cases d'H1, entièrement exposé, en visé. | 75 %, la meilleure chance possible d'un soldat du scénario (Dextérité 3). 99 % n'est atteint qu'avec une Dextérité de 6. | Le plafond de 99 % et les chances observées conviennent-ils ? |
| 4. « Se montrer, tirer, se cacher » sans riposte | S3 (se lever, tirer, se rabaisser), S4 (avancer, tirer, reculer), S5 (sortir à genou, tirer, se recoucher). Comparer avec S3b, S4b et S5b. | Aucun tir sur le soldat qui s'est caché ; riposte nette sur celui qui reste exposé (S3b : P4 tombe à 4 PV). | Acceptable en T1 ? Le remède relève des Hostiles mobiles (T2) et des tirs de réaction (T4), pas de T1. |
| 5. Présentation | Tout le protocole ; captures de référence dans `LOT-1W-T1-COMBAT-CAPTURES/`. | Trait du tireur (jaune ou cramoisi), étoile au but, anneau barré si manqué, texte « touché : 11 » ; cartouche sous la cible ; panneau de combat ; bandeau de fin. | Lisibilité, sobriété, emplacement du panneau ; effets provisoires à valider ou à reprendre plus tard. |
| 6. Paramètres en T2 | S1, S3b, S6 et la partie libre. | Un soldat immobile à découvert meurt en quatre phases Hostiles (S6) ; deux à trois coups au but tuent ; 60 TU donnent quatre tirs instantanés ou deux tirs visés et un rechargement. | Reconduire en T2 les valeurs d'essai de T1 (puissance 12, 30 PV, coûts, tables) ou les revoir. Décision attendue avec le mandat de T2. |

## 5. Anomalies bloquantes et limitations couvertes par `MEC-0010`

### 5.1 Anomalies bloquantes pour T1

Toute observation suivante bloque la réception :
- plantage, blocage ou fenêtre inutilisable ; régression d'un scénario 0 à 9 ou du prototype ;
- aperçu et tir exécuté en désaccord (distance, exposition, chance, coût), ou journal différent du résultat affiché ;
- TU, chargeur ou réserve faux ; tir accepté à exposition nulle, sans TU ou chargeur vide ; rechargement accepté chargeur plein ;
- ordre refusé qui modifie l'état (TU, munitions, position, connaissance) ;
- dégâts hors de 6 à 18 ; mort non annoncée, corps absent ou mal posé, unité morte qui agit ou reste sélectionnable ;
- Hostile qui marche ou change de posture ; Hostile qui tire sur un soldat que son camp ne connaît pas (par exemple sur P4 rabaissé en S3, sur P2 replié en S4, sur P1 couché en S5) ;
- révélation du tireur qui ne prend pas fin au premier pas (S4) ;
- unité inconnue dessinée, nommée ou ciblable ; PV ou chance d'un Hostile affichés ;
- civil N1 ciblable ou acteur ;
- issue non annoncée, ou commande acceptée après la fin ;
- après R, résultats différents pour la même séquence.

### 5.2 Non bloquant : limitations couvertes par `MEC-0010` (penché contrôlé, lots P-1 à P-5)

`MEC-0010` ne change rien à T1 tant que ses lots ne sont pas mandatés ; T1 se reçoit sans penché.
- **Angle de la ferme (cas A de l'étude)** : de R, P3 avance vers l'est le long de la ferme. En (3,5) : H3 à 9,2 cases, 10/18, 33 % / 42 %. En (4,5) : « P3 : Destination (4,5) atteinte. Pas exécutés : 1 ; coût : 4 TU, 2 d'énergie. Pas 1 : H3 n'est plus visible. » ; H3 voit encore P3, sans ligne de tir (0/18). En (5,5) : plus rien, dans les deux sens. Un tireur réel se pencherait au coin : c'est l'absence de penché, pas une erreur de calcul (`MEC-0010`, P-1 à P-3).
- **« Vu, aucune ligne de tir »** : une cible vue mais à exposition nulle est refusée avec « aucune ligne de tir dégagée (exposition nulle) » ; le message dédié relève de P-3 (M10-C12).
- **Riposte sur un tireur penché, Hostiles qui se penchent** : rien de cela n'existe en T1 ; les Hostiles ne se pencheront qu'en T2 (M10-C10, P-5).

### 5.3 Non bloquant : comportements attendus de T1 (règles acceptées)

- **P4 à genou derrière sa caisse (cas B de l'étude)** : œil à 1 050 mm, caisse à 1 300 mm : ni vue, ni tir ; le penché n'y changerait rien. Il faut se lever (4 TU).
- **Couché derrière le muret** : aucune ligne de tir, dans les deux sens (S5).
- **Orientation après une marche** : le soldat finit tourné dans le sens du dernier pas. Exemple : de (5,5) à (5,6), P3 regarde au sud, ne voit pas H3, qui le voit en entier (18/18) ; F vers l'est le rétablit (2 TU : H1, H3 et H4 apparaissent).
- **Vu sans être ciblable** (étude, R3) : exposition nulle malgré la vue (H3 sur P3 en (4,5)).
- **Marche interrompue** à chaque ennemi repéré ; reprendre l'ordre (S5).
- **Tirs Hostiles sans chance affichée** : choix de non-fuite.

### 5.4 Non bloquant : limites connues de T1, hors `MEC-0010`

Hostiles immobiles (T2) ; aucun tir de réaction (T4), d'où la tactique « se montrer, tirer, se cacher » ; aucune fuite ni abandon (T2) ; persistance des révélations par obstruction (point 1) ; tirs Hostiles à 0 % permis (point 2) ; plafond de 99 % (point 3) ; effets visuels et panneau provisoires (point 5).

### 5.5 Cas douteux

Un écart relève de `MEC-0010` s'il disparaîtrait en décalant l'œil d'un tireur debout ou à genou de 600 mm sur le côté, sans changer de case ; il relève de T1 s'il touche aux comptes, aux refus, à la connaissance des camps, aux dégâts ou à la concordance entre l'aperçu et le tir. En cas de doute, le noter avec la séquence exacte depuis R : elle se rejoue à l'identique.

## 6. Correction de la procédure du rapport du lot

Deux erreurs de la « Procédure de validation manuelle » de `LOT-1W-T1-COMBAT.md` sont corrigées dans ce même commit :
- **lancement** : la touche A n'agit que dans la scène de bataille ; il faut **5, puis A** ;
- **étape 5** : les expositions « environ 4/18 à genou, 9/18 debout » étaient celles de P1 vu par H1 (3/18 et 9/18), invisibles pour le joueur. L'aperçu de P1 sur H1 donne **9/18 à genou** (30 % / 38 %) et **18/18 debout** (60 % / 75 %).

## 7. Grille de retour

| Réf. | Situation | Conforme / écart | Observation |
|---|---|---|---|
| 3.0 | Non-régression | | |
| 3.1 | Chargement | | |
| 3.2 | S1 | | |
| 3.3 | S2 | | |
| 3.4 | S3 et S3b | | |
| 3.5 | S4 et S4b | | |
| 3.6 | S5, S5b, S5c | | |
| 3.7 | S6 et partie libre | | |
| 3.8 | Contrôles transverses | | |
| 4 | Points 1 à 6 : décisions ou avis | | |
