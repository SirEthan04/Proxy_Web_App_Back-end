using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Commercial.Domain.Exceptions;
using BodeGo.API.Commercial.Domain.Model.Commands;
using BodeGo.API.Commercial.Interfaces.REST.Resources;
using BodeGo.API.Commercial.Interfaces.REST.Transform;
using BodeGo.API.IAM.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Commercial.Interfaces.REST;
[ApiController, Tags("Commercial"), Route("api/v1")]
[Authorize(Policy = IamAuthenticationExtensions.Commercial)]
public partial class CommercialDraftController(ICommercialDraftService service) : ControllerBase
{
    private async Task<IActionResult> Respond<T>(Func<Task<T>> action)
    {
        try { return Ok(await action()); }
        catch (CommercialConfirmationException e) { return Problem(statusCode: ConfirmationHttp.StatusCode(e), title: e.Message); }
        catch (ArgumentException e) { return Problem(statusCode: 400, title: e.Message); }
    }
    [HttpPut("purchases/{id}")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Reemplaza detalles solo en Draft. Requiere expectedRevision vigente; no modifica stock.")]
    [ProducesResponseType<CommercialResponse>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> UpdatePurchase(Guid id, UpdateCommercialDraftResource body, CancellationToken ct) =>
        Respond(async () => CommercialAssembler.From(await service.Handle(new UpdatePurchaseDraftCommand(id, body.ExpectedRevision, CommercialAssembler.ToCommands(body.Items)), ct)));
}
