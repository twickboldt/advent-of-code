namespace Runner.Puzzles._2026;

public class Day4 : DailyPuzzle
{
    public override int Year => 2026;
    public override int Day => 4;

    public override PuzzleResultLong SolvePuzzle1(string[] input)
    {
        return new PuzzleResultLong(input.Sum(ShortestInstruction));
    }

    public override PuzzleResultLong SolvePuzzle2(string[] input)
    {
        var joinedInput = string.Join("", input);
        return new PuzzleResultLong(ShortestInstruction(joinedInput));
    }

    private static long ShortestInstruction(string input)
    {
        for (var instructionLength = 1; instructionLength < input.Length; instructionLength++)
        {
            if (IsValidLength(input, instructionLength))
            {
                return instructionLength;
            }
        }

        return input.Length;
    }

    private static bool IsValidLength(string input, int instructionLength)
    {
        for (var i = 0; i < instructionLength; i++)
        {
            char? color = null;
            for (var j = i; j < input.Length; j += instructionLength)
            {
                if (input[j] == '?') continue;
                color ??= input[j];
                if (color != input[j]) return false;
            }
        }

        return true;
    }
}