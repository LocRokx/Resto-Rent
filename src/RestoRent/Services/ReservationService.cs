using MongoDB.Driver;
using RestoRent.Data;
using RestoRent.Days;
using RestoRent.Models;

namespace RestoRent.Services;

// Single Responsibility Principle: this class only handles reservations.
//
// Changes from the coursework version:
//  - `goto up:` / `goto toptime:` / `goto confirm:` replaced with while loops.
//  - The seven-case switch with DaysSelector ds1..ds7 collapsed into a single
//    dictionary lookup. The LSP demonstration is intact — every entry is an
//    IDay subtype handed to DaySelector through constructor injection.
//  - ReserveTable used to print a random number and store nothing; it now
//    computes real availability (total tables minus confirmed bookings for
//    that day) and persists the reservation to MongoDB.

public sealed class ReservationService : IReservationService
{
    private static readonly IReadOnlyDictionary<int, IDay> DayMenu = new Dictionary<int, IDay>
    {
        [1] = new Monday(),
        [2] = new Tuesday(),
        [3] = new Wednesday(),
        [4] = new Thursday(),
        [5] = new Friday(),
        [6] = new Saturday(),
        [7] = new Sunday(),
    };

    private readonly IRestaurantRepository _repository;
    private readonly IRestaurantDisplay _display;

    public ReservationService(IRestaurantRepository repository, IRestaurantDisplay display)
    {
        _repository = repository;
        _display = display;
    }

    public void ReserveTime()
    {
        Console.WriteLine("RESERVATION DETAILS");

        var keepGoing = true;
        while (keepGoing)
        {
            try
            {
                _display.ShowRestaurants();

                Console.Write("Pick the number : ");
                if (!int.TryParse(Console.ReadLine(), out var number))
                {
                    Console.WriteLine("\nPlease enter a number from the list.\n");
                    continue;
                }

                var restaurant = _repository.LoadById(number);
                if (restaurant is null)
                {
                    Console.WriteLine("\nNo restaurant with that number — try again.\n");
                    continue;
                }

                Console.WriteLine($"\n\n\t{restaurant.Name.ToUpper()}");

                var day = PickDay(restaurant);
                if (day is not null)
                {
                    new DaySelector(day).ShowTimings(restaurant);
                    ReserveTable(restaurant, day.Name);
                }

                keepGoing = AskToContinue();
            }
            catch (Exception e) when (e is MongoException or TimeoutException)
            {
                Console.WriteLine("\n\tOH NO :(\n\tWe noticed a problem!\n");
                Console.WriteLine($"Problem : could not reach MongoDB ({e.Message})");
                Console.WriteLine("Is the database running? Try: docker compose up -d\n");
                keepGoing = AskToContinue();
            }
        }
    }

    public void ReserveTable(Restaurant restaurant, string day)
    {
        var booked = _repository.CountReservations(restaurant.RestaurantId, day);
        var available = Math.Max(0, restaurant.TotalTables - booked);

        Console.WriteLine($"Tables Available at this time : {available}");
        if (available == 0)
        {
            Console.WriteLine("Please choose another time!");
            return;
        }

        Console.Write("Book a table? (Y/N) : ");
        var answer = (Console.ReadLine() ?? string.Empty).Trim();
        if (!answer.StartsWith("Y", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        Console.Write("Name for the reservation : ");
        var guestName = (Console.ReadLine() ?? string.Empty).Trim();
        if (guestName.Length == 0)
        {
            guestName = "Guest";
        }

        Console.Write("Party size : ");
        int partySize;
        while (!int.TryParse(Console.ReadLine(), out partySize) || partySize <= 0)
        {
            Console.Write("Please enter a positive number : ");
        }

        _repository.AddReservation(new Reservation
        {
            RestaurantId = restaurant.RestaurantId,
            RestaurantName = restaurant.Name,
            Day = day,
            GuestName = guestName,
            PartySize = partySize,
            CreatedAtUtc = DateTime.UtcNow,
        });

        Console.WriteLine($"\nReservation confirmed for {guestName} ({partySize} guests) at {restaurant.Name} on {day}.\n");
    }

    private IDay? PickDay(Restaurant restaurant)
    {
        while (true)
        {
            Console.WriteLine("" +
                              "When do you wanna book your table??" +
                              "\n\t1.Monday" +
                              "\n\t2.Tuesday" +
                              "\n\t3.Wednesday" +
                              "\n\t4.Thursday" +
                              "\n\t5.Friday" +
                              "\n\t6.Saturday" +
                              "\n\t7.Sunday" +
                              "\n\t0.All Timings" +
                              "");

            Console.Write("Day : ");
            if (!int.TryParse(Console.ReadLine(), out var choice))
            {
                Console.WriteLine("\nInvalid Option!!!\n");
                continue;
            }

            if (choice == 0)
            {
                _display.ShowAllTimings(restaurant.OperatingHours);
                continue; // show everything, then let the user pick a day
            }

            if (DayMenu.TryGetValue(choice, out var day))
            {
                return day;
            }

            Console.WriteLine("\nInvalid Option!!!\n");
        }
    }

    private static bool AskToContinue()
    {
        while (true)
        {
            Console.Write("Want to continue??? : ");
            var answer = (Console.ReadLine() ?? string.Empty).Trim();

            if (answer.StartsWith("Y", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (answer.StartsWith("N", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nExiting...");
                return false;
            }

            Console.WriteLine("Please enter Yes or No!!");
        }
    }
}
