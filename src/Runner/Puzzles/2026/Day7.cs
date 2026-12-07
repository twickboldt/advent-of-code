using Runner.Utils;

namespace Runner.Puzzles._2026;

public class Day7 : DailyPuzzle
{
    public override int Year => 2026;
    public override int Day => 7;

    public override PuzzleResultString SolvePuzzle1(string[] input)
    {
        var calculatedCoords = new Dictionary<string, Coordinate2D>();
        var betweenQueue = new Queue<(string name, string left, string right)>();
        var relativeQueue = new Queue<(string name, Coordinate2D distance, string relativeTo)>();
        foreach (var line in input)
        {
            if (line.Contains(" is at "))
            {
                var splits = line.Split(' ');
                var coords = new Coordinate2D(splits[3]);
                calculatedCoords.Add(splits[0], coords);
            }
            else if (line.Contains(" is between "))
            {
                var splits = line.Split(' ');
                betweenQueue.Enqueue((splits[0], splits[3], splits[5]));
            }
            else if (line.Contains(" from "))
            {
                var splits = line.Split(' ');
                relativeQueue.Enqueue((splits[0], new Coordinate2D(splits[2]), splits[4]));
            }
        }

        var coordinatesMissing = true;
        while (coordinatesMissing)
        {
            var unresolvedRelatives = new Queue<(string name, Coordinate2D distance, string relativeTo)>();
            while (relativeQueue.Count > 0)
            {
                var relative = relativeQueue.Dequeue();

                if (calculatedCoords.TryGetValue(relative.relativeTo, out var coord))
                {
                    calculatedCoords.Add(relative.name, coord + relative.distance);
                    continue;
                }
                
                if (calculatedCoords.TryGetValue(relative.name, out coord))
                {
                    calculatedCoords.Add(relative.relativeTo, coord - relative.distance);
                    continue;
                }
                
                unresolvedRelatives.Enqueue(relative);
            }
            
            relativeQueue = unresolvedRelatives;

            var unresolvedBetweens = new Queue<(string name, string left, string right)>();
            while (betweenQueue.Count > 0)
            {
                var between = betweenQueue.Dequeue();
                
                if (calculatedCoords.TryGetValue(between.left, out var left) &&
                    calculatedCoords.TryGetValue(between.right, out var right))
                {
                    calculatedCoords.Add(between.name, left.MiddleBetween(right));
                    continue;
                }
                
                unresolvedBetweens.Enqueue(between);
            }
            
            betweenQueue = unresolvedBetweens;
            
            coordinatesMissing = betweenQueue.Count + relativeQueue.Count > 0;
            
            if (calculatedCoords.TryGetValue("SHOVEL", out var s))
            {
                return new PuzzleResultString($"{s.X},{s.Y}");
            }
        }

        throw new ArgumentException($"No result found");
    }

    public override PuzzleResultString SolvePuzzle2(string[] input)
    {
        throw new NotImplementedException();
    }
}