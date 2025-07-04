using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebApplication1.Data;
using System;
using System.Linq;
using WebApplication1.Models;

namespace WebApplication1.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new WebApplication1Context(
            serviceProvider.GetRequiredService<
                DbContextOptions<WebApplication1Context>>()))
        {
            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }
            context.Movie.AddRange(
                new Movie
                {
                    title = "When Harry Met Sally",
                    ReleaseDate = DateTime.Parse("1989-2-12"),
                    genre = "Romantic Comedy",
                    price = 7.99M
                },
                new Movie
                {
                    title = "Ghostbusters ",
                    ReleaseDate = DateTime.Parse("1984-3-13"),
                    genre = "Comedy",
                    price = 8.99M
                },
                new Movie
                {
                    title = "Ghostbusters 2",
                    ReleaseDate = DateTime.Parse("1986-2-23"),
                    genre = "Comedy",
                    price = 9.99M
                },
                new Movie
                {
                    title = "Rio Bravo",
                    ReleaseDate = DateTime.Parse("1959-4-15"),
                    genre = "Western",
                    price = 3.99M
                }
            );
            context.SaveChanges();
        }
    }
}