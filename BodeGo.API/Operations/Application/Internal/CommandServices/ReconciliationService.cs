using System.Security.Cryptography;
using System.Text.Json;
using BodeGo.API.IAM.Application.Services;
using BodeGo.API.Inventory.Domain.Model.Aggregates;
using BodeGo.API.Operations.Application.Services;
using BodeGo.API.Operations.Domain;
using BodeGo.API.Operations.Domain.Exceptions;
using BodeGo.API.Operations.Domain.Model.Aggregates;
using BodeGo.API.Operations.Domain.Model.Commands;
using BodeGo.API.Operations.Domain.Model.Entities;
using BodeGo.API.Operations.Domain.Model.ValueObjects;
using BodeGo.API.Operations.Domain.Repositories;
using BodeGo.API.Operations.Domain.Services;
namespace BodeGo.API.Operations.Application.Internal.CommandServices;
public class ReconciliationService(IReconciliationSession session, IReconciliationRepository repository, ICurrentUser currentUser, TimeProvider clock) : IReconciliationService
{
    public Task<ReconciliationRegistration> Handle(ReconcileInventoryCountCommand command, CancellationToken ct)
    {
        var actor = currentUser.User;
        if (!actor.IsAdministrator) throw new OperationsException("Solo Administrador puede conciliar inventario.", forbidden: true);
        OperationsRules.Id(command.CountId); OperationsRules.Id(command.IdempotencyKey);
        OperationsRules.Text(command.Reason, 255, "motivo");
        var reason = command.Reason.Trim();
        var hash = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new { command.CountId, reason })));
        return session.Execute(async () => {
            var count = await session.LockCount(command.CountId, ct) ?? throw new OperationNotFoundException("No se encontro el conteo.");
            if (!await session.IsActiveUser(actor.Id, ct)) throw new OperationsException("El usuario esta inactivo.", forbidden: true);
            var previous = await repository.FindByCount(count.Id, ct);
            if (previous is not null)
            {
                if (previous.IdempotencyKey != command.IdempotencyKey || previous.RequestHash != hash)
                    throw new OperationsException("El conteo ya tiene una conciliacion distinta.", true);
                return new ReconciliationRegistration(previous, true);
            }
            ReconciliationRules.Eligible(count);
            var products = new Dictionary<Guid, Product>();
            foreach (var id in count.Items.Select(i => i.ProductId).Distinct().OrderBy(id => id))
            {
                var product = await session.LockProduct(id, ct) ?? throw new OperationsException("No se encontro el producto original.", true);
                ReconciliationRules.Snapshot(count, product);
                products.Add(id, product);
            }
            var result = new InventoryReconciliation(count.Id, actor.Id, command.IdempotencyKey, hash, reason, clock.GetUtcNow().UtcDateTime);
            var movements = new List<InventoryMovement>();
            foreach (var item in count.Items.OrderBy(i => i.ProductId).ThenBy(i => i.Difference > 0).ThenBy(i => i.LotId))
            {
                var product = products[item.ProductId];
                InventoryMovement? movement = null;
                if (item.Difference != 0)
                {
                    if (item.Difference > 0) product.ReceiveStock(item.LotId!.Value, item.Difference);
                    else product.RemoveStock(item.LotId!.Value, checked(-item.Difference));
                    movement = new InventoryMovement(product.Id, item.LotId, actor.Id, MovementType.CountAdjustment,
                        item.Difference, "InventoryReconciliation", result.Id);
                    movements.Add(movement);
                }
                result.AddItem(item, movement?.Id);
            }
            foreach (var product in products.Values)
                if (product.Stock.Value != product.Lots.Sum(l => (long)l.QuantityAvailable))
                    throw new OperationsException("El ajuste no conserva la igualdad entre stock y lotes.", true);
            repository.Add(result); session.AddMovements(movements);
            return new ReconciliationRegistration(result, false);
        }, ct);
    }
}