namespace CookingHub.Core;

/// <summary>
/// Whether a stove can start a cook, and whether its fuel is read, from its cook row's type (Config_FurnitureCook.CookType).
/// A station that runs on power can also have a fuel backup: Kitchen Expanded's Professional Stove burns the fuel in its
/// slots while the power is out, when its backup is on. Without that mod, no station has a backup.
/// </summary>
public static class StoveHeat
{
    /// <summary>A stove that burns fuel.</summary>
    public const int BurnsFuel = 1;

    /// <summary>A station that runs on power: microwave, oven, juicer, coffee machine.</summary>
    public const int UsesPower = 2;

    /// <summary>
    /// The checks the Cook button makes before it starts: a fuel stove has fuel in, a power station has power. A power
    /// station with the power out can still start when its backup can cook (it is on and holds fuel). Anything else,
    /// like the Ration Press, always can.
    /// </summary>
    public static bool HasHeat(int cookType, bool isPowerOff, bool hasFuelIn, bool canCookOnBackup) => cookType switch
    {
        BurnsFuel => hasFuelIn,
        UsesPower => !isPowerOff || canCookOnBackup,
        _ => true,
    };

    /// <summary>Whether the stove's fuel slots are read, so they can be topped up: a fuel stove, or a power station with its backup on.</summary>
    public static bool ReadsFuel(int cookType, bool isBackupOn) => cookType == BurnsFuel || (cookType == UsesPower && isBackupOn);

    /// <summary>The fuel is only a backup when the station runs on power.</summary>
    public static bool IsBackupFuel(int cookType) => cookType != BurnsFuel;
}
