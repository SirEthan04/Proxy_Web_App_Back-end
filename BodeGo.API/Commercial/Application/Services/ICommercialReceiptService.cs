using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Domain.Model.Queries;
namespace BodeGo.API.Commercial.Application.Services;
public interface ICommercialReceiptRepository
{
    Task<InternalReceiptResult?> Purchase(Guid id, CancellationToken ct);
}
public interface ICommercialReceiptService
{
    Task<InternalReceiptResult> Handle(GetPurchaseReceiptQuery query, CancellationToken ct);
}
