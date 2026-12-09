using DotnetTP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DotnetTP.ViewModels;
using TP4_Dotnet.Services.Interfaces;

namespace DotnetTP.Controllers;

[Authorize]
[Route("[controller]")]
public sealed class RentalController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly IRentalService _rentals;

    public RentalController(UserManager<ApplicationUser> users, IRentalService rentals)
        => (_users, _rentals) = (users, rentals);

    [HttpPost("Louer/{movieId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(int movieId)
    {
        var customerId = await GetCurrentCustomerIdAsync();
        if (customerId is null)
            return Forbid();

        var result = await _rentals.RentMovie(movieId, customerId.Value);
        TempData[result.Success ? "Success" : "Error"] = result.Message;

        return result.Success
            ? RedirectToAction(nameof(MesLocations))
            : RedirectToAction("Details", "Movie", new { id = movieId });
    }

    [HttpGet("MesLocations")]
    public async Task<IActionResult> MesLocations()
    {
        var customerId = await GetCurrentCustomerIdAsync();
        if (customerId is null)
            return View(Array.Empty<RentalHistoryItemVm>());

        return View(await _rentals.GetRentalHistoryAsync(customerId.Value));
    }

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var customerId = await GetCurrentCustomerIdAsync();
        if (customerId is null)
            return NotFound();

        var rental = await _rentals.GetRentalDetailsAsync(id, customerId.Value);
        return rental is null ? NotFound() : View(rental);
    }

    private async Task<int?> GetCurrentCustomerIdAsync()
    {
        var userId = _users.GetUserId(User);
        if (userId is null)
            return null;

        var user = await _users.FindByIdAsync(userId);
        return user?.CustomerId;
    }
}
