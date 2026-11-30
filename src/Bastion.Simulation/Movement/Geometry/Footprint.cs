using Bastion.Simulation.Movement;

namespace Bastion.Simulation.Movement.Geometry;

/// <summary>Emprise rectangulaire orientée, centrée sur une position physique (millimètres).</summary>
/// <remarks>Type expérimental interne de CT08-1 ; n'intervient dans aucune règle de marche.</remarks>
internal readonly struct Footprint
{
    internal Footprint(Vec center, int widthMm, int depthMm, Direction heading)
    {
        if (widthMm <= 0 || depthMm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(widthMm), "Dimensions strictement positives requises.");
        }

        if (!Enum.IsDefined(heading))
        {
            throw new ArgumentOutOfRangeException(nameof(heading));
        }

        Center = center;
        WidthMm = widthMm;
        DepthMm = depthMm;
        Heading = heading;
    }

    internal Vec Center { get; }

    internal int WidthMm { get; }

    internal int DepthMm { get; }

    internal Direction Heading { get; }

    internal Rational RadiusSquared
    {
        get
        {
            Rational a = Rational.Of(WidthMm, 2);
            Rational b = Rational.Of(DepthMm, 2);
            return a * a + b * b;
        }
    }

    internal static Footprint OnGrid(int column, int row, int cellWidthMm, int widthMm, int depthMm, Direction heading)
    {
        if (cellWidthMm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cellWidthMm));
        }

        return new Footprint(
            new Vec((long)column * cellWidthMm, (long)row * cellWidthMm),
            widthMm, depthMm, heading);
    }

    internal Footprint WithHeading(Direction heading) => new(Center, WidthMm, DepthMm, heading);

    internal Footprint MovedBy(Vec displacement) => new(Center + displacement, WidthMm, DepthMm, Heading);

    internal Vec[] Corners()
    {
        (Vec forward, Vec right) = Frame(Heading);
        Vec lateral = right * Rational.Of(WidthMm, 2);
        Vec longitudinal = forward * Rational.Of(DepthMm, 2);
        return
        [
            Center + lateral + longitudinal,
            Center + lateral - longitudinal,
            Center - lateral - longitudinal,
            Center - lateral + longitudinal,
        ];
    }

    private static (Vec Forward, Vec Right) Frame(Direction heading)
    {
        Surd halfRoot2 = Surd.HalfRoot2;
        (Surd sin, Surd cos) = heading switch
        {
            Direction.N => (0, 1),
            Direction.NE => (halfRoot2, halfRoot2),
            Direction.E => (1, 0),
            Direction.SE => (halfRoot2, -halfRoot2),
            Direction.S => (0, -1),
            Direction.SW => (-halfRoot2, -halfRoot2),
            Direction.W => (-1, 0),
            Direction.NW => (-halfRoot2, halfRoot2),
            _ => throw new ArgumentOutOfRangeException(nameof(heading)),
        };
        return (new Vec(sin, -cos), new Vec(cos, sin));
    }
}
