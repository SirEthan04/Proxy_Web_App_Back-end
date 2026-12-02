using BodeGo.API.Monitoring.Domain.Model.ValueObjects;
namespace BodeGo.API.Monitoring.Domain.Services;
public sealed record LotMonitoringSnapshot(Guid LotId, Guid ProductId, int QuantityAvailable, DateOnly? ExpirationDate);
public static class ExpirationAlertPolicy
{
    public static DateOnly BusinessDate(DateTimeOffset instant) =>
        DateOnly.FromDateTime(instant.ToOffset(TimeSpan.FromHours(-5)).DateTime);
    public static IReadOnlyList<AlertCandidate> Evaluate(ProductMonitoringSnapshot product, LotMonitoringSnapshot lot,
        int advanceDays, bool expiringEnabled, bool expiredEnabled, DateTimeOffset evaluatedAt)
    {
        ArgumentNullException.ThrowIfNull(product); ArgumentNullException.ThrowIfNull(lot);
        product.Validate();
        if (lot.LotId == Guid.Empty || lot.ProductId != product.ProductId || lot.QuantityAvailable < 0)
            throw new ArgumentException("Los datos del lote no son validos o no pertenecen al producto.");
        if (advanceDays is < 0 or > 365) throw new ArgumentException("La anticipacion debe estar entre 0 y 365 dias.");
        if (!product.Active || lot.QuantityAvailable == 0 || !lot.ExpirationDate.HasValue) return [];
        var today = BusinessDate(evaluatedAt);
        var remainingDays = lot.ExpirationDate.Value.DayNumber - today.DayNumber;
        var evidence = new MonitoringEvidence(product.Version, product.Stock, product.MinimumStock,
            lot.QuantityAvailable, lot.ExpirationDate, today);
        if (remainingDays < 0 && expiredEnabled)
            return [new(product.ProductId, lot.LotId, AlertType.Expiration, MonitoringCondition.ExpiredLot,
                $"Lote vencido: fecha {lot.ExpirationDate:yyyy-MM-dd}; {lot.QuantityAvailable} unidades disponibles.", evaluatedAt.UtcDateTime, evidence)];
        if (remainingDays >= 0 && remainingDays <= advanceDays && expiringEnabled)
            return [new(product.ProductId, lot.LotId, AlertType.Expiration, MonitoringCondition.ExpiringLot,
                $"Lote proximo a vencer: fecha {lot.ExpirationDate:yyyy-MM-dd}; faltan {remainingDays} dias; {lot.QuantityAvailable} unidades disponibles.", evaluatedAt.UtcDateTime, evidence)];
        return [];
    }
}