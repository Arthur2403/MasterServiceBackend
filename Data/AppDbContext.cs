using ExamBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        public DbSet<Service> Services => Set<Service>();
    }
}
