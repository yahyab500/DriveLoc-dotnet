using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DriveLoc.Data;

// Utilise UNIQUEMENT par les commandes de migration (Add-Migration, Update-Database).
// La chaine de connexion vient des user-secrets (ConnectionStrings:Default).
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        IConfiguration config = new ConfigurationBuilder()
            .AddUserSecrets<AppDbContextFactory>()
            .AddEnvironmentVariables()
            .Build();

        string connectionString = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "Chaine de connexion manquante. Lancez : dotnet user-secrets set \"ConnectionStrings:Default\" \"...\" --project src/DriveLoc.Data");

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new AppDbContext(options);
    }
}
