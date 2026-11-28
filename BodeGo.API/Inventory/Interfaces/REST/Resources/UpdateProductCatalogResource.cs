using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace BodeGo.API.Inventory.Interfaces.REST.Resources;
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record UpdateProductCatalogResource(
    [Required] Guid? CategoryId, [Required, StringLength(150)] string Name,
    [Required, Range(0, int.MaxValue)] int? ExpectedVersion);
