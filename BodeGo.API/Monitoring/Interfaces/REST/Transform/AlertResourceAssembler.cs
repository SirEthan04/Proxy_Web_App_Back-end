using BodeGo.API.Monitoring.Application.Model.Results;
using BodeGo.API.Monitoring.Interfaces.REST.Resources;
namespace BodeGo.API.Monitoring.Interfaces.REST.Transform;
public static class AlertResourceAssembler
{
    public static AlertResource From(AlertResult a)=>new(a.Id,a.ProductId,a.LotId,a.AttendedByUserId,a.AlertType,a.Status,a.Message,
        a.CreatedAt,a.AttendedAt,a.Condition,a.Evidence,a.EvaluationId,a.IsCurrent,a.IsUnverifiedLegacy,a.ResolvedAt,a.ResolutionReason);
}