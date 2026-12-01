using BodeGo.API.Monitoring.Domain.Model.ValueObjects;
namespace BodeGo.API.Monitoring.Interfaces.REST.Resources;
public sealed record AlertResource(Guid Id,Guid ProductId,Guid? LotId,Guid? AttendedByUserId,string AlertType,string Status,string Message,
    DateTime CreatedAt,DateTime? AttendedAt,string? Condition=null,MonitoringEvidence? Evidence=null,Guid? EvaluationId=null,
    bool IsCurrent=false,bool IsUnverifiedLegacy=true,DateTime? ResolvedAt=null,string? ResolutionReason=null);