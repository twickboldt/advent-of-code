using Runner.Utils;

namespace Runner.Puzzles._2026;

public class Day3 : DailyPuzzle
{
    public override int Year => 2026;
    public override int Day => 3;

    public override PuzzleResultLong SolvePuzzle1(string[] input)
    {
        var grid = ConvertToGrid(input);
        long numberOfSquares = 0;
        for (var row = 0; row < grid.Length; row++)
        {
            var treeIndicesInRow = grid[row].Select((tree, treeIndex) => (tree, treeIndex)).Where(t => t.tree)
                .Select(t => t.treeIndex).ToArray();
            foreach (var treeIndex in treeIndicesInRow)
            {
                var treesBeyond = treeIndicesInRow.Where(otherTreeIndex => otherTreeIndex > treeIndex).ToArray();
                numberOfSquares += NumberOfSquares(treeIndex, row, treesBeyond);
            }
        }
        
        return new PuzzleResultLong(numberOfSquares);

        long NumberOfSquares(int upperLeftTreeIndex, int row, int[] treesBeyond)
        {
            long squares = 0;
            foreach (var upperRightTreeIndex in treesBeyond)
            {
                var diff = upperRightTreeIndex - upperLeftTreeIndex;
                if (grid.Length <= row + diff)
                {
                    // tree could only be out of bounds from now on
                    break;
                }

                if (grid[row + diff][upperLeftTreeIndex] && grid[row + diff][upperRightTreeIndex])
                {
                    squares++;
                }
            }
            
            return squares;
        }
    }

    public override PuzzleResultLong SolvePuzzle2(string[] input)
    {
        var trees = GetTreeCoordinates(input);
        var squares = new HashSet<Square>();

        for (var startTreeIndex = 0; startTreeIndex < trees.Length; startTreeIndex++)
        {
            for (var companionTreeIndex = startTreeIndex + 1; companionTreeIndex < trees.Length; companionTreeIndex++)
            {
                var line = new Line(trees[startTreeIndex], trees[companionTreeIndex]);
                
                var (square1, square2) = line.GenerateSquaresFromEdge();
                if (square1.Corners.All(trees.Contains))
                {
                    squares.Add(square1);
                }
                
                if (square2.Corners.All(trees.Contains))
                {
                    squares.Add(square2);
                }
            }
        }

        return new PuzzleResultLong(squares.Distinct().Count());
    }

    private static bool[][] ConvertToGrid(string[] input)
    {
        return [.. input.Select(row => row.Select(element => element == '#').ToArray())];
    }
    
    private static Coordinate2D[] GetTreeCoordinates(string[] input)
    {
        var trees = new List<Coordinate2D>();

        for (var row = 0; row < input.Length; row++)
        {
            for (var col = 0; col < input[row].Length; col++)
            {
                if (input[row][col] == '#')
                {
                    trees.Add(new Coordinate2D(row, col));
                }
            }
        }

        return [.. trees];
    }
}