namespace BodeGo.API.Monitoring.Domain.Model.Commands;
public sealed record EvaluateAlertsCommand(Guid IdempotencyKey, string Reason);