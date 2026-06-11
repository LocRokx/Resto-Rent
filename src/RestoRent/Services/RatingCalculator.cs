using RestoRent.Models;

namespace RestoRent.Services;

// Single Responsibility Principle: this class only does calculations.
// The coursework version divided by the review count without checking for
// zero; a restaurant with no reviews now reports 0 instead of crashing.

public sealed class RatingCalculator : IRatingCalculator
{
    public double AverageRating(Restaurant restaurant) =>
        restaurant.Reviews.Count == 0
            ? 0
            : Math.Round(restaurant.Reviews.Average(r => r.Rating), 2);
}
