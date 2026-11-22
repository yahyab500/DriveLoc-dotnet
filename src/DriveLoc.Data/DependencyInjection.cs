using DriveLoc.Core.Services;
using DriveLoc.Data.Seed;
using DriveLoc.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DriveLoc.Data;

public static class DependencyInjection
{
    // A appeler au demarrage du Desktop et du Web :  services.AddDriveLocData(configuration);
    public static IServiceCollection AddDriveLocData(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Chaine de connexion 'ConnectionStrings:Default' manquante (user-secrets).");

        services.AddDbContextFactory<AppDbContext>(options => options.UseNpgsql(connectionString));

        services.AddTransient<IUtilisateurService, UtilisateurService>();
        services.AddTransient<IUserAuthService, UserAuthService>();
        services.AddTransient<IClientService, ClientService>();
        services.AddTransient<ICategorieService, CategorieService>();
        services.AddTransient<IVehiculeService, VehiculeService>();
        services.AddTransient<IEntretienService, EntretienService>();
        services.AddTransient<IAvailabilityService, AvailabilityService>();
        services.AddTransient<IReservationService, ReservationService>();
        services.AddTransient<IPaiementService, PaiementService>();
        // Ihssane : ajouter ici  services.AddTransient<IAlertService, AlertService>();

        return services;
    }

    // A appeler une fois apres le demarrage : applique les migrations puis ajoute les donnees de demo.
    public static async Task InitializeDriveLocDatabaseAsync(this IServiceProvider services)
    {
        var factory = services.GetRequiredService<IDbContextFactory<AppDbContext>>();
        using var db = await factory.CreateDbContextAsync();
        await db.Database.MigrateAsync();
        await DataSeeder.SeedAsync(db);
    }
}
