using RestoRent.Models;

namespace RestoRent.Services;

// Interface Segregation Principle: three small, focused contracts instead of
// one fat interface. A class that only needs to display restaurants never has
// to know reservations exist.
//
// Coursework mapping: IDisplayRestos -> IRestaurantDisplay,
//                     ICalculations  -> IRatingCalculator,
//                     IReservation   -> IReservationService.

public interface IRestaurantDisplay
{
    void ShowRestaurants();

    void ShowAllTimings(OperatingHours hours);
}

public interface IRatingCalculator
{
    double AverageRating(Restaurant restaurant);
}

public interface IReservationService
{
    void ReserveTime();

    void ReserveTable(Restaurant restaurant, string day);
}
