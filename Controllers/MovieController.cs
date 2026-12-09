using DotnetTP.Models;
using DotnetTP.Services;
using DotnetTP.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP4_Dotnet.Services.Interfaces;

namespace DotnetTP.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly RentalService _rentalService;
        public MovieController(IMovieService movieService, RentalService rentalService)
        {
            _movieService = movieService;
            _rentalService = rentalService;
        }
        [HttpGet]
        public async Task<IActionResult> Test(int genreId = 8)
        {
            var movies = await _movieService.GetAvailableByGenreAsync(genreId, null, 1, 50);
            return Content(string.Join("\n", movies.Items.Select(m => $"{m.Name} - {m.Genre?.Name}")));
        }
        public async Task<IActionResult> Index()
        {
            var movies = await _movieService.GetCatalogAsync();
            return View(movies);
        }
        public async Task<IActionResult> TestService(
            [FromServices] IMovieService svc,
            [FromServices] IRentalService rentalSvc,
            int genreId = 8)
        {
            var byName  = await svc.GetByGenreNameAsync("Science-fiction");
            var ordered = await svc.GetAllOrderedAsync();
            var byId    = await svc.GetByGenreIdAsync(genreId);
            var paged   = await svc.GetAvailableByGenreAsync(genreId, null, 1, 5);
            var early   = await svc.GetAvailableByGenreTooEarlyAsync(genreId, 5);
            var list    = await svc.GetMovieListAsync();
            var counts  = await svc.GetMovieCountByGenreAsync();
            var search  = await svc.SearchAsync("the", genreId, onlyAvailable: true);
            var canDelete = await svc.CanDeleteGenreAsync(genreId);
            var lastRentals = await svc.GetLastRentalsAsync(customerId: 1, count: 5);
            var mostRented = await svc.GetMostRentedMoviesAsync(top: 5);
            var neverRented = await svc.GetNeverRentedMoviesAsync();
            var averageRentals = await svc.GetAverageRentalsPerCustomerAsync();
            var rentalHistory = await rentalSvc.GetRentalHistoryAsync(customerId: 1);

            return Content(
                $"1. by name: {byName.Count}\n2. ordered: {string.Join(", ", ordered.Select(m => m.Name))}\n" +
                $"3. by id: {byId.Count}\n4. paged: {paged.Items.Count} / total {paged.TotalCount} / pages {paged.TotalPages}\n" +
                $"too early: {early.Count}\n5. projected list: {list.Count}\n" +
                $"6. genre counts: {string.Join(", ", counts.Select(c => $"{c.GenreName}={c.MovieCount}"))}\n" +
                $"7. search results: {search.Count}\n8. can delete genre {genreId}: {canDelete}\n" +
                $"9. last rentals: {lastRentals.Count}\n10. most rented: {mostRented.Count}\n" +
                $"11. never rented: {neverRented.Count}\n12. average rentals/customer: {averageRentals:F2}\n" +
                $"rental history for customer 1: {rentalHistory.Count}");
        }
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movieService.GetMovieAsync(id);

            if (movie == null)
                return NotFound();

            ViewBag.Genres = new SelectList(await _movieService.GetGenresAsync(), "Id", "Name", movie.GenreId);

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
                ViewBag.Genres = new SelectList(await _movieService.GetGenresAsync(), "Id", "Name", movie.GenreId);

                return View(movie);
            }

            await _movieService.UpdateMovieAsync(movie);

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id)
        {
            var model = await _movieService.GetMovieDetailsAsync(id);
            if (model is null)
                return NotFound();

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

            var movie = await _movieService.GetMovieAsync(id.Value);

            if (movie == null)
                return NotFound();

            return View(movie);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _movieService.DeleteMovieAsync(id);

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
        public async Task<IActionResult> Create() => await CreateViewAsync();

        private async Task<IActionResult> CreateViewAsync()
        {
            ViewBag.Genres = new SelectList(await _movieService.GetGenresAsync(), "Id", "Name");
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Genres = new SelectList(await _movieService.GetGenresAsync(), "Id", "Name", movie.GenreId);

                    return View(movie);
                }

                await _movieService.CreateMovieAsync(movie);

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

                if (await _movieService.GetMovieAsync(movieId) is null)
                    return NotFound();
                await _movieService.AddReviewAsync(movieId, rating, comment, tags, spoiler, language);

                return RedirectToAction(nameof(Details), new { id = movieId });
            }
    }
}
