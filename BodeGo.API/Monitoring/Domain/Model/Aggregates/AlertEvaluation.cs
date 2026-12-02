using BodeGo.API.Shared.Domain;
namespace BodeGo.API.Monitoring.Domain.Model.Aggregates;
public sealed class AlertEvaluation
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid IdempotencyKey { get; private set; }
    public string RequestHash { get; private set; } = null!;
    public string Reason { get; private set; } = null!;
    public DateTime EvaluatedAt { get; private set; }
    public int RulesVersion { get; private set; }
    public string EvidenceJson { get; private set; } = null!;
    public string ResultJson { get; private set; } = null!;
    private AlertEvaluation() { }
    public AlertEvaluation(Guid userId, Guid key, string hash, string reason, DateTime instant, int rulesVersion, string evidenceJson)
    {
        Id = Guid.NewGuid(); UserId = Validation.Id(userId, nameof(userId)); IdempotencyKey = Validation.Id(key, nameof(key));
        if (hash.Length != 64 || !hash.All(Uri.IsHexDigit)) throw new ArgumentException("Huella invalida.");
        if (instant.Kind != DateTimeKind.Utc || rulesVersion < 0) throw new ArgumentException("Auditoria invalida.");
        RequestHash = hash; Reason = Validation.Text(reason, 255, nameof(reason)); EvaluatedAt = BodeGo.API.Monitoring.Domain.Model.ValueObjects.MonitoringInstant.UtcMicroseconds(instant);
        RulesVersion = rulesVersion; EvidenceJson = evidenceJson; ResultJson = "{}";
    }
    public void Complete(string resultJson) => ResultJson = resultJson;
}