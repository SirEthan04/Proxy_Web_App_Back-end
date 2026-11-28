using BodeGo.API.Commercial.Domain.Exceptions;
using BodeGo.API.Inventory.Domain.Model.Aggregates;
using BodeGo.API.Inventory.Domain.Model.Entities;
namespace BodeGo.API.Commercial.Domain.Services;
public static class CommercialLotPolicy
{
    // Politica comercial actual de Peru: UTC-05:00, independiente del SO y de TZ del contenedor.
    public static DateOnly BusinessDate(DateTimeOffset utcInstant) =>
        DateOnly.FromDateTime(utcInstant.ToOffset(TimeSpan.FromHours(-5)).DateTime);
    public static bool Expired(ProductLot lot, DateOnly today) => lot.ExpirationDate.HasValue && lot.ExpirationDate.Value < today;
    public static IReadOnlyList<ProductLot> EligibleLots(Product product, Guid? requestedLot, DateOnly today)
    {
        if (requestedLot.HasValue)
        {
            var lot = product.Lots.SingleOrDefault(l => l.Id == requestedLot.Value)
                ?? throw new CommercialConfirmationException("El lote no pertenece al producto.");
            if (Expired(lot, today)) throw new CommercialConfirmationException("No se puede vender un lote vencido.", ConfirmationFailure.Conflict);
        }
        return product.Lots.Where(l => (!requestedLot.HasValue || l.Id == requestedLot.Value)
                && l.QuantityAvailable > 0 && !Expired(l, today))
            .OrderBy(l => !l.ExpirationDate.HasValue).ThenBy(l => l.ExpirationDate)
            .ThenBy(l => l.ReceivedAt).ThenBy(l => l.Id).ToArray();
    }
}
