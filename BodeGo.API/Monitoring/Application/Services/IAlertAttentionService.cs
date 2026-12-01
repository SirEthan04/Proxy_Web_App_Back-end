using BodeGo.API.Monitoring.Application.Model.Results;
using BodeGo.API.Monitoring.Domain.Model.Commands;
namespace BodeGo.API.Monitoring.Application.Services;
public interface IAlertAttentionService { Task<AlertResult> Handle(AttendAlertCommand command,CancellationToken ct); }