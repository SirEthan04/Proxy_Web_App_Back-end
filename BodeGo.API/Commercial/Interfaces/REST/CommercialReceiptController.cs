using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Commercial.Domain.Exceptions;
using BodeGo.API.Commercial.Domain.Model.Queries;
using BodeGo.API.IAM.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Commercial.Interfaces.REST;
[ApiController, Tags("Commercial"), Route("api/v1")]
[Authorize(Policy = IamAuthenticationExtensions.Commercial)]
public partial class CommercialReceiptController(ICommercialReceiptService queries) : ControllerBase
{
    private async Task<IActionResult> Respond(Func<Task<InternalReceiptResult>> query)
    {
        try { return Ok(await query()); }
        catch (CommercialConfirmationException e) { return Problem(statusCode: ConfirmationHttp.StatusCode(e), title: e.Message); }
        catch (ArgumentException e) { return Problem(statusCode: 400, title: e.Message); }
    }
    [HttpGet("purchases/{id}/receipt")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Comprobante interno no tributario. Administrador o creador autenticado; ajeno responde 404. Precios registrados y nombres actuales del catalogo.")]
    [ProducesResponseType<InternalReceiptResult>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404)]
    public Task<IActionResult> Purchase(Guid id, CancellationToken ct) => Respond(() => queries.Handle(new GetPurchaseReceiptQuery(id), ct));
}
