using DriveLoc.Core.Services;
using DriveLoc.Data;
using DriveLoc.Infrastructure.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// Outil console : prepare la base de donnees et verifie que les services fonctionnent.

// 1. Lire la chaine de connexion (user-secrets)
IConfiguration configuration = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables()
    .Build();

// 2. Enregistrer les services (exactement comme le fera le Desktop et le Web)
var services = new ServiceCollection();
services.AddDriveLocLogging(configuration);
services.AddDriveLocData(configuration);
using var provider = services.BuildServiceProvider();

// 3. Migrations + donnees de demo (les donnees ne sont ajoutees que si la base est vide)
Console.WriteLine("Application des migrations et ajout des donnees de demo...");
await provider.InitializeDriveLocDatabaseAsync();

// 4. Nombre de lignes par table
var factory = provider.GetRequiredService<IDbContextFactory<AppDbContext>>();
using (var db = await factory.CreateDbContextAsync())
{
    Console.WriteLine();
    Console.WriteLine("Contenu de la base :");
    Console.WriteLine($"  Utilisateurs : {await db.Utilisateurs.CountAsync()}");
    Console.WriteLine($"  Clients      : {await db.Clients.CountAsync()}");
    Console.WriteLine($"  Categories   : {await db.Categories.CountAsync()}");
    Console.WriteLine($"  Vehicules    : {await db.Vehicules.CountAsync()}");
    Console.WriteLine($"  Reservations : {await db.Reservations.CountAsync()}");
    Console.WriteLine($"  Paiements    : {await db.Paiements.CountAsync()}");
    Console.WriteLine($"  Entretiens   : {await db.Entretiens.CountAsync()}");
}

// 5. Test de connexion au back-office
var auth = provider.GetRequiredService<IUserAuthService>();
var bonneConnexion = await auth.LoginAsync("admin@driveloc.ma", "Admin123!");
var mauvaiseConnexion = await auth.LoginAsync("admin@driveloc.ma", "mauvais");
Console.WriteLine();
Console.WriteLine($"Connexion admin (bon mot de passe)     : {(bonneConnexion.IsSuccess ? "OK" : "ECHEC " + bonneConnexion.ErrorKey)}");
Console.WriteLine($"Connexion admin (mauvais mot de passe) : {(mauvaiseConnexion.IsSuccess ? "ANORMAL" : "refusee comme prevu (" + mauvaiseConnexion.ErrorKey + ")")}");

// 6. Test de disponibilite : vehicules libres dans 20 jours, pour 3 jours
var debut = DateOnly.FromDateTime(DateTime.Today).AddDays(20);
var fin = debut.AddDays(3);
var availability = provider.GetRequiredService<IAvailabilityService>();
var libres = await availability.SearchAvailableAsync(debut, fin);
Console.WriteLine();
Console.WriteLine($"Vehicules disponibles du {debut} au {fin} : {libres.Count}");
foreach (var v in libres)
{
    Console.WriteLine($"  - {v.Marque} {v.Modele} ({v.Categorie?.Nom}), {v.Immatriculation}");
}

Console.WriteLine();
Console.WriteLine("Termine. Appuie sur une touche pour fermer.");
Console.ReadKey();
