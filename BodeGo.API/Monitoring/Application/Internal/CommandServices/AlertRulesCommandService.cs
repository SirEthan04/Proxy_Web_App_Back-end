using BodeGo.API.IAM.Application.Services;
using BodeGo.API.Monitoring.Application.Services;
using BodeGo.API.Monitoring.Domain.Model.Commands;
namespace BodeGo.API.Monitoring.Application.Internal.CommandServices;
public sealed class AlertRulesCommandService(IMonitoringStore store,ICurrentUser user):IAlertRulesCommandService
{
    public Task<AlertRulesResult> Handle(UpdateAlertRulesCommand command,CancellationToken ct)
    {
        if(!user.User.IsAdministrator)throw new UnauthorizedAccessException("Solo Administrador modifica reglas.");
        if(command.AdvanceDays is <0 or >365 || command.ExpectedVersion<0)throw new ArgumentException("Anticipacion 0..365 y version no negativa son obligatorias.");
        return store.Execute(rules=>{
            if(rules.Version!=command.ExpectedVersion||rules.Version==int.MaxValue)throw new MonitoringConflictException("La version de reglas cambio o alcanzo su limite.");
            rules.Replace(command.AdvanceDays,command.LowStockEnabled,command.OutOfStockEnabled,command.ExpiringEnabled,command.ExpiredEnabled,command.ExpectedVersion);
            return Task.FromResult(AlertRulesResult.From(rules));
        },ct);
    }
}