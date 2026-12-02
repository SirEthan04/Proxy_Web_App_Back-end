using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Domain.Exceptions;
using BodeGo.API.Commercial.Domain.Model.Commands;
using BodeGo.API.Commercial.Domain.Services;
namespace BodeGo.API.Commercial.Application.Internal.CommandServices;
public partial class CommercialDraftService
{
    public Task<SaleResult> Handle(UpdateSaleDraftCommand command, CancellationToken ct)
    {
        ConfirmationRules.Id(command.Id);
        return session.Sale(command.Id, true, async sale => {
            CommercialIdentity.Authorize(currentUser.User, sale.UserId);
            CommercialRevision.Require(command.ExpectedRevision, CommercialRevision.For(SaleResult.From(sale)));
            PurchaseCommandService.ValidateItems(sale.UserId, command.Items);
            await validator.ValidateReferences(currentUser.User.Id, command.Items, ct);
            var today = CommercialLotPolicy.BusinessDate(clock.GetUtcNow());
            foreach (var group in command.Items.GroupBy(i => i.ProductId).OrderBy(g => g.Key))
            {
                var product = await inventory.LockProductAsync(group.Key, ct)
                    ?? throw new CommercialConfirmationException("No se encontro un producto.");
                ConfirmationRules.Product(product);
                var available = CommercialLotPolicy.EligibleLots(product, null, today).Sum(l => (long)l.QuantityAvailable);
                if (group.Sum(i => (long)i.Quantity) > available)
                    throw new CommercialConfirmationException("Stock utilizable insuficiente para el borrador.", ConfirmationFailure.Conflict);
                foreach (var lots in group.Where(i => i.LotId.HasValue).GroupBy(i => i.LotId))
                    if (lots.Sum(i => (long)i.Quantity) > CommercialLotPolicy.EligibleLots(product, lots.Key, today).Sum(l => (long)l.QuantityAvailable))
                        throw new CommercialConfirmationException("Stock insuficiente del lote solicitado.", ConfirmationFailure.Conflict);
            }
            sale.ReplaceItems(command.Items);
            return SaleResult.From(sale);
        }, ct);
    }
}
