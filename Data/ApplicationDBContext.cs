using DotnetTP.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DotnetTP
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId);

            var path = Path.Combine(
                AppContext.BaseDirectory,
                "Data", "Seed", "genres.json"
            );

            var genres = JsonSerializer.Deserialize<List<Genre>>(
                File.ReadAllText(path),
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            ) ?? new List<Genre>();

            mb.Entity<Genre>().HasData(genres);

            mb.Entity<Movie>().HasData(
                new Movie { Id = 1, Name = "Inception", GenreId = 8, IsAvailable = true },
                new Movie { Id = 2, Name = "Gladiator", GenreId = 6, IsAvailable = true },
                new Movie { Id = 3, Name = "Interstellar", GenreId = 8, IsAvailable = true }
            );
        }
    }
}