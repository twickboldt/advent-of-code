using Runner.Puzzles._2026;

namespace Runner.Tests.Puzzles._2026;

public class Day2Tests
{
    private readonly Day2 _instance = new Day2();

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Puzzle1(string input, long expected)
    {
        var result = _instance.SolvePuzzle1([input]);
        Assert.Equal(expected, (long) result);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void Puzzle2(string input, long expected)
    {
        var result = _instance.SolvePuzzle2([input]);
        Assert.Equal(expected, (long) result);
    }
}