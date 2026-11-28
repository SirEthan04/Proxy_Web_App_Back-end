using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Domain.Model.Aggregates;
using BodeGo.API.Commercial.Domain.Model.Entities;
using BodeGo.API.Commercial.Domain.Model.Commands;
namespace BodeGo.API.Commercial.Application.Services;
public interface ISaleReturnRepository
{
    Task<SaleReturn?> FindRequest(Guid saleId, Guid key, CancellationToken ct);
    Task<IReadOnlyList<SaleReturnItem>> ReturnedItems(Guid saleId, CancellationToken ct);
    Task<IReadOnlyList<SaleLotEvidence>> SoldLots(Guid saleId, CancellationToken ct);
    void Add(SaleReturn value);
}
public interface ISaleReturnService
{
    Task<SaleReturnRegistration> Handle(RegisterSaleReturnCommand command, CancellationToken ct);
}
