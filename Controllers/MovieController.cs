using DotnetTP.Models;
using DotnetTP.Services;
using DotnetTP.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP4_Dotnet.Repositories;

namespace DotnetTP.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly RentalDbContext _rentalDb;
        private readonly RentalService _rentalService;
        private readonly IReviewRepository _reviews;
        private readonly IGenericRepository<Movie> _movieRepo;
        public MovieController(ApplicationDbContext db, RentalDbContext rentalDb, RentalService rentalService, IReviewRepository reviews,
        IGenericRepository<Movie> movieRepo)
        {
            _db = db;
            _rentalDb = rentalDb;
            _rentalService = rentalService;
            _reviews = reviews;
            _movieRepo = movieRepo;
        }
        [HttpGet]
        public async Task<IActionResult> Test()
        {
            var movies = await _movieRepo.GetAllAsync();
            return Ok(movies);
        }
        public IActionResult Index()
        {
            var movies = _db.Movies
                .Include(m => m.Genre)
                .ToList();

            return View(movies);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _db.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            ViewBag.Genres = new SelectList(
                _db.Genres, "Id", "Name", movie.GenreId);

            return View(movie);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Genres = new SelectList(
                    _db.Genres, "Id", "Name", movie.GenreId);

                return View(movie);
            }

            _db.Movies.Update(movie);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _db.Movies
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
                return NotFound();

            var customers = await _rentalDb.Customers
                .AsNoTracking()
                .ToListAsync();

            var reviews = await _reviews.GetByMovieIdAsync(id);

            var averageRating = await _reviews.GetAverageRatingAsync(id);

            var model = new MovieDetailsViewModel
            {
                Movie = movie,
                Customers = customers,
                Reviews = reviews.ToList(),
                AverageRating = averageRating
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int movieId, int customerId)
        {
            var result = await _rentalService.RentMovie(movieId, customerId);

            if (!result.Success)
                TempData["Error"] = result.Message;
            else
                TempData["Success"] = result.Message;

            return RedirectToAction(nameof(Details), new { id = movieId });
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _db.Movies
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        private List<Customer> getAll()
        {
            var customers = new List<Customer>
            {
                new Customer{Id= 1,Name= "Salah"},
                new Customer{Id= 2,Name= "Ali"},
                new Customer{Id= 3,Name= "Mohammed"},
                new Customer{Id= 4,Name= "Kamel"},
            };
            return customers;
        }
        public IActionResult CustomerDetails(int? id)
        {
            if (id==null)
            {
                return View("Id invalide");
            }
            var customer = getAll().FirstOrDefault(c=> c.Id == id);
            if (customer == null)
            {
                return NotFound("Client introuvable");
            }
            return View(customer);
        }
        public IActionResult Create()
            {
                ViewBag.Genres = new SelectList(_db.Genres, "Id", "Name");
                return View();
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Movie movie)
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Genres = new SelectList(
                        _db.Genres, "Id", "Name", movie.GenreId);

                    return View(movie);
                }

                movie.IsAvailable = true;

                _db.Movies.Add(movie);
                _db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> AddReview(
                int movieId,
                int rating,
                string comment,
                string? tags,
                bool spoiler,
                string? language)
            {
                if (rating < 1 || rating > 5 || string.IsNullOrWhiteSpace(comment))
                    return RedirectToAction(nameof(Details), new { id = movieId });

                var movieExists = await _db.Movies.AnyAsync(m => m.Id == movieId);

                if (!movieExists)
                    return NotFound();

                var review = new Review
                {
                    MovieId = movieId,
                    Rating = rating,
                    Comment = comment,
                    Tags = string.IsNullOrWhiteSpace(tags)
                        ? new List<string>()
                        : tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(t => t.Trim())
                            .ToList(),
                    Spoiler = spoiler,
                    Language = string.IsNullOrWhiteSpace(language) ? "fr" : language
                };

                await _reviews.AddAsync(review);

                return RedirectToAction(nameof(Details), new { id = movieId });
            }
    }
}
