using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Domain.Model.Commands;
using BodeGo.API.Inventory.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Inventory.Interfaces.REST;
public partial class InventoryMaintenanceController
{
    [Microsoft.AspNetCore.Http.EndpointDescription("Reemplaza nombre y categoria activa. expectedVersion obligatorio; no acepta stock, precio, minimo ni estado; 409 si cambio.")]
    [HttpPut("products/{id}")]
    [ProducesResponseType<ProductResult>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> ProductCatalog(Guid id, UpdateProductCatalogResource body, CancellationToken ct) =>
        Respond(() => service.Handle(new UpdateProductCatalogCommand(id, body.CategoryId!.Value, body.Name, body.ExpectedVersion!.Value), ct));
}
