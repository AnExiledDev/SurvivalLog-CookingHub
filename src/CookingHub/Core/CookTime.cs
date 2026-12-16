namespace CookingHub.Core;

/// <summary>
/// How long a pot started with its cooking screen closed cooks. The game's rule (Reducer_Web_Cooking.CalcCookDuration)
/// is asked first, so a pot of several dishes in Individual mode takes as long as the Cook button would give it. When
/// that rule cannot be asked, the pot cooks for its first dish's time, which is what Mix mode gives anyway.
/// </summary>
public static class CookTime
{
    /// <summary>
    /// The first dish's time over the stove's speed, times the difficulty's cook time multiplier
    /// (DifficultyExtraParams.CookDurationMul). A stove with no speed set cooks at normal speed.
    /// </summary>
    public static float FirstDish(int recipeCookTime, float speedRate, float durationMul = 1f) =>
        recipeCookTime / (speedRate > 0 ? speedRate : 1f) * Multiplier(durationMul);

    /// <summary>The difficulty's cook time multiplier, 1 when it is not a usable number.</summary>
    public static float Multiplier(float durationMul) =>
        durationMul > 0 && !float.IsNaN(durationMul) && !float.IsInfinity(durationMul) ? durationMul : 1f;

    /// <summary>The game's time when it gave a usable one, else the first dish's time.</summary>
    public static float Pick(float? gameTime, float firstDish) =>
        gameTime is { } time && time > 0 && !float.IsNaN(time) && !float.IsInfinity(time) ? time : firstDish;
}
