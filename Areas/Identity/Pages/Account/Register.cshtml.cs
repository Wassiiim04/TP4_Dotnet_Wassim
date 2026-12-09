using System.ComponentModel.DataAnnotations;
using DotnetTP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TP4_Dotnet.Services.Interfaces;

namespace DotnetTP.Areas.Identity.Pages.Account;

[AllowAnonymous]
public sealed class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ICustomerService _customers;
    private readonly ILogger<RegisterModel> _logger;

    public RegisterModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ICustomerService customers,
        ILogger<RegisterModel> logger)
        => (_userManager, _signInManager, _customers, _logger) =
            (userManager, signInManager, customers, logger);

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string ReturnUrl { get; private set; } = "/";

    public void OnGet(string? returnUrl = null) =>
        ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl! : "/";

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl! : "/";
        if (!ModelState.IsValid)
            return Page();

        var user = new ApplicationUser
        {
            UserName = Input.Email,
            Email = Input.Email,
            City = Input.City.Trim()
        };

        var createUser = await _userManager.CreateAsync(user, Input.Password);
        if (!createUser.Succeeded)
        {
            AddErrors(createUser);
            return Page();
        }

        Customer? customer = null;
        try
        {
            customer = await _customers.CreateForIdentityAsync(
                string.IsNullOrWhiteSpace(Input.Name) ? Input.Email : Input.Name.Trim(),
                Input.Email);

            user.CustomerId = customer.Id;
            var updateUser = await _userManager.UpdateAsync(user);
            if (!updateUser.Succeeded)
            {
                AddErrors(updateUser);
                await CompensateAsync(user, customer);
                return Page();
            }

            var addRole = await _userManager.AddToRoleAsync(user, "Customer");
            if (!addRole.Succeeded)
            {
                AddErrors(addRole);
                await CompensateAsync(user, customer);
                return Page();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Registration could not create the linked customer record.");
            if (customer is not null)
                await _customers.DeleteAsync(customer.Id);
            await _userManager.DeleteAsync(user);
            ModelState.AddModelError(string.Empty,
                "We couldn't finish creating your customer account. Please try again.");
            return Page();
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return LocalRedirect(ReturnUrl);
    }

    private async Task CompensateAsync(ApplicationUser user, Customer customer)
    {
        await _customers.DeleteAsync(customer.Id);
        await _userManager.DeleteAsync(user);
    }

    private void AddErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);
    }

    public sealed class InputModel
    {
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 8)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
