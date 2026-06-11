using RestoRent.Data;
using RestoRent.Services;

// Composition root: the only place that knows about concrete types.
// Everything below the surface depends on interfaces (Dependency Inversion).
//
// The connection string comes from the MONGO_URI environment variable so that
// nothing sensitive is ever committed; it falls back to a local instance,
// which is what `docker compose up -d` provides.

var connectionString = Environment.GetEnvironmentVariable("MONGO_URI")
                       ?? "mongodb://localhost:27017";

IRestaurantRepository repository = new MongoRestaurantRepository(connectionString);
IRatingCalculator calculator = new RatingCalculator();
IRestaurantDisplay display = new Display(repository, calculator);
IReservationService reservations = new ReservationService(repository, display);

reservations.ReserveTime();
