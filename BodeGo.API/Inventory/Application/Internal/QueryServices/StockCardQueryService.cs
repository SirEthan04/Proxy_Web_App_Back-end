using BodeGo.API.Inventory.Application.Model.Results;
using BodeGo.API.Inventory.Application.Services;
using BodeGo.API.Inventory.Domain;
using BodeGo.API.Inventory.Domain.Exceptions;
using BodeGo.API.Inventory.Domain.Model.Queries;
namespace BodeGo.API.Inventory.Application.Internal.QueryServices;
public sealed class StockCardQueryService(IStockCardRepository repository) : IStockCardQueryService
{
    public async Task<StockCardResult> Handle(GetStockCardQuery query, CancellationToken ct)
    {
        InventoryValidation.Id(query.ProductId);
        var snapshot = await repository.Read(query.ProductId, ct)
            ?? throw new InventoryMaintenanceException("No se encontro el producto.", 404);
        var net = snapshot.Movements.Sum(m => (long)m.QuantityDelta);
        var inferred = checked((long)snapshot.CurrentStock - net);
        var warnings = new List<string> {
            "Los saldos reconstruidos son estimaciones ancladas al stock actual; no se ha probado la integridad historica.",
            "Orden estable por fecha e identificador; no garantiza la secuencia transaccional real."
        };
        var sufficient = snapshot.Movements.Count > 0 && inferred >= 0;
        if (inferred != 0) warnings.Add("Hay diferencia entre el stock actual y el neto registrado; el saldo inicial inferido no acredita existencias historicas.");
        var balance = inferred;
        var rows = new List<StockCardRow>();
        foreach (var movement in snapshot.Movements)
        {
            var opening = balance;
            balance = checked(balance + movement.QuantityDelta);
            if (balance < 0) sufficient = false;
            rows.Add(new(movement.Id, movement.CreatedAt, movement.MovementType,
                Math.Max(0L, movement.QuantityDelta), Math.Max(0L, -(long)movement.QuantityDelta),
                opening, balance, movement.LotId, movement.SourceType, movement.SourceId));
        }
        if (!sufficient || inferred != 0)
        {
            warnings.Add("No hay datos suficientes o coherentes para mostrar saldos historicos; se omiten las estimaciones por movimiento.");
            rows = rows.Select(r => r with { EstimatedOpeningBalance = null, EstimatedClosingBalance = null }).ToList();
        }
        return new(query.ProductId, snapshot.CurrentStock, net, inferred, false, warnings, rows);
    }
}
