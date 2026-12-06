using ExamBackend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExamBackend.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Service> Services => Set<Service>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Service>().HasData(
            new Service
            {
                Id = 1,
                Title = "Test1",
                Description = "Desc 1",
                BasePrice = 800m,
                IsActive = true
            },
            new Service
            {
                Id = 2,
                Title = "Test2",
                Description = "Desc 2",
                BasePrice = 600m,
                IsActive = true
            },
            new Service
            {
                Id = 3,
                Title = "Test3",
                Description = "Desc 3",
                BasePrice = 350m,
                IsActive = true
            }
        );
    }
}