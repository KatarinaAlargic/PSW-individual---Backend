using Microsoft.EntityFrameworkCore;
using PSW_individual.Model;

namespace PSW_individual.Seed
{
    public static class UserSeed
    {
        public static void SeedUser(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User()
                {
                    Id = 1,
                    Name = "Admin",
                    Surname = "Adminovic",
                    Username = "admin",
                    Password = "$2a$10$rv1H2CMRSEvw8APD1YihGeijcqykh0tlyhJO/fs2GQDYWkhPNJFDC",
                    Email = "kalargic@gmail.com",
                    Role = Model.Enums.UserRole.Admin,
                    Deleted = false
                },
                new User()
                {
                    Id = 2,
                    Name = "Autor",
                    Surname = "Autoric",
                    Username = "author",
                    Password = "$2a$10$rv1H2CMRSEvw8APD1YihGeijcqykh0tlyhJO/fs2GQDYWkhPNJFDC",
                    Email = "kalargic@gmail.com",
                    Role = Model.Enums.UserRole.TourAuthor,
                    Deleted = false
                }
            );

        }
    }
}
