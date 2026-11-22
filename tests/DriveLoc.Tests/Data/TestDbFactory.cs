using DriveLoc.Data;
using Microsoft.EntityFrameworkCore;

namespace DriveLoc.Tests.Data;

// Base de donnees en memoire, neuve pour chaque test.
public class TestDbFactory : IDbContextFactory<AppDbContext>
{
    private readonly DbContextOptions<AppDbContext> _options = new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .Options;

    public AppDbContext CreateDbContext() => new AppDbContext(_options);
}
