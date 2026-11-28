using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Domain.Model.Commands;
using BodeGo.API.Inventory.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Inventory.Interfaces.REST;
public partial class InventoryMaintenanceController
{
    [Microsoft.AspNetCore.Http.EndpointDescription("Precio 0..9999999999.99, maximo dos decimales; expectedVersion obligatorio; conserva ventas historicas.")]
    [HttpPatch("products/{id}/sale-price")]
    [ProducesResponseType<ProductResult>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> SalePrice(Guid id, ChangeSalePriceResource body, CancellationToken ct) =>
        Respond(() => service.Handle(new ChangeSalePriceCommand(id, body.SalePrice!.Value, body.ExpectedVersion!.Value), ct));
}
