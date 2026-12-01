using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using BodeGo.API.Reporting.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Reporting.Interfaces.REST;
public sealed partial class AnalyticalReportsController
{
    [HttpGet("wastes-summary")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Solo Administrador. Mermas registradas: cantidades fisicas, sin valorizacion historica. Totales del periodo completo y productos principales limitados (1..100, defecto 50); productsTruncated indica recorte. from/to UTC inclusivos ambos o ninguno; defecto 30 dias, maximo 366.")]
    [ProducesResponseType<WastesSummaryReadModel>(200), ProducesResponseType<ProblemDetails>(400)]
    public Task<IActionResult> Wastes([FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? limit, CancellationToken ct) =>
        Respond(() => service.Handle(new GetWastesSummaryQuery(ReportParameterParser.Date(from), ReportParameterParser.Date(to), Integer(limit, 50)), ct));
}
