using Runner.Puzzles._2026;

namespace Runner.Tests.Puzzles._2026;

public class Day3Tests
{
    private readonly Day3 _instance = new Day3();

    [Theory]
    [InlineData("""
                #...#
                .....
                .....
                .....
                #...#
                """, 1)]
    [InlineData("""
                .#..#
                .....
                .....
                .#..#
                .....
                """, 1)]
    [InlineData("""
                .....
                .....
                .##..
                .##..
                .....
                """, 1)]
    [InlineData("""
                #.###
                .##.#
                ##.##
                .#.#.
                .##.#
                """, 1)]
    [InlineData("""
                #..#
                .##.
                .##.
                #..#
                """, 2)]
    [InlineData("""
                #...#
                .....
                ..#.#
                .....
                #.#.#
                """, 2)]
    [InlineData("""
                #...#..
                .......
                ..#...#
                .......
                #...#..
                .......
                ..#...#
                """, 2)]
    [InlineData("""
                .##..
                .##.#
                .....
                #.##.
                ..##.
                """, 2)]
    [InlineData("""
                #.#.#
                .....
                #.#.#
                .....
                #.#.#
                """, 5)]
    [InlineData("""
                #####
                #####
                #####
                #####
                #####
                """, 30)]
    public void Puzzle1(string input, long expected)
    {
        var result = _instance.SolvePuzzle1(input.Split('\n'));
        Assert.Equal(expected, (long) result);
    }
    
    [Theory]
    [InlineData("""
                #..#..#
                .......
                .......
                #..#..#
                .......
                .......
                #..#..#
                """
                , 6)]
    [InlineData("""
                ..#....
                ....#..
                .#....#
                ...#...
                #....#.
                ..#....
                ....#..
                """
                , 6)]
    [InlineData("""
                #.###
                .##.#
                ##.##
                .#.#.
                .##.#
                """
                , 5)]
    [InlineData("""
                #######
                #######
                #######
                #######
                #######
                #######
                #######
                """
                , 196)]
    public void Puzzle2(string input, long expected)
    {
        var result = _instance.SolvePuzzle2(input.Split('\n'));
        Assert.Equal(expected, (long) result);
    }
}