using BodeGo.API.IAM.Application.Services;
using BodeGo.API.Monitoring.Application.Services;
using BodeGo.API.Monitoring.Domain.Model.Queries;
namespace BodeGo.API.Monitoring.Application.Internal.QueryServices;
public sealed class AlertRulesQueryService(IMonitoringStore store,ICurrentUser user):IAlertRulesQueryService
{
    public async Task<AlertRulesResult> Handle(GetAlertRulesQuery query,CancellationToken ct){
        if(!user.User.IsAdministrator)throw new UnauthorizedAccessException("Solo Administrador consulta reglas.");
        return AlertRulesResult.From(await store.ReadRules(ct));
    }
}