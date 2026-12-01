using BodeGo.API.IAM.Application.Model.Results;
using BodeGo.API.Commercial.Domain.Exceptions;
namespace BodeGo.API.Commercial.Application.Internal.QueryServices;
internal static class CommercialReadScope
{
    public static Guid? Owner(AuthenticatedUser actor)
    {
        if (actor.Id == Guid.Empty || actor.Role is not ("Administrador" or "Empleado"))
            throw new CommercialConfirmationException("No tiene permiso para consultar documentos comerciales.", ConfirmationFailure.Forbidden);
        return actor.IsAdministrator ? null : actor.Id;
    }
}