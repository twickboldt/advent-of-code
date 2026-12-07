namespace Runner.Puzzles._2026;

public class Day6 : DailyPuzzle
{
    public override int Year => 2026;
    public override int Day => 6;

    public override PuzzleResultLong SolvePuzzle1(string[] input)
    {
        var connectedLights = ConnectAllLights(input);
        var edgeLights = connectedLights.Where(light => light.Value.Count == 2).ToArray();
        var neededDistanceToEdge = (int)Math.Sqrt(connectedLights.Count) - 1;

        foreach (var light in connectedLights)
        {
            if (edgeLights.All(edgeLight =>
                    ShortestPath(connectedLights, edgeLight.Key, light.Key) == neededDistanceToEdge))
            {
                return new PuzzleResultLong(light.Key);
            }
        }
        
        throw new Exception("No solution found");
    }

    public override PuzzleResultLong SolvePuzzle2(string[] input)
    {
        throw new NotImplementedException();
    }

    private static Dictionary<int, List<int>> ConnectAllLights(string[] input)
    {
        var dic = new Dictionary<int, List<int>>();
        foreach (var line in input)
        {
            var x = line.Split('-');
            var baseLight = int.Parse(x[0]);
            var connectedLights = x[1].Split(',').Select(int.Parse).ToList();
            if (dic.TryGetValue(baseLight, out var connected))
            {
                connected.AddRange(connectedLights);
            }
            else
            {
                dic.Add(baseLight, connectedLights);
            }

            foreach (var light in connectedLights)
            {
                if (dic.TryGetValue(light, out var lights))
                {
                    lights.Add(baseLight);
                }
                else
                {
                    dic.Add(light, [baseLight]);
                }
            }
        }

        return dic;
    }

    private static int ShortestPath(Dictionary<int, List<int>> connectedLights, int startLight, int endLight)
    {
        var pathMemory = new Dictionary<int, int> { [startLight] = startLight };
        var queue = new Queue<int>([startLight]);

        while (queue.TryDequeue(out var currentLight))
        {
            if (currentLight == endLight)
            {
                var path = new List<int>();
                for (var n = endLight; n != startLight; n = pathMemory[n])
                {
                    path.Add(n);
                }

                path.Add(startLight);
                return path.Count -1;
            }

            foreach (var nextLight in connectedLights.GetValueOrDefault(currentLight, []))
            {
                if (pathMemory.TryAdd(nextLight, currentLight))
                {
                    queue.Enqueue(nextLight);
                }
            }
        }

        return int.MaxValue;
    }
}