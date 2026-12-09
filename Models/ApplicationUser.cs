using Microsoft.AspNetCore.Identity;

namespace DotnetTP.Models;

public sealed class ApplicationUser : IdentityUser
{
    public string? City { get; set; }

    // Customer is stored in RentalDbContext, so this is an application-level link,
    // not a cross-database foreign key.
    public int? CustomerId { get; set; }
}
