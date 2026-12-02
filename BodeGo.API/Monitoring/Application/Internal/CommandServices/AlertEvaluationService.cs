using System.Security.Cryptography;
using System.Text.Json;
using BodeGo.API.IAM.Application.Services;
using BodeGo.API.Monitoring.Application.Services;
using BodeGo.API.Monitoring.Domain.Model.Aggregates;
using BodeGo.API.Monitoring.Domain.Model.Commands;
using BodeGo.API.Monitoring.Domain.Model.ValueObjects;
using BodeGo.API.Monitoring.Domain.Services;
namespace BodeGo.API.Monitoring.Application.Internal.CommandServices;
public sealed class AlertEvaluationService(IMonitoringStore store, ICurrentUser currentUser, TimeProvider clock) : IAlertEvaluationService
{
    public Task<EvaluationRegistration> Handle(EvaluateAlertsCommand command,CancellationToken ct)
    {
        var actor=currentUser.User;
        if(!actor.IsAdministrator)throw new UnauthorizedAccessException("Solo Administrador puede evaluar alertas.");
        if(command.IdempotencyKey==Guid.Empty)throw new ArgumentException("Idempotency-Key debe ser un GUID no vacio.");
        if(string.IsNullOrWhiteSpace(command.Reason)||command.Reason.Trim().Length>255)throw new ArgumentException("El motivo es obligatorio y admite 255 caracteres.");
        var reason=command.Reason.Trim();
        var hash=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{reason})));
        return store.Execute(async rules=>{
            var previous=await store.FindEvaluation(command.IdempotencyKey,ct);
            if(previous!=null){
                if(previous.RequestHash!=hash)throw new MonitoringConflictException("La clave ya se utilizo con otra solicitud.");
                return new EvaluationRegistration(JsonSerializer.Deserialize<EvaluationResult>(previous.ResultJson)!,true);
            }
            var instant=new DateTimeOffset(MonitoringInstant.UtcMicroseconds(clock.GetUtcNow().UtcDateTime));
            var inventory=await store.ReadInventory(ct);
            var candidates=new List<AlertCandidate>();
            var lots=inventory.Lots.ToLookup(l=>l.ProductId);
            foreach(var product in inventory.Products){
                candidates.AddRange(StockAlertPolicy.Evaluate(product,rules.LowStockEnabled,rules.OutOfStockEnabled,instant));
                foreach(var lot in lots[product.ProductId]) candidates.AddRange(ExpirationAlertPolicy.Evaluate(product,lot,rules.AdvanceDays,rules.ExpiringEnabled,rules.ExpiredEnabled,instant));
            }
            var rulesSnapshot=new{rules.AdvanceDays,rules.LowStockEnabled,rules.OutOfStockEnabled,rules.ExpiringEnabled,rules.ExpiredEnabled,rules.Version};
            var evaluation=new AlertEvaluation(actor.Id,command.IdempotencyKey,hash,reason,instant.UtcDateTime,rules.Version,
                JsonSerializer.Serialize(new{policyVersion=1,rules=rulesSnapshot,inventory,candidates}));
            var current=await store.LockActiveAlerts(ct);var desired=candidates.ToDictionary(Alert.Key);
            var existingKeys=current.Select(a=>a.ActiveKey!).ToHashSet(StringComparer.Ordinal);
            var resolved=new List<Guid>();var created=new List<Guid>();
            foreach(var alert in current)if(!desired.ContainsKey(alert.ActiveKey!)){
                alert.Resolve(instant.UtcDateTime,"La condicion no esta vigente en la fotografia evaluada o su regla esta deshabilitada.");resolved.Add(alert.Id);
            }
            foreach(var candidate in candidates)if(!existingKeys.Contains(Alert.Key(candidate))){var alert=Alert.Managed(candidate,evaluation.Id);store.Add(alert);created.Add(alert.Id);}
            var result=new EvaluationResult(evaluation.Id,actor.Id,instant.UtcDateTime,ExpirationAlertPolicy.BusinessDate(instant),rules.Version,
                inventory.Products.Count,inventory.Lots.Count,created,resolved,candidates.Count);
            evaluation.Complete(JsonSerializer.Serialize(result));store.Add(evaluation);
            return new EvaluationRegistration(result,false);
        },ct);
    }
}