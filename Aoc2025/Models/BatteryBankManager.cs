namespace Aoc2024Day01.Models;

public class BatteryBankManager(IEnumerable<string> batteryBankConfigurations)
{
    private readonly List<BatteryBank> _batteryBanks =
        batteryBankConfigurations.Select(config => new BatteryBank(config)).ToList();

    public long GetMaxJoltageOutput(int numberOfBatteries)
    {
        return _batteryBanks.Sum(batteryBank => batteryBank.GetMaxOutput(numberOfBatteries));
    }
}
