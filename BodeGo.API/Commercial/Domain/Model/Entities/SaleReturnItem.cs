using BodeGo.API.Shared.Domain;
namespace BodeGo.API.Commercial.Domain.Model.Entities;
public class SaleReturnItem
{
    public Guid Id { get; private set; }
    public Guid ReturnId { get; private set; }
    public Guid SaleId { get; private set; }
    public Guid SaleItemId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid? LotId { get; private set; }
    public int Quantity { get; private set; }
    public bool MerchandiseFit { get; private set; }
    public bool RestockRequested { get; private set; }
    public bool Restocked { get; private set; }
    public string DispositionReason { get; private set; } = null!;
    private SaleReturnItem() { }
    internal SaleReturnItem(Guid returnId, Guid saleId, Guid saleItemId, Guid productId, int quantity,
        bool fit, bool requested, Guid? lotId, bool restocked, string disposition)
    {
        Id = Guid.NewGuid(); ReturnId = Validation.Id(returnId, nameof(returnId)); SaleId = Validation.Id(saleId, nameof(saleId));
        SaleItemId = Validation.Id(saleItemId, nameof(saleItemId)); ProductId = Validation.Id(productId, nameof(productId));
        if (quantity <= 0 || (restocked && (!fit || !requested || lotId is null))) throw new ArgumentException("Disposicion invalida.");
        Quantity = quantity; LotId = Validation.OptionalId(lotId, nameof(lotId)); MerchandiseFit = fit;
        RestockRequested = requested; Restocked = restocked; DispositionReason = Validation.Text(disposition, 255, nameof(disposition));
    }
}
