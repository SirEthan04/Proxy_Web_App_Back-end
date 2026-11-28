using BodeGo.API.Commercial.Domain.Model.Commands;
using BodeGo.API.Commercial.Interfaces.REST.Resources;
using BodeGo.API.Commercial.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Commercial.Interfaces.REST;
public partial class CommercialDraftController
{
    [HttpPost("purchases/{id}/cancel")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Cancela una compra Draft del propietario o Administrador, sin modificar stock.")]
    [ProducesResponseType<CommercialResponse>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> CancelPurchase(Guid id, CancelCommercialDraftResource body, CancellationToken ct) =>
        Respond(async () => CommercialAssembler.From(await service.Handle(new CancelPurchaseDraftCommand(id, body.ExpectedRevision), ct)));
}
