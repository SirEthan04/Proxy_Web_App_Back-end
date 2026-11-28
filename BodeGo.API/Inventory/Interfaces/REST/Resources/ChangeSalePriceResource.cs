using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace BodeGo.API.Inventory.Interfaces.REST.Resources;
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ChangeSalePriceResource([Required] decimal? SalePrice, [Required, Range(0, int.MaxValue)] int? ExpectedVersion);
