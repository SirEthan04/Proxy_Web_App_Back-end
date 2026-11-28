using BodeGo.API.Operations.Domain.Model.Entities;
using BodeGo.API.Shared.Domain;
namespace BodeGo.API.Operations.Domain.Model.Aggregates;
public class InventoryReconciliation
{
    private readonly List<InventoryReconciliationItem> _items = [];
    public Guid Id { get; private set; }
    public Guid CountId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid IdempotencyKey { get; private set; }
    public string RequestHash { get; private set; } = null!;
    public string Reason { get; private set; } = null!;
    public DateTime AppliedAt { get; private set; }
    public IReadOnlyCollection<InventoryReconciliationItem> Items => _items.AsReadOnly();
    private InventoryReconciliation() { }
    public InventoryReconciliation(Guid countId, Guid userId, Guid key, string hash, string reason, DateTime appliedAt)
    {
        Id = Guid.NewGuid(); CountId = Validation.Id(countId, nameof(countId));
        UserId = Validation.Id(userId, nameof(userId)); IdempotencyKey = Validation.Id(key, nameof(key));
        if (hash.Length != 64 || !hash.All(Uri.IsHexDigit)) throw new ArgumentException("Huella invalida.");
        RequestHash = hash; Reason = Validation.Text(reason, 255, nameof(reason));
        if (appliedAt.Kind != DateTimeKind.Utc) throw new ArgumentException("La fecha debe ser UTC.");
        AppliedAt = appliedAt;
    }
    public void AddItem(InventoryCountItem original, Guid? movementId)
    {
        if (original.CountId != CountId || _items.Any(i => i.CountItemId == original.Id))
            throw new ArgumentException("Detalle ajeno o repetido.");
        _items.Add(new InventoryReconciliationItem(Id, original, movementId));
    }
}