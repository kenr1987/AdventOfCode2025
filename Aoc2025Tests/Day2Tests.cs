using Aoc2024Day01.Models;
using FluentAssertions;

namespace Aoc2025Tests;

public class Day2Tests
{
    [Fact]
    public void Verification()
    {
        // Arrange
        var dial = new Dial(50);
        string[] dialSequences =
        [
            "L68",
            "L30",
            "R48",
            "L5",
            "R60",
            "L55",
            "L1",
            "L99",
            "R14",
            "L82",
        ];

        // Act
        dial.DialSequence(dialSequences);

        // Assert
        dial.CurrentNumber.Should().Be(32);
        dial.Method0X434C49434BCounter.Should().Be(6);
    }
}
