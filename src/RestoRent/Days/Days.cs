using RestoRent.Models;

namespace RestoRent.Days;

// Open/Closed Principle: supporting a new schedule type means adding a class
// that implements IDay — nothing existing has to change. Each class is sealed
// (closed for modification, open for extension through the interface).
//
// Liskov Substitution Principle: every day class below can stand in wherever
// an IDay is expected. DaySelector and ReservationService only ever talk to
// the interface.

public interface IDay
{
    string Name { get; }

    string GetTimings(Restaurant restaurant);
}

public sealed class Monday : IDay
{
    public string Name => "Monday";
    public string GetTimings(Restaurant restaurant) => restaurant.OperatingHours.Monday;
}

public sealed class Tuesday : IDay
{
    public string Name => "Tuesday";
    public string GetTimings(Restaurant restaurant) => restaurant.OperatingHours.Tuesday;
}

public sealed class Wednesday : IDay
{
    public string Name => "Wednesday";
    public string GetTimings(Restaurant restaurant) => restaurant.OperatingHours.Wednesday;
}

public sealed class Thursday : IDay
{
    public string Name => "Thursday";
    public string GetTimings(Restaurant restaurant) => restaurant.OperatingHours.Thursday;
}

public sealed class Friday : IDay
{
    public string Name => "Friday";
    public string GetTimings(Restaurant restaurant) => restaurant.OperatingHours.Friday;
}

public sealed class Saturday : IDay
{
    public string Name => "Saturday";
    public string GetTimings(Restaurant restaurant) => restaurant.OperatingHours.Saturday;
}

public sealed class Sunday : IDay
{
    public string Name => "Sunday";
    public string GetTimings(Restaurant restaurant) => restaurant.OperatingHours.Sunday;
}
