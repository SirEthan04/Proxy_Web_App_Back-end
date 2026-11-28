using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace BodeGo.API.Inventory.Interfaces.REST.Resources;
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record UpdateCategoryResource(
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(100)] string Name,
    [StringLength(255)] string? Description);
