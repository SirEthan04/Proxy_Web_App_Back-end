using BodeGo.API.Reporting.Application.Model.Queries;
namespace BodeGo.API.Reporting.Infrastructure.Persistence.EFC.Queries;
internal static class AnalyticalSqlParameters
{
    // Los seis reportes nuevos usan periodos acotados. Evitar predicados OR de fecha
    // permite al optimizador considerar directamente los rangos; no cambia reportes anteriores.
    public static object[] Create(ReportDateRange range)
    {
        if (!range.StartUtc.HasValue || !range.EndExclusiveUtc.HasValue)
            throw new ArgumentException("Los reportes analiticos requieren limites UTC explicitos.");
        return ReportSqlParameters.Create(range);
    }
}
