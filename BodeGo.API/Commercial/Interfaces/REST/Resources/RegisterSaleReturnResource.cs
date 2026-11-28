using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace BodeGo.API.Commercial.Interfaces.REST.Resources;
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ReturnSaleItemResource(
    [Required] Guid? SaleItemId, [Required, Range(1, int.MaxValue)] int? Quantity,
    [Required] bool? MerchandiseFit, [Required] bool? RestockRequested, Guid? LotId);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record RegisterSaleReturnResource([Required, StringLength(255)] string Reason,
    [Required, MinLength(1), MaxLength(100)] List<ReturnSaleItemResource> Items);
