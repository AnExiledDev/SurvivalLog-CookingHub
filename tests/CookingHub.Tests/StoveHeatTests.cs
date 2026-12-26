using CookingHub.Core;
using Xunit;

namespace CookingHub.Tests;

/// <summary>
/// The queue starts a stove only when the game's Cook button would, and Top up reads a stove's fuel only when it burns
/// some. Kitchen Expanded's Professional Stove runs on power but burns fuel during an outage when its backup is on, so
/// with the backup on it must still cook and be refueled. Stock stoves and stations must not change.
/// </summary>
public class StoveHeatTests
{
    private const int RationPress = 3;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_fuel_stove_with_fuel_in_can_cook_whatever_the_power(bool isPowerOff)
    {
        Assert.True(StoveHeat.HasHeat(StoveHeat.BurnsFuel, isPowerOff, hasFuelIn: true, canCookOnBackup: false));
    }

    [Fact]
    public void A_fuel_stove_with_no_fuel_waits_even_with_the_power_on()
    {
        Assert.False(StoveHeat.HasHeat(StoveHeat.BurnsFuel, isPowerOff: false, hasFuelIn: false, canCookOnBackup: false));
    }

    [Fact]
    public void A_power_station_cooks_while_the_power_is_on()
    {
        Assert.True(StoveHeat.HasHeat(StoveHeat.UsesPower, isPowerOff: false, hasFuelIn: false, canCookOnBackup: false));
    }

    [Fact]
    public void A_power_station_with_no_backup_waits_while_the_power_is_out()
    {
        Assert.False(StoveHeat.HasHeat(StoveHeat.UsesPower, isPowerOff: true, hasFuelIn: false, canCookOnBackup: false));
    }

    [Fact]
    public void A_power_station_whose_backup_can_cook_starts_during_an_outage()
    {
        Assert.True(StoveHeat.HasHeat(StoveHeat.UsesPower, isPowerOff: true, hasFuelIn: false, canCookOnBackup: true));
    }

    [Fact]
    public void The_ration_press_needs_neither_fuel_nor_power()
    {
        Assert.True(StoveHeat.HasHeat(RationPress, isPowerOff: true, hasFuelIn: false, canCookOnBackup: false));
    }

    [Theory]
    [InlineData(StoveHeat.BurnsFuel, false, true)]
    [InlineData(StoveHeat.BurnsFuel, true, true)]
    [InlineData(StoveHeat.UsesPower, false, false)]
    [InlineData(StoveHeat.UsesPower, true, true)]
    [InlineData(RationPress, false, false)]
    [InlineData(RationPress, true, false)]
    public void Fuel_is_read_for_a_fuel_stove_and_a_power_station_with_its_backup_on(int cookType, bool isBackupOn, bool expected)
    {
        Assert.Equal(expected, StoveHeat.ReadsFuel(cookType, isBackupOn));
    }

    [Fact]
    public void Only_a_power_station_has_backup_fuel()
    {
        Assert.False(StoveHeat.IsBackupFuel(StoveHeat.BurnsFuel));
        Assert.True(StoveHeat.IsBackupFuel(StoveHeat.UsesPower));
    }
}
