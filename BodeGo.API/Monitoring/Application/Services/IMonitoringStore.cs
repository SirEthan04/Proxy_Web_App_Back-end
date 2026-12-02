using BodeGo.API.Monitoring.Domain.Model.Aggregates;
using BodeGo.API.Monitoring.Domain.Model.ValueObjects;
using BodeGo.API.Monitoring.Domain.Services;
namespace BodeGo.API.Monitoring.Application.Services;
public sealed record InventoryMonitoringData(IReadOnlyList<ProductMonitoringSnapshot> Products, IReadOnlyList<LotMonitoringSnapshot> Lots);
public interface IMonitoringStore
{
    Task<T> Execute<T>(Func<AlertRules,Task<T>> action, CancellationToken ct);
    Task<AlertRules> ReadRules(CancellationToken ct);
    Task<AlertEvaluation?> FindEvaluation(Guid key, CancellationToken ct);
    Task<InventoryMonitoringData> ReadInventory(CancellationToken ct);
    Task<IReadOnlyList<Alert>> LockActiveAlerts(CancellationToken ct);
    Task<Alert?> LockAlert(Guid id, CancellationToken ct);
    void Add(Alert alert);
    void Add(AlertEvaluation evaluation);
}
public sealed class MonitoringConflictException(string message) : Exception(message);
public sealed class MonitoringNotFoundException(string message) : Exception(message);