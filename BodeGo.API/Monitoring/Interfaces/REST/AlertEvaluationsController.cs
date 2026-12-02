using BodeGo.API.Monitoring.Application.Services;
using BodeGo.API.Monitoring.Domain.Model.Commands;
using BodeGo.API.Monitoring.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Monitoring.Interfaces.REST;
[ApiController,Tags("Monitoring"),Route("api/v1/alerts/evaluations"),Authorize(Roles="Administrador")]
public sealed class AlertEvaluationsController(IAlertEvaluationService service):ControllerBase
{
    [HttpPost]
    [Microsoft.AspNetCore.Http.EndpointDescription("Evalua una fotografia consistente con las reglas vigentes. No cambia inventario. Idempotency-Key GUID obligatorio: misma clave y motivo normalizado retorna el resultado anterior sin reevaluar. Actualizacion solo bajo demanda; maximo 5000 productos y 20000 lotes.")]
    [ProducesResponseType<EvaluationResult>(200),ProducesResponseType<ProblemDetails>(400),ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> Evaluate([FromHeader(Name="Idempotency-Key")] Guid key,EvaluateAlertsResource body,CancellationToken ct)
    {
        try{var result=await service.Handle(new(key,body.Reason),ct);Response.Headers["Idempotency-Replayed"]=result.Replayed?"true":"false";return Ok(result.Result);}
        catch(MonitoringConflictException e){return Problem(statusCode:409,title:e.Message);}
        catch(UnauthorizedAccessException e){return Problem(statusCode:403,title:e.Message);}
        catch(ArgumentException e){return Problem(statusCode:400,title:e.Message);}
    }
}