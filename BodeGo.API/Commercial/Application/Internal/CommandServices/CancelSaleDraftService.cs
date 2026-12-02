using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Domain.Model.Commands;
namespace BodeGo.API.Commercial.Application.Internal.CommandServices;
public partial class CommercialDraftService
{
    public Task<SaleResult> Handle(CancelSaleDraftCommand command, CancellationToken ct)
    {
        ConfirmationRules.Id(command.Id);
        return session.Sale(command.Id, false, sale => {
            CommercialIdentity.Authorize(currentUser.User, sale.UserId);
            CommercialRevision.Require(command.ExpectedRevision, CommercialRevision.For(SaleResult.From(sale)));
            sale.Cancel();
            return Task.FromResult(SaleResult.From(sale));
        }, ct);
    }
}
