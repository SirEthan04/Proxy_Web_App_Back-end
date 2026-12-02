using System.Globalization;
using System.Runtime.CompilerServices;
using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using BodeGo.API.Reporting.Application.Services;
using BodeGo.API.Reporting.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Reporting.Interfaces.REST;
[ProducesResponseType<ProblemDetails>(401), ProducesResponseType<ProblemDetails>(403)]
[ApiController, Tags("Reporting"), Route("api/v1/reports"), Authorize(Roles = "Administrador")]
public sealed partial class AnalyticalReportsController(IAnalyticalReportsQueryService service) : ControllerBase
{
    private async Task<IActionResult> Respond<T>(Func<Task<T>> action, [CallerMemberName] string endpoint = "")
    {
        try { ValidateParameters(endpoint); return Ok(await action()); }
        catch (ArgumentException e) { return Problem(statusCode: 400, title: e.Message); }
        catch (UnauthorizedAccessException e) { return Problem(statusCode: 403, title: e.Message); }
    }
    private void ValidateParameters(string endpoint)
    {
        string[] allowed = endpoint switch
        {
            nameof(Purchases) => ["from", "to"],
            nameof(Wastes) => ["from", "to", "limit"],
            nameof(Aging) => ["limit"],
            nameof(Expiring) => ["days", "limit"],
            nameof(SlowMoving) => ["from", "to", "maxSoldUnits", "limit"],
            nameof(Discrepancies) => ["from", "to", "reconciled", "limit"],
            _ => throw new ArgumentException("Reporte desconocido.")
        };
        foreach (var parameter in Request.Query)
        {
            if (!allowed.Contains(parameter.Key, StringComparer.OrdinalIgnoreCase)
                || parameter.Value.Count != 1 || string.IsNullOrWhiteSpace(parameter.Value[0]))
                throw new ArgumentException("Parametro no admitido, vacio o repetido. Revise los filtros documentados.");
        }
    }
    private static int Integer(string? value, int fallback)
    {
        if (value is null) return fallback;
        if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var result))
            throw new ArgumentException("El parametro debe ser un numero entero no negativo.");
        return result;
    }
    [HttpGet("purchases-summary")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Solo Administrador. Compras Confirmed, cantidad e importe bruto de adquisicion; no utilidad. from/to yyyy-MM-dd ambos o ninguno; UTC inclusivos, defecto 30 dias y maximo 366. Currency null: el modelo no almacena moneda.")]
    [ProducesResponseType<PurchasesSummaryReadModel>(200), ProducesResponseType<ProblemDetails>(400)]
    public Task<IActionResult> Purchases([FromQuery] string? from, [FromQuery] string? to, CancellationToken ct) =>
        Respond(() => service.Handle(new GetPurchasesSummaryQuery(ReportParameterParser.Date(from), ReportParameterParser.Date(to)), ct));
}
