using Runner.Puzzles._2026;

namespace Runner.Tests.Puzzles._2026;

public class Day7Tests
{
    private const string Input = """
                                 A is at 10606,13707
                                 B is +17,-161 from A
                                 C is -91,+60 from D
                                 E is at 10379,13888
                                 G is +0,-0 from H
                                 SHOVEL is between F and C
                                 F is at 9960,13817
                                 D is between E and B
                                 """;

    private readonly Day7 _instance = new Day7();

    [Fact]
    public void Puzzle1()
    {
        var result = _instance.SolvePuzzle1(Input.Split('\n'));
        Assert.Equal("10185,13797", result.FormatAnswer());
    }
}