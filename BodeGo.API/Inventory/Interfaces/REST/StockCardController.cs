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
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        try { return Ok(await queries.Handle(new GetStockCardQuery(id), ct)); }
        catch (InventoryMaintenanceException e) { return Problem(statusCode: e.StatusCode, title: e.Message); }
        catch (ArgumentException) { return Problem(statusCode: 400, title: "Identificador invalido."); }
    }
}
