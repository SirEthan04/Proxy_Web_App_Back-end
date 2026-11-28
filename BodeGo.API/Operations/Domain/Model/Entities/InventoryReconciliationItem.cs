using BodeGo.API.Shared.Domain;
namespace BodeGo.API.Operations.Domain.Model.Entities;
public class InventoryReconciliationItem
{
    public Guid Id { get; private set; }
    public Guid ReconciliationId { get; private set; }
    public Guid CountId { get; private set; }
    public Guid CountItemId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid LotId { get; private set; }
    public int PreviousQuantity { get; private set; }
    public int ResultingQuantity { get; private set; }
    public int QuantityDelta { get; private set; }
    public Guid? MovementId { get; private set; }
    private InventoryReconciliationItem() { }
    internal InventoryReconciliationItem(Guid reconciliationId, InventoryCountItem original, Guid? movementId)
    {
        Id = Guid.NewGuid(); ReconciliationId = Validation.Id(reconciliationId, nameof(reconciliationId));
        CountId = original.CountId; CountItemId = original.Id; ProductId = original.ProductId;
        LotId = original.LotId ?? throw new ArgumentException("Se requiere lote explicito.");
        if (!original.ExpectedProductVersion.HasValue) throw new ArgumentException("Falta version original.");
        PreviousQuantity = original.ExpectedQuantity; ResultingQuantity = original.CountedQuantity; QuantityDelta = original.Difference;
        if ((QuantityDelta == 0) != (movementId is null)) throw new ArgumentException("Movimiento incoherente con la diferencia.");
        MovementId = Validation.OptionalId(movementId, nameof(movementId));
    }
}