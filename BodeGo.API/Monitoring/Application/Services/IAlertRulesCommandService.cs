using BodeGo.API.Monitoring.Domain.Model.Commands;
namespace BodeGo.API.Monitoring.Application.Services;
public interface IAlertRulesCommandService { Task<AlertRulesResult> Handle(UpdateAlertRulesCommand command,CancellationToken ct); }