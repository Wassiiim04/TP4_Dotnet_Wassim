using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetTP.Models;
using Microsoft.AspNetCore.Mvc;
using TP4_Dotnet.Services.Interfaces;

namespace DotnetTP.Controllers
{
    public class GenreController : Controller
    {
        private readonly IGenreService _genres;
        public GenreController(IGenreService genres) => _genres = genres;
        public async Task<IActionResult> Index()
        => View(await _genres.GetAllAsync());
        public IActionResult Create() => View();
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Genre genre)
        {
        if (!ModelState.IsValid) return View(genre);
        await _genres.CreateAsync(genre);
        return RedirectToAction(nameof(Index));

        }
    }
}
