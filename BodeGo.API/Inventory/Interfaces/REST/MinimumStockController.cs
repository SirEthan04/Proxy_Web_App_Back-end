using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Domain.Model.Commands;
using BodeGo.API.Inventory.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Inventory.Interfaces.REST;
public partial class InventoryMaintenanceController
{
    [Microsoft.AspNetCore.Http.EndpointDescription("Minimo entero no negativo; expectedVersion obligatorio. No modifica stock real ni genera alertas automaticamente.")]
    [HttpPatch("products/{id}/minimum-stock")]
    [ProducesResponseType<ProductResult>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> MinimumStock(Guid id, ChangeMinimumStockResource body, CancellationToken ct) =>
        Respond(() => service.Handle(new ChangeMinimumStockCommand(id, body.MinimumStock!.Value, body.ExpectedVersion!.Value), ct));
}
