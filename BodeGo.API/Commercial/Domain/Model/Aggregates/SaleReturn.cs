using BodeGo.API.Commercial.Domain.Model.Entities;
using BodeGo.API.Shared.Domain;
namespace BodeGo.API.Commercial.Domain.Model.Aggregates;
public class SaleReturn
{
    private readonly List<SaleReturnItem> _items = [];
    public Guid Id { get; private set; }
    public Guid SaleId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid IdempotencyKey { get; private set; }
    public string RequestHash { get; private set; } = null!;
    public string Reason { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyCollection<SaleReturnItem> Items => _items.AsReadOnly();
    private SaleReturn() { }
    public SaleReturn(Guid saleId, Guid userId, Guid key, string hash, string reason, DateTime createdAt)
    {
        Id = Guid.NewGuid(); SaleId = Validation.Id(saleId, nameof(saleId));
        UserId = Validation.Id(userId, nameof(userId)); IdempotencyKey = Validation.Id(key, nameof(key));
        if (hash.Length != 64 || !hash.All(Uri.IsHexDigit)) throw new ArgumentException("Huella de solicitud invalida.");
        RequestHash = hash; Reason = Validation.Text(reason, 255, nameof(reason)); CreatedAt = createdAt;
    }
    public void AddItem(SaleItem original, int quantity, bool fit, bool requested, Guid? verifiedLot, bool restocked, string disposition)
    {
        if (original.SaleId != SaleId || quantity <= 0 || quantity > original.Quantity.Value)
            throw new ArgumentException("El detalle o la cantidad no corresponden a la venta.");
        if (_items.Any(i => i.SaleItemId == original.Id)) throw new ArgumentException("No repita un detalle en la misma devolucion.");
        _items.Add(new SaleReturnItem(Id, SaleId, original.Id, original.ProductId, quantity, fit, requested, verifiedLot, restocked, disposition));
    }
}
