using EFCTask.Data;
using EFCTask.Models;
using Microsoft.EntityFrameworkCore;

using (CinemaDbContext db = new CinemaDbContext())
{
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();

    Genre genre1 = new Genre { Name = "Бойовик" };
    Genre genre2 = new Genre { Name = "Комедія" };
    Genre genre3 = new Genre { Name = "Драма" };
    Genre genre4 = new Genre { Name = "Жахи" };
    db.Genres.AddRange(genre1, genre2, genre3, genre4);

    Movie movie1 = new Movie { Title = "Бетмен", Year = 2023, DurationMinutes = 135, GenreId = 1 };
    Movie movie2 = new Movie { Title = "Швидкісний поїзд", Year = 2025, DurationMinutes = 96, GenreId = 2 };
    Movie movie3 = new Movie { Title = "Над безоднею", Year = 2020, DurationMinutes = 80, GenreId = 4 };
    Movie movie4 = new Movie { Title = "Три тисячі років бажань", Year = 2022, DurationMinutes = 120, GenreId = 3 };
    Movie movie5 = new Movie { Title = "Uncharted: Незвідане", Year = 2026, DurationMinutes = 110, GenreId = 1 };
    Movie movie6 = new Movie { Title = "Топ Ґан: Меверік", Year = 2025, DurationMinutes = 90, GenreId = 1 };
    db.Movies.AddRange(movie1, movie2, movie3, movie4, movie5, movie6);

    Hall hall1 = new Hall { Name = "Big hall", SeatsCount = 450 };
    Hall hall2 = new Hall { Name = "Small hall", SeatsCount = 200 };
    db.Halls.AddRange(hall1, hall2);

    Session session1 = new Session { MovieId = 6, HallId = 1, StartTime = new DateTime(2024, 10, 20), TicketPrice = 150 };
    Session session2 = new Session { MovieId = 2, HallId = 2, StartTime = new DateTime(2026, 05, 06), TicketPrice = 120 };
    Session session3 = new Session { MovieId = 1, HallId = 1, StartTime = new DateTime(2023, 10, 20), TicketPrice = 250 };
    Session session4 = new Session { MovieId = 3, HallId = 2, StartTime = new DateTime(2022, 10, 20), TicketPrice = 180 };
    Session session5 = new Session { MovieId = 5, HallId = 1, StartTime = new DateTime(2026, 05, 06), TicketPrice = 130 };
    Session session6 = new Session { MovieId = 4, HallId = 2, StartTime = new DateTime(2026, 04, 30), TicketPrice = 200 };
    Session session7 = new Session { MovieId = 6, HallId = 1, StartTime = new DateTime(2025, 05, 30), TicketPrice = 350 };
    Session session8 = new Session { MovieId = 1, HallId = 2, StartTime = new DateTime(2022, 10, 21), TicketPrice = 220 };

    db.Sessions.AddRange(session1, session2, session3, session4, session5, session6, session7, session8);


    db.SaveChanges();
}

async Task ConsoleTask()
{
    bool running = true;
    while (running)
    {
        Console.WriteLine("------------------");
        Console.WriteLine("1. Add new film");
        Console.WriteLine("2. Change ticket price on a certain session");
        Console.WriteLine("3. Delete session by Id");
        Console.WriteLine("4. Select all film");
        Console.WriteLine("5. Select all films with their genre name");
        Console.WriteLine("6. Select all sessions with info about film and hall");
        Console.WriteLine("7. Select all sessions with films and their genres");
        Console.WriteLine("8. Select films where duration is more than 120 minutes and sorted by year");
        Console.WriteLine("9. Select number of all films in every genre");
        Console.WriteLine("10. Select title, hall and price of session with the most cheap ticket");
        Console.WriteLine("11. Select all sessions which are meant to happen today");
        Console.WriteLine("12. Select number of all seats in all halls where is running the certain film (by name)");
        Console.WriteLine("13. Show aphish");
        Console.WriteLine("14. Find the genre that is the mmost profitable");
        Console.WriteLine("15. Exit");
        Console.Write("Choose your action -> ");


        int choice = int.Parse(Console.ReadLine());
        Console.WriteLine("------------------");

        if (choice == 1)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    Console.Write("Enter title of the movie -> ");
                    string title = Console.ReadLine();
                    Console.Write("Enter year of the movie -> ");
                    int year = int.Parse(Console.ReadLine());
                    Console.Write("Enter duration of the movie (in minutes) -> ");
                    int duration = int.Parse(Console.ReadLine());
                    var genres = db.Genres.ToList();
                    Console.WriteLine("Genres list: ");
                    foreach (var g in genres) Console.WriteLine($"{g.Id}. {g.Name}");
                    Console.Write("Enter id of the genre from 1 to 4 -> ");
                    int genre = int.Parse(Console.ReadLine());

                    Movie movie = new Movie
                    {
                        Title = title,
                        Year = year,
                        DurationMinutes = duration,
                        GenreId = genre,
                    };

                    db.Movies.Add(movie);
                    db.SaveChanges();
                    Console.WriteLine("Movie is added");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 2)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    var sessions = db.Sessions.ToList();
                    Console.WriteLine("Sessions list: ");
                    foreach (var s in sessions) Console.WriteLine($"{s.Id}. {s.MovieId} - {s.HallId} - {s.StartTime} - {s.TicketPrice}");

                    Console.Write("Enter ID of session ticket you want to change -> ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Enter new ticket price -> ");
                    decimal price = decimal.Parse(Console.ReadLine());


                    Session? session = db.Sessions.FirstOrDefault(s => s.Id.Equals(id));

                    if (session != null)
                    {
                        session.TicketPrice = price;
                        db.Sessions.Update(session);
                        db.SaveChanges();
                    }
                    Console.WriteLine("Ticket price is changed");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 3)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    var sessions = db.Sessions.ToList();
                    Console.WriteLine("Sessions list: ");
                    foreach (var s in sessions) Console.WriteLine($"{s.Id}. {s.MovieId} - {s.HallId} - {s.StartTime} - {s.TicketPrice}");

                    Console.Write("Enter ID of session you want to delete -> ");
                    int id = int.Parse(Console.ReadLine());

                    Session? session = db.Sessions.FirstOrDefault(s => s.Id.Equals(id));
                    if (session != null)
                    {
                        db.Sessions.Remove(session);
                        db.SaveChanges();
                    }
                    Console.WriteLine("Session is deleted");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 4)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    var movies = db.Movies.ToList();
                    Console.WriteLine("Movies list: ");
                    foreach (var movie in movies) Console.WriteLine($"{movie.Id}. {movie.Title} - {movie.Year}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 5)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    var movies = db.Movies.Include(g => g.Genre).ToList();
                    foreach (var m in movies)
                    {
                        Console.WriteLine($"{m.Id}. {m.Title} - {m.Genre.Name}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 6)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    var sessions = db.Sessions.Include(s => s.Movie).Include(s => s.Hall).ToList();
                    foreach (var s in sessions)
                    {
                        Console.WriteLine($"Hall {s.Hall.Name} | {s.Movie.Title} | {s.StartTime} | {s.TicketPrice}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 7)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    var sessions = db.Sessions.Include(s => s.Movie).ThenInclude(m => m.Genre).ToList();
                    foreach (var s in sessions)
                    {
                        Console.WriteLine($"{s.Movie.Title} | {s.Movie.Genre.Name} | {s.StartTime} | {s.TicketPrice}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 8)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    var movies = db.Movies.Where(m => m.DurationMinutes >= 120).OrderBy(m => m.Year).ToList();
                    Console.WriteLine("Movies list sorted by years: ");
                    foreach (var movie in movies) Console.WriteLine($"{movie.Title} - {movie.Year} - {movie.DurationMinutes}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 9)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    var genres = db.Movies.GroupBy(m => m.Genre.Name).Select(g => new
                    {
                        Name = g.Key,
                        Count = g.Count()
                    }).ToList();
                    Console.WriteLine("List of genres and number of movies in each: ");
                    foreach (var genre in genres) Console.WriteLine($"{genre.Name} - {genre.Count}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 10)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    var session = db.Sessions.Include(s => s.Movie).Include(s => s.Hall).OrderBy(s => s.TicketPrice).FirstOrDefault();
                    Console.WriteLine($"{session.Movie.Title} - {session.Hall.Name} - {session.TicketPrice}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 11)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    var sessions = db.Sessions.Where(s => s.StartTime == DateTime.Today).Include(s => s.Movie).ToList();
                    Console.WriteLine("Movies list sorted by years: ");
                    foreach (var session in sessions) Console.WriteLine($"{session.Id}. {session.Movie.Title} - {session.StartTime} - {session.TicketPrice}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 12)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    Console.Write("Enter the name of the movie -> ");

                    string movie = Console.ReadLine();

                    var totalSeats = db.Sessions
                        .Where(s => s.Movie.Title == movie)
                        .Select(s => s.Hall)
                        .Distinct()
                        .Sum(h => h.SeatsCount);

                    Console.WriteLine($"The overall number of seats for movie '{movie}': {totalSeats}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 13)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    var today = DateTime.Today;

                    var aphish = db.Sessions
                        .Where(s => s.StartTime.Date == today)
                        .Include(s => s.Hall)
                        .Include(s => s.Movie)
                        .GroupBy(s => s.Hall.Name)
                        .ToList();

                    foreach (var hallGroup in aphish)
                    {
                        Console.WriteLine($"--- Hall: {hallGroup.Key} ---");
                        var movieGroups = hallGroup.GroupBy(s => s.Movie.Title);

                        foreach (var movieGroup in movieGroups)
                        {
                            var minPrice = movieGroup.Min(s => s.TicketPrice);
                            var maxPrice = movieGroup.Max(s => s.TicketPrice);

                            Console.WriteLine($"Movie: '{movieGroup.Key}' | Ticket: from {minPrice:C} to {maxPrice:C}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else if (choice == 14)
        {
            try
            {
                using (CinemaDbContext db = new CinemaDbContext())
                {
                    var bestGenre = db.Sessions
                        .GroupBy(s => s.Movie.Genre.Name) 
                        .Select(group => new
                        {
                            GenreName = group.Key,
                            PotentialIncome = group.Sum(s => (double)s.TicketPrice * s.Hall.SeatsCount)
                        })
                        .OrderByDescending(g => g.PotentialIncome)
                        .FirstOrDefault();

                    if (bestGenre != null)
                    {
                        Console.WriteLine($"The most profutable genre: {bestGenre.GenreName} ({bestGenre.PotentialIncome:N2} UAH)");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
                running = false;
            }
        }
        else
        {
            Console.WriteLine("Exiting the program");
            running = false;
        }
    }
}

await ConsoleTask();