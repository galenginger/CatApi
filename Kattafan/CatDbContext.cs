using Microsoft.EntityFrameworkCore;
using CatImageApi.Models;

namespace CatImageApi.Data
{
    public class CatDbContext : DbContext
    {
        public CatDbContext(DbContextOptions<CatDbContext> options) : base(options)
        {
        }

        public DbSet<Cat> Cats { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cat>().HasData(
                new Cat { Id = 1, Name = "Måns", ImageUrl = "https://cataas.com/cat/cute", Breed = "Persian" },
                new Cat { Id = 2, Name = "Findus", ImageUrl = "https://cataas.com/cat/funny", Breed = "Siamese" },
                new Cat { Id = 3, Name = "Sigge", ImageUrl = "https://cataas.com/cat/sleeping", Breed = "Maine Coon" },
                new Cat { Id = 4, Name = "Maja", ImageUrl = "https://cataas.com/cat/playing", Breed = "Bengal" },
                new Cat { Id = 5, Name = "Tiger", ImageUrl = "https://cataas.com/cat/orange", Breed = "Tabby" },
                new Cat { Id = 6, Name = "Molly", ImageUrl = "https://cataas.com/cat/kitten", Breed = "British Shorthair" },
                new Cat { Id = 7, Name = "Pansen", ImageUrl = "https://cataas.com/cat/says/meow", Breed = "Ragdoll" },
                new Cat { Id = 8, Name = "Simba", ImageUrl = "https://cataas.com/cat/white", Breed = "Sphynx" },
                new Cat { Id = 9, Name = "Tasansen", ImageUrl = "https://cataas.com/cat/black", Breed = "Scottish Fold" },
                new Cat { Id = 10, Name = "Koransen", ImageUrl = "https://cataas.com/cat/gray", Breed = "Russian Blue" },
                new Cat { Id = 11, Name = "Pelle", ImageUrl = "https://cataas.com/cat/chubby", Breed = "Exotic Shorthair" },
                new Cat { Id = 12, Name = "Lisa", ImageUrl = "https://cataas.com/cat/cute/says/hi", Breed = "Savannah" },
                new Cat { Id = 13, Name = "Skutansen", ImageUrl = "https://cataas.com/cat/angry", Breed = "Norwegian Forest Cat" },
                new Cat { Id = 14, Name = "Fansen", ImageUrl = "https://cataas.com/cat/small", Breed = "Cornish Rex" },
                new Cat { Id = 15, Name = "Kansen", ImageUrl = "https://cataas.com/cat/pretty", Breed = "Abyssinian" }
            );
        }
    }
}