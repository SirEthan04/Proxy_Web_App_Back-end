using System.Text.Json;
using BodeGo.API.Monitoring.Domain.Model.Aggregates;
using BodeGo.API.Monitoring.Domain.Model.ValueObjects;
namespace BodeGo.API.Monitoring.Application.Model.Results;
public sealed record AlertResult(Guid Id,Guid ProductId,Guid? LotId,Guid? AttendedByUserId,string AlertType,string Status,string Message,
    DateTime CreatedAt,DateTime? AttendedAt,string? Condition=null,MonitoringEvidence? Evidence=null,Guid? EvaluationId=null,
    bool IsCurrent=false,bool IsUnverifiedLegacy=true,DateTime? ResolvedAt=null,string? ResolutionReason=null)
{
    private static DateTime? Utc(DateTime? value)=>value.HasValue?DateTime.SpecifyKind(value.Value,DateTimeKind.Utc):null;
    public static AlertResult From(Alert a)=>new(a.Id,a.ProductId,a.LotId,a.AttendedByUserId,a.AlertType.ToString(),a.Status.ToString(),a.Message,
        DateTime.SpecifyKind(a.CreatedAt,DateTimeKind.Utc),Utc(a.AttendedAt),a.Condition?.ToString(),
        a.EvidenceJson is null?null:JsonSerializer.Deserialize<MonitoringEvidence>(a.EvidenceJson),a.EvaluationId,
        a.ActiveKey!=null,a.Condition is null,Utc(a.ResolvedAt),a.ResolutionReason);
}