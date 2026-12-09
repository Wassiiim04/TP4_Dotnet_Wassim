using DotnetTP.Models;
using DotnetTP.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotnetTP.Controllers;

[Authorize(Roles = "Admin")]
public sealed class UserManagementController : Controller
{
    private readonly UserManager<ApplicationUser> _users;

    public UserManagementController(UserManager<ApplicationUser> users) => _users = users;

    public async Task<IActionResult> Index()
    {
        var users = await _users.Users.AsNoTracking()
            .OrderBy(user => user.Email)
            .Select(user => new UserSummaryVm(user.Email ?? "", user.City))
            .ToListAsync();

        return View(users);
    }
}
