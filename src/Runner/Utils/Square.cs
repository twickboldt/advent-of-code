namespace Runner.Utils;

public record Square
{
    public readonly Coordinate2D[] Corners;

    public Square(Coordinate2D[] coordinates)
    {
        if (coordinates.Length != 4)
        {
            throw new ArgumentOutOfRangeException(nameof(coordinates));
        }
        Corners = [.. coordinates.OrderBy(x => x.X).ThenBy(x => x.Y)];
    }
    
    public virtual bool Equals(Square? other) =>
        other is not null && Corners.SequenceEqual(other.Corners);

    public override int GetHashCode() =>
        Corners.Aggregate(0, HashCode.Combine);
}