using Runner.Puzzles._2026;

namespace Runner.Tests.Puzzles._2026;

public class Day6Tests
{
    private readonly Day6 _instance = new Day6();

    private const string Input = """
                                 7-8
                                 6-9,8
                                 1-4,6
                                 5-7,6,2
                                 9-2,4
                                 3-1
                                 8-3
                                 """;

    [Fact]
    public void Puzzle1()
    {
        var result = _instance.SolvePuzzle1(Input.Split('\n'));
        Assert.Equal(6, (long) result);
    }
}