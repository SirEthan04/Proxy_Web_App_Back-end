using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace BodeGo.API.Inventory.Interfaces.REST.Resources;
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ChangeProductStatusResource([Required] bool? Active, [Required, Range(0, int.MaxValue)] int? ExpectedVersion);
