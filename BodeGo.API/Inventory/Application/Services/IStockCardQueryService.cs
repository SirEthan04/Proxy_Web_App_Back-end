using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Domain.Model.Queries;
namespace BodeGo.API.Inventory.Application.Services;
public interface IStockCardRepository
{
    Task<StockCardSnapshot?> Read(Guid productId, CancellationToken ct);
}
public interface IStockCardQueryService
{
    Task<StockCardResult> Handle(GetStockCardQuery query, CancellationToken ct);
}
