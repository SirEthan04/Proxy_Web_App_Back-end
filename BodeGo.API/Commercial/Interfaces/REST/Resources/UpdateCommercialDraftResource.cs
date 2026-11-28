using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace BodeGo.API.Commercial.Interfaces.REST.Resources;
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record UpdateCommercialDraftResource(
    [Required, RegularExpression("^[a-fA-F0-9]{64}$")] string ExpectedRevision,
    [Required, MinLength(1)] List<CommercialItemResource> Items);
