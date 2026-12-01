using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using BodeGo.API.Reporting.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Reporting.Interfaces.REST;
public sealed partial class AnalyticalReportsController
{
    private static bool? Reconciled(string? value) => value is null ? null : bool.TryParse(value,out var parsed) ? parsed
        : throw new ArgumentException("reconciled debe ser true o false.");
    [HttpGet("inventory-discrepancies")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Solo Administrador. Detalles originales de conteos, incluso diferencia cero, estado y conciliacion posterior identificada por reconciliationId/appliedAt/movementId. No son stock actual ni todos son elegibles para conciliar. lotId y expectedProductVersion historicos pueden ser null, sin reconstruccion. from/to filtra fecha UTC del conteo, inclusivos ambos o ninguno; defecto 30 dias, maximo 366. reconciled true/false opcional; limit 1..100 defecto 50 y truncated. Orden conteo fecha DESC/id/detalle.")]
    [ProducesResponseType<InventoryDiscrepanciesReadModel>(200), ProducesResponseType<ProblemDetails>(400)]
    public Task<IActionResult> Discrepancies([FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? reconciled, [FromQuery] string? limit, CancellationToken ct) =>
        Respond(() => service.Handle(new GetInventoryDiscrepanciesQuery(ReportParameterParser.Date(from),ReportParameterParser.Date(to),Reconciled(reconciled),Integer(limit,50)),ct));
}
