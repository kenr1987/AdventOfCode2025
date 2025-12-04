using Aoc2024Day01.Models;
using FluentAssertions;

namespace Aoc2025Tests;

public class Day4Tests
{
    // [Theory]
    // [InlineData("987654321111111", 98)]
    // [InlineData("811111111111119", 89)]
    // [InlineData("234234234234278", 78)]
    // [InlineData("818181911112111", 92)]
    // public void BatteryBank_Should_ReturnCorrectJoltage(string batteryConfiguration, long maxJoltageOutput)
    // {
    //     // Arrange
    //     var bank = new BatteryBank(batteryConfiguration);
    //
    //     // Act
    //     var output = bank.GetMaxOutput(2);
    //
    //     // Assert
    //     output.Should().Be(maxJoltageOutput);
    // }


    [Fact]
    public void VerifyInitialization()
    {
        // Arrange
        PaperRollGridManager paperRollGridManager = new
        (
            [
                "..@@.@@@@.",
                "@@@.@.@.@@",
                "@@@@@.@.@@",
                "@.@@@@..@.",
                "@@.@@@@.@@",
                ".@@@@@@@.@",
                ".@.@.@.@@@",
                "@.@@@.@@@@",
                ".@@@@@@@@.",
                "@.@.@@@.@."
            ]
        );

        // Act
        var paperRollGrid = paperRollGridManager.PaperRollGrid;

        // Assert
        paperRollGrid[0, 3].Should().Be('@');
        paperRollGrid[3, 1].Should().Be('.');
    }

    [Theory]
    [InlineData(false, false, 13)]
    [InlineData(true, false, 30)]
    [InlineData(true, true, 43)]
    public void Verification(bool removeRollsContinuously, bool rerunUntilAllRemoved, int expectedCount)
    {
        // Arrange
        PaperRollGridManager paperRollGridManager = new
        (
            [
                "..@@.@@@@.",
                "@@@.@.@.@@",
                "@@@@@.@.@@",
                "@.@@@@..@.",
                "@@.@@@@.@@",
                ".@@@@@@@.@",
                ".@.@.@.@@@",
                "@.@@@.@@@@",
                ".@@@@@@@@.",
                "@.@.@@@.@."
            ]
        );

        // Act
        var accessiblePaperRolls = paperRollGridManager.FindAccessiblePaperRolls(4, removeRollsContinuously, rerunUntilAllRemoved);

        // Assert
        accessiblePaperRolls.Should().Be(expectedCount);
    }
}
