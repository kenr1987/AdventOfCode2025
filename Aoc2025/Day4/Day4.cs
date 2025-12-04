using Aoc2024Day01.Models;

namespace Aoc2024Day01.Day4;

public class Day4
{
    private static readonly string[] Lines = File.ReadAllLines("Input\\input_4.txt");
    private readonly PaperRollGridManager _paperRollGridManager = new(Lines);

    public long GetAccesiblePaperRolls()
    {
        return _paperRollGridManager.FindAccessiblePaperRolls(4);
    }

    public long GetAccesiblePaperRollsContinuouslyRemoving()
    {
        return _paperRollGridManager.FindAccessiblePaperRolls(4, true, true);
    }
}
