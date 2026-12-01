using BodeGo.API.IAM.Application.Services;
using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
namespace BodeGo.API.Reporting.Application.Internal.QueryServices;
internal static class AnalyticalReportPolicy
{
    public static void Administrator(ICurrentUser user)
    {
        if (user.User.Id == Guid.Empty || !user.User.IsAdministrator)
            throw new UnauthorizedAccessException("Solo Administrador puede consultar este reporte.");
    }
    public static (ReportPeriod Period, ReportDateRange Range) Period(DateOnly? from, DateOnly? to, DateTimeOffset now)
    {
        if (from.HasValue != to.HasValue) throw new ArgumentException("Indique ambas fechas from y to, o ninguna.");
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        var start = from ?? today.AddDays(-29); var end = to ?? today;
        if (start > end || end.DayNumber - start.DayNumber > 365 || end == DateOnly.MaxValue)
            throw new ArgumentException("El periodo debe ser ordenado, de hasta 366 dias y permitir un fin exclusivo.");
        return (new(start, end), new(start, end));
    }
    public static void Limit(int value)
    {
        if (value is < 1 or > 100) throw new ArgumentException("El limite debe estar entre 1 y 100.");
    }
    public static void Days(int value)
    {
        if (value is < 0 or > 365) throw new ArgumentException("Los dias deben estar entre 0 y 365.");
    }
}
