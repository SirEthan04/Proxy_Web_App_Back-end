using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Reporting.Interfaces.REST;
public sealed partial class AnalyticalReportsController
{
    [HttpGet("expiring-lots")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Solo Administrador. Lotes disponibles vencidos, vencen hoy o hasta hoy+days inclusive. Dia comercial Peru UTC-05; valido durante vencimiento. days 0..365 defecto 7; limit 1..100 defecto 50. Sin fecha y sin unidades excluidos; incluye productos inactivos identificados. Orden vencimiento/id y aviso truncated. No modifica alertas ni stock.")]
    [ProducesResponseType<ExpiringLotsReadModel>(200), ProducesResponseType<ProblemDetails>(400)]
    public Task<IActionResult> Expiring([FromQuery] string? days, [FromQuery] string? limit, CancellationToken ct) =>
        Respond(() => service.Handle(new GetExpiringLotsQuery(Integer(days, 7), Integer(limit, 50)), ct));
}
