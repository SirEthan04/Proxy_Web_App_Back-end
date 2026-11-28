using BodeGo.API.IAM.Infrastructure.Authentication;
using BodeGo.API.Operations.Application.Services;
using BodeGo.API.Operations.Domain.Exceptions;
using BodeGo.API.Operations.Domain.Model.Queries;
using BodeGo.API.Operations.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Operations.Interfaces.REST;
public partial class InventoryReconciliationsController
{
    [HttpGet, Authorize(Policy = IamAuthenticationExtensions.Operations)]
    [Microsoft.AspNetCore.Http.EndpointDescription("Historial real, separado del conteo original. Cero o una conciliacion Applied por conteo, con diferencias por lote y GUID de los movimientos; diferencias cero no generan movimiento. Administrador o Empleado.")]
    [ProducesResponseType<IEnumerable<ReconciliationResource>>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404)]
    public async Task<IActionResult> Get(Guid id, [FromServices] IReconciliationQueryService queries, CancellationToken ct)
    {
        try { return Ok((await queries.Handle(new GetCountReconciliationsQuery(id), ct)).Select(ReconciliationResource.From)); }
        catch (OperationNotFoundException e) { return Problem(statusCode: 404, title: e.Message); }
        catch (OperationsException e) { return Problem(statusCode: 400, title: e.Message); }
    }
}