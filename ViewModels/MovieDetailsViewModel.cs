
using DotnetTP.Models;

namespace DotnetTP.ViewModels
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = null!;

        public List<Customer> Customers { get; set; } = new();

        public List<Review> Reviews { get; set; } = new();

        public double AverageRating { get; set; }
    }
}
