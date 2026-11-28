using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Application.Services;
using BodeGo.API.Inventory.Domain.Exceptions;
using BodeGo.API.Inventory.Domain.Model.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Inventory.Interfaces.REST;
[ApiController, Tags("Inventory"), Route("api/v1/products")]
[Authorize(Roles = "Administrador,Empleado")]
public sealed class StockCardController(IStockCardQueryService queries) : ControllerBase
{
    [HttpGet("{id}/stock-card")]
    [ProducesResponseType<StockCardResult>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404)]
    [Microsoft.AspNetCore.Http.EndpointDescription("Kardex reconstruido: stock actual real; saldos estimados, nunca historia certificada. Orden fecha/ID no garantiza secuencia transaccional. Filtros UTC inclusivos; pagina no reinicia el saldo. Advertencias de integridad incluidas.")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct,
        [FromQuery] DateOnly? from = null, [FromQuery] DateOnly? to = null,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
    {
        try { return Ok(await queries.Handle(new GetStockCardQuery(id, from, to, page, pageSize), ct)); }
        catch (InventoryMaintenanceException e) { return Problem(statusCode: e.StatusCode, title: e.Message); }
        catch (ArgumentException) { return Problem(statusCode: 400, title: "Identificador, fechas o paginacion invalidos. Fechas desde 1000; from no posterior a to; page >= 1; pageSize entre 1 y 100."); }
    }
}
