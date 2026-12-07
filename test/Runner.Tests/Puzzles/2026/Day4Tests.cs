using Runner.Puzzles._2026;

namespace Runner.Tests.Puzzles._2026;

public class Day4Tests
{
    private readonly Day4 _instance = new Day4();

    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    public void Puzzle1(string input, long expected)
    {
        var result = _instance.SolvePuzzle1([input]);
        Assert.Equal(expected, (long) result);
    }
}