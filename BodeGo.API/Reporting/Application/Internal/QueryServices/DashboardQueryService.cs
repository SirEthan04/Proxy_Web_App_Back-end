using BodeGo.API.IAM.Application.Services;
using BodeGo.API.Reporting.Application.Model.Queries;
using BodeGo.API.Reporting.Application.Model.ReadModels;
using BodeGo.API.Reporting.Application.Services;
namespace BodeGo.API.Reporting.Application.Internal.QueryServices;
public sealed class DashboardQueryService(IDashboardRepository repository,ICurrentUser user,TimeProvider clock):IDashboardQueryService
{
    public async Task<DashboardReadModel> Handle(GetDashboardQuery query,CancellationToken ct)
    {
        var actor=user.User;if(actor.Role is not("Administrador" or "Empleado"))throw new UnauthorizedAccessException("No tiene permiso para consultar dashboard.");
        if(query.From.HasValue!=query.To.HasValue)throw new ArgumentException("Indique ambas fechas from y to, o ninguna.");
        var today=DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);var from=query.From??today.AddDays(-29);var to=query.To??today;
        var range=new ReportDateRange(from,to);
        if(to.DayNumber-from.DayNumber>365)throw new ArgumentException("El periodo admite como maximo 366 dias inclusivos.");
        var result=await repository.Read(range,actor.IsAdministrator,ct);
        // No confiar en el repositorio para decidir que datos se serializan al Empleado.
        return new(from,to,"UTC",actor.IsAdministrator,result.Operations,actor.IsAdministrator?result.Financial:null);
    }
}