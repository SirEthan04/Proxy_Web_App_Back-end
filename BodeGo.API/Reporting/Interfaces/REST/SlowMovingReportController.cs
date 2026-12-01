using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using BodeGo.API.Reporting.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Reporting.Interfaces.REST;
public sealed partial class AnalyticalReportsController
{
    [HttpGet("slow-moving-products")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Solo Administrador. Productos activos con stock actual>0 y unidades brutas de ventas Confirmed <= maxSoldUnits (0..1000000, defecto 5). NoRecordedSales=0; LowRecordedSales=1..umbral. No infiere demanda, antiguedad en catalogo ni ventas netas. Devoluciones de ventas del periodo se muestran separadas, registradas hasta la consulta, sin restarlas ni calcular reembolsos. from/to UTC inclusivos ambos o ninguno, defecto 30 dias, maximo 366. Orden unidades/id; limit 1..100 defecto 50 y truncated.")]
    [ProducesResponseType<SlowMovingProductsReadModel>(200), ProducesResponseType<ProblemDetails>(400)]
    public Task<IActionResult> SlowMoving([FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? maxSoldUnits, [FromQuery] string? limit, CancellationToken ct) =>
        Respond(() => service.Handle(new GetSlowMovingProductsQuery(ReportParameterParser.Date(from),ReportParameterParser.Date(to),Integer(maxSoldUnits,5),Integer(limit,50)),ct));
}
