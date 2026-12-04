namespace Runner.Utils;

public record struct Line(Coordinate2D Start, Coordinate2D End)
{
    public (Square square1, Square square2) GenerateSquaresFromEdge()
    {
        var walkingDistance = Start - End;
        var square1 = new Square([
            Start, End, new Coordinate2D(Start.X + walkingDistance.Y * -1, Start.Y + walkingDistance.X),
            new Coordinate2D(End.X + walkingDistance.Y * -1, End.Y + walkingDistance.X)
        ]);
        var square2 = new Square([
            Start, End, new Coordinate2D(Start.X + walkingDistance.Y, Start.Y + walkingDistance.X * -1),
            new Coordinate2D(End.X + walkingDistance.Y, End.Y + walkingDistance.X * -1)
        ]);
        
        return (square1, square2);
    }
}