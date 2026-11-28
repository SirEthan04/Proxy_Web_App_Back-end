using BodeGo.API.Operations.Application.Services;
using BodeGo.API.Operations.Domain;
using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.Queries;
using BodeGo.API.Operations.Domain.Repositories;
namespace BodeGo.API.Operations.Application.Internal.QueryServices;
public class InventoryCountQueryService(IOperationsRepository repository) : IInventoryCountQueryService
{
    public Task<InventoryCountPage> Handle(GetInventoryCountsQuery query, CancellationToken ct = default)
    {
        if (query.Page < 1 || query.PageSize is < 1 or > 100 || (long)(query.Page - 1) * query.PageSize > int.MaxValue)
            throw new BodeGo.API.Operations.Domain.Exceptions.OperationsException("Pagina invalida; pageSize debe estar entre 1 y 100.");
        if (query.From > query.To)
            throw new BodeGo.API.Operations.Domain.Exceptions.OperationsException("La fecha inicial no puede superar la final.");
        if (query.UserId.HasValue) OperationsRules.Id(query.UserId.Value);
        if (query.ProductId.HasValue) OperationsRules.Id(query.ProductId.Value);
        if (query.Status is not null && !Enum.GetNames<BodeGo.API.Operations.Domain.Model.ValueObjects.InventoryCountStatus>().Contains(query.Status))
            throw new BodeGo.API.Operations.Domain.Exceptions.OperationsException("Estado invalido. Utilice Draft, Confirmed o Cancelled.");
        return repository.ListCountsAsync(query, ct);
    }
    public Task<InventoryCount?> Handle(GetInventoryCountByIdQuery query, CancellationToken ct = default)
    {
        OperationsRules.Id(query.Id);
        return repository.FindCountAsync(query.Id, ct);
    }
}
