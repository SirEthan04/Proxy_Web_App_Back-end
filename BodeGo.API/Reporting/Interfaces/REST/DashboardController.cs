using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using BodeGo.API.Reporting.Application.Services;
using BodeGo.API.Reporting.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Reporting.Interfaces.REST;
[ApiController,Tags("Reporting"),Route("api/v1/reports/dashboard"),Authorize(Roles="Administrador,Empleado")]
public sealed class DashboardController(IDashboardQueryService service):ControllerBase
{
    [HttpGet]
    [Microsoft.AspNetCore.Http.EndpointDescription("Indicadores actuales de inventario y alertas de la ultima evaluacion. Finanzas solo Administrador y solo Confirmed; importes brutos, no utilidad ni netos de devoluciones. Empleado no recibe financial. Periodo financiero UTC: from/to yyyy-MM-dd inclusivos, ambos o ninguno; defecto ultimos 30 dias, maximo 366. El periodo no reconstruye existencias pasadas.")]
    [ProducesResponseType<DashboardReadModel>(200),ProducesResponseType<ProblemDetails>(400)]
    public async Task<IActionResult> Get([FromQuery]string? from,[FromQuery]string? to,CancellationToken ct){
        try{return Ok(await service.Handle(new GetDashboardQuery(ReportParameterParser.Date(from),ReportParameterParser.Date(to)),ct));}
        catch(ArgumentException e){return Problem(statusCode:400,title:e.Message);}
        catch(UnauthorizedAccessException e){return Problem(statusCode:403,title:e.Message);}
    }
}