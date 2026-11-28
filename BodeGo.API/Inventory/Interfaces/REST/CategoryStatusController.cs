using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Domain.Model.Commands;
using BodeGo.API.Inventory.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Inventory.Interfaces.REST;
public partial class InventoryMaintenanceController
{
    [Microsoft.AspNetCore.Http.EndpointDescription("Activa o desactiva sin borrar productos ni referencias; requiere Administrador.")]
    [HttpPatch("categories/{id}/status")]
    [ProducesResponseType<CategoryResult>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> CategoryStatus(Guid id, ChangeStatusResource body, CancellationToken ct) =>
        Respond(() => service.Handle(new ChangeCategoryStatusCommand(id, body.Active!.Value), ct));
}
