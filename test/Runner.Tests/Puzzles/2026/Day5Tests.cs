using Runner.Puzzles._2026;

namespace Runner.Tests.Puzzles._2026;

public class Day5Tests
{
    private readonly Day5 _instance = new Day5();

    [Fact]
    public void Puzzle1()
    {
        var input = "[9] [*9] [/2] [1->9] [oct] [bksp]";
        var result = _instance.SolvePuzzle1([input]);
        Assert.Equal(4268, (long) result);
    }

    [Fact]
    public void Puzzle2()
    {
        var input = "[9] [*9] [/2] [1->9] [oct] [bksp]";
        var result = _instance.SolvePuzzle2([input]);
        Assert.Equal(35332647, (long) result);
    }

    [Theory]
    [InlineData("[9] [oct] [bksp]", 1)]
    [InlineData("[9] [/2] [/2]", 2)]
    [InlineData("[9] [/2]", 4)]
    [InlineData("[9] [oct] [/2]", 5)]
    [InlineData("[9] [*9] [bksp]", 8)]
    [InlineData("[9]", 9)]
    [InlineData("[9] [oct]", 11)]
    [InlineData("[9] [oct] [oct]", 13)]
    [InlineData("[9] [/2] [*9]", 36)]
    [InlineData("[9] [*9] [/2]", 40)]
    [InlineData("[9] [9] [/2]", 49)]
    [InlineData("[9] [*9]", 81)]
    [InlineData("[9] [*9] [1->9]", 89)]
    [InlineData("[9] [9]", 99)]
    [InlineData("[9] [oct] [9]", 119)]
    [InlineData("[9] [*9] [oct]", 121)]
    [InlineData("[9] [9] [oct]", 143)]
    [InlineData("[9] [*9] [*9]", 729)]
    [InlineData("[9] [*9] [9]", 819)]
    [InlineData("[9] [9] [*9]", 891)]
    [InlineData("[9] [9] [9]", 999)]
    public void TestCalculation(string input, int expected)
    {
        var instructions = Instruction.Parse(input);
        var actual = 0;
        foreach (var instruction in instructions)
        {
            actual = instruction.Calculate(actual);
        }

        Assert.Equal(expected, actual);
    }
}