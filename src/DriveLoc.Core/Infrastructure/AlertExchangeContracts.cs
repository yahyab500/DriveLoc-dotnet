namespace DriveLoc.Core.Infrastructure;

// ---- Alertes (implemente par Ihssane) ----
public enum AlertType { AssuranceProche, VisiteTechniqueProche, VidangeProche, RetourEnRetard }
public enum AlertSeverity { Info, Avertissement, Critique }

public record AlertItem(AlertType Type, AlertSeverity Severity, string Message,
                        int? VehiculeId = null, int? ReservationId = null);

public interface IAlertService
{
    Task<IReadOnlyList<AlertItem>> GetActiveAlertsAsync(DateOnly today, CancellationToken ct = default);
}

// ---- Import / Export (implemente par Ihssane) ----
public enum ImportFormat { Csv, Xlsx }
public record ImportError(int Row, string Message);
public record ImportReport(int Imported, int Skipped, IReadOnlyList<ImportError> Errors);

public interface IExportService
{
    byte[] ToCsv<T>(IEnumerable<T> rows);
    byte[] ToXlsx<T>(IEnumerable<T> rows, string sheetName);
}

public interface IVehiculeImportService
{
    Task<ImportReport> ImportAsync(Stream file, ImportFormat format, CancellationToken ct = default);
}
