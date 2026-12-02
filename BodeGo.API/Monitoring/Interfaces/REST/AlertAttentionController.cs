using BodeGo.API.Monitoring.Application.Services;
using BodeGo.API.Monitoring.Interfaces.REST.Resources;
using BodeGo.API.Monitoring.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Monitoring.Interfaces.REST;
[ApiController,Tags("Monitoring"),Route("api/v1/alerts"),Authorize(Roles="Administrador,Empleado")]
public sealed class AlertAttentionController(IAlertAttentionService service):ControllerBase
{
    [HttpPatch("{id}/attention")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Atiende Pending sin resolver su condicion. Repetir conserva fecha y responsable originales; Resolved devuelve 409. Se permite atender legado sin inventar vigencia. Sin cuerpo JSON.")]
    [ProducesResponseType<AlertResource>(200),ProducesResponseType<ProblemDetails>(400),ProducesResponseType<ProblemDetails>(404),ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> Attend(Guid id,CancellationToken ct){
        try{return Ok(AlertResourceAssembler.From(await service.Handle(new(id),ct)));}
        catch(MonitoringNotFoundException e){return Problem(statusCode:404,title:e.Message);}
        catch(MonitoringConflictException e){return Problem(statusCode:409,title:e.Message);}
        catch(UnauthorizedAccessException e){return Problem(statusCode:403,title:e.Message);}
        catch(ArgumentException e){return Problem(statusCode:400,title:e.Message);}
    }
}