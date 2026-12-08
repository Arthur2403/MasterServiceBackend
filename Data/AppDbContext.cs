using ExamBackend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExamBackend.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Service> Services => Set<Service>();

        public DbSet<ServiceOrder> Orders => Set<ServiceOrder>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ServiceOrder>(entity =>
            {
                entity.Property(o => o.TotalPrice)
                    .HasColumnType("decimal(18,2)");

                entity.HasOne(o => o.Service)
                    .WithMany()
                    .HasForeignKey(o => o.ServiceId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(o => o.User)
                    .WithMany()
                    .HasForeignKey(o => o.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Service>().HasData(
                new Service
                {
                    Id = 1,
                    Title = "Gardener",
                    Description = "Cheap and high quality service of expert gardener, work with flowers, decorative bushes and trees",
                    BasePrice = 800m,
                    IsActive = true
                },
                new Service
                {
                    Id = 2,
                    Title = "Plumber",
                    Description = "Work with pipes, toilets, sinks(5 years of expirience)",
                    BasePrice = 600m,
                    IsActive = true
                },
                new Service
                {
                    Id = 3,
                    Title = "Car mechanic",
                    Description = "Provide great service for repearing and cleaning cars(Do not work with vintage cars)",
                    BasePrice = 350m,
                    IsActive = true
                });
        }
    }
}