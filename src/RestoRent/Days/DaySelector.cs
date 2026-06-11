using RestoRent.Models;

namespace RestoRent.Days;

// Constructor (dependency) injection: the selector receives whichever IDay it
// should report on and never needs to know which concrete day it was given.

public sealed class DaySelector
{
    private readonly IDay _day;

    public DaySelector(IDay day)
    {
        _day = day;
    }

    public void ShowTimings(Restaurant restaurant)
    {
        var timings = _day.GetTimings(restaurant);

        Console.WriteLine(string.Equals(timings, "Closed", StringComparison.OrdinalIgnoreCase)
            ? $"The restaurant is closed on {_day.Name}."
            : $"The timings for {_day.Name} are {timings}");
    }
}
