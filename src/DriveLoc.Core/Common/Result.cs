namespace DriveLoc.Core.Common;

// Resultat d'une operation : reussite, ou echec avec une cle d'erreur (voir ErrorKeys).
// On n'envoie pas d'exception a l'interface : elle lit ErrorKey et affiche un message en francais.
public record Result(bool IsSuccess, string? ErrorKey = null)
{
    public static Result Ok() => new(true);
    public static Result Fail(string errorKey) => new(false, errorKey);
}

public record Result<T>(bool IsSuccess, T? Value = default, string? ErrorKey = null)
{
    public static Result<T> Ok(T value) => new(true, value);
    public static Result<T> Fail(string errorKey) => new(false, default, errorKey);
}
