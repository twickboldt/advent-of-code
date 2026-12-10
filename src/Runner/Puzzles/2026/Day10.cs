using Runner.Utils;

namespace Runner.Puzzles._2026;

public class Day10 : DailyPuzzle
{
    public override int Year => 2026;
    public override int Day => 10;

    private const char RobotIdentifier = '@';
    private const char ShelterIdentifier = 'S';
    private const char CrystalIdentifier = '#';

    public override PuzzleResultLong SolvePuzzle1(string[] input)
    {
        var grids = new List<(int width, int height, Dictionary<Coordinate2D, char> tiles)>();
        var gridTiles = new List<(char, Coordinate2D)>();
        var previousGridY = -1;
        for (var y = 0; y <= input.Length; y++)
        {
            if (y == input.Length || input[y].Length == 0)
            {
                var width = input[y - 1].Length;
                var height = y - previousGridY - 1;
                grids.Add((width, height, gridTiles.ToDictionary(t => t.Item2, t => t.Item1)));

                gridTiles = [];
                previousGridY = y;

                if (y == input.Length)
                {
                    break;
                }
            }

            for (var x = 0; x < input[y].Length; x++)
            {
                gridTiles.Add((input[y][x], new Coordinate2D(x, y)));
            }
        }

        long distance = 1;
        foreach (var grid in grids)
        {
            var totalGridDistance = grid.tiles.Where(t => t.Value == RobotIdentifier)
                .Select(r => ShortestPathToShelter(grid, r.Key));
            distance = totalGridDistance.Sum() * distance;
        }

        return new PuzzleResultLong(distance);
    }

    public override PuzzleResultLong SolvePuzzle2(string[] input)
    {
        throw new NotImplementedException();
    }

    private static int ShortestPathToShelter((int width, int height, Dictionary<Coordinate2D, char> tiles) grid,
        Coordinate2D start)
    {
        var pathMemory = new Dictionary<Coordinate2D, Coordinate2D> { [start] = start };
        var queue = new Queue<Coordinate2D>([start]);

        while (queue.TryDequeue(out var currentPosition))
        {
            if (grid.tiles[currentPosition] == ShelterIdentifier)
            {
                var path = new List<Coordinate2D>();
                for (var n = currentPosition; n != start; n = pathMemory[n])
                {
                    path.Add(n);
                }

                path.Add(start);
                return path.Count - 1;
            }


            foreach (var neighbor in currentPosition.GetNeighbors())
            {
                if (!grid.tiles.TryGetValue(neighbor, out var neighborTile) || neighborTile == CrystalIdentifier)
                {
                    continue;
                }

                if (pathMemory.TryAdd(neighbor, currentPosition))
                {
                    queue.Enqueue(neighbor);
                }
            }
        }

        return int.MaxValue;
    }
}