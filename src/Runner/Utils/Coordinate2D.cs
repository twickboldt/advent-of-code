namespace Runner.Utils;

public record Coordinate2D
{
    public readonly int X;
    public readonly int Y;

    public Coordinate2D(int x, int y)
    {
        X = x;
        Y = y;
    }

    public Coordinate2D(string coordinates)
    {
        var coords = coordinates.Split(',');
        X = int.Parse(coords[0]);
        Y = int.Parse(coords[1]);
    }

    public Coordinate2D MiddleBetween(Coordinate2D coordinate)
    {
        return new Coordinate2D((X + coordinate.X) / 2, (Y + coordinate.Y) / 2);
    }

    public static Coordinate2D operator -(Coordinate2D a, Coordinate2D b)
    {
        return new Coordinate2D(a.X - b.X, a.Y - b.Y);
    }
    
    public static Coordinate2D operator +(Coordinate2D a, Coordinate2D b)
    {
        return new Coordinate2D(a.X + b.X, a.Y + b.Y);
    }

    public IEnumerable<Coordinate2D> GetNeighbors()
    {
        return
        [
            new Coordinate2D(X - 1, Y), new Coordinate2D(X + 1, Y), new Coordinate2D(X, Y - 1),
            new Coordinate2D(X, Y + 1)
        ];
    }
}