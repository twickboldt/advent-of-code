using System.Diagnostics;

namespace Runner.Puzzles._2026;

public class Day5 : DailyPuzzle
{
    public override int Year => 2026;
    public override int Day => 5;
    private const int ScreenDisplayLimit = 9999;

    public override PuzzleResultLong SolvePuzzle1(string[] input)
    {
        // input is only one line
        var instructions = Instruction.Parse(input[0]);
        var combinations = Combinations(instructions);
        var numbers = combinations.Select(EvaluateInstructions);
        return new PuzzleResultLong(numbers.Distinct().Sum());
    }

    public override PuzzleResultLong SolvePuzzle2(string[] input)
    {
        // input is only one line
        var instructions = Instruction.Parse(input[0]);

        var reachedNumbers = new HashSet<int>();
        foreach (var instruction in instructions)
        {
            reachedNumbers.Add(instruction.Calculate(0));
        }

        var numbersAdded = true;
        while (numbersAdded)
        {
            numbersAdded = false;
            foreach (var number in reachedNumbers.ToArray())
            {
                foreach (var instruction in instructions)
                {
                    var calculated = instruction.Calculate(number);
                    if (calculated <= ScreenDisplayLimit && !reachedNumbers.Contains(calculated))
                    {   
                        var added = reachedNumbers.Add(calculated);
                        numbersAdded = numbersAdded || added;
                    }
                }
            }
        }
        
        return new PuzzleResultLong(reachedNumbers.Distinct().Sum());
    }

    private static int EvaluateInstructions(IReadOnlyList<Instruction> instructions)
    {
        // var debug = new StringBuilder();
        var result = 0;
        foreach (var instruction in instructions)
        {
            result = instruction.Calculate(result);
            // debug.Append(instruction);
        }

        // Console.WriteLine($"{result}: {debug}");
        return result;
    }
    
    private static List<Instruction[]> Combinations(Instruction[] instructions)
    {
        var combinations = new List<Instruction[]>();
        foreach (var i1 in instructions)
        {
            combinations.Add([i1]);

            foreach (var i2 in instructions)
            {
                combinations.Add([i1, i2]);

                foreach (var i3 in instructions)
                {
                    combinations.Add([i1, i2, i3]);
                }
            }
        }
        
        return [.. combinations];
    }
}

public enum InstructionType
{
    Append,
    Multiply,
    Divide,
    Replace,
    Octal,
    Backspace
}

[DebuggerDisplay("{ToString(),nq}")]
public record Instruction
{
    private readonly InstructionType _type;
    private readonly int _left;
    private readonly int _right;

    private Instruction(InstructionType type, int left = 0, int right = 0)
    {
        _type = type;
        _left = left;
        _right = right;
    }

    public int Calculate(int input)
    {
        return _type switch
        {
            InstructionType.Append => input * 10 + _left,
            InstructionType.Multiply => input * _right,
            InstructionType.Divide => input / _right,
            InstructionType.Replace => int.Parse(input.ToString().Replace(_left.ToString(), _right.ToString())),
            InstructionType.Octal => int.Parse(Convert.ToString(input, 8)),
            InstructionType.Backspace => input / 10,
            _ => throw new ArgumentOutOfRangeException()
        };
    }
    
    public static Instruction[] Parse(string input)
    {
        var instructions = new List<Instruction>();
        foreach (var instruction in input.Split(' '))
        {
            switch (instruction)
            {
                case "[oct]":
                    instructions.Add(new Instruction(InstructionType.Octal));
                    continue;
                case "[bksp]":
                    instructions.Add(new Instruction(InstructionType.Backspace));
                    continue;
            }

            if (instruction.Contains('-'))
            {
                var left = ParseLeft(instruction, '-');
                var right = ParseRight(instruction, '>');
                instructions.Add(new Instruction(InstructionType.Replace, left, right));
                continue;
            }
            
            if (instruction.Contains('/'))
            {
                var right = ParseRight(instruction, '/');
                instructions.Add(new Instruction(InstructionType.Divide, 0, right));
                continue;
            }
            if (instruction.Contains('*'))
            {
                var right = ParseRight(instruction, '*');
                instructions.Add(new Instruction(InstructionType.Multiply, 0, right));
                continue;
            }

            instructions.Add(new Instruction(InstructionType.Append, int.Parse(instruction[1..^1])));
        }

        return [.. instructions];

        int ParseLeft(string instruction, char separator)
        {
            return int.Parse(instruction[1..].Split(separator)[0]);
        }

        int ParseRight(string instruction, char separator)
        {
            return int.Parse(instruction.Split(separator)[1][..^1]);
        }
    }

    public override string ToString()
    {
        return _type switch
        {
            InstructionType.Append => $"[{_left}]",
            InstructionType.Multiply => $"[*{_right}]",
            InstructionType.Divide => $"[/{_right}]",
            InstructionType.Replace => $"[{_left}->{_right}]",
            InstructionType.Octal => "[oct]",
            InstructionType.Backspace => "[bksp]",
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}