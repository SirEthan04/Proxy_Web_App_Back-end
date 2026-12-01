using BodeGo.API.Monitoring.Domain.Model.Aggregates;
using BodeGo.API.Monitoring.Domain.Model.Queries;
namespace BodeGo.API.Monitoring.Application.Services;
public sealed record AlertRulesResult(int AdvanceDays,bool LowStockEnabled,bool OutOfStockEnabled,bool ExpiringEnabled,bool ExpiredEnabled,int Version)
{
    public static AlertRulesResult From(AlertRules r)=>new(r.AdvanceDays,r.LowStockEnabled,r.OutOfStockEnabled,r.ExpiringEnabled,r.ExpiredEnabled,r.Version);
}
public interface IAlertRulesQueryService { Task<AlertRulesResult> Handle(GetAlertRulesQuery query,CancellationToken ct); }