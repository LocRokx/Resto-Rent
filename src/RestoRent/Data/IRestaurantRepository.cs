using RestoRent.Models;

namespace RestoRent.Data;

// Dependency Inversion Principle: the services depend on this abstraction,
// not on MongoDB directly. Swapping the database means writing one new class.

public interface IRestaurantRepository
{
    List<Restaurant> LoadAll();

    Restaurant? LoadById(int restaurantId);

    void AddReservation(Reservation reservation);

    int CountReservations(int restaurantId, string day);
}
