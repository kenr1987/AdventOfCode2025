using Aoc2024Day01.Models;

namespace Aoc2024Day01.Day1;

public class Day1
{
    private Dial _dial = new(50);
    string[] _lines = File.ReadAllLines("Input\\input_1.txt");

    public int GetPassword()
    {
        _dial.DialSequence(_lines);
        return _dial.NumberOfTimesEndingAtZero;
    }

    public int GetPassword2()
    {
        _dial.DialSequence(_lines);
        return _dial.Method0X434C49434BCounter;
    }
}
