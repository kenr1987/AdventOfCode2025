using Aoc2024Day01.Models;
using FluentAssertions;

namespace Aoc2025Tests;

public class Day3Tests
{
    [Theory]
    [InlineData("987654321111111", 98)]
    [InlineData("811111111111119", 89)]
    [InlineData("234234234234278", 78)]
    [InlineData("818181911112111", 92)]
    public void BatteryBank_Should_ReturnCorrectJoltage(string batteryConfiguration, long maxJoltageOutput)
    {
        // Arrange
        var bank = new BatteryBank(batteryConfiguration);

        // Act
        var output = bank.GetMaxOutput(2);

        // Assert
        output.Should().Be(maxJoltageOutput);
    }

    [Theory]
    [InlineData("1122222222222222212122322122212232112223122222222221322212233264122442222172232123321212292322225222", 792322225222)]
    public void BatteryBank_Should_ReturnCorrectJoltage12Batteries(string batteryConfiguration, long maxJoltageOutput)
    {
        // Arrange
        var bank = new BatteryBank(batteryConfiguration);

        // Act
        var output = bank.GetMaxOutput(12);

        // Assert
        output.Should().Be(maxJoltageOutput);
    }

    [Fact]
    public void Verification1()
    {
        // Arrange
        BatteryBankManager batteryBankManager = new
        (
            [
                "987654321111111",
                "811111111111119",
                "234234234234278",
                "818181911112111"
            ]
        );

        // Act
        var maxJoltageOutput = batteryBankManager.GetMaxJoltageOutput(2);

        // Assert
        maxJoltageOutput.Should().Be(357);
    }
}
