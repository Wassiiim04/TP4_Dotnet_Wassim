using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DotnetTP.Models;
using Microsoft.AspNetCore.Authorization;
using TP4_Dotnet.Services.Interfaces;

namespace DotnetTP.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customersService;

        public CustomerController(ICustomerService customersService) => _customersService = customersService;

        public async Task<IActionResult> Index()
        {
            var customers = await _customersService.GetAllWithMembershipAsync();

            return View(customers);
        }

        public async Task<IActionResult> Create()
        {
            await LoadMembershipsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer c)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                await LoadMembershipsAsync();
                return View(c);
            }

            await _customersService.CreateAsync(c);

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadMembershipsAsync()
        {
            ViewBag.Memberships = (await _customersService.GetMembershipTypesAsync())
                .Select(m => new SelectListItem
                {
                    Text = m.Name,
                    Value = m.Id.ToString()
                })
                .ToList();
        }
    }
}
