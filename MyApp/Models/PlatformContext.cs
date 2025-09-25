using Microsoft.EntityFrameworkCore;

namespace MyApp.Models
{
    public class PlatformContext : DbContext
    {
        public PlatformContext(DbContextOptions<PlatformContext> options) : base(options) { }

        public DbSet<Platform> Platforms => Set<Platform>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Platform>().HasData(
                new Platform { PlatformId = 1, Name = "NES", Manufacturer = "Nintendo", Year = 1985, Rating = 5 },
                new Platform { PlatformId = 2, Name = "PlayStation 2", Manufacturer = "Sony", Year = 2000, Rating = 5 }
            );
        }
    }
}
