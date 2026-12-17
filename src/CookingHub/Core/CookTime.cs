using System.Collections.Generic;
using System.Linq;

namespace CookingHub.Core;

/// <summary>
/// How long a pot started with its cooking screen closed cooks. The game's rule (Reducer_Web_Cooking.CalcCookDuration)
/// is asked first, so the pot takes as long as the Cook button would give it. When that rule cannot be asked, the pot
/// cooks for all of its dishes' times added up, which is what the game does since 1.2 (CalcBaseCookDuration).
/// </summary>
public static class CookTime
{
    /// <summary>The time the game gives a dish whose recipe row is missing.</summary>
    public const int MissingDishSeconds = 30;

    /// <summary>
    /// Every dish's time added up, over the stove's speed, times the difficulty's cook time multiplier
    /// (DifficultyExtraParams.CookDurationMul). A stove with no speed set cooks at normal speed.
    /// </summary>
    public static float AllDishes(IEnumerable<int> recipeCookTimes, float speedRate, float durationMul = 1f) =>
        recipeCookTimes.Sum() / (speedRate > 0 ? speedRate : 1f) * Multiplier(durationMul);

    /// <summary>One dish's time, the same way as <see cref="AllDishes"/>.</summary>
    public static float FirstDish(int recipeCookTime, float speedRate, float durationMul = 1f) =>
        AllDishes(new[] { recipeCookTime }, speedRate, durationMul);

    /// <summary>The difficulty's cook time multiplier, 1 when it is not a usable number.</summary>
    public static float Multiplier(float durationMul) =>
        durationMul > 0 && !float.IsNaN(durationMul) && !float.IsInfinity(durationMul) ? durationMul : 1f;

    /// <summary>The game's time when it gave a usable one, else the time worked out here.</summary>
    public static float Pick(float? gameTime, float fallback) =>
        gameTime is { } time && time > 0 && !float.IsNaN(time) && !float.IsInfinity(time) ? time : fallback;
}
