using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace BodeGo.API.Monitoring.Interfaces.REST.Resources;
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record UpdateAlertRulesResource([Required,Range(0,365)] int? AdvanceDays,
    [Required] bool? LowStockEnabled,[Required] bool? OutOfStockEnabled,[Required] bool? ExpiringEnabled,[Required] bool? ExpiredEnabled,
    [Required,Range(0,int.MaxValue)] int? ExpectedVersion);