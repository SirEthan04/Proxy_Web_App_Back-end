using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace BodeGo.API.Commercial.Interfaces.REST.Resources;
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CancelCommercialDraftResource([Required, RegularExpression("^[a-fA-F0-9]{64}$")] string ExpectedRevision);
