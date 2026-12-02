using BodeGo.API.Monitoring.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Monitoring.Interfaces.REST;
[ApiController,Tags("Monitoring"),Route("api/v1/alert-rules"),Authorize(Roles="Administrador")]
public partial class AlertRulesController : ControllerBase
{
    [HttpGet]
    [Microsoft.AspNetCore.Http.EndpointDescription("Configuracion unica efectiva: anticipacion inclusiva 0..365 dias y cuatro condiciones. Stock bajo: 0 < stock <= minimumStock de Inventory; agotado: stock = 0. Ventana segun dia de Peru; aplicacion en la siguiente evaluacion.")]
    [ProducesResponseType<AlertRulesResult>(200)]
    public async Task<IActionResult> Get([FromServices] IAlertRulesQueryService service,CancellationToken ct)=>Ok(await service.Handle(new(),ct));
}