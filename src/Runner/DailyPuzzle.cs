namespace Runner;

public abstract class DailyPuzzle
{
    public abstract int Year { get; }
    public abstract int Day { get; }

    public abstract IPuzzleResult SolvePuzzle1(string[] input);
    public abstract IPuzzleResult SolvePuzzle2(string[] input);
}

public interface IPuzzleResult
{
    string FormatAnswer();
}

public class PuzzleResultLong : IPuzzleResult
{
    private readonly long _answer;

    public PuzzleResultLong(long answer)
    {
        _answer = answer;
    }

    public string FormatAnswer()
    {
        return _answer.ToString();
    }

    public static implicit operator long(PuzzleResultLong result)
    {
        return result._answer;
    }
}

public class PuzzleResultString : IPuzzleResult
{
    private readonly string _answer;

    public PuzzleResultString(string answer)
    {
        _answer = answer;
    }

    public string FormatAnswer()
    {
        return _answer;
    }
}