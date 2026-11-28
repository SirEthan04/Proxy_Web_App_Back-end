using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Commercial.Domain.Model.Commands;
using BodeGo.API.IAM.Application.Services;
namespace BodeGo.API.Commercial.Application.Internal.CommandServices;
public partial class CommercialDraftService(ICommercialDraftSession session, PurchaseCommandService validator, ICurrentUser currentUser, ICommercialConfirmationSession inventory, TimeProvider clock) : ICommercialDraftService
{
    public Task<PurchaseResult> Handle(UpdatePurchaseDraftCommand command, CancellationToken ct)
    {
        ConfirmationRules.Id(command.Id);
        return session.Purchase(command.Id, true, async purchase => {
            CommercialIdentity.Authorize(currentUser.User, purchase.UserId);
            CommercialRevision.Require(command.ExpectedRevision, CommercialRevision.For(PurchaseResult.From(purchase)));
            PurchaseCommandService.ValidateItems(purchase.UserId, command.Items);
            await validator.ValidateReferences(currentUser.User.Id, command.Items, ct);
            purchase.ReplaceItems(command.Items);
            return PurchaseResult.From(purchase);
        }, ct);
    }
}
