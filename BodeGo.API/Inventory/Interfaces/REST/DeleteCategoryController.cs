using BodeGo.API.Inventory.Domain.Model.Commands;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Inventory.Interfaces.REST;
public partial class InventoryMaintenanceController
{
    [HttpDelete("categories/{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken ct)
    {
        var response = await Respond(async () => { await service.Handle(new DeleteCategoryCommand(id), ct); return true; });
        return response is OkObjectResult ? NoContent() : response;
    }
}
