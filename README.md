# Resto-Rent

A console-based restaurant reservation application in C# (.NET 8) backed by MongoDB, designed around the **SOLID principles**. Users browse restaurants with their average review ratings, check opening hours for any day of the week, see live table availability, and book a table — with every reservation persisted to the database.

Originally built as my term project for *CS633P – Design Patterns* (April 2022), then modernized: structured into a proper solution layout, refactored to idiomatic C#, and made fully reproducible with Docker so anyone can clone and run it in three commands.

> Looking for isolated, single-concept demos of SOLID and the Gang of Four patterns? See my companion repo: [design-patterns-csharp](https://github.com/your-username/design-patterns-csharp). This repo is the *application* — those concepts applied to one cohesive program with a real database behind it.

## Demo

Browsing restaurants with calculated ratings:

![Restaurant list output](docs/output-restaurant-list.png)

Checking a day's timings and table availability:

![Reservation flow output](docs/output-reservation-flow.png)

*(Screenshots from the original coursework build — the current version additionally prompts for a guest name and party size and saves the booking.)*

## Architecture

![Class diagram](docs/class-diagram.png)

How each SOLID principle shows up in the code:

| Principle | Where | How |
|---|---|---|
| **S**ingle Responsibility | `Services/` | `Display` only displays, `RatingCalculator` only calculates, `ReservationService` only reserves. |
| **O**pen/Closed | `Days/Days.cs` | New schedule behavior = a new sealed class implementing `IDay`; nothing existing changes. |
| **L**iskov Substitution | `Days/` + `ReservationService` | `Monday`–`Sunday` are interchangeable wherever an `IDay` is expected. |
| **I**nterface Segregation | `Services/Interfaces.cs` | Three small contracts (`IRestaurantDisplay`, `IRatingCalculator`, `IReservationService`) instead of one fat interface. |
| **D**ependency Inversion | `Data/IRestaurantRepository.cs` + `Program.cs` | Services depend on the repository abstraction; only the composition root knows MongoDB exists. Dependencies arrive via constructor injection. |

## Getting started

Prerequisites: [.NET 8 SDK](https://dotnet.microsoft.com/download) and [Docker](https://www.docker.com/).

```bash
# 1. Start MongoDB
docker compose up -d

# 2. Import the seed data (11 restaurants with hours and reviews)
docker compose exec mongo mongoimport --db Resto --collection restos --file /seed/restaurants.json --jsonArray --drop

# 3. Run the app
dotnet run --project src/RestoRent
```

The app connects to `mongodb://localhost:27017` by default. Point it elsewhere with an environment variable — the connection string is never hard-coded:

```bash
MONGO_URI="mongodb://user:pass@host:27017" dotnet run --project src/RestoRent
```

To inspect saved bookings:

```bash
docker compose exec mongo mongosh Resto --eval "db.reservations.find().pretty()"
```

## Project structure

```
resto-rent/
├── docker-compose.yml        # MongoDB 7 with the seed folder mounted
├── seed/restaurants.json     # Sample data for the restos collection
├── docs/                     # Class diagram and output screenshots
└── src/RestoRent/
    ├── Program.cs            # Composition root — wires interfaces to implementations
    ├── Models/               # Restaurant, OperatingHours, Review, Reservation
    ├── Data/                 # IRestaurantRepository + MongoDB implementation
    ├── Days/                 # IDay, the seven day classes, DaySelector (OCP/LSP/DI)
    └── Services/             # Display, RatingCalculator, ReservationService (SRP/ISP)
```

## Changes from the original coursework

The 2022 submission worked, but I revisited it with fresher eyes before publishing:

- **`goto` → structured loops.** Control flow used `goto up:` / `goto toptime:` / `goto confirm:` labels; these are now `while` loops.
- **Real table availability.** Booking a table used to print a random number and store nothing. It now computes availability as total tables minus confirmed reservations for that day, and persists each booking to a `reservations` collection.
- **Repository abstraction.** Services constructed `MongoConnection` internally; they now receive an `IRestaurantRepository` through their constructors, making the Dependency Inversion demonstration genuine.
- **Naming and safety.** `RestrauntModel` → `Restaurant`, methods to PascalCase, the unused `Time` class removed, a divide-by-zero in the average-rating calculation guarded, and user input validated with `TryParse` instead of crashing on bad input.
- **Reproducibility.** Docker Compose + seed data replace the implicit assumption of a pre-populated local database.

## Future scope

A GUI layer on top of the console interface, reservation cancellation and date-specific (not just day-of-week) booking, and richer sorting/filtering of restaurants by cuisine, neighborhood, or rating.

## License

[MIT](LICENSE)
