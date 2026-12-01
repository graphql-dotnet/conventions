using System;
using DataLoaderWithEFCore.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace DataLoaderWithEFCore.Data
{
    public class MovieDbContext : DbContext
    {
        public MovieDbContext(DbContextOptions<MovieDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Actor> Actors { get; set; }

        public virtual DbSet<Country> Countries { get; set; }

        public virtual DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Keep the seed values aligned with the initial migration for EF model validation.
            var movie1 = new Movie { Id = new Guid("a9d69485-4980-467c-8afe-f385935d1b86"), Title = "Johnny English Strikes Again", Genre = "Action/Adventure", ReleaseDateUtc = new DateTime(2018, 10, 12, 2, 0, 0, DateTimeKind.Utc) };
            var movie2 = new Movie { Id = new Guid("95e03cd2-1b4d-4300-8d7c-56bdf8aae646"), Title = "A Star Is Born", Genre = "Drama/Romance", ReleaseDateUtc = new DateTime(2018, 10, 4, 2, 0, 0, DateTimeKind.Utc) };

            modelBuilder.Entity<Actor>().HasData(
                new Actor { Id = new Guid("5ff76e2f-699f-41b1-8521-e633afac4141"), CountryCode = "UK", Name = "Rowan Atkinson", MovieId = movie1.Id },
                new Actor { Id = new Guid("11423353-4745-44e9-91ce-65cb4bc0e8b7"), CountryCode = "FR", Name = "Olga Kurylenko", MovieId = movie1.Id },
                new Actor { Id = new Guid("fe22e6da-c921-40b7-8b1b-782a03260e6d"), CountryCode = "US", Name = "Jake Lacy", MovieId = movie1.Id },
                new Actor { Id = new Guid("a39df656-711b-4386-abbc-8deaf4f24d09"), CountryCode = "US", Name = "Bradley Cooper", MovieId = movie2.Id },
                new Actor { Id = new Guid("8eb4ac98-6cca-4bfb-a067-bf9fd863fcc5"), CountryCode = "US", Name = "Lady Gaga", MovieId = movie2.Id },
                new Actor { Id = new Guid("65d3c8d6-cef8-4647-acb0-c8d5c9cb5bbc"), CountryCode = "US", Name = "Sam Elliott", MovieId = movie2.Id },
                new Actor { Id = new Guid("fc30f61b-b013-4590-999e-4f0a93704015"), CountryCode = "US", Name = "Andrew Dice Clay", MovieId = movie2.Id },
                new Actor { Id = new Guid("1baa4cc1-e148-4fa0-8e68-ed0089a0bdce"), CountryCode = "US", Name = "Dave Chappelle", MovieId = movie2.Id },
                new Actor { Id = new Guid("d84898af-ce94-4dd4-8c8e-4ee525a33117"), CountryCode = "US", Name = "Rebecca Field", MovieId = movie2.Id },
                new Actor { Id = new Guid("67df57b2-a8d2-41e1-8c46-fe0e68514e9b"), CountryCode = "US", Name = "Michael Harney", MovieId = movie2.Id },
                new Actor { Id = new Guid("e0d6cadf-ce5d-410c-8a19-5e20944051ce"), CountryCode = "US", Name = "Rafi Gavron", MovieId = movie2.Id },
                new Actor { Id = new Guid("4e79963d-00ad-4019-9d61-730505997022"), CountryCode = "US", Name = "Willam Belli", MovieId = movie2.Id },
                new Actor { Id = new Guid("260d7ea3-0f21-49bf-8aa5-8ccf8bd62d22"), CountryCode = "US", Name = "Halsey", MovieId = movie2.Id });

            modelBuilder.Entity<Country>().HasData(
                new Country { Code = "UK", Name = "United Kingdom" },
                new Country { Code = "FR", Name = "France" },
                new Country { Code = "US", Name = "United States" });

            modelBuilder.Entity<Movie>().HasData(movie1, movie2);
        }
    }
}
