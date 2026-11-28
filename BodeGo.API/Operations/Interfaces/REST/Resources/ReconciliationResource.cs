using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BodeGo.API.Operations.Domain.Model.Aggregates;
namespace BodeGo.API.Operations.Interfaces.REST.Resources;
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public record ReconcileInventoryCountResource([Required, StringLength(255)] string Reason);
public record ReconciliationItemResource(Guid Id, Guid CountItemId, Guid ProductId, Guid LotId, int PreviousQuantity,
    int ResultingQuantity, int QuantityDelta, Guid? MovementId);
public record ReconciliationResource(Guid Id, Guid CountId, Guid UserId, DateTime AppliedAt, string Reason,
    string Status, IReadOnlyList<ReconciliationItemResource> Items)
{
    public static ReconciliationResource From(InventoryReconciliation r) => new(r.Id, r.CountId, r.UserId,
        DateTime.SpecifyKind(r.AppliedAt, DateTimeKind.Utc), r.Reason, "Applied",
        r.Items.OrderBy(i => i.ProductId).ThenBy(i => i.LotId).Select(i => new ReconciliationItemResource(i.Id,
            i.CountItemId, i.ProductId, i.LotId, i.PreviousQuantity, i.ResultingQuantity, i.QuantityDelta, i.MovementId)).ToArray());
}