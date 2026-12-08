using Runner.Puzzles._2026;

namespace Runner.Tests.Puzzles._2026;

public class Day8Tests
{
    private const string Input = """
                                 Seed: abcde
                                 Password start: 60
                                 Password length: 8
                                 """;

    private readonly Day8 _instance = new Day8();

    [Fact]
    public void Puzzle1()
    {
        var result = _instance.SolvePuzzle1(Input.Split('\n'));
        Assert.Equal("dceacbed", result.FormatAnswer());
    }

    [Fact]
    public void Puzzle2()
    {
        var result = _instance.SolvePuzzle2(Input.Split('\n'));
        Assert.Equal("edebcaac", result.FormatAnswer());
    }
}