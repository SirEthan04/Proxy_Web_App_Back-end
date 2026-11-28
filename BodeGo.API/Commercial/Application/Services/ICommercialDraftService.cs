using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Domain.Model.Commands;
namespace BodeGo.API.Commercial.Application.Services;
public interface ICommercialDraftService
{
    Task<PurchaseResult> Handle(CancelPurchaseDraftCommand command, CancellationToken ct);
    Task<SaleResult> Handle(UpdateSaleDraftCommand command, CancellationToken ct);
    Task<SaleResult> Handle(CancelSaleDraftCommand command, CancellationToken ct);
    Task<PurchaseResult> Handle(UpdatePurchaseDraftCommand command, CancellationToken ct);
}
