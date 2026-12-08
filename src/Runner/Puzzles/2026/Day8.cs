using System.Text;

namespace Runner.Puzzles._2026;

public class Day8 : DailyPuzzle
{
    public override int Year => 2026;
    public override int Day => 8;

    public override PuzzleResultString SolvePuzzle1(string[] input)
    {
        var seed = input[0].Split(' ')[1];
        var passwordStart = int.Parse(input[1].Split(' ')[2]);
        var passwordLength = int.Parse(input[2].Split(' ')[2]);

        var neededLength = passwordStart + passwordLength;
        var counter = 1;
        while (seed.Length < neededLength)
        {
            var toAdd = seed[(counter - 1)..(2 * counter - 1)];
            seed += new string(toAdd.Reverse().ToArray());
            counter++;
        }

        return new PuzzleResultString(seed[(passwordStart - 1)..(passwordStart + passwordLength - 1)]);
    }

    public override PuzzleResultString SolvePuzzle2(string[] input)
    {
        var seed = input[0].Split(' ')[1];
        var passwordStart = long.Parse(input[1].Split(' ')[2]) + 100_000_000_000_000;
        var passwordLength = int.Parse(input[2].Split(' ')[2]);

        var chars = new List<char>();
        for (var i = 0; i < passwordLength; i++)
        {
            chars.Add(CharAt(seed, passwordStart - 1 + i));
        }

        return new PuzzleResultString(new string(chars.ToArray()));
    }

    private static char CharAt(string seed, long position)
    {
        while (position >= seed.Length)
        {
            var offset = position - seed.Length;
            var counter = 1L;
            while (offset >= counter)
            {
                offset -= counter;
                counter++;
            }

            position = 2 * counter - 2 - offset;
        }

        return seed[(int)position];
    }
}