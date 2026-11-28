using Microsoft.AspNetCore.Authorization;
using BodeGo.API.IAM.Infrastructure.Authentication;
using BodeGo.API.Operations.Application.Services;
using BodeGo.API.Operations.Domain.Model.Queries;
using BodeGo.API.Operations.Interfaces.REST.Resources;
using BodeGo.API.Operations.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Operations.Interfaces.REST;
[Authorize(Policy = IamAuthenticationExtensions.Operations)]
[ApiController]
[Tags("Operations")]
[Route("api/v1/inventory-movements")]
public class InventoryMovementsController(IInventoryMovementQueryService queries) : ControllerBase
{
    [HttpGet("{id}")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Consulta un movimiento historico real con cantidad firmada, origen y responsable. No modifica inventario.")]
    [ProducesResponseType<InventoryMovementResource>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        try
        {
            var movement = await queries.Handle(new GetInventoryMovementByIdQuery(id), ct);
            return movement is null ? Problem(statusCode: 404, title: "No se encontro el movimiento solicitado.") : Ok(InventoryMovementResourceAssembler.From(movement));
        }
        catch (BodeGo.API.Operations.Domain.Exceptions.OperationsException e) { return Problem(statusCode: 400, title: e.Message); }
    }
    [HttpGet]
    [ProducesResponseType<IEnumerable<InventoryMovementResource>>(200)]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok((await queries.Handle(new GetInventoryMovementsQuery(), ct)).Select(InventoryMovementResourceAssembler.From));
}
