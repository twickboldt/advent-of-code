using Runner.Puzzles._2026;

namespace Runner.Tests.Puzzles._2026;

public class Day9Tests
{
    private readonly Day9 _instance = new Day9();

    [Theory]
    [InlineData("""
                ...#..
                ......
                F...F.
                L..7..
                ......
                ...#..
                """, 290521)]
    [InlineData("""
                F-7
                |#|
                L-J
                """, 50104)]
    [InlineData("""
                ..........
                .|.F..|...
                ..|....-..
                ...L.F-..J
                L...#...-.
                .....-...|
                ..7#L..|..
                |.........
                ..||..-.-.
                ..........
                """, 1853455)]
    public void Puzzle1(string input, long expected)
    {
        var result = _instance.SolvePuzzle1(input.Split('\n'));
        Assert.Equal(expected, (long)result);
    }
}