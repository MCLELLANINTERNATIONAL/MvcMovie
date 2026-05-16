using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Look for any movies.
            if (context.Movie.Any())
            {
                return;   // DB has been seeded
            }
            context.Movie.AddRange(
                new Movie
                {
                    Title = "When Harry Met Sally",
                    ReleaseDate = DateTime.Parse("1989-2-12"),
                    Genre = "Romantic Comedy",
                    Rating = "R",
                    Price = 7.99M
                },
                new Movie
                {
                    Title = "Ghostbusters ",
                    ReleaseDate = DateTime.Parse("1984-3-13"),
                    Genre = "Comedy",
                    Rating = "PG",
                    Price = 8.99M
                },
                new Movie
                {
                    Title = "Ghostbusters 2",
                    ReleaseDate = DateTime.Parse("1986-2-23"),
                    Genre = "Comedy",
                    Rating = "PG",
                    Price = 9.99M
                },
                new Movie
                {
                    Title = "Rio Bravo",
                    ReleaseDate = DateTime.Parse("1959-4-15"),
                    Genre = "Western",
                    Rating = "G",
                    Price = 3.99M
                },
                new Movie
                {
                    Title = "Devil Wears Prada",
                    ReleaseDate = DateTime.Parse("2006-10-05"),
                    Genre = "Romantic Comedy",
                    Rating = "PG-13",
                    Price = 4.99M
                },
                new Movie
                {
                    Title = "Top Gun: Maverick",
                    ReleaseDate = DateTime.Parse("2022-5-27"),
                    Genre = "Action",
                    Rating = "PG-13",
                    Price = 19.99M
                },
                new Movie
                {
                    Title = "Interstellar",
                    ReleaseDate = DateTime.Parse("2014-11-07"),
                    Genre = "Science Fiction",
                    Rating = "PG-13",
                    Price = 14.99M
                },
                new Movie
                {
                    Title = "The Dark Knight",
                    ReleaseDate = DateTime.Parse("2008-7-18"),
                    Genre = "Action",
                    Rating = "G",
                    Price = 12.99M
                },
                new Movie
                {
                    Title = "Hidden Figures",
                    ReleaseDate = DateTime.Parse("2016-12-25"),
                    Genre = "Drama",
                    Rating = "PG",
                    Price = 11.99M
                },
                new Movie
                {
                    Title = "Lucy",
                    ReleaseDate = DateTime.Parse("2014-7-25"),
                    Genre = "Science Fiction",
                    Rating = "R",
                    Price = 10.99M
                }
            );
            context.SaveChanges();
        }
    }
}