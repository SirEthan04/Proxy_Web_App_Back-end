using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace BodeGo.API.Inventory.Interfaces.REST.Resources;
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ChangeMinimumStockResource([Required, Range(0, int.MaxValue)] int? MinimumStock, [Required, Range(0, int.MaxValue)] int? ExpectedVersion);
