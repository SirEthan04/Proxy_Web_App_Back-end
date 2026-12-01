using BodeGo.API.IAM.Application.Services;
using BodeGo.API.Monitoring.Application.Model.Results;
using BodeGo.API.Monitoring.Application.Services;
using BodeGo.API.Monitoring.Domain.Model.Commands;
using BodeGo.API.Monitoring.Domain.Model.ValueObjects;
namespace BodeGo.API.Monitoring.Application.Internal.CommandServices;
public sealed class AlertAttentionService(IMonitoringStore store,ICurrentUser currentUser,TimeProvider clock):IAlertAttentionService
{
    public Task<AlertResult> Handle(AttendAlertCommand command,CancellationToken ct)
    {
        var actor=currentUser.User;
        if(actor.Role is not ("Administrador" or "Empleado"))throw new UnauthorizedAccessException("No tiene permiso para atender alertas.");
        if(command.Id==Guid.Empty)throw new ArgumentException("El identificador no puede estar vacio.");
        return store.Execute(async _=>{
            var alert=await store.LockAlert(command.Id,ct)??throw new MonitoringNotFoundException("No se encontro la alerta.");
            if(alert.Status==AlertStatus.Resolved)throw new MonitoringConflictException("Una alerta resuelta no puede atenderse.");
            if(alert.Status==AlertStatus.Pending)alert.Attend(actor.Id,clock.GetUtcNow().UtcDateTime);
            // Repetir conserva la primera atencion, incluso si el solicitante es otro usuario.
            return AlertResult.From(alert);
        },ct);
    }
}