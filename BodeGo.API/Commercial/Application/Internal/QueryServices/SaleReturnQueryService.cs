using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Commercial.Domain.Exceptions;
using BodeGo.API.Commercial.Domain.Model.Queries;
namespace BodeGo.API.Commercial.Application.Internal.QueryServices;
public sealed class SaleReturnQueryService(ISaleReturnRepository repository, BodeGo.API.IAM.Application.Services.ICurrentUser currentUser) : ISaleReturnQueryService
{
    public async Task<SaleReturnHistoryResult> Handle(GetSaleReturnsQuery query, CancellationToken ct)
    {
        if (query.SaleId == Guid.Empty) throw new ArgumentException("El identificador no puede estar vacio.");
        var owner = CommercialReadScope.Owner(currentUser.User);
        var data = await repository.ReadHistory(query.SaleId, owner, ct)
            ?? throw new CommercialConfirmationException("No se encontro la venta.", ConfirmationFailure.NotFound);
        CommercialReadScope.RequireVisible(owner, data.Sale.UserId);
        if (data.Sale.Status != "Confirmed")
            throw new CommercialConfirmationException("El historial corresponde a ventas Confirmed.", ConfirmationFailure.Conflict);
        var quantities = data.Sale.Items.Select(i => {
            var returned = data.Returns.SelectMany(r => r.Items).Where(r => r.SaleItemId == i.Id).Sum(r => (long)r.Quantity);
            return new SaleReturnedQuantityResult(i.Id, i.Quantity, returned, i.Quantity - returned);
        }).ToArray();
        return new(query.SaleId, data.Returns, quantities);
    }
}
