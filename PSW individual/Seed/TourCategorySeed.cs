using Microsoft.EntityFrameworkCore;
using PSW_individual.Model;

namespace PSW_individual.Seed
{
    public static class TourCategorySeed
    {

        public static void SeedTourCategory(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TourCategory>().HasData(
                new TourCategory() { Id = 1, Name = "Nature", Deleted = false },
                new TourCategory() { Id = 2, Name = "Art", Deleted = false },
                new TourCategory() { Id = 3, Name = "Sport", Deleted = false },
                new TourCategory() { Id = 4, Name = "Shopping", Deleted = false },
                new TourCategory() { Id = 5, Name = "Food", Deleted = false }
                );

        }
    }
}
