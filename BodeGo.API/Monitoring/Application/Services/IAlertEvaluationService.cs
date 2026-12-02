using BodeGo.API.Monitoring.Domain.Model.Commands;
namespace BodeGo.API.Monitoring.Application.Services;
public sealed record EvaluationResult(Guid Id, Guid UserId, DateTime EvaluatedAt, DateOnly BusinessDate, int RulesVersion,
    int ProductsExamined, int LotsExamined, IReadOnlyList<Guid> CreatedAlertIds, IReadOnlyList<Guid> ResolvedAlertIds, int ConditionsStillActive);
public sealed record EvaluationRegistration(EvaluationResult Result, bool Replayed);
public interface IAlertEvaluationService { Task<EvaluationRegistration> Handle(EvaluateAlertsCommand command, CancellationToken ct); }