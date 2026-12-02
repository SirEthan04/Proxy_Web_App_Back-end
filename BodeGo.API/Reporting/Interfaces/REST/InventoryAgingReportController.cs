using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Reporting.Interfaces.REST;
public sealed partial class AnalyticalReportsController
{
    [HttpGet("inventory-aging")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Solo Administrador. Existencias actuales por lote; corte de edad: fecha UTC al iniciar consulta, dias calendario desde recepcion original. No reconstruye stock historico ni edad de cada unidad repuesta. Incluye productos inactivos identificados; solo lotes con unidades. Fecha futura: ageDays null y advertencia dataQuality. Orden recepcion/id; limit 1..100, defecto 50, truncated indica recorte. Sin costos ni vencimientos inferidos.")]
    [ProducesResponseType<InventoryAgingReadModel>(200), ProducesResponseType<ProblemDetails>(400)]
    public Task<IActionResult> Aging([FromQuery] string? limit, CancellationToken ct) =>
        Respond(() => service.Handle(new GetInventoryAgingQuery(Integer(limit, 50)), ct));
}
