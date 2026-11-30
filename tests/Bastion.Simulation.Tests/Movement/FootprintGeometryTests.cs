using Bastion.Simulation.Movement;
using Bastion.Simulation.Movement.Geometry;

namespace Bastion.Simulation.Tests.Movement;

/// <summary>CT08-1 : prédicats géométriques expérimentaux, sans comportement de simulation.</summary>
public class FootprintGeometryTests
{
    private const int Cell = 1500;
    private static readonly (int Width, int Depth)[] Sizes =
    [
        (600, 600), (1400, 200), (200, 1400), (1600, 1600), (600, 800), (1100, 1000),
    ];
    private static readonly Vec[] Axes = [new(1, 0), new(0, 1), new(1, 1), new(1, -1)];

    private static Footprint K(int column, int row, int width, int depth, Direction direction) =>
        Footprint.OnGrid(column, row, Cell, width, depth, direction);

    [Fact]
    public void ContactExactSansMargeEtChevauchementDeUnMillimetre()
    {
        Footprint fixedUnit = K(0, 0, 600, 600, Direction.N);
        Footprint touching = new(new Vec(600, 0), 600, 600, Direction.N);
        Footprint overlapping = new(new Vec(599, 0), 600, 600, Direction.N);
        Assert.Equal(FootprintRelation.ContactOnly, FootprintContact.AtRest(fixedUnit, touching));
        Assert.Equal(FootprintRelation.InteriorOverlap, FootprintContact.AtRest(fixedUnit, overlapping));
        Assert.Equal(FootprintRelation.Separated, FootprintContact.AtRest(
            fixedUnit, new Footprint(new Vec(601, 0), 600, 600, Direction.N)));
    }

    [Fact]
    public void D8b_ContactMaintenuDonneExactementZeroADeuxCinquiemes()
    {
        Footprint moving = K(0, 1, 600, 600, Direction.N);
        Footprint blocker = K(1, 1, 2400, 600, Direction.N);
        TranslationContacts result = FootprintContact.Translate(moving, blocker, new Vec(0, -Cell));
        Assert.False(result.Contact.IsEmpty);
        Assert.True(result.Contact.Start.CompareTo(0) == 0);
        Assert.True(result.Contact.End.CompareTo(new Surd(Rational.Of(2, 5), 0)) == 0);
        Assert.True(result.Contact.IncludesStart && result.Contact.IncludesEnd);
        Assert.True(result.InteriorOverlap.IsEmpty);
    }

    [Fact]
    public void D8c_ContactAuSeulInstantInitialEstUnSingleton()
    {
        Footprint moving = K(0, 1, 600, 600, Direction.N);
        Footprint blocker = K(0, 2, 600, 2400, Direction.N);
        TranslationContacts result = FootprintContact.Translate(moving, blocker, new Vec(0, -Cell));
        Assert.False(result.Contact.IsEmpty);
        Assert.True(result.Contact.Start.CompareTo(0) == 0 && result.Contact.End.CompareTo(0) == 0);
        Assert.True(result.Contact.Contains(0));
        Assert.False(result.Contact.Contains(Rational.Of(1, 100)));
        Assert.True(result.InteriorOverlap.IsEmpty);
    }

    [Fact]
    public void NouvelleRencontreEnFinDeTranslationEstConservee()
    {
        Footprint moving = K(0, 1, 600, 600, Direction.N);
        Footprint target = K(0, 0, 600, 600, Direction.N);
        TranslationContacts result = FootprintContact.Translate(moving, target, new Vec(0, -900));
        Assert.False(result.Contact.IsEmpty);
        Assert.True(result.Contact.Start.CompareTo(1) == 0);
        Assert.True(result.Contact.End.CompareTo(1) == 0);
        Assert.True(result.InteriorOverlap.IsEmpty);
    }

    [Fact]
    public void ChevauchementSurSousIntervalleOuvertEtContactFerme()
    {
        Footprint moving = K(0, 0, 600, 600, Direction.N);
        Footprint other = new(new Vec(800, 0), 600, 600, Direction.N);
        TranslationContacts result = FootprintContact.Translate(moving, other, new Vec(1000, 0));
        Assert.True(result.Contact.Start.CompareTo(Rational.Of(1, 5)) == 0);
        Assert.True(result.Contact.End.CompareTo(1) == 0);
        Assert.True(result.Contact.IncludesStart && result.Contact.IncludesEnd);
        Assert.True(result.InteriorOverlap.Start.CompareTo(Rational.Of(1, 5)) == 0);
        Assert.True(result.InteriorOverlap.End.CompareTo(1) == 0);
        Assert.False(result.InteriorOverlap.IncludesStart);
        Assert.True(result.InteriorOverlap.IncludesEnd);
    }

    [Fact]
    public void D4_RaccordOrthogonalSepareMalgreLesDeuxAxesDiagonaux()
    {
        Footprint moving = K(0, 1, 1100, 1000, Direction.NE);
        Footprint other = K(1, 1, 1100, 1000, Direction.NE);
        Vec north = new(0, -Cell);
        TranslationContacts result = FootprintContact.Translate(moving, other, north);
        Assert.True(result.Contact.IsEmpty && result.InteriorOverlap.IsEmpty);
        Assert.Equal(FootprintRelation.Separated, FootprintContact.TranslationHull(moving, other, north));
        Surd positiveGap = 1500 - new Surd(0, 1050);
        Assert.True(positiveGap.Sign > 0);

        Vec[] hull = [.. moving.Corners(), .. moving.MovedBy(north).Corners()];
        Vec[] corners = other.Corners();
        Assert.True(ProjectionsOverlapStrictly(hull, corners, new Vec(1, 1)));
        Assert.True(ProjectionsOverlapStrictly(hull, corners, new Vec(1, -1)));
        Assert.False(ProjectionsOverlapStrictly(hull, corners, new Vec(1, 0)));
    }

    [Fact]
    public void D8a_D9_ContactsIsolesDansLaRotationSansChevauchement()
    {
        Footprint moving = K(0, 0, 600, 800, Direction.N);
        Footprint other = K(1, 0, 2000, 600, Direction.N);
        Assert.True(moving.RadiusSquared.CompareTo(250000) == 0);
        Assert.Equal(RotationContactResult.ContactWithoutExactAngle,
            FootprintContact.Rotate(moving, other, Direction.S, RotationSense.Clockwise));
        Direction[] headings = [Direction.N, Direction.NE, Direction.E, Direction.SE, Direction.S];
        int contacts = 0;
        for (int i = 0; i < headings.Length - 1; i++)
        {
            RotationContactResult result = FootprintContact.Rotate(
                moving.WithHeading(headings[i]), other, headings[i + 1], RotationSense.Clockwise);
            Assert.NotEqual(RotationContactResult.InteriorOverlap, result);
            if (result == RotationContactResult.ContactWithoutExactAngle)
            {
                contacts++;
            }
        }

        Assert.Equal(2, contacts);
    }

    [Fact]
    public void D8d_RencontreIsoléeALaJonctionRotationTranslation()
    {
        Footprint moving = K(0, 2, 600, 800, Direction.E);
        Footprint other = K(1, 1, 2400, 2200, Direction.N);
        Assert.Equal(RotationContactResult.ContactWithoutExactAngle,
            FootprintContact.Rotate(moving, other, Direction.S, RotationSense.Clockwise));
        TranslationContacts movement = FootprintContact.Translate(moving.WithHeading(Direction.S), other, new Vec(0, Cell));
        Assert.False(movement.Contact.IsEmpty);
        Assert.True(movement.Contact.Start.CompareTo(0) == 0 && movement.Contact.End.CompareTo(0) == 0);
        Assert.True(movement.InteriorOverlap.IsEmpty);
    }

    [Fact]
    public void O1_ContactInitialPendantRotationResteIndetermine()
    {
        Footprint moving = K(0, 0, 600, 600, Direction.N);
        Footprint other = new(new Vec(600, 0), 600, 600, Direction.N);
        Assert.Equal(RotationContactResult.IndeterminateInitialContact,
            FootprintContact.Rotate(moving, other, Direction.NE, RotationSense.Clockwise));
    }

    [Fact]
    public void D3_DemiTourPossedeMemeBalayageDansLesDeuxSens()
    {
        Footprint moving = K(0, 0, 600, 800, Direction.N);
        Footprint[] others =
        [
            K(1, 0, 2000, 600, Direction.N),
            K(0, 1, 600, 600, Direction.N),
            K(2, 0, 600, 600, Direction.N),
            K(1, 1, 1600, 1600, Direction.NE),
        ];
        foreach (Footprint other in others)
        {
            Assert.Equal(
                FootprintContact.Rotate(moving, other, Direction.S, RotationSense.Clockwise),
                FootprintContact.Rotate(moving, other, Direction.S, RotationSense.CounterClockwise));
        }
    }

    [Fact]
    public void D7_RechercheDeContreExempleDeContactAuReposAvecOrientationDiagonale()
    {
        int count = 0;
        foreach ((int widthA, int depthA) in Sizes)
            foreach ((int widthB, int depthB) in Sizes)
                foreach (Direction headingA in Enum.GetValues<Direction>())
                    foreach (Direction headingB in Enum.GetValues<Direction>())
                    {
                        if (!headingA.IsDiagonal() && !headingB.IsDiagonal())
                        {
                            continue;
                        }

                        Footprint first = K(0, 0, widthA, depthA, headingA);
                        for (int dx = -2; dx <= 2; dx++)
                            for (int dy = -2; dy <= 2; dy++)
                            {
                                Footprint second = K(dx, dy, widthB, depthB, headingB);
                                FootprintRelation relation = FootprintContact.AtRest(first, second);
                                Assert.True(relation != FootprintRelation.ContactOnly,
                                    $"Contre-exemple D-7 : {widthA}x{depthA}/{headingA} et {widthB}x{depthB}/{headingB}, d=({dx},{dy})");
                                count++;
                            }
                    }

        Assert.Equal(43200, count);
    }

    [Fact]
    public void SymetrieEtPariteAvecCollisionPourLesObstaclesAlignes()
    {
        int count = 0;
        foreach ((int wA, int dA) in Sizes)
            foreach ((int wB, int dB) in Sizes)
                foreach (Direction headingA in Enum.GetValues<Direction>())
                    foreach (Direction headingB in new[] { Direction.N, Direction.E, Direction.S, Direction.W })
                    {
                        Footprint a = K(0, 0, wA, dA, headingA);
                        for (int dx = -2; dx <= 2; dx++)
                            for (int dy = -2; dy <= 2; dy++)
                            {
                                Footprint b = K(dx, dy, wB, dB, headingB);
                                FootprintRelation relation = FootprintContact.AtRest(a, b);
                                Assert.Equal(relation, FootprintContact.AtRest(b, a));
                                Box box = AxisAlignedBox(dx, dy, wB, dB, headingB);
                                bool oldOverlap = Collision.ConvexOverlapsBox(a.Corners(), Axes, box);
                                Assert.Equal(oldOverlap, relation == FootprintRelation.InteriorOverlap);
                                count++;
                            }
                    }

        Assert.Equal(28800, count);
    }

    [Fact]
    public void PariteDuBalayageDeTranslationSurObstaclesAlignes()
    {
        foreach ((int width, int depth) in Sizes)
            foreach (Direction heading in Enum.GetValues<Direction>())
                foreach (int dx in new[] { -2, -1, 0, 1, 2 })
                    foreach (int dy in new[] { -2, -1, 0, 1, 2 })
                    {
                        Footprint mobile = K(0, 0, width, depth, heading);
                        Footprint other = K(dx, dy, 600, 800, Direction.N);
                        Vec vector = new(0, -Cell);
                        bool oldOverlap = Collision.ConvexOverlapsBox(
                            [.. mobile.Corners(), .. mobile.MovedBy(vector).Corners()],
                            Axes, AxisAlignedBox(dx, dy, 600, 800, Direction.N));
                        bool newOverlap = !FootprintContact.Translate(mobile, other, vector).InteriorOverlap.IsEmpty;
                        Assert.Equal(oldOverlap, newOverlap);
                    }
    }

    [Fact]
    public void PariteDesBalayagesAngulairesSurObstaclesAlignes()
    {
        foreach ((int width, int depth) in Sizes)
            foreach (Direction heading in Enum.GetValues<Direction>())
                foreach (int dx in new[] { -2, -1, 0, 1, 2 })
                    foreach (int dy in new[] { -2, -1, 0, 1, 2 })
                    {
                        Footprint moving = K(0, 0, width, depth, heading);
                        Footprint obstacle = K(dx, dy, 600, 800, Direction.N);
                        Direction next = (Direction)(((int)heading + 1) % 8);
                        Box box = AxisAlignedBox(dx, dy, 600, 800, Direction.N);
                        bool previousOverlap = Collision.ConvexOverlapsBox(moving.Corners(), Axes, box);
                        bool finalOverlap = Collision.ConvexOverlapsBox(moving.WithHeading(next).Corners(), Axes, box);
                        bool sectorOverlap = false;
                        Vec[] start = moving.Corners();
                        Vec[] end = moving.WithHeading(next).Corners();
                        for (int i = 0; i < 4; i++)
                        {
                            sectorOverlap |= Collision.SectorOverlapsBox(moving.Center,
                                start[i] - moving.Center, end[i] - moving.Center, moving.RadiusSquared, box);
                        }

                        RotationContactResult actual = FootprintContact.Rotate(moving, obstacle, next, RotationSense.Clockwise);
                        if (FootprintContact.AtRest(moving, obstacle) == FootprintRelation.ContactOnly)
                        {
                            Assert.Equal(RotationContactResult.IndeterminateInitialContact, actual);
                            continue;
                        }

                        Assert.Equal(previousOverlap || finalOverlap || sectorOverlap,
                            actual == RotationContactResult.InteriorOverlap);
                    }
    }

    private static Box AxisAlignedBox(int column, int row, int width, int depth, Direction heading)
    {
        int horizontal = heading is Direction.E or Direction.W ? depth : width;
        int vertical = heading is Direction.E or Direction.W ? width : depth;
        Rational x = (long)column * Cell;
        Rational y = (long)row * Cell;
        Rational halfX = Rational.Of(horizontal, 2);
        Rational halfY = Rational.Of(vertical, 2);
        return new Box(x - halfX, y - halfY, x + halfX, y + halfY);
    }

    private static bool ProjectionsOverlapStrictly(IReadOnlyList<Vec> a, IReadOnlyList<Vec> b, Vec axis)
    {
        Surd minA = a[0].Dot(axis);
        Surd maxA = minA;
        foreach (Vec value in a)
        {
            minA = Surd.Min(minA, value.Dot(axis));
            maxA = Surd.Max(maxA, value.Dot(axis));
        }

        Surd minB = b[0].Dot(axis);
        Surd maxB = minB;
        foreach (Vec value in b)
        {
            minB = Surd.Min(minB, value.Dot(axis));
            maxB = Surd.Max(maxB, value.Dot(axis));
        }

        return maxA.CompareTo(minB) > 0 && maxB.CompareTo(minA) > 0;
    }
}
