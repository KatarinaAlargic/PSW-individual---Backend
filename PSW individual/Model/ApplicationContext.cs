using Microsoft.EntityFrameworkCore;
using PSW_individual.Configuration;
using PSW_individual.EventSourcing.Infrastructure;
using PSW_individual.EventSourcing.Model.Problem;
using PSW_individual.Seed;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Security.Cryptography;

namespace PSW_individual.Model
{
    public class ApplicationContext : DbContext
    {
        public static ProjectConfiguration _configuration;

        public ApplicationContext(ProjectConfiguration configuration)
        {
            if (configuration != null)
            {
                _configuration = configuration;
            }
        }
        // public ApplicationContext(DbContextOptions options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Tour> Tours { get; set; }
        public DbSet<TourCategory> TourCategories { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<DomainEventEntity> DomainEvents { get; set; }
        public DbSet<Problem> Problems { get; set; }



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured)
            {
                return;
            }

            optionsBuilder.UseNpgsql(_configuration.DatabaseConfiguration.ConnectionString);

        }
        public void SetTestConnectionString(string testConnectionString)
        {
            _configuration.DatabaseConfiguration.ConnectionString = testConnectionString;
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.SeedUser();
            modelBuilder.SeedTourCategory();

            modelBuilder.Entity<User>()
             .HasMany(u => u.Interests)
             .WithMany()
             .UsingEntity<Dictionary<string, object>>(
             "UserInterest",
             j => j.HasOne<TourCategory>().WithMany().HasForeignKey("InterestId"),
             j => j.HasOne<User>().WithMany().HasForeignKey("UserId")
             );


            modelBuilder.Entity<Tour>()
              .OwnsMany(t => t.KeyPoints, kp =>
              {
                  kp.WithOwner().HasForeignKey("TourId");
                  kp.OwnsOne(k => k.Location, l =>
                  {
                      l.Property(loc => loc.Longitude).HasColumnName("Longitude");
                      l.Property(loc => loc.Latitude).HasColumnName("Latitude");
                  });
              });
            modelBuilder.Ignore<DomainEvent>();

        }
    }
}