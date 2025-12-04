namespace Aoc2024Day01.Models;

public class Dial
{
    public int CurrentNumber { get; private set; } = 0;
    public int NumberOfTimesEndingAtZero { get; private set; } = 0;

    public int Method0X434C49434BCounter { get; private set; } = 0;

    public Dial(int initialNumber = 0)
    {
        CurrentNumber = initialNumber;
    }

    public void DialRight(int steps = 1)
    {
        for (int i = 0; i < steps; i++)
        {
            CurrentNumber = (CurrentNumber +=1) % 100;
            if (CurrentNumber is 0)
            {
                Method0X434C49434BCounter++;
            }
        }

        Console.WriteLine($"Current number is {CurrentNumber}");
        if (CurrentNumber is 0)
        {
            NumberOfTimesEndingAtZero++;
        }
    }

    public void DialLeft(int steps = 1)
    {
        for (int i = 0; i < steps; i++)
        {
            CurrentNumber--;
            if (CurrentNumber is 0)
            {
                Method0X434C49434BCounter++;
            }
            if (CurrentNumber < 0)
            {
                CurrentNumber += 100;
            }
        }

        Console.WriteLine($"Current number is {CurrentNumber}");
        if (CurrentNumber is 0)
        {
            NumberOfTimesEndingAtZero++;
        }
    }

    public void DialSequence(string sequence)
    {
        if (sequence[0].ToString().Equals("L", StringComparison.OrdinalIgnoreCase)
            && int.TryParse(sequence[1..], out var number))
        {
            DialLeft(number);
            return;
        }

        if (sequence[0].ToString().Equals("R", StringComparison.OrdinalIgnoreCase)
            && int.TryParse(sequence[1..], out number))
        {
            DialRight(number);
            return;
        }

        throw new ArgumentException("Invalid sequence");
    }

    public void DialSequence(string[] sequences)
    {
        var number = CurrentNumber;
        foreach (var sequence in sequences)
        {
            DialSequence(sequence);
        }
    }


}
