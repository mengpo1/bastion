using Bastion.Simulation.Battle;
using Bastion.Simulation.Movement;

namespace Bastion.Client;

/// <summary>
/// Scénario jouable « observation tactique » du LOT-1T (touche 0 ; contrat §3 ; mandat §10), donnée de test au sens
/// d'A-10.4 : copie identique de <c>Bastion.Simulation.Tests.Battle.ObservationScenario</c> (tests de la simulation), où
/// chaque objectif est vérifié par un oracle indépendant puis par un test d'acceptation. Le moteur valide le scénario et
/// décide de tout ; le client n'en tire aucune règle. Une ferme isolée,
/// abordée par l'ouest par une escouade de quatre soldats ; aucun adversaire n'est connu au départ, aucune déclaration :
/// tout se découvre.
/// </summary>
/// <remarks>
/// <para>
/// Plan : 16 × 12 cases de 1 500 mm (24 × 18 m). Colonne vers l'est, ligne vers le sud ; centre de la case (c, l) en
/// (1 500·c, 1 500·l) mm.
/// </para>
/// <code>
///        0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15
///    0   .  .  .  .  .  .  .  .  .  .  .  .  .  . N1  .     potager (lignes 0-1, colonnes 12-15)
///    1   . P1  .  .  .  .  .  .  .  .  .  .  .  .  . C1
///    2   .  .  .  .  .  .  #  #  #  .  .  .  m  m  m  m     m : muret du potager, 1 000 mm
///    3   .  .  .  .  .  .  #  #  #  .  .  .  .  . H4  .     # : ferme, blocs pleins de 3 000 mm
///    4   .  .  .  .  .  .  #  #  #  .  .  . H1  .  .  .
///    5   .  . P3  .  .  .  #  #  #  .  .  .  .  .  .  .
///    6   .  .  .  .  .  .  .  .  .  .  c  .  .  .  .  .     c : caisse, 1 300 mm
///    7   . P4  c  .  .  .  .  .  .  .  .  . H3  .  .  .     cour de la ferme
///    8   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
///                 =  =  =  =  =  =  =  =  =  =              = : mur de clôture (mur standard, arêtes sud de (3..12, 8))
///    9   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .     chemin (lignes 9-11)
///   10   . P2  .  .  .  .  .  .  .  .  .  .  .  .  . H2
///   11   .  .  .  .  .  .  .  .  .  .  .  .  .  .  .  .
/// </code>
/// <para>
/// Unités (profil « fantassin » du contrat §2 ; 60 TU, récupération 60, énergie 100, récupération 20) :
/// P1 (1,1) debout face à l'est, flanc nord ; P3 (2,5) debout face au nord, couvre le flanc nord ; P4 (1,7) agenouillé
/// face à l'est derrière la caisse (2,7) ; P2 (1,10) debout face à l'est, dans le chemin. H1 (12,4) sentinelle derrière la
/// ferme, face au sud ; H2 (15,10) au bout du chemin, face à l'ouest ; H3 (12,7) dans la cour, face à l'ouest ; H4 (14,3)
/// couché au pied du muret, face à l'ouest. N1 (14,0), civil conscient dans le potager, face au sud (profil « civil »,
/// mêmes valeurs que le fantassin). C1 (15,1), Hostile mort, couché dans le potager, face à l'est. Couchés, C1 et H4
/// mesurent 1 800 mm de la tête aux pieds et sont ancrés par la tête (décision du propriétaire du 12 décembre 2026) :
/// leur case est celle de la tête, et le corps s'étend sur la case arrière, (14,1) pour C1 et (15,3) pour H4, sans la
/// réserver. C1 revient ainsi en colonne 15, que les dernières observations du LOT-1T lui avaient fait quitter quand
/// son corps était centré : ancré en (14,1), il aurait les pieds à 17,85 m de P1, qui le verrait dès la création.
/// </para>
/// <para>
/// À la création, le Joueur ne voit personne : H1 est derrière la ferme, H2 hors de portée (14 cases, 21 m), H3 hors du
/// champ de P3 et masqué à P4 par sa caisse, H4 couché derrière le muret, N1 et C1 hors de portée. H3 voit déjà P3
/// (vue Hostile, non présentée au Joueur). Objectifs du contrat §3, chacun certifié dans les tests de la simulation
/// (<c>ObservationOracleTests</c>, prémisses du scénario ; <c>ObservationAcceptanceTests</c>, démonstration par l'API) ;
/// c'est aussi la procédure de validation manuelle :
/// </para>
/// <list type="number">
/// <item>P2 avance de deux pas dans le chemin, vers (3,10) : au dernier pas, H2 entre à portée et apparaît, à 17,7 m
/// (coin le plus proche), sans interruption puisque la destination est atteinte.</item>
/// <item>P1 longe le flanc nord de la ferme vers (11,1) : en (8,1), à l'angle nord-est, la zone derrière la ferme
/// s'ouvre et H1 apparaît.</item>
/// <item>Cette même marche s'interrompt après ce pas d'indice 6 : sept pas payés (28 TU, 14 d'énergie), les trois
/// suivants ne sont pas tentés.</item>
/// <item>P4, après s'être relevé, s'agenouille de nouveau derrière sa caisse : il ne voit plus H3 et H3 ne le voit plus.</item>
/// <item>P4 commence agenouillé derrière la caisse ; debout (4 TU), il voit H3 par-dessus la caisse.</item>
/// <item>P3, face au nord, ne voit rien ; tourné vers l'est (2 huitièmes, 2 TU), il découvre H3 dans la cour.</item>
/// <item>H3, vu par P4 debout, sort de la zone atteignable de P3, qui ne le voit pas (face au nord).</item>
/// <item>Pendant la marche de P1, N1 et le corps C1 apparaissent ensemble après le pas 0, à plus de 17 m, sans
/// interrompre la marche ; H4, couché derrière le muret, reste caché pendant toute la marche (il serait vu agenouillé dès
/// la colonne 7).</item>
/// </list>
/// <para>
/// Marche basse (MEC-0009, tranche U1) : le profil du fantassin porte le barème de la marche basse, de sorte que P4, à genou, se
/// déplace sans se relever (6 TU et 3 d'énergie par pas orthogonal, 9 TU et 5 par pas diagonal, contre 4 et 2, 6 et 3 debout),
/// et l'aperçu du trajet et du coût s'affiche au survol. Les situations d'essai (progression à genou, découverte
/// progressive, interruption, comparaison des coûts, aperçu avant le clic) sont certifiées par
/// <c>LowWalkScenarioTests</c> ; la procédure de validation manuelle est dans <c>docs/reviews/LOT-1U-U1-MARCHE-BASSE.md</c>.
/// </para>
/// <para>
/// Reptation (MEC-0009, tranche U2) : le profil porte aussi le barème de la reptation, de sorte qu'un fantassin couché se
/// déplace dans les huit directions sans tourner ni se relever (8 TU et 4 d'énergie par pas orthogonal vers l'avant ou
/// l'avant-oblique, 12 TU et 6 en diagonale ; 10 TU et 5, 15 TU et 8 pour les pas latéraux, arrière-obliques et vers
/// l'arrière). La carte, les unités et l'abri de P4 sont inchangés. Les situations d'essai (avance, recul, pas latéral et
/// oblique, progression à couvert, orientation conservée, jambes bloquées, découverte) sont certifiées par
/// <c>CrawlScenarioTests</c> ; la procédure de validation manuelle est dans <c>docs/reviews/LOT-1U-U2-REPTATION.md</c>.
/// </para>
/// </remarks>
internal static class ObservationScenario
{
    /// <summary>Hauteur d'une caisse (contrat §2) : masque un personnage agenouillé à distance, pas un personnage debout.</summary>
    public const int CrateHeightMm = 1300;

    /// <summary>Hauteur d'un muret (contrat §2) : masque un personnage couché.</summary>
    public const int LowWallHeightMm = 1000;

    /// <summary>Profil « fantassin » du contrat §2 (données expérimentales, configurables, non définitives).</summary>
    public static UnitProfile Infantry { get; } = Profile("fantassin");

    /// <summary>Profil du civil : mêmes valeurs que le fantassin ; seul le nom change.</summary>
    public static UnitProfile Civilian { get; } = Profile("civil");

    /// <summary>
    /// Largeur × profondeur × hauteur (A8) : debout 600 × 600 × 1 800, yeux 1 650 ; agenouillé 600 × 600 × 1 200, yeux
    /// 1 050 ; couché 600 × 1 800 × 500, le corps dans le sens de l'orientation (proposition expérimentale confirmée par
    /// le propriétaire le 12 décembre 2026, dernières observations du LOT-1T, §1), ancré par la tête : centre du volume
    /// 750 mm derrière le centre de la case (décision du propriétaire du 12 décembre 2026) ; yeux 350, 750 mm devant le
    /// centre du volume (§2), donc au centre de la case ; champ 90° ; portée 18 000 mm ; 1 TU par huitième de tour ;
    /// debout ↔ agenouillé 4 TU, agenouillé ↔ couché 4 TU, debout ↔ couché 8 TU, sans énergie ; marche basse (MEC-0009, U1) :
    /// 6 TU et 3 d'énergie par pas orthogonal, 9 TU et 5 d'énergie par pas diagonal sur terrain normal (valeurs
    /// expérimentales de la section 4 de la fiche), contre 4 TU et 2 d'énergie, 6 TU et 3 d'énergie debout ; reptation
    /// (MEC-0009, U2) : vers l'avant et l'avant-oblique, 8 TU et 4 d'énergie par pas orthogonal, 12 TU et 6 en diagonale ;
    /// latéral, arrière-oblique et arrière, 10 TU et 5, 15 TU et 8 (section 4 de la fiche).
    /// </summary>
    /// <remarks>
    /// Debout et agenouillé, les yeux restent sur l'axe du centre. Couché, le volume de 1 800 mm représente le corps de
    /// la tête aux pieds, la tête du côté de la face : les yeux sont à environ 150 mm en arrière de l'avant du volume
    /// (dessus du crâne), soit 750 mm devant le centre du volume, sans décalage latéral. Le volume étant ancré 750 mm
    /// en arrière, les yeux tombent au centre de la case, à la verticale des yeux debout et agenouillé, et le client
    /// dessine la tête à cet endroit. Orienté selon un axe, le corps ne dépasse pas devant sa case : il en couvre
    /// 900 mm et autant de la case arrière, qu'il ne réserve pas (collisions, contacts et vue suivent le volume réel).
    /// Valeurs expérimentales, cohérentes avec cette morphologie, et non des constantes universelles.
    /// </remarks>
    public static UnitProfile Profile(string typeName) =>
        new(
            typeName,
            new PostureShape(new UnitBody(600m, 600m, 1800m), 1650),
            new PostureShape(new UnitBody(600m, 600m, 1200m), 1050),
            new PostureShape(new UnitBody(600m, 1800m, 500m, -750m), 350, 750),
            FieldOfViewDegrees: 90,
            ViewRangeMm: 18000,
            RotationTuPerEighth: 1,
            new PostureCosts(
                StandingToKneeling: new StepCost(4, 0),
                KneelingToStanding: new StepCost(4, 0),
                StandingToProne: new StepCost(8, 0),
                ProneToStanding: new StepCost(8, 0),
                KneelingToProne: new StepCost(4, 0),
                ProneToKneeling: new StepCost(4, 0)),
            KneelingWalk: new MovementRules(6, 3, 1.5m),
            ProneCrawl: new CrawlRules(new MovementRules(8, 4, 1.5m), new MovementRules(10, 5, 1.5m)));

    /// <summary>Carte de 16 × 12 cases de 1 500 mm : ferme, mur de clôture, caisses et muret du potager.</summary>
    public static TacticalMap Map()
    {
        var builder = new TacticalMapBuilder(16, 12, 1500m);

        // Ferme : blocs pleins, hauteur pleine (3 000 mm), colonnes 6 à 8, lignes 2 à 5.
        for (int column = 6; column <= 8; column++)
        {
            for (int row = 2; row <= 5; row++)
            {
                builder.Block(new GridPosition(column, row));
            }
        }

        // Mur de clôture entre la cour (ligne 8) et le chemin (ligne 9), colonnes 3 à 12.
        for (int column = 3; column <= 12; column++)
        {
            builder.AddWall(new GridPosition(column, 8), Direction.S, WallType.Standard);
        }

        // Caisses : celle de P4, à l'entrée de la cour, et une autre dans la cour.
        builder.Block(new GridPosition(2, 7), CrateHeightMm);
        builder.Block(new GridPosition(10, 6), CrateHeightMm);

        // Muret sud du potager, colonnes 12 à 15.
        for (int column = 12; column <= 15; column++)
        {
            builder.Block(new GridPosition(column, 2), LowWallHeightMm);
        }

        return builder.Build();
    }

    /// <summary>Unités du scénario, dans l'ordre du plan.</summary>
    public static BattleUnitSetup[] Units() =>
    [
        Unit("P1", Side.Player, 1, 1, Direction.E),
        Unit("P2", Side.Player, 1, 10, Direction.E),
        Unit("P3", Side.Player, 2, 5, Direction.N),
        Unit("P4", Side.Player, 1, 7, Direction.E, Posture.Kneeling),
        Unit("H1", Side.Hostile, 12, 4, Direction.S),
        Unit("H2", Side.Hostile, 15, 10, Direction.W),
        Unit("H3", Side.Hostile, 12, 7, Direction.W),
        Unit("H4", Side.Hostile, 14, 3, Direction.W, Posture.Prone),
        Unit("N1", Side.Neutral, 14, 0, Direction.S, profile: Civilian),
        Unit("C1", Side.Hostile, 15, 1, Direction.E, Posture.Prone, UnitCondition.Dead),
    ];

    /// <summary>
    /// Scénario complet : barème initial de MEC-0003, aucune déclaration, aucun terrain inconnu ; relations « non
    /// décidée » (QO-14), comme les autres scénarios du client.
    /// </summary>
    public static BattleScenario Build() =>
        new(Map(), Units(), new SideRelations("non décidée", "non décidée", "non décidée"), [], [], MovementRules.Initial);

    private static BattleUnitSetup Unit(
        string id,
        Side side,
        int column,
        int row,
        Direction orientation,
        Posture posture = Posture.Standing,
        UnitCondition condition = UnitCondition.ConsciousFit,
        UnitProfile? profile = null)
    {
        UnitProfile chosen = profile ?? Infantry;
        bool conscious = condition is UnitCondition.ConsciousFit or UnitCondition.ConsciousUnfit;
        UnitResources resources = conscious ? new UnitResources(60, 60, 100, 20, 60, 100) : new UnitResources(60, 60, 100, 20, 0, 0);
        return new BattleUnitSetup(
            new UnitId(id), side, condition, posture, new GridPosition(column, row), orientation, chosen.ShapeOf(posture).Body, resources, chosen);
    }
}
