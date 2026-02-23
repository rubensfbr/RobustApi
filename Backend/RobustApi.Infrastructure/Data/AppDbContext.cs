using Microsoft.EntityFrameworkCore;
using RobustApi.Domain.Entities;

namespace RobustApi.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> User { get; set; }

        public DbSet<Product> Products { get; set; }

    }

}
