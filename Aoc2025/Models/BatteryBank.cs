namespace Aoc2024Day01.Models;

public class BatteryBank(string batteryDescriptionLine)
{
    private readonly List<int> _batteries = GetDigitsArray(batteryDescriptionLine);

    public long GetMaxOutput(int numberOfActiveBatteries)
    {
        var outputString = "";
        var indexOfFirstAvailable = 0;

        for (var i = 1; i <= numberOfActiveBatteries; i++)
        {
            var availableBatteries = _batteries[indexOfFirstAvailable..^(numberOfActiveBatteries-i)];
            var max = availableBatteries.Max();
            var index = availableBatteries.IndexOf(max);
            indexOfFirstAvailable = index+indexOfFirstAvailable+1;
            outputString += $"{max}";
        }

        var maxOutput = long.Parse(outputString);
        Console.WriteLine($"Max output of configuration {batteryDescriptionLine}: {maxOutput}");
        return maxOutput;
    }

    private static List<int> GetDigitsArray(string digits)
    {
        return digits.ToCharArray().Select(c => int.Parse(c.ToString())).ToList();
    }
}
