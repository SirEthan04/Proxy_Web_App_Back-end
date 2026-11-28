using BodeGo.API.Commercial.Domain.Model.Aggregates;
namespace BodeGo.API.Commercial.Application.Model.Results;
public sealed record SaleReturnItemResult(Guid Id, Guid SaleItemId, Guid ProductId, int Quantity, Guid? LotId,
    bool MerchandiseFit, bool RestockRequested, bool Restocked, string DispositionReason);
public sealed record SaleReturnResult(Guid Id, Guid SaleId, Guid UserId, Guid IdempotencyKey,
    DateTime CreatedAt, string Reason, IReadOnlyList<SaleReturnItemResult> Items)
{
    public static SaleReturnResult From(SaleReturn value) => new(value.Id, value.SaleId, value.UserId, value.IdempotencyKey,
        DateTime.SpecifyKind(value.CreatedAt, DateTimeKind.Utc), value.Reason, value.Items.OrderBy(i => i.Id).Select(i => new SaleReturnItemResult(
            i.Id, i.SaleItemId, i.ProductId, i.Quantity, i.LotId, i.MerchandiseFit, i.RestockRequested, i.Restocked, i.DispositionReason)).ToArray());
}
public sealed record SaleReturnRegistration(SaleReturnResult Return, bool Replayed);
public sealed record SaleLotEvidence(Guid ProductId, Guid? LotId, int Delta);
public sealed record SaleReturnedQuantityResult(Guid SaleItemId, int SoldQuantity, long ReturnedQuantity, long RemainingReturnableQuantity);
public sealed record SaleReturnHistoryResult(Guid SaleId, IReadOnlyList<SaleReturnResult> Returns, IReadOnlyList<SaleReturnedQuantityResult> Quantities);
public sealed record SaleReturnHistorySnapshot(SaleResult Sale, IReadOnlyList<SaleReturnResult> Returns);
