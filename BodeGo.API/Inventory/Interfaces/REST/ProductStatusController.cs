using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Domain.Model.Commands;
using BodeGo.API.Inventory.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Inventory.Interfaces.REST;
public partial class InventoryMaintenanceController
{
    [HttpPatch("products/{id}/status")]
    [ProducesResponseType<ProductResult>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> ProductStatus(Guid id, ChangeProductStatusResource body, CancellationToken ct) =>
        Respond(() => service.Handle(new ChangeProductStatusCommand(id, body.Active!.Value, body.ExpectedVersion!.Value), ct));
}
