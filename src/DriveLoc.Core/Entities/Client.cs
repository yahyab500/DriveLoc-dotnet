namespace DriveLoc.Core.Entities;

public class Client
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public string Cin { get; set; } = "";              // unique
    public string Telephone { get; set; } = "";
    public string Email { get; set; } = "";            // unique
    public string Adresse { get; set; } = "";
    public string NumeroPermis { get; set; } = "";
    public DateOnly ExpirationPermis { get; set; }
    public string? UserId { get; set; }                // id du compte web (ASP.NET Identity), null si pas de compte
    public List<Reservation> Reservations { get; set; } = new();
}
