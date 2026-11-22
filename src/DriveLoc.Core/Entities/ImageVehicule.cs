namespace DriveLoc.Core.Entities;

public class ImageVehicule
{
    public int Id { get; set; }
    public int VehiculeId { get; set; }
    public string Chemin { get; set; } = "";           // chemin RELATIF au dossier Storage:ImagesRoot
    public bool EstPrincipale { get; set; }
}
