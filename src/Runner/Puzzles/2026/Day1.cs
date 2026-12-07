namespace Runner.Puzzles._2026;

public class Day1 : DailyPuzzle
{
    public override int Year => 2026;
    public override int Day => 1;

    public override PuzzleResultLong SolvePuzzle1(string[] input)
    {
        var gizmos = input.Select(long.Parse).GroupBy(x => x).OrderByDescending(g => g.Count()).Take(3).ToArray();

        return new PuzzleResultLong(gizmos[0].Key * gizmos[1].Key * gizmos[2].Key);
    }

    public override PuzzleResultLong SolvePuzzle2(string[] input)
    {
        var gizmos = input.Select(long.Parse).GroupBy(x => x).OrderBy(g => g.Count()).Take(3).ToArray();

        return new PuzzleResultLong(gizmos[0].Key * gizmos[1].Key * gizmos[2].Key);
    }
}