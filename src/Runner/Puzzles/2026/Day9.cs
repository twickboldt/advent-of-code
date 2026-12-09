using System.Diagnostics.CodeAnalysis;
using System.Text;
using Runner.Enums;

namespace Runner.Puzzles._2026;

public class Day9 : DailyPuzzle
{
    public override int Year => 2026;
    public override int Day => 9;

    private static int _width;
    private static int _height;

    private static readonly Dictionary<char, long> PriceDict = new()
    {
        ['|'] = 2,
        ['-'] = 3,
        ['F'] = 5,
        ['7'] = 7,
        ['L'] = 11,
        ['J'] = 13
    };

    public override PuzzleResultLong SolvePuzzle1(string[] input)
    {
        var grid = input.Select(line => line.Select(c => c).ToArray()).ToArray();
        _height = grid.Length;
        _width = grid[0].Length;

        var tracesAdded = true;
        while (tracesAdded)
        {
            tracesAdded = false;
            for (var y = 0; y < grid.Length; y++)
            {
                for (var x = 0; x < grid[y].Length; x++)
                {
                    var currentTile = grid[y][x];
                    var leftTile = GetTile(x - 1, y);
                    var upTile = GetTile(x, y - 1);
                    var rightTile = GetTile(x + 1, y);
                    var downTile = GetTile(x, y + 1);

                    (Direction, char)[] connectedTiles =
                    [
                        (Direction.Left, leftTile), (Direction.Up, upTile), (Direction.Right, rightTile),
                        (Direction.Down, downTile)
                    ];
                    if (currentTile == '.')
                    {
                        if (CanResolve(connectedTiles, out var tile))
                        {
                            grid[y][x] = tile.Value;
                            tracesAdded = true;
                        }
                    }
                }
            }
        }

        return new PuzzleResultLong(CalculatePrice(grid));

        bool Connects((Direction direction, char tile) connectedTile)
        {
            return connectedTile.direction switch
            {
                Direction.Left => connectedTile.tile is '-' or 'L' or 'F' or '.',
                Direction.Up => connectedTile.tile is '|' or '7' or 'F' or '.',
                Direction.Right => connectedTile.tile is '-' or '7' or 'J' or '.',
                Direction.Down => connectedTile.tile is '|' or 'L' or 'J' or '.',
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        bool Blocks((Direction direction, char tile) connectedTile)
        {
            if (connectedTile.tile is '#' or 'X')
            {
                return true;
            }

            return connectedTile.direction switch
            {
                Direction.Left => connectedTile.tile is '|' or '7' or 'J',
                Direction.Up => connectedTile.tile is '-' or 'L' or 'J',
                Direction.Right => connectedTile.tile is '|' or 'L' or 'F',
                Direction.Down => connectedTile.tile is '-' or '7' or 'F',
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        char GetTile(int x, int y) => IsOutOfBounds(x, y) ? 'X' : grid[y][x];

        bool CanResolve((Direction direction, char tile)[] connectedTiles, [NotNullWhen(true)] out char? connection)
        {
            connection = null;
            Direction[] connected;
            var connections = connectedTiles.Select(ct => (ct, connects: Connects(ct))).ToArray();
            if (connections.Count(c => c.connects && c.ct.tile != '.') == 2)
            {
                connected = [.. connections.Where(c => c.connects && c.ct.tile != '.').Select(c => c.ct.direction)];
            }
            else if (connections.Count(c => c.connects) == 2)
            {
                connected = [.. connections.Where(c => c.connects).Select(c => c.ct.direction)];
            }
            else if (connections.Count(c => Blocks(c.ct)) >= 2)
            {
                connection = '#';
                return true;
            }
            else
            {
                return false;
            }

            if (connected.SequenceEqual([Direction.Left, Direction.Up]))
            {
                connection = 'J';
                return true;
            }

            if (connected.SequenceEqual([Direction.Left, Direction.Right]))
            {
                connection = '-';
                return true;
            }

            if (connected.SequenceEqual([Direction.Left, Direction.Down]))
            {
                connection = '7';
                return true;
            }

            if (connected.SequenceEqual([Direction.Up, Direction.Right]))
            {
                connection = 'L';
                return true;
            }

            if (connected.SequenceEqual([Direction.Up, Direction.Down]))
            {
                connection = '|';
                return true;
            }

            if (connected.SequenceEqual([Direction.Right, Direction.Down]))
            {
                connection = 'F';
                return true;
            }

            return false;
        }
    }

    public override PuzzleResultLong SolvePuzzle2(string[] input)
    {
        throw new NotImplementedException();
    }

    private static bool IsOutOfBounds(int x, int y)
    {
        return x < 0 || x >= _width || y < 0 || y >= _height;
    }

    private static long CalculatePrice(char[][] grid)
    {
        var sb = new StringBuilder();
        long totalPrice = 0;
        for (var y = 0; y < grid.Length; y++)
        {
            for (var x = 0; x < grid[y].Length; x++)
            {
                sb.Append(grid[y][x]);
                if (!PriceDict.TryGetValue(grid[y][x], out var price))
                {
                    continue;
                }

                var positionFactor = y + 1 + 1000 * x;
                totalPrice += price * positionFactor;
            }

            sb.AppendLine();
        }

        return totalPrice;
    }
}