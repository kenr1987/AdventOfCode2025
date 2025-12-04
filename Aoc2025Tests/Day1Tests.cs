using Aoc2024Day01.Models;
using FluentAssertions;

namespace Aoc2025Tests;

public class UnitTest1
{
    [Fact]
    public void DialRight_should_BeZ100()
    {
        //Arrange
        var dial = new Dial(99);

        // Act
        dial.DialRight(2);

        // Assert
        dial.CurrentNumber.Should().Be(1);
    }

    [Fact]
    public void DialLeft_should_BeZ100()
    {
        //Arrange
        var dial = new Dial(10);

        // Act
        dial.DialLeft(12);

        // Assert
        dial.CurrentNumber.Should().Be(98);
    }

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
        dial.NumberOfTimesEndingAtZero.Should().Be(3);
    }
}
