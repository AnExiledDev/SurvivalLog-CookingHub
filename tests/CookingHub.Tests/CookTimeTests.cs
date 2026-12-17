using CookingHub.Core;
using Xunit;

namespace CookingHub.Tests;

/// <summary>
/// A pot the queue starts with the screen closed must cook as long as the game's Cook button would make it: in Individual
/// mode a pot of repeated dishes takes longer than its first dish. When the game's rule cannot be asked, the pot still
/// starts, for all of its dishes' times added up.
/// </summary>
public class CookTimeTests
{
    [Fact]
    public void The_games_time_is_used_when_it_gives_one()
    {
        // Two Watermelon Juices in Individual mode: the game gives 60, the first dish alone would be 30.
        Assert.Equal(60f, CookTime.Pick(60f, CookTime.FirstDish(30, 1f)));
    }

    [Fact]
    public void The_games_time_is_used_even_when_it_is_shorter_than_the_first_dish()
    {
        // Individual mode times from the dish Mix would make first, which can be quicker than the first one started.
        Assert.Equal(20f, CookTime.Pick(20f, 45f));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0f)]
    [InlineData(-5f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void Without_a_usable_game_time_the_pot_cooks_for_its_first_dish(float? gameTime)
    {
        Assert.Equal(15f, CookTime.Pick(gameTime, CookTime.FirstDish(30, 2f)));
    }

    [Fact]
    public void A_stove_without_a_speed_cooks_at_normal_speed()
    {
        Assert.Equal(30f, CookTime.FirstDish(30, 0f));
        Assert.Equal(20f, CookTime.FirstDish(30, 1.5f));
    }

    [Fact]
    public void The_first_dish_time_follows_the_difficulty_cook_time_multiplier()
    {
        // A harder run with cooking 1.5 times slower: a 30 second dish on a stove at speed 2 takes 22.5.
        Assert.Equal(22.5f, CookTime.FirstDish(30, 2f, 1.5f));
        Assert.Equal(22.5f, CookTime.Pick(null, CookTime.FirstDish(30, 2f, 1.5f)));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void A_multiplier_that_is_not_a_usable_number_leaves_the_time_alone(float durationMul)
    {
        Assert.Equal(15f, CookTime.FirstDish(30, 2f, durationMul));
    }

    [Fact]
    public void Without_the_games_time_a_pot_of_several_dishes_cooks_for_all_of_them()
    {
        // Since game 1.2 the times add up: 30 + 45 at speed 1.5 is 50, and 75 on a run that cooks 1.5 times slower.
        Assert.Equal(50f, CookTime.Pick(null, CookTime.AllDishes(new[] { 30, 45 }, 1.5f)));
        Assert.Equal(75f, CookTime.AllDishes(new[] { 30, 45 }, 1.5f, 1.5f));
    }
}
