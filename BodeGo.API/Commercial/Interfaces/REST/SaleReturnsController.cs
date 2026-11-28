using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Commercial.Domain.Exceptions;
using BodeGo.API.Commercial.Domain.Model.Commands;
using BodeGo.API.Commercial.Interfaces.REST.Resources;
using BodeGo.API.IAM.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Commercial.Interfaces.REST;
[ApiController, Tags("Commercial"), Route("api/v1/sales/{id}/returns")]
public partial class SaleReturnsController(ISaleReturnService commands) : ControllerBase
{
    [HttpPost, Authorize(Policy = IamAuthenticationExtensions.Administrator)]
    [Microsoft.AspNetCore.Http.EndpointDescription("Solo Administrador. Idempotency-Key obligatorio. Reintegro condicionado a aptitud y evidencia del lote original.")]
    [ProducesResponseType<SaleReturnResult>(201), ProducesResponseType<SaleReturnResult>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> Create(Guid id, [FromHeader(Name = "Idempotency-Key")] Guid idempotencyKey,
        RegisterSaleReturnResource body, CancellationToken ct)
    {
        try
        {
            var items = body.Items.Select(i => i is null ? throw new ArgumentException("No incluya detalles nulos.") :
                new ReturnSaleItemCommand(i.SaleItemId!.Value, i.Quantity!.Value, i.MerchandiseFit!.Value, i.RestockRequested!.Value, i.LotId)).ToArray();
            var result = await commands.Handle(new RegisterSaleReturnCommand(id, idempotencyKey, body.Reason, items), ct);
            Response.Headers["Idempotency-Replayed"] = result.Replayed ? "true" : "false";
            return result.Replayed ? Ok(result.Return) : Created($"/api/v1/sales/{id}/returns", result.Return);
        }
        catch (CommercialConfirmationException e) { return Problem(statusCode: ConfirmationHttp.StatusCode(e), title: e.Message); }
        catch (ArgumentException e) { return Problem(statusCode: 400, title: e.Message); }
    }
}
