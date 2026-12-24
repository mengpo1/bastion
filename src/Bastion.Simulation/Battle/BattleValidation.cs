using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Battle;

/// <summary>
/// Validation atomique d'un scénario (M6-C01, A-10.6, CT-02) : toutes les erreurs sont collectées avant toute
/// création ; un scénario qui en compte au moins une ne produit aucun état. Les exceptions sont réservées aux
/// arguments nuls.
/// </summary>
/// <remarks>
/// Un contrôle qui suppose une donnée valide n'est fait que si elle l'est : l'emprise n'est comparée à la carte que si
/// la case est sur la carte et franchissable, comme dans <c>MovementModel.CreateState</c>, et si l'orientation est
/// connue ; deux unités ne sont comparées entre elles que si leur état est connu et conscient, leur orientation
/// connue et leur case sur la carte.
/// </remarks>
internal static class BattleValidation
{
    internal static BattleCreation Create(BattleScenario scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        TacticalMap map = scenario.Map ?? throw new ArgumentNullException(nameof(scenario), "Le scénario doit avoir une carte.");
        SideRelations relations = scenario.Relations
            ?? throw new ArgumentNullException(nameof(scenario), "Le scénario doit donner les relations entre les camps.");
        IReadOnlyList<BattleUnitSetup> units = RequireElements(scenario.Units, "unités");
        IReadOnlyList<DeclaredKnowledge> declarations = RequireElements(scenario.DeclaredKnowledge, "connaissances déclarées");
        IReadOnlyList<UnknownFixedTerrain> unknownTerrain = RequireElements(scenario.UnknownFixedTerrain, "terrains inconnus");
        foreach (BattleUnitSetup unit in units)
        {
            if (unit.Body is null || unit.Resources is null)
            {
                throw new ArgumentException($"L'unité « {unit.Id} » doit avoir une emprise et des ressources.", nameof(scenario));
            }

            if (unit.Profile is UnitProfile profile
                && (profile.Standing?.Body is null || profile.Kneeling?.Body is null || profile.Prone?.Body is null || profile.PostureCosts is null))
            {
                throw new ArgumentException(
                    $"Le profil de l'unité « {unit.Id} » doit donner un volume pour chaque posture et les coûts des transitions.",
                    nameof(scenario));
            }
        }

        var errors = new List<BattleSetupError>();
        CheckIdentifiers(units, errors);
        foreach (BattleUnitSetup unit in units)
        {
            CheckEnumerations(unit, errors);
            CheckResources(unit, errors);
            CheckProfile(unit, errors);
            CheckLean(unit, scenario.Combat is not null, errors);
        }

        CheckPlacements(map, units, scenario.Combat is not null, errors);
        CheckOverlaps(map, units, scenario.Combat is not null, errors);
        CheckUnknownTerrain(unknownTerrain, errors);
        CheckDeclarations(units, declarations, errors);
        CheckRelations(relations, errors);
        CheckCombat(scenario.Combat, units, errors);

        if (errors.Count > 0)
        {
            errors.Sort(CompareErrors);
            return new BattleCreation(null, new ValueList<BattleSetupError>(errors));
        }

        var battleUnits = new ValueList<BattleUnit>(units.Select(BattleUnit.From).OrderBy(unit => unit.Id));
        var orderedDeclarations = new ValueList<DeclaredKnowledge>(
            declarations.OrderBy(declaration => declaration.Observer).ThenBy(declaration => declaration.Unit));
        var state = new BattleState(
            map,
            relations,
            battleUnits,
            orderedDeclarations,
            scenario.MovementRules,
            1,
            Side.Player,
            BattleStatus.Created,
            null,
            scenario.Combat is CombatSettings combat ? CombatState.Start(combat) : null);
        return new BattleCreation(state, new ValueList<BattleSetupError>([]));
    }

    private static IReadOnlyList<T> RequireElements<T>(IReadOnlyList<T>? list, string what)
        where T : class
    {
        if (list is null)
        {
            throw new ArgumentNullException("scenario", $"La liste des {what} du scénario est nulle.");
        }

        if (list.Any(element => element is null))
        {
            throw new ArgumentException($"La liste des {what} du scénario contient un élément nul.", "scenario");
        }

        return list;
    }

    /// <summary>Identifiants vides ou blancs, puis identifiants portés par plusieurs unités (A-10.6, TJ-27).</summary>
    private static void CheckIdentifiers(IReadOnlyList<BattleUnitSetup> units, List<BattleSetupError> errors)
    {
        foreach (BattleUnitSetup unit in units.Where(unit => string.IsNullOrWhiteSpace(unit.Id.Value)))
        {
            errors.Add(Error(
                BattleSetupErrorCode.EmptyUnitId,
                $"Identifiant d'unité vide ou blanc : « {unit.Id} », unité placée en {unit.Position}.",
                unit.Id));
        }

        IEnumerable<IGrouping<UnitId, BattleUnitSetup>> duplicates = units
            .Where(unit => !string.IsNullOrWhiteSpace(unit.Id.Value))
            .GroupBy(unit => unit.Id)
            .Where(group => group.Count() > 1);
        foreach (IGrouping<UnitId, BattleUnitSetup> group in duplicates)
        {
            errors.Add(Error(
                BattleSetupErrorCode.DuplicateUnitId,
                $"L'identifiant « {group.Key} » est porté par {group.Count()} unités : chaque unité doit avoir un identifiant unique.",
                group.Key));
        }
    }

    private static void CheckEnumerations(BattleUnitSetup unit, List<BattleSetupError> errors)
    {
        if (!Enum.IsDefined(unit.Side))
        {
            errors.Add(Error(BattleSetupErrorCode.UnknownSide, $"Unité « {unit.Id} » : camp inconnu ({(int)unit.Side}).", unit.Id));
        }

        if (!Enum.IsDefined(unit.Condition))
        {
            errors.Add(Error(BattleSetupErrorCode.UnknownCondition, $"Unité « {unit.Id} » : état tactique inconnu ({(int)unit.Condition}).", unit.Id));
        }

        if (!Enum.IsDefined(unit.Posture))
        {
            errors.Add(Error(BattleSetupErrorCode.UnknownPosture, $"Unité « {unit.Id} » : posture inconnue ({(int)unit.Posture}).", unit.Id));
        }

        if (!Enum.IsDefined(unit.Orientation))
        {
            errors.Add(Error(
                BattleSetupErrorCode.UnknownOrientation,
                $"Unité « {unit.Id} » : orientation inconnue ({(int)unit.Orientation}) ; l'une des huit directions est attendue.",
                unit.Id));
        }
    }

    /// <summary>Paramètres et soldes de ressources, contrôlés comme dans MEC-0004 §3.2, sans écrêtage (T1K-34, T1K-83).</summary>
    private static void CheckResources(BattleUnitSetup unit, List<BattleSetupError> errors)
    {
        UnitResources resources = unit.Resources;
        var parameters = new List<string>();
        if (resources.MaxTu <= 0)
        {
            parameters.Add($"plafond de TU {resources.MaxTu} (strictement positif attendu)");
        }

        if (resources.TuRecovery < 0)
        {
            parameters.Add($"récupération de TU {resources.TuRecovery} (positive ou nulle attendue)");
        }

        if (resources.MaxEnergy <= 0)
        {
            parameters.Add($"plafond d'énergie {resources.MaxEnergy} (strictement positif attendu)");
        }

        if (resources.EnergyRecovery < 0)
        {
            parameters.Add($"récupération d'énergie {resources.EnergyRecovery} (positive ou nulle attendue)");
        }

        if (parameters.Count > 0)
        {
            errors.Add(Error(
                BattleSetupErrorCode.InvalidResourceParameter,
                $"Unité « {unit.Id} » : paramètres de ressources invalides : {string.Join(" ; ", parameters)} (MEC-0004, §3.2).",
                unit.Id));
        }

        var balances = new List<string>();
        if (resources.Tu < 0 || resources.Tu > resources.MaxTu)
        {
            balances.Add($"{resources.Tu} TU pour un plafond de {resources.MaxTu}");
        }

        if (resources.Energy < 0 || resources.Energy > resources.MaxEnergy)
        {
            balances.Add($"{resources.Energy} d'énergie pour un plafond de {resources.MaxEnergy}");
        }

        if (balances.Count > 0)
        {
            errors.Add(Error(
                BattleSetupErrorCode.ResourceOutOfBounds,
                $"Unité « {unit.Id} » : soldes hors des bornes, sans écrêtage : {string.Join(" ; ", balances)}. "
                + "Chaque solde doit être compris entre 0 et son plafond (MEC-0004, §3.2).",
                unit.Id));
        }
    }

    /// <summary>
    /// Profil (MEC-0007, M7-C01), s'il y en a un : une erreur <see cref="BattleSetupErrorCode.InvalidProfile"/> qui liste
    /// tous ses défauts (nom vide ou blanc ; yeux hors de 1 à la hauteur du volume, ou décalés hors de l'intérieur strict de
    /// l'emprise horizontale (2 × |avant| &lt; profondeur, 2 × |latéral| &lt; largeur), pour chaque posture ; champ autre que
    /// 90, 180, 270 ou 360 degrés ; paramètres de penché, <see cref="LeanDefects"/> ; portée, coût de rotation, TU ou énergie
    /// d'une transition négatifs), puis une erreur
    /// <see cref="BattleSetupErrorCode.BodyInconsistentWithProfile"/> si l'emprise de l'unité n'est pas le volume du
    /// profil pour sa posture (contrôlée seulement pour une posture connue). Une unité sans profil n'est pas contrôlée.
    /// </summary>
    private static void CheckProfile(BattleUnitSetup unit, List<BattleSetupError> errors)
    {
        if (unit.Profile is not UnitProfile profile)
        {
            return;
        }

        var defects = new List<string>();
        if (string.IsNullOrWhiteSpace(profile.TypeName))
        {
            defects.Add("nom de type vide ou blanc");
        }

        foreach (Posture posture in Enum.GetValues<Posture>())
        {
            PostureShape shape = profile.ShapeOf(posture);
            if (shape.EyeHeightMm < 1 || shape.EyeHeightMm > shape.Body.HeightMm)
            {
                defects.Add($"yeux à {shape.EyeHeightMm} mm en posture {BattleRules.Label(posture)} "
                    + $"(de 1 à {shape.Body.HeightMm} mm, hauteur du volume, attendus)");
            }

            // L'œil reste strictement dans l'emprise horizontale, donc dans le volume de l'unité : jamais dans un obstacle
            // fixe ni de l'autre côté d'un mur, puisque l'emprise n'en chevauche aucun (mandat LOT-1T v1.1, §4).
            if (2 * Math.Abs((long)shape.EyeForwardMm) >= shape.Body.DepthMm || 2 * Math.Abs((long)shape.EyeLateralMm) >= shape.Body.WidthMm)
            {
                defects.Add($"yeux décalés de {shape.EyeForwardMm} mm vers l'avant et de {shape.EyeLateralMm} mm vers la droite en "
                    + $"posture {BattleRules.Label(posture)} (strictement à l'intérieur de l'emprise de {shape.Body.WidthMm} × "
                    + $"{shape.Body.DepthMm} mm, largeur × profondeur, attendus)");
            }

            defects.AddRange(LeanDefects(shape, posture).Select(defect => $"penché en posture {BattleRules.Label(posture)} : {defect}"));
        }

        if (profile.FieldOfViewDegrees is not (90 or 180 or 270 or 360))
        {
            defects.Add($"champ de vision de {profile.FieldOfViewDegrees}° (90, 180, 270 ou 360 attendu)");
        }

        if (profile.ViewRangeMm < 0)
        {
            defects.Add($"portée de {profile.ViewRangeMm} mm (positive ou nulle attendue)");
        }

        if (profile.RotationTuPerEighth < 0)
        {
            defects.Add($"coût de rotation de {profile.RotationTuPerEighth} TU par huitième de tour (positif ou nul attendu)");
        }

        foreach (Posture from in Enum.GetValues<Posture>())
        {
            foreach (Posture to in Enum.GetValues<Posture>().Where(to => to != from))
            {
                StepCost cost = profile.PostureCosts.Of(from, to);
                if (cost.Tu < 0 || cost.Energy < 0)
                {
                    defects.Add($"transition {BattleRules.Label(from)} → {BattleRules.Label(to)} à {cost.Tu} TU et {cost.Energy} "
                        + "d'énergie (coûts positifs ou nuls attendus)");
                }
            }
        }

        if (defects.Count > 0)
        {
            errors.Add(Error(
                BattleSetupErrorCode.InvalidProfile,
                $"Unité « {unit.Id} » : profil « {profile.TypeName} » invalide : {string.Join(" ; ", defects)}.",
                unit.Id));
        }

        if (Enum.IsDefined(unit.Posture) && profile.ShapeOf(unit.Posture).Body != unit.Body)
        {
            UnitBody expected = profile.ShapeOf(unit.Posture).Body;
            errors.Add(Error(
                BattleSetupErrorCode.BodyInconsistentWithProfile,
                $"Unité « {unit.Id} » : son emprise de {unit.Body.WidthMm} × {unit.Body.DepthMm} × {unit.Body.HeightMm} mm "
                + $"n'est pas le volume de son profil en posture {BattleRules.Label(unit.Posture)} "
                + $"({expected.WidthMm} × {expected.DepthMm} × {expected.HeightMm} mm).",
                unit.Id));
        }
    }

    /// <summary>
    /// Défauts des paramètres de penché d'une posture (<c>MEC-0010</c>, M10-C01 à M10-C03) ; aucun sans paramètres. Le contrôle
    /// d'intériorité de l'œil (M7-C01) s'étend au volume composite : l'œil penché, d'un côté comme de l'autre, est strictement
    /// dans l'emprise d'une partie du volume à sa hauteur (les deux au bas exact de la partie haute). Les deux parties doivent se
    /// recouvrir en plan : l'emprise d'un seul tenant garantit, comme au neutre, que l'œil n'est jamais au-delà d'un obstacle
    /// qu'elle ne chevauche pas. Le débord hors de la case n'est pas un défaut (M10-I06 est un critère des paramètres).
    /// </summary>
    private static List<string> LeanDefects(PostureShape shape, Posture posture)
    {
        var defects = new List<string>();
        if (shape.Lean is not LeanShape lean)
        {
            return defects;
        }

        if (posture == Posture.Prone)
        {
            defects.Add("une unité couchée est toujours neutre (aucun paramètre attendu)");
            return defects;
        }

        if (lean.EyeLateralMm < 1 || lean.UpperWidthMm < 1 || lean.UpperDepthMm < 1 || lean.UpperLateralMm < 1)
        {
            defects.Add($"amplitude de l'œil {lean.EyeLateralMm} mm, partie haute de {lean.UpperWidthMm} × {lean.UpperDepthMm} mm décalée de "
                + $"{lean.UpperLateralMm} mm (valeurs strictement positives attendues)");
        }

        if (lean.UpperBottomMm < 1 || lean.UpperBottomMm >= shape.Body.HeightMm)
        {
            defects.Add($"bas de la partie haute à {lean.UpperBottomMm} mm (de 1 à {shape.Body.HeightMm - 1} mm attendus)");
        }

        if (defects.Count > 0)
        {
            return defects;
        }

        if (2L * lean.UpperLateralMm >= (long)lean.UpperWidthMm + shape.Body.WidthMm)
        {
            defects.Add($"partie haute de {lean.UpperWidthMm} mm de large décalée de {lean.UpperLateralMm} mm, sans recouvrement en plan avec la "
                + $"partie basse de {shape.Body.WidthMm} mm de large");
        }

        foreach (int side in new[] { -1, 1 })
        {
            long lateral = shape.EyeLateralMm + ((long)side * lean.EyeLateralMm);
            bool inUpper = shape.EyeHeightMm >= lean.UpperBottomMm
                && Inside(lateral - ((long)side * lean.UpperLateralMm), lean.UpperWidthMm)
                && Inside(shape.EyeForwardMm, lean.UpperDepthMm);
            bool inLower = shape.EyeHeightMm <= lean.UpperBottomMm
                && Inside(lateral, shape.Body.WidthMm)
                && Inside(shape.EyeForwardMm, shape.Body.DepthMm);
            if (!inUpper && !inLower)
            {
                defects.Add($"œil penché à {(side < 0 ? "gauche" : "droite")}, à {lateral} mm de l'axe, hors de l'intérieur strict du volume penché");
            }
        }

        return defects;

        static bool Inside(long offsetMm, int widthMm) => 2 * Math.Abs(offsetMm) < widthMm;
    }

    /// <summary>
    /// Raison pour laquelle l'unité ne peut pas être penchée comme son scénario la décrit (<c>MEC-0010</c>, M10-C01), ou
    /// <c>null</c> : neutre, ou penchée debout ou à genou, consciente, du Joueur ou Hostile, avec les paramètres de penché de sa
    /// posture, dans un scénario de combat.
    /// </summary>
    private static string? LeanDefect(BattleUnitSetup unit, bool combat) =>
        unit.Lean == Lean.None ? null
        : !Enum.IsDefined(unit.Lean) ? $"état de penché inconnu ({(int)unit.Lean})"
        : unit.Posture is not (Posture.Standing or Posture.Kneeling) ? "une unité penchée doit être debout ou à genou"
        : unit.Profile?.ShapeOf(unit.Posture).Lean is null ? "son profil n'a pas de paramètres de penché dans sa posture"
        : !unit.Condition.IsConscious() ? "une unité penchée doit être consciente"
        : unit.Side == Side.Neutral ? "une unité Neutre ne se penche pas"
        : !combat ? "le penché n'existe que dans un scénario de combat"
        : null;

    private static void CheckLean(BattleUnitSetup unit, bool combat, List<BattleSetupError> errors)
    {
        if (LeanDefect(unit, combat) is string defect)
        {
            errors.Add(Error(BattleSetupErrorCode.InvalidLean, $"Unité « {unit.Id} » : penché invalide : {defect}.", unit.Id));
        }
    }

    /// <summary>
    /// Géométrie de l'unité décrite, pour les contrôles de place : volume réel si son penché, ses paramètres et son volume sont
    /// cohérents, volume neutre sinon (l'incohérence a sa propre erreur).
    /// </summary>
    private static BodyGeometry GeometryOf(BattleUnitSetup unit, bool combat, int cellWidthMm)
    {
        bool leaned = LeanDefect(unit, combat) is null
            && (unit.Lean == Lean.None
                || (unit.Body == unit.Profile!.ShapeOf(unit.Posture).Body
                    && LeanDefects(unit.Profile.ShapeOf(unit.Posture), unit.Posture).Count == 0));
        return BodyGeometry.Of(BattleUnit.From(unit with { Lean = leaned ? unit.Lean : Lean.None, Combat = null }), cellWidthMm);
    }

    /// <summary>
    /// Case et emprise au repos contre la carte, par le code de MEC-0003 appelé sans modification
    /// (<c>StepGeometry.RestIsFree</c>), une instance par emprise distincte (A-3, CT-12).
    /// </summary>
    private static void CheckPlacements(TacticalMap map, IReadOnlyList<BattleUnitSetup> units, bool combat, List<BattleSetupError> errors)
    {
        var geometries = new Dictionary<UnitBody, StepGeometry>();
        foreach (BattleUnitSetup unit in units)
        {
            if (!map.Contains(unit.Position))
            {
                errors.Add(Error(
                    BattleSetupErrorCode.PositionOutsideMap,
                    $"Unité « {unit.Id} » : la case {unit.Position} est hors de la carte ({map.Columns} × {map.Rows}).",
                    unit.Id));
                continue;
            }

            if (map.IsBlocked(unit.Position))
            {
                errors.Add(Error(
                    BattleSetupErrorCode.PositionOnImpassableCell,
                    $"Unité « {unit.Id} » : la case {unit.Position} est infranchissable.",
                    unit.Id));
                continue;
            }

            if (!Enum.IsDefined(unit.Orientation))
            {
                continue;
            }

            if (!geometries.TryGetValue(unit.Body, out StepGeometry? geometry))
            {
                geometry = new StepGeometry(map, unit.Body);
                geometries.Add(unit.Body, geometry);
            }

            if (!geometry.RestIsFree(unit.Position, unit.Orientation))
            {
                errors.Add(Error(
                    BattleSetupErrorCode.FootprintOverlapsFixedObstacle,
                    $"Unité « {unit.Id} » : en {unit.Position}, orientée {unit.Orientation}, son emprise de "
                    + $"{unit.Body.WidthMm} × {unit.Body.DepthMm} mm chevauche un obstacle fixe (mur, case infranchissable ou bord de la carte).",
                    unit.Id));
            }
            else if (!GeometryOf(unit, combat, map.CellWidthMm).UpperRestIsFree(map))
            {
                errors.Add(Error(
                    BattleSetupErrorCode.FootprintOverlapsFixedObstacle,
                    $"Unité « {unit.Id} » : en {unit.Position}, orientée {unit.Orientation}, le haut de son corps penché chevauche un "
                    + "obstacle fixe (mur, case infranchissable ou bord de la carte).",
                    unit.Id));
            }
        }
    }

    /// <summary>
    /// Chevauchement intérieur entre deux unités conscientes, aptes ou inaptes (L878, A-5, B-5, TJ-22), par la
    /// relation statique exacte du noyau ; le contact est admis. Les corps inconscients ou morts ne sont pas comparés :
    /// leur chevauchement avec une autre unité est admis (section 2 de MEC-0005, point 2). Toutes les paires sont
    /// comparées, sans préfiltre.
    /// </summary>
    private static void CheckOverlaps(TacticalMap map, IReadOnlyList<BattleUnitSetup> units, bool combat, List<BattleSetupError> errors)
    {
        var conscious = units
            .Where(unit => Enum.IsDefined(unit.Condition) && unit.Condition.IsConscious()
                && Enum.IsDefined(unit.Orientation) && map.Contains(unit.Position))
            .Select(unit => (Unit: unit, Shape: GeometryOf(unit, combat, map.CellWidthMm)))
            .ToList();
        for (int first = 0; first < conscious.Count; first++)
        {
            for (int second = first + 1; second < conscious.Count; second++)
            {
                if (!conscious[first].Shape.Overlaps(conscious[second].Shape))
                {
                    continue;
                }

                UnitId[] pair = [conscious[first].Unit.Id, conscious[second].Unit.Id];
                Array.Sort(pair);
                errors.Add(new BattleSetupError(
                    BattleSetupErrorCode.ConsciousUnitsOverlap,
                    $"Les unités conscientes « {pair[0]} » et « {pair[1]} » se chevauchent : le contact est admis, "
                    + "un chevauchement intérieur ne l'est pas.",
                    new ValueList<UnitId>(pair)));
            }
        }
    }

    /// <summary>Le terrain fixe est connu de tous les camps (B-7) : toute déclaration contraire est refusée (T1K-100 A).</summary>
    private static void CheckUnknownTerrain(IReadOnlyList<UnknownFixedTerrain> unknownTerrain, List<BattleSetupError> errors)
    {
        foreach (UnknownFixedTerrain terrain in unknownTerrain)
        {
            string what = terrain.WallSide is Direction side
                ? $"mur du côté {side} de la case {terrain.Cell}"
                : $"case {terrain.Cell}";
            errors.Add(new BattleSetupError(
                BattleSetupErrorCode.UnknownFixedTerrain,
                $"Terrain fixe déclaré inconnu du camp {SideText(terrain.Observer)} : {what}. "
                + "Le terrain fixe est connu de tous les camps.",
                new ValueList<UnitId>([])));
        }
    }

    /// <summary>
    /// Connaissances déclarées (A-10.4, 1P-Q6 b) : observateur connu, unité existante d'un autre camp, sans répétition.
    /// </summary>
    private static void CheckDeclarations(
        IReadOnlyList<BattleUnitSetup> units, IReadOnlyList<DeclaredKnowledge> declarations, List<BattleSetupError> errors)
    {
        foreach (DeclaredKnowledge declaration in declarations)
        {
            string observer = SideText(declaration.Observer);
            if (!Enum.IsDefined(declaration.Observer))
            {
                errors.Add(Error(
                    BattleSetupErrorCode.UnknownSide,
                    $"Déclaration de connaissance de l'unité « {declaration.Unit} » : camp observateur inconnu ({(int)declaration.Observer}).",
                    declaration.Unit));
            }

            List<BattleUnitSetup> targets = units.Where(unit => unit.Id == declaration.Unit).ToList();
            if (targets.Count == 0)
            {
                errors.Add(Error(
                    BattleSetupErrorCode.DeclarationUnknownUnit,
                    $"Déclaration du camp {observer} : l'unité « {declaration.Unit} » n'existe pas.",
                    declaration.Unit));
            }
            else if (Enum.IsDefined(declaration.Observer) && targets.Any(unit => unit.Side == declaration.Observer))
            {
                errors.Add(Error(
                    BattleSetupErrorCode.DeclarationOwnSide,
                    $"Déclaration du camp {observer} : l'unité « {declaration.Unit} » appartient à ce camp.",
                    declaration.Unit));
            }
        }

        foreach (IGrouping<DeclaredKnowledge, DeclaredKnowledge> group in declarations.GroupBy(declaration => declaration).Where(group => group.Count() > 1))
        {
            errors.Add(Error(
                BattleSetupErrorCode.DuplicateDeclaration,
                $"Déclaration du camp {SideText(group.Key.Observer)} : l'unité « {group.Key.Unit} » est déclarée {group.Count()} fois.",
                group.Key.Unit));
        }
    }

    /// <summary>Un libellé non vide par paire de camps (QO-14) ; il n'est pas interprété.</summary>
    private static void CheckRelations(SideRelations relations, List<BattleSetupError> errors)
    {
        foreach ((string pair, string? label) in new[]
        {
            ("Joueur–Hostile", relations.PlayerHostile),
            ("Joueur–Neutre", relations.PlayerNeutral),
            ("Hostile–Neutre", relations.HostileNeutral),
        })
        {
            if (string.IsNullOrWhiteSpace(label))
            {
                errors.Add(new BattleSetupError(
                    BattleSetupErrorCode.InvalidRelations,
                    $"Relation {pair} : libellé vide ; le scénario doit donner un libellé pour chaque paire de camps.",
                    new ValueList<UnitId>([])));
            }
        }
    }

    /// <summary>
    /// Données de combat (<c>MEC-0008</c> ; mandat LOT-1W, §6, §7 et §15). Hors scénario de combat, toute donnée de combat
    /// d'une unité ou de son profil est une erreur <see cref="BattleSetupErrorCode.InvalidCombatData"/>. Dans un scénario de
    /// combat : tables de six entrées positives ou nulles ; pour chaque unité qui en porte, arme et points de vie du profil,
    /// caractéristiques de 1 à 6, points de vie de 1 au maximum (0 admis pour une unité morte), cartouches de 0 à la
    /// capacité, chargeurs de réserve de 1 à la capacité ; chaque unité consciente du Joueur ou Hostile doit porter des
    /// données complètes, unité et profil (<see cref="BattleSetupErrorCode.MissingCombatData"/>) ; chacun de ces deux camps
    /// doit avoir au moins un combattant apte (<see cref="BattleSetupErrorCode.NoFitCombatant"/>).
    /// </summary>
    private static void CheckCombat(CombatSettings? settings, IReadOnlyList<BattleUnitSetup> units, List<BattleSetupError> errors)
    {
        if (settings is null)
        {
            foreach (BattleUnitSetup unit in units.Where(unit => unit.Combat is not null || unit.Profile?.Combat is not null))
            {
                errors.Add(Error(
                    BattleSetupErrorCode.InvalidCombatData,
                    $"Unité « {unit.Id} » : données de combat hors d'un scénario de combat ; le scénario ne porte pas de réglages de combat.",
                    unit.Id));
            }

            return;
        }

        CombatTables tables = settings.Tables ?? throw new ArgumentNullException("scenario", "Les réglages de combat doivent donner des tables.");
        if (tables.BaseAccuracy is null || tables.DistanceLossHalfPoints is null)
        {
            throw new ArgumentNullException("scenario", "Les tables de combat ne doivent pas être nulles.");
        }

        if (tables.BaseAccuracy.Count != CombatTables.Entries || tables.DistanceLossHalfPoints.Count != CombatTables.Entries
            || tables.BaseAccuracy.Any(value => value < 0) || tables.DistanceLossHalfPoints.Any(value => value < 0))
        {
            errors.Add(new BattleSetupError(
                BattleSetupErrorCode.InvalidCombatData,
                $"Tables de combat invalides : {CombatTables.Entries} valeurs positives ou nulles attendues pour la précision de base et pour la pente de la perte.",
                new ValueList<UnitId>([])));
        }

        foreach (BattleUnitSetup unit in units)
        {
            bool conscious = Enum.IsDefined(unit.Condition) && unit.Condition.IsConscious();
            bool fighter = Enum.IsDefined(unit.Side) && unit.Side != Side.Neutral;
            CombatProfile? profile = unit.Profile?.Combat;
            if (unit.Combat is null || profile is null)
            {
                if (conscious && fighter)
                {
                    errors.Add(Error(
                        BattleSetupErrorCode.MissingCombatData,
                        $"Unité « {unit.Id} » : dans un scénario de combat, une unité consciente du Joueur ou Hostile porte des données de "
                        + "combat (caractéristiques, santé et munitions) et un profil doté d'une arme et de points de vie.",
                        unit.Id));
                }
                else if (unit.Combat is not null)
                {
                    errors.Add(Error(
                        BattleSetupErrorCode.MissingCombatData,
                        $"Unité « {unit.Id} » : données de combat sans profil doté d'une arme et de points de vie.",
                        unit.Id));
                }

                continue;
            }

            List<string> defects = CombatDefects(unit, profile, conscious);
            if (defects.Count > 0)
            {
                errors.Add(Error(
                    BattleSetupErrorCode.InvalidCombatData,
                    $"Unité « {unit.Id} » : données de combat invalides : {string.Join(" ; ", defects)}.",
                    unit.Id));
            }
        }

        foreach (Side side in new[] { Side.Player, Side.Hostile })
        {
            bool fit = units.Any(unit => unit.Side == side && unit.Condition == UnitCondition.ConsciousFit
                && unit.Combat is not null && unit.Profile?.Combat is not null);
            if (!fit)
            {
                errors.Add(new BattleSetupError(
                    BattleSetupErrorCode.NoFitCombatant,
                    $"Scénario de combat sans combattant apte dans le camp {BattleRules.Label(side)}.",
                    new ValueList<UnitId>([])));
            }
        }
    }

    /// <summary>
    /// Borne technique d'un modificateur de profil, en points de précision : elle garde l'arithmétique exacte de
    /// <see cref="HitChance"/> dans les entiers de 64 bits ; ce n'est pas une valeur d'équilibrage.
    /// </summary>
    private const int MaximumProfileModifier = 1000;

    private static List<string> CombatDefects(BattleUnitSetup unit, CombatProfile profile, bool conscious)
    {
        var defects = new List<string>();
        Weapon? weapon = profile.Weapon;
        if (weapon is null || weapon.Snap is null || weapon.Aimed is null)
        {
            throw new ArgumentException($"Le profil de l'unité « {unit.Id} » doit donner une arme et ses deux modes.", "scenario");
        }

        if (unit.Combat!.SpareMagazines is null)
        {
            throw new ArgumentException($"L'unité « {unit.Id} » doit donner la liste de ses chargeurs de réserve.", "scenario");
        }

        if (profile.MaxHitPoints < 1)
        {
            defects.Add($"points de vie maximaux {profile.MaxHitPoints} (au moins 1 attendu)");
        }

        if (string.IsNullOrWhiteSpace(weapon.Name) || weapon.Power < 0 || weapon.Snap.TuCost < 0 || weapon.Aimed.TuCost < 0
            || weapon.EffectiveRangeCells < 0 || weapon.MaximumRangeCells < 1 || weapon.EffectiveRangeCells > weapon.MaximumRangeCells
            || weapon.MagazineCapacity < 1 || weapon.ReloadTu < 0)
        {
            defects.Add($"arme « {weapon.Name} » invalide (nom non vide, puissance et coûts positifs ou nuls, portée efficace de 0 à la "
                + "portée maximale, portée maximale et capacité d'au moins 1 attendus)");
        }

        foreach (FireMode mode in Enum.GetValues<FireMode>())
        {
            if (ProfileDefect(weapon.ModeOf(mode).DistanceProfile, weapon.EffectiveRangeCells) is string defect)
            {
                defects.Add($"profil de distance du {BattleRules.Label(mode)} invalide ({defect})");
            }
        }

        Combatant combat = unit.Combat;
        if (combat.Dexterity is < 1 or > CombatTables.Entries || combat.Perception is < 1 or > CombatTables.Entries)
        {
            defects.Add($"Dextérité {combat.Dexterity} et Perception {combat.Perception} (de 1 à {CombatTables.Entries} attendues)");
        }

        int minimum = conscious ? 1 : 0;
        if (combat.HitPoints < minimum || combat.HitPoints > profile.MaxHitPoints)
        {
            defects.Add($"points de vie {combat.HitPoints} (de {minimum} à {profile.MaxHitPoints} attendus)");
        }

        if (combat.LoadedRounds < 0 || combat.LoadedRounds > weapon.MagazineCapacity
            || combat.SpareMagazines.Any(rounds => rounds < 1 || rounds > weapon.MagazineCapacity))
        {
            defects.Add($"munitions invalides (chargeur engagé de 0 à {weapon.MagazineCapacity} cartouches, chargeurs de réserve de 1 à "
                + $"{weapon.MagazineCapacity} attendus)");
        }

        return defects;
    }

    /// <summary>
    /// Défaut d'un profil de distance (M8-C15), ou <c>null</c> : distances positives ou nulles et strictement croissantes,
    /// modificateurs de −<see cref="MaximumProfileModifier"/> à <see cref="MaximumProfileModifier"/> points, dernier
    /// modificateur nul à une distance au plus égale à la portée efficace. Un profil vide est valide.
    /// </summary>
    private static string? ProfileDefect(IReadOnlyList<DistancePoint> profile, int effectiveRangeCells)
    {
        if (profile is null)
        {
            throw new ArgumentNullException("scenario", "Le profil de distance d'un mode de tir ne doit pas être nul ; il peut être vide.");
        }

        if (profile.Count == 0)
        {
            return null;
        }

        if (profile[0].DistanceCells < 0 || profile.Skip(1).Where((point, index) => point.DistanceCells <= profile[index].DistanceCells).Any())
        {
            return "distances positives ou nulles et strictement croissantes attendues";
        }

        if (profile.Any(point => point.Modifier is < -MaximumProfileModifier or > MaximumProfileModifier))
        {
            return $"modificateurs de −{MaximumProfileModifier} à {MaximumProfileModifier} attendus";
        }

        return profile[^1].Modifier != 0 ? "dernier modificateur nul attendu"
            : profile[^1].DistanceCells > effectiveRangeCells ? "dernier point au plus à la portée efficace attendu"
            : null;
    }

    private static BattleSetupError Error(BattleSetupErrorCode code, string message, UnitId unit) =>
        new(code, message, new ValueList<UnitId>([unit]));

    private static string SideText(Side side) => Enum.IsDefined(side) ? BattleRules.Label(side) : $"inconnu ({(int)side})";

    /// <summary>Ordre canonique des erreurs : code, puis identifiants (ordinaux), puis message (ordinal).</summary>
    private static int CompareErrors(BattleSetupError first, BattleSetupError second)
    {
        int byCode = first.Code.CompareTo(second.Code);
        if (byCode != 0)
        {
            return byCode;
        }

        for (int index = 0; index < Math.Min(first.Units.Count, second.Units.Count); index++)
        {
            int byUnit = first.Units[index].CompareTo(second.Units[index]);
            if (byUnit != 0)
            {
                return byUnit;
            }
        }

        int byCount = first.Units.Count.CompareTo(second.Units.Count);
        return byCount != 0 ? byCount : string.CompareOrdinal(first.Message, second.Message);
    }
}
