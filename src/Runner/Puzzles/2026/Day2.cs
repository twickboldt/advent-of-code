namespace Runner.Puzzles._2026;

public class Day2 : DailyPuzzle
{
    public override int Year => 2026;
    public override int Day => 2;
    private readonly char[] _waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];

    public override PuzzleResultLong SolvePuzzle1(string[] input)
    {
        long distance = 0;
        var curPos = -1;
        foreach (var nextWaypoint in input[0])
        {
            var nextPos = _waypoints.IndexOf(nextWaypoint);

            if (curPos < 0)
            {
                if (nextPos == 0)
                {
                    distance = _waypoints.Length;
                }
                else
                {
                    distance += nextPos;
                }
            }
            else
            {
                distance += CalculateTravelDistance(nextPos, curPos);
            }


            curPos = nextPos;
        }

        return new PuzzleResultLong(distance);
    }

    public override PuzzleResultLong SolvePuzzle2(string[] input)
    {
        long distance = 0;
        var groups = input[0].GroupBy(x => x)
            .Select(group => (indexPos: _waypoints.IndexOf(group.Key), Count: group.Count()))
            .ToDictionary(x => x.indexPos, x => x.Count); // key = index, value = count

        var groupCount = groups.Count;
        var currPos = 0;
        for (var i = 0; i < groupCount; i++)
        {
            var nextGroup = groups.Select(group => (distance: CalculateTravelDistance(group.Key, currPos), group))
                .OrderByDescending(x => x.distance).First();

            distance += nextGroup.distance + (nextGroup.group.Value - 1) * _waypoints.Length;

            groups.Remove(nextGroup.group.Key);
            currPos = nextGroup.group.Key;
        }

        return new PuzzleResultLong(distance);
    }

    private long CalculateTravelDistance(int nextPos, int curPos)
    {
        var travelDistance = nextPos - curPos;
        if (travelDistance <= 0)
        {
            travelDistance = _waypoints.Length + travelDistance;
        }

        return travelDistance;
    }
}