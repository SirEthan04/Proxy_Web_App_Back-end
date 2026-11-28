using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Domain.Model.Commands;
using BodeGo.API.Commercial.Interfaces.REST.Resources;
namespace BodeGo.API.Commercial.Interfaces.REST.Transform;
public static class CommercialAssembler
{
    public static IReadOnlyList<CommercialItemCommand> ToCommands(IEnumerable<CommercialItemResource> items) => items.Select(x => x is null ? throw new ArgumentException("Los detalles no pueden ser nulos.") : new CommercialItemCommand(x.ProductId!.Value, x.LotId, x.Quantity!.Value, x.UnitAmount!.Value, x.ReceivedLotCode, x.ReceivedExpirationDate)).ToArray();
    public static CommercialResponse From(PurchaseResult x) => new(x.Id,x.UserId,x.RegisteredAt,x.Status,x.Total,x.Items.Select(Item).ToArray(),CommercialRevision.For(x));
    public static CommercialResponse From(SaleResult x) => new(x.Id,x.UserId,x.RegisteredAt,x.Status,x.Total,x.Items.Select(Item).ToArray(),CommercialRevision.For(x));
    private static CommercialItemResponse Item(CommercialItemResult x) => new(x.Id,x.ProductId,x.LotId,x.Quantity,x.UnitAmount,x.Subtotal,x.ReceivedLotCode,x.ReceivedExpirationDate);
}
