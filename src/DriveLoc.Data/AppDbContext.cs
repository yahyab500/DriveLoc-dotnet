using DriveLoc.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DriveLoc.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<CategorieVehicule> Categories => Set<CategorieVehicule>();
    public DbSet<Vehicule> Vehicules => Set<Vehicule>();
    public DbSet<ImageVehicule> ImagesVehicules => Set<ImageVehicule>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Paiement> Paiements => Set<Paiement>();
    public DbSet<Entretien> Entretiens => Set<Entretien>();

    // Regles valables pour TOUTES les entites.
    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<decimal>().HavePrecision(10, 2);   // montants : 10 chiffres dont 2 decimales
        builder.Properties<Enum>().HaveConversion<string>();   // enums stockes en texte (lisible en base)
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Champs uniques
        modelBuilder.Entity<Utilisateur>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Client>().HasIndex(c => c.Cin).IsUnique();
        modelBuilder.Entity<Client>().HasIndex(c => c.Email).IsUnique();
        modelBuilder.Entity<Vehicule>().HasIndex(v => v.Immatriculation).IsUnique();
        modelBuilder.Entity<Reservation>().HasIndex(r => r.Code).IsUnique();

        // Interdire de supprimer une categorie, un client ou un vehicule encore utilises
        modelBuilder.Entity<Vehicule>()
            .HasOne(v => v.Categorie).WithMany(c => c.Vehicules)
            .HasForeignKey(v => v.CategorieId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.Client).WithMany(c => c.Reservations)
            .HasForeignKey(r => r.ClientId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.Vehicule).WithMany(v => v.Reservations)
            .HasForeignKey(r => r.VehiculeId).OnDelete(DeleteBehavior.Restrict);

        // Les images, entretiens et paiements sont supprimes avec leur "parent" (comportement par defaut).
    }
}
