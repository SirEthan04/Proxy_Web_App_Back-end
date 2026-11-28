namespace BodeGo.API.Operations.Domain.Model.Commands;
public record ReconcileInventoryCountCommand(Guid CountId, Guid IdempotencyKey, string Reason);