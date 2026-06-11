using MongoDB.Driver;
using RestoRent.Models;

namespace RestoRent.Data;

// MongoDB-backed implementation of IRestaurantRepository.
// The connection string is supplied by the composition root (Program.cs),
// never hard-coded here.

public sealed class MongoRestaurantRepository : IRestaurantRepository
{
    private readonly IMongoCollection<Restaurant> _restaurants;
    private readonly IMongoCollection<Reservation> _reservations;

    public MongoRestaurantRepository(string connectionString, string databaseName = "Resto")
    {
        var client = new MongoClient(connectionString);
        var database = client.GetDatabase(databaseName);

        _restaurants = database.GetCollection<Restaurant>("restos");
        _reservations = database.GetCollection<Reservation>("reservations");
    }

    public List<Restaurant> LoadAll() =>
        _restaurants.Find(FilterDefinition<Restaurant>.Empty)
                    .SortBy(r => r.RestaurantId)
                    .ToList();

    public Restaurant? LoadById(int restaurantId) =>
        _restaurants.Find(r => r.RestaurantId == restaurantId).FirstOrDefault();

    public void AddReservation(Reservation reservation) =>
        _reservations.InsertOne(reservation);

    public int CountReservations(int restaurantId, string day) =>
        (int)_reservations.CountDocuments(r => r.RestaurantId == restaurantId && r.Day == day);
}
