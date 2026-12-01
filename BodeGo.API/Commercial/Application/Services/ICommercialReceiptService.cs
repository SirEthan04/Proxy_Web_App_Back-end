using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Domain.Model.Queries;
namespace BodeGo.API.Commercial.Application.Services;
public interface ICommercialReceiptRepository
{
    Task<InternalReceiptResult?> Sale(Guid id, Guid? ownerId, CancellationToken ct);
    Task<InternalReceiptResult?> Purchase(Guid id, Guid? ownerId, CancellationToken ct);
}
public interface ICommercialReceiptService
{
    Task<InternalReceiptResult> Handle(GetSaleReceiptQuery query, CancellationToken ct);
    Task<InternalReceiptResult> Handle(GetPurchaseReceiptQuery query, CancellationToken ct);
}
