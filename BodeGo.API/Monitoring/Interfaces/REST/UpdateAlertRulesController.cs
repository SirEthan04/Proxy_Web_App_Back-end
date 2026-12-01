using BodeGo.API.Monitoring.Application.Services;
using BodeGo.API.Monitoring.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Monitoring.Interfaces.REST;
public partial class AlertRulesController
{
    [HttpPut]
    [Microsoft.AspNetCore.Http.EndpointDescription("Reemplaza todas las reglas con expectedVersion. Se aplican en la siguiente evaluacion; no modifica alertas existentes ni inventario. Todas las condiciones pueden deshabilitarse explicitamente.")]
    [ProducesResponseType<AlertRulesResult>(200),ProducesResponseType<ProblemDetails>(400),ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> Put(UpdateAlertRulesResource body,[FromServices] IAlertRulesCommandService service,CancellationToken ct){
        try{return Ok(await service.Handle(new(body.AdvanceDays!.Value,body.LowStockEnabled!.Value,body.OutOfStockEnabled!.Value,
            body.ExpiringEnabled!.Value,body.ExpiredEnabled!.Value,body.ExpectedVersion!.Value),ct));}
        catch(MonitoringConflictException e){return Problem(statusCode:409,title:e.Message);}
        catch(UnauthorizedAccessException e){return Problem(statusCode:403,title:e.Message);}
        catch(ArgumentException e){return Problem(statusCode:400,title:e.Message);}
    }
}