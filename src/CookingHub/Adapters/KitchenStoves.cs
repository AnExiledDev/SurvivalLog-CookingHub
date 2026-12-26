using System;
using System.Reflection;
using BepInEx.Unity.IL2CPP;

namespace CookingHub.Adapters;

/// <summary>
/// Kitchen Expanded's Professional Stove has a cook row that runs on power, and a fuel backup switch: with the switch on
/// and the power out, it burns the fuel in its slots. Its row can't say that, so its StoveBackup class is asked. The
/// class is found by name, so Cooking Hub runs without Kitchen Expanded. Without it, or with a version that has no
/// StoveBackup, every answer is false and every station is read by its cook row alone.
/// </summary>
internal static class KitchenStoves
{
    public const string Guid = "com.dev.survivallog.kitchenexpanded";

    private const string BackupType = "KitchenExpanded.StoveBackup";

    private static Backup? _backup;
    private static bool _isLookedUp;

    /// <summary>Whether this furniture is a Kitchen Expanded stove with its fuel backup on.</summary>
    public static bool IsBackupOn(long furnitureId, Action<string> log) => Ask(log, backup => backup.IsOn(furnitureId));

    /// <summary>Whether this furniture is a Kitchen Expanded stove that can cook right now, on power or on its backup fuel.</summary>
    public static bool CanCook(long furnitureId, Action<string> log) => Ask(log, backup => backup.CanCook(furnitureId));

    private static bool Ask(Action<string> log, Func<Backup, bool> question)
    {
        try
        {
            return Find(log) is { } backup && question(backup);
        }
        catch (Exception ex)
        {
            _backup = null;
            log($"could not ask Kitchen Expanded about its stove's fuel backup, its stoves are read as electric only: {ex.Message}");

            return false;
        }
    }

    private static Backup? Find(Action<string> log)
    {
        if (_isLookedUp) return _backup;

        _isLookedUp = true;

        if (!IL2CPPChainloader.Instance.Plugins.TryGetValue(Guid, out var info) || info.Instance == null) return null;

        _backup = Backup.Of(info.Instance.GetType().Assembly.GetType(BackupType, false));

        if (_backup == null) log("Kitchen Expanded is installed but has no fuel backup to ask about, its stoves are read as electric only");

        return _backup;
    }

    /// <summary>StoveBackup's two questions, each a public static bool method taking a furniture id.</summary>
    private sealed record Backup(Func<long, bool> IsOn, Func<long, bool> CanCook)
    {
        public static Backup? Of(Type? type)
        {
            var isOn = Question(type, "IsOn");
            var canCook = Question(type, "CanCook");

            return isOn == null || canCook == null ? null : new Backup(isOn, canCook);
        }

        private static Func<long, bool>? Question(Type? type, string name)
        {
            var method = type?.GetMethod(name, BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(long) }, null);

            return method?.ReturnType == typeof(bool) ? (Func<long, bool>)Delegate.CreateDelegate(typeof(Func<long, bool>), method) : null;
        }
    }
}
