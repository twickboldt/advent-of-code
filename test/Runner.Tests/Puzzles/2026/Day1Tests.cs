using Runner.Puzzles._2026;

namespace Runner.Tests.Puzzles._2026;

public class Day1Tests
{
    private const string Input = """
                                 57
                                 57
                                 55
                                 57
                                 76
                                 78
                                 57
                                 45
                                 43
                                 78
                                 43
                                 76
                                 43
                                 78
                                 57
                                 45
                                 57
                                 76
                                 43
                                 43
                                 76
                                 """;

    private readonly Day1 _instance = new Day1();

    [Fact]
    public void Puzzle1()
    {
        var result = _instance.SolvePuzzle1(Input.Split('\n'));
        Assert.Equal(186276, (long) result);
    }

    [Fact]
    public void Puzzle2()
    {
        var result = _instance.SolvePuzzle2(Input.Split('\n'));
        Assert.Equal(193050, (long) result);
    }
}