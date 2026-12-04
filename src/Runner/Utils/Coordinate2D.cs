namespace Runner.Utils;

public record Coordinate2D(int X, int Y)
{
    public static Coordinate2D operator -(Coordinate2D a, Coordinate2D b)
    {
        return new Coordinate2D(a.X - b.X, a.Y - b.Y);
    }
}