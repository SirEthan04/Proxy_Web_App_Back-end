using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Commercial.Domain.Exceptions;
using BodeGo.API.Commercial.Domain.Model.Queries;
using BodeGo.API.IAM.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Commercial.Interfaces.REST;
public partial class SaleReturnsController
{
    [HttpGet, Authorize(Policy = IamAuthenticationExtensions.Commercial)]
    [Microsoft.AspNetCore.Http.EndpointDescription("Consulta devoluciones de venta Confirmed: Administrador o creador autenticado. Venta ajena responde 404 antes de consultar su historial.")]
    [ProducesResponseType<SaleReturnHistoryResult>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public async Task<IActionResult> Get(Guid id, [FromServices] ISaleReturnQueryService queries, CancellationToken ct)
    {
        try { return Ok(await queries.Handle(new GetSaleReturnsQuery(id), ct)); }
        catch (CommercialConfirmationException e) { return Problem(statusCode: ConfirmationHttp.StatusCode(e), title: e.Message); }
        catch (ArgumentException e) { return Problem(statusCode: 400, title: e.Message); }
    }
}
