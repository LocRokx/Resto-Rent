using RestoRent.Data;
using RestoRent.Models;

namespace RestoRent.Services;

// Single Responsibility Principle: this class only displays things.
// Its dependencies arrive through the constructor (DIP) instead of being
// constructed internally with `new MongoConnection()` as in the coursework.

public sealed class Display : IRestaurantDisplay
{
    private readonly IRestaurantRepository _repository;
    private readonly IRatingCalculator _calculator;

    public Display(IRestaurantRepository repository, IRatingCalculator calculator)
    {
        _repository = repository;
        _calculator = calculator;
    }

    public void ShowRestaurants()
    {
        var restaurants = _repository.LoadAll();

        if (restaurants.Count == 0)
        {
            Console.WriteLine("No restaurants found. Did you import the seed data? (see README)");
            return;
        }

        Console.WriteLine("List of Restaurants :");
        foreach (var restaurant in restaurants)
        {
            Console.Write($"\t{restaurant.RestaurantId}.{restaurant.Name} ");
            Console.Write("----");
            Console.WriteLine($" Rating : {_calculator.AverageRating(restaurant)}\n");
        }
    }

    public void ShowAllTimings(OperatingHours hours)
    {
        Console.WriteLine("OPEN ON : ");
        Console.WriteLine($"Monday    : {hours.Monday}");
        Console.WriteLine($"Tuesday   : {hours.Tuesday}");
        Console.WriteLine($"Wednesday : {hours.Wednesday}");
        Console.WriteLine($"Thursday  : {hours.Thursday}");
        Console.WriteLine($"Friday    : {hours.Friday}");
        Console.WriteLine($"Saturday  : {hours.Saturday}");
        Console.WriteLine($"Sunday    : {hours.Sunday}");
        Console.WriteLine();
    }
}
