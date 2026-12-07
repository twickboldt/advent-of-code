using Runner.Puzzles._2023;

namespace Runner.Tests.Puzzles._2023;

public class Day4Tests
{
    private const string Input = """
                                 Card 1: 41 48 83 86 17 | 83 86  6 31 17  9 48 53
                                 Card 2: 13 32 20 16 61 | 61 30 68 82 17 32 24 19
                                 Card 3:  1 21 53 59 44 | 69 82 63 72 16 21 14  1
                                 Card 4: 41 92 73 84 69 | 59 84 76 51 58  5 54 83
                                 Card 5: 87 83 26 28 32 | 88 30 70 12 93 22 82 36
                                 Card 6: 31 18 13 56 72 | 74 77 10 23 35 67 36 11
                                 """;
    
    private readonly Day4 _instance = new();

    [Fact]
    public void Puzzle1()
    {
        var result = _instance.SolvePuzzle1(Input.Split('\n'));
        Assert.Equal(13, (long) result);
    }
    
    [Fact]
    public void Puzzle2()
    {
        var result = _instance.SolvePuzzle2(Input.Split('\n'));
        Assert.Equal(467835, (long) result);
    }
}