using BodeGo.API.IAM.Infrastructure.Authentication;
using BodeGo.API.Operations.Application.Services;
using BodeGo.API.Operations.Domain.Exceptions;
using BodeGo.API.Operations.Domain.Model.Commands;
using BodeGo.API.Operations.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Operations.Interfaces.REST;
[ApiController, Tags("Operations"), Route("api/v1/inventory-counts/{id}/reconciliations")]
public partial class InventoryReconciliationsController : ControllerBase
{
    [HttpPost, Authorize(Policy = IamAuthenticationExtensions.Administrator)]
    [Microsoft.AspNetCore.Http.EndpointDescription("Aplica una sola conciliacion por conteo con lotes y versiones capturadas. Requiere Administrador e Idempotency-Key GUID. Misma clave y motivo normalizado repiten el resultado sin efectos. No redistribuye diferencias globales ni vuelve vendibles los lotes vencidos.")]
    [ProducesResponseType<ReconciliationResource>(201), ProducesResponseType<ReconciliationResource>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> Create(Guid id, [FromHeader(Name = "Idempotency-Key")] Guid key,
        ReconcileInventoryCountResource body, [FromServices] IReconciliationService service, CancellationToken ct)
    {
        try
        {
            var result = await service.Handle(new ReconcileInventoryCountCommand(id, key, body.Reason), ct);
            var resource = ReconciliationResource.From(result.Reconciliation);
            Response.Headers["Idempotency-Replayed"] = result.Replayed ? "true" : "false";
            return result.Replayed ? Ok(resource) : Created($"/api/v1/inventory-counts/{id}/reconciliations", resource);
        }
        catch (OperationNotFoundException e) { return Problem(statusCode: 404, title: e.Message); }
        catch (OperationsException e) { return Problem(statusCode: e.Forbidden ? 403 : e.Conflict ? 409 : 400, title: e.Message); }
    }
}