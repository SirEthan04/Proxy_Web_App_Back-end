using System.Security.Cryptography;
using System.Text.Json;
using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Commercial.Domain.Exceptions;
using BodeGo.API.Commercial.Domain.Model.Aggregates;
using BodeGo.API.Commercial.Domain.Model.Commands;
using BodeGo.API.Commercial.Domain.Model.Entities;
using BodeGo.API.Commercial.Domain.Model.ValueObjects;
using BodeGo.API.Commercial.Domain.Services;
using BodeGo.API.Inventory.Domain.Model.Aggregates;
using BodeGo.API.IAM.Application.Services;
using BodeGo.API.Operations.Domain.Model.Entities;
using BodeGo.API.Operations.Domain.Model.ValueObjects;
namespace BodeGo.API.Commercial.Application.Internal.CommandServices;
public sealed class SaleReturnService(ICommercialConfirmationSession session, ISaleReturnRepository repository,
    ICurrentUser currentUser, TimeProvider clock) : ISaleReturnService
{
    public Task<SaleReturnRegistration> Handle(RegisterSaleReturnCommand command, CancellationToken ct)
    {
        if (!currentUser.User.IsAdministrator) throw new CommercialConfirmationException("Solo Administrador registra devoluciones.", ConfirmationFailure.Forbidden);
        ConfirmationRules.Id(command.SaleId); ConfirmationRules.Id(command.IdempotencyKey);
        var reason = BodeGo.API.Shared.Domain.Validation.Text(command.Reason, 255, nameof(command.Reason));
        if (command.Items is null || command.Items.Count is < 1 or > 100 || command.Items.Any(i => i is null))
            throw new ArgumentException("Incluya entre 1 y 100 detalles validos.");
        if (command.Items.GroupBy(i => i.SaleItemId).Any(g => g.Count() > 1)) throw new ArgumentException("No repita un detalle de venta.");
        foreach (var item in command.Items)
            if (item.SaleItemId == Guid.Empty || item.Quantity <= 0 || item.LotId == Guid.Empty) throw new ArgumentException("Detalle, lote o cantidad invalidos.");
        var hash = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new {
            reason, items = command.Items.OrderBy(i => i.SaleItemId).ToArray()
        })));
        return session.ExecuteAsync(async () => {
            var sale = await session.LockSaleAsync(command.SaleId, ct)
                ?? throw new CommercialConfirmationException("No se encontro la venta.", ConfirmationFailure.NotFound);
            if (sale.Status != CommercialStatus.Confirmed) throw Conflict("Solo se admiten devoluciones de ventas Confirmed.");
            var existing = await repository.FindRequest(sale.Id, command.IdempotencyKey, ct);
            if (existing is not null)
            {
                if (existing.RequestHash != hash) throw Conflict("La clave de idempotencia ya se uso con otro contenido.");
                return new SaleReturnRegistration(SaleReturnResult.From(existing), true);
            }
            if (!await session.IsActiveUserAsync(currentUser.User.Id, ct))
                throw new CommercialConfirmationException("El usuario no existe o esta inactivo.", ConfirmationFailure.Forbidden);
            var previous = (await repository.ReturnedItems(sale.Id, ct)).ToList();
            var evidence = await repository.SoldLots(sale.Id, ct);
            var originals = new Dictionary<Guid, SaleItem>();
            foreach (var item in command.Items)
            {
                var original = sale.Items.SingleOrDefault(i => i.Id == item.SaleItemId)
                    ?? throw new ArgumentException("El detalle no pertenece a la venta.");
                if (previous.Where(i => i.SaleItemId == original.Id).Sum(i => (long)i.Quantity) + item.Quantity > original.Quantity.Value)
                    throw Conflict("La cantidad devuelta acumulada supera la cantidad vendida.");
                originals.Add(original.Id, original);
            }
            var products = new Dictionary<Guid, Product>();
            foreach (var id in originals.Values.Select(i => i.ProductId).Distinct().OrderBy(id => id))
            {
                var product = await session.LockProductAsync(id, ct) ?? throw Conflict("No se encontro el producto original.");
                ConfirmationRules.ProductForReturn(product);
                products.Add(id, product);
            }
            var instant = clock.GetUtcNow(); var today = CommercialLotPolicy.BusinessDate(instant);
            var result = new SaleReturn(sale.Id, currentUser.User.Id, command.IdempotencyKey, hash, reason, instant.UtcDateTime);
            var movements = new List<InventoryMovement>();
            foreach (var item in command.Items.OrderBy(i => i.SaleItemId))
            {
                var original = originals[item.SaleItemId]; var product = products[original.ProductId];
                var proof = evidence.Where(e => e.ProductId == product.Id && e.Delta < 0 && e.LotId.HasValue).ToArray();
                var candidate = item.LotId ?? original.LotId;
                if (candidate is null && proof.Select(e => e.LotId).Distinct().Count() == 1) candidate = proof[0].LotId;
                var lot = candidate.HasValue ? product.Lots.SingleOrDefault(l => l.Id == candidate) : null;
                var attributable = original.LotId.HasValue ? original.LotId == candidate : sale.Items.Count(i => i.ProductId == product.Id) == 1;
                var complete = proof.Sum(e => -(long)e.Delta) == sale.Items.Where(i => i.ProductId == product.Id).Sum(i => (long)i.Quantity.Value);
                var known = lot is not null && attributable && complete
                    && !previous.Any(i => i.ProductId == product.Id && i.LotId is null)
                    && proof.Where(e => e.LotId == candidate).Sum(e => -(long)e.Delta)
                        >= previous.Where(i => i.ProductId == product.Id && i.LotId == candidate).Sum(i => (long)i.Quantity) + item.Quantity;
                var restock = known && item.RestockRequested && item.MerchandiseFit && !CommercialLotPolicy.Expired(lot!, today);
                var disposition = !known ? "Sin evidencia suficiente del lote original; sin reincorporacion automatica."
                    : !item.RestockRequested ? "No se solicito reincorporacion."
                    : !item.MerchandiseFit ? "Mercaderia no apta; no se reincorpora."
                    : CommercialLotPolicy.Expired(lot!, today) ? "Lote vencido; no se reincorpora." : "Mercaderia apta reincorporada al lote original verificado.";
                var verifiedLot = known ? candidate : null;
                result.AddItem(original, item.Quantity, item.MerchandiseFit, item.RestockRequested, verifiedLot, restock, disposition);
                if (restock)
                {
                    product.ReceiveStock(lot!.Id, item.Quantity);
                    movements.Add(new InventoryMovement(product.Id, lot.Id, currentUser.User.Id,
                        MovementType.SaleReturn, item.Quantity, "SaleReturn", result.Id));
                }
                previous.Add(result.Items.Single(i => i.SaleItemId == original.Id));
            }
            repository.Add(result); session.AddMovements(movements);
            return new SaleReturnRegistration(SaleReturnResult.From(result), false);
        }, ct);
    }
    private static CommercialConfirmationException Conflict(string message) => new(message, ConfirmationFailure.Conflict);
}
