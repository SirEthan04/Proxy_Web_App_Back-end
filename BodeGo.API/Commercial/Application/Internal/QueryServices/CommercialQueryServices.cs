using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Commercial.Domain.Model.Queries;
using BodeGo.API.Commercial.Domain.Repositories;
using BodeGo.API.IAM.Application.Services;
namespace BodeGo.API.Commercial.Application.Internal.QueryServices;
public class PurchaseQueryService(IPurchaseRepository repo, ICurrentUser currentUser) : IPurchaseQueryService
{
    public async Task<IReadOnlyList<PurchaseResult>> Handle(GetPurchasesQuery query, CancellationToken ct = default)
    {
        var owner = CommercialReadScope.Owner(currentUser.User);
        var documents = await repo.ListAsync(owner, ct);
        foreach (var document in documents) CommercialReadScope.RequireVisible(owner, document.UserId);
        return documents.Select(PurchaseResult.From).ToArray();
    }
    public async Task<PurchaseResult?> Handle(GetPurchaseByIdQuery query, CancellationToken ct = default)
    {
        var owner = CommercialReadScope.Owner(currentUser.User);
        if (query.Id == Guid.Empty) throw new ArgumentException("El identificador no puede estar vacio.");
        var document = await repo.FindByIdAsync(query.Id, owner, ct);
        if (document is null) return null;
        CommercialReadScope.RequireVisible(owner, document.UserId);
        return PurchaseResult.From(document);
    }
}
public class SaleQueryService(ISaleRepository repo, ICurrentUser currentUser) : ISaleQueryService
{
    public async Task<IReadOnlyList<SaleResult>> Handle(GetSalesQuery query, CancellationToken ct = default)
    {
        var owner = CommercialReadScope.Owner(currentUser.User);
        var documents = await repo.ListAsync(owner, ct);
        foreach (var document in documents) CommercialReadScope.RequireVisible(owner, document.UserId);
        return documents.Select(SaleResult.From).ToArray();
    }
    public async Task<SaleResult?> Handle(GetSaleByIdQuery query, CancellationToken ct = default)
    {
        var owner = CommercialReadScope.Owner(currentUser.User);
        if (query.Id == Guid.Empty) throw new ArgumentException("El identificador no puede estar vacio.");
        var document = await repo.FindByIdAsync(query.Id, owner, ct);
        if (document is null) return null;
        CommercialReadScope.RequireVisible(owner, document.UserId);
        return SaleResult.From(document);
    }
}