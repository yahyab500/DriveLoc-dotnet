using DriveLoc.Core.Enums;

namespace DriveLoc.Core.Infrastructure;

// ---- Email asynchrone (implemente par Sdaq) ----
public record EmailAttachment(string FileName, byte[] Content, string ContentType);
public record EmailMessage(string To, string Subject, string HtmlBody,
                           IReadOnlyList<EmailAttachment>? Attachments = null);

public interface IEmailQueue
{
    ValueTask EnqueueAsync(EmailMessage message, CancellationToken ct = default);
}

// ---- QR Code + PDF (implemente par Sdaq) ----
public interface IQrCodeService
{
    byte[] GeneratePng(string content, int pixelsPerModule = 10);
}

public record LignePaiement(DateOnly Date, TypePaiement Type, ModePaiement Mode, decimal Montant);

public record BonReservationData(
    string CodeReservation, DateTime DateEmission,
    string ClientNomComplet, string ClientCin, string ClientTelephone, string ClientEmail,
    string NumeroPermis,
    string VehiculeLibelle, string Immatriculation,
    DateOnly DateDebut, DateOnly DateFin, int NombreJours, decimal TarifJournalier,
    decimal MontantTotal, decimal Caution, StatutReservation Statut,
    IReadOnlyList<LignePaiement> Paiements, string QrContent);

public interface IPdfService
{
    byte[] GenerateBonReservation(BonReservationData data);
}

// ---- Notifications (implemente par Sdaq) ----
public interface IReservationNotifier
{
    Task NotifyConfirmationAsync(int reservationId, CancellationToken ct = default);
    Task NotifyCancellationAsync(int reservationId, CancellationToken ct = default);
}
