using BodeGo.API.Inventory.Application.Services;
using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Domain.Exceptions;
using BodeGo.API.Inventory.Domain.Model.Commands;
using BodeGo.API.Inventory.Interfaces.REST.Resources;
using BodeGo.API.IAM.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Inventory.Interfaces.REST;
[ApiController, Tags("Inventory"), Route("api/v1")]
[Authorize(Policy = IamAuthenticationExtensions.Administrator)]
public partial class InventoryMaintenanceController(IInventoryMaintenanceService service) : ControllerBase
{
    private async Task<IActionResult> Respond<T>(Func<Task<T>> action)
    {
        try { return Ok(await action()); }
        catch (InventoryMaintenanceException e) { return Problem(statusCode: e.StatusCode, title: e.Message); }
        catch (ArgumentException) { return Problem(statusCode: 400, title: "Datos invalidos. Revise identificadores, longitudes y valores permitidos."); }
        catch (OverflowException) { return Problem(statusCode: 409, title: "Se alcanzo el limite de version del producto."); }
    }
    [Microsoft.AspNetCore.Http.EndpointDescription("Reemplaza nombre y descripcion de categoria; GUID permanente, nombre unico; requiere Administrador.")]
    [HttpPut("categories/{id}")]
    [ProducesResponseType<CategoryResult>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> UpdateCategory(Guid id, UpdateCategoryResource body, CancellationToken ct) =>
        Respond(() => service.Handle(new UpdateCategoryCommand(id, body.Name, body.Description), ct));
}
