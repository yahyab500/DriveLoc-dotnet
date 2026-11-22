using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;

namespace DriveLoc.Infrastructure.Logging;

public static class LoggingExtensions
{
    // A appeler au demarrage :  services.AddDriveLocLogging(configuration);
    // Ensuite, dans n'importe quelle classe : injecter ILogger<MaClasse> et ecrire _logger.LogInformation("...").
    // Les logs vont dans la console et dans logs/driveloc-AAAAMMJJ.log (un fichier par jour).
    public static IServiceCollection AddDriveLocLogging(this IServiceCollection services, IConfiguration configuration)
    {
        string cheminFichier = configuration["Logs:Path"] ?? "logs/driveloc-.log";

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)   // pas de SQL dans les logs
            .WriteTo.Console()
            .WriteTo.File(cheminFichier, rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14)
            .CreateLogger();

        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog(dispose: true);
        });

        return services;
    }
}
