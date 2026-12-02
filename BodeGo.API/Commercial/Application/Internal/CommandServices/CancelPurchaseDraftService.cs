using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Domain.Model.Commands;
namespace BodeGo.API.Commercial.Application.Internal.CommandServices;
public partial class CommercialDraftService
{
    public Task<PurchaseResult> Handle(CancelPurchaseDraftCommand command, CancellationToken ct)
    {
        ConfirmationRules.Id(command.Id);
        return session.Purchase(command.Id, false, purchase => {
            CommercialIdentity.Authorize(currentUser.User, purchase.UserId);
            CommercialRevision.Require(command.ExpectedRevision, CommercialRevision.For(PurchaseResult.From(purchase)));
            purchase.Cancel();
            return Task.FromResult(PurchaseResult.From(purchase));
        }, ct);
    }
}
