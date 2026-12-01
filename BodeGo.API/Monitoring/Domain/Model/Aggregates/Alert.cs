using BodeGo.API.Monitoring.Domain.Model.ValueObjects;
using BodeGo.API.Shared.Domain;
namespace BodeGo.API.Monitoring.Domain.Model.Aggregates;
public class Alert
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid? LotId { get; private set; }
    public Guid? AttendedByUserId { get; private set; }
    public AlertType AlertType { get; private set; }
    public AlertStatus Status { get; private set; }
    public string Message { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? AttendedAt { get; private set; }
    public MonitoringCondition? Condition { get; private set; }
    public string? EvidenceJson { get; private set; }
    public Guid? EvaluationId { get; private set; }
    public string? ActiveKey { get; private set; }
    public DateTime? ResolvedAt { get; private set; }
    public string? ResolutionReason { get; private set; }
    private Alert() { }
    public static string Key(AlertCandidate candidate) => $"{candidate.Condition}:{candidate.ProductId:D}:{candidate.LotId?.ToString("D") ?? "product"}";
    public static Alert Managed(AlertCandidate candidate, Guid evaluationId)
    {
        var alert = new Alert(candidate.ProductId, candidate.LotId, candidate.AlertType, candidate.Message);
        alert.CreatedAt = MonitoringInstant.UtcMicroseconds(candidate.DetectedAtUtc);
        alert.Condition = candidate.Condition; alert.ActiveKey = Key(candidate);
        alert.EvaluationId = Validation.Id(evaluationId, nameof(evaluationId));
        alert.EvidenceJson = System.Text.Json.JsonSerializer.Serialize(candidate.Evidence);
        return alert;
    }
    public void Resolve(DateTime instant, string reason)
    {
        if (Condition is null || ActiveKey is null || Status == AlertStatus.Resolved)
            throw new InvalidOperationException("No se puede resolver una alerta de legado o ya resuelta.");
        instant = MonitoringInstant.UtcMicroseconds(instant);
        if (instant < CreatedAt || instant < AttendedAt)
            throw new ArgumentException("Fecha de resolucion invalida.");
        ResolutionReason = Validation.Text(reason, 255, nameof(reason));
        ResolvedAt = instant; ActiveKey = null; Status = AlertStatus.Resolved;
    }
    public Alert(Guid productId, Guid? lotId, AlertType type, string message)
    {
        if (!Enum.IsDefined(type)) throw new ArgumentOutOfRangeException(nameof(type));
        if (type == AlertType.Expiration && lotId is null)
            throw new ArgumentException("Expiration alerts require a lot.", nameof(lotId));
        Id = Guid.NewGuid();
        ProductId = Validation.Id(productId, nameof(productId));
        LotId = Validation.OptionalId(lotId, nameof(lotId));
        AlertType = type;
        Status = AlertStatus.Pending;
        Message = Validation.Text(message, 255, nameof(message));
        CreatedAt = MonitoringInstant.UtcMicroseconds(DateTime.UtcNow);
    }
    public void Attend(Guid userId, DateTime? instant = null)
    {
        if (Status != AlertStatus.Pending) throw new InvalidOperationException("Alert already attended.");
        var time = MonitoringInstant.UtcMicroseconds(instant ?? DateTime.UtcNow);
        if (time.Kind != DateTimeKind.Utc || time < CreatedAt) throw new ArgumentException("Fecha de atencion invalida.");
        AttendedByUserId = Validation.Id(userId, nameof(userId));
        AttendedAt = time;
        Status = AlertStatus.Attended;
    }
}
