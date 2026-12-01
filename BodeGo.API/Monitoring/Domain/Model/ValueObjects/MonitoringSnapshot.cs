namespace BodeGo.API.Monitoring.Domain.Model.ValueObjects;
public sealed record ProductMonitoringSnapshot(Guid ProductId, bool Active, int Stock, int MinimumStock, int Version)
{
    public void Validate()
    {
        if (ProductId == Guid.Empty || Stock < 0 || MinimumStock < 0 || Version < 0)
            throw new ArgumentException("Los datos del inventario son incompletos o invalidos; no se pueden evaluar.");
    }
}
public sealed record MonitoringEvidence(int ProductVersion, int Stock, int MinimumStock,
    int? LotQuantity = null, DateOnly? ExpirationDate = null, DateOnly? BusinessDate = null);
public sealed record AlertCandidate(Guid ProductId, Guid? LotId, AlertType AlertType,
    MonitoringCondition Condition, string Message, DateTime DetectedAtUtc, MonitoringEvidence Evidence);