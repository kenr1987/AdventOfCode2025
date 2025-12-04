using Aoc2024Day01.Models;

namespace Aoc2024Day01.Day3;

public class Day3
{
    private static readonly string[] Lines = File.ReadAllLines("Input\\input_3.txt");
    private readonly BatteryBankManager _batteryBankManager = new(Lines);

    public long GetMaxOutputTwoBatteries()
    {
        return _batteryBankManager.GetMaxJoltageOutput(2);
    }

    public long GetMaxOutputTwelveBatteries()
    {
        return _batteryBankManager.GetMaxJoltageOutput(12);
    }
}
