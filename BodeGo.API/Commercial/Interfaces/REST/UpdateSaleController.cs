using BodeGo.API.Commercial.Domain.Model.Commands;
using BodeGo.API.Commercial.Interfaces.REST.Resources;
using BodeGo.API.Commercial.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Commercial.Interfaces.REST;
public partial class CommercialDraftController
{
    [HttpPut("sales/{id}")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Reemplaza detalles solo en Draft y con expectedRevision vigente; no descuenta stock.")]
    [ProducesResponseType<CommercialResponse>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404), ProducesResponseType<ProblemDetails>(409)]
    public Task<IActionResult> UpdateSale(Guid id, UpdateCommercialDraftResource body, CancellationToken ct) =>
        Respond(async () => CommercialAssembler.From(await service.Handle(new UpdateSaleDraftCommand(id, body.ExpectedRevision, CommercialAssembler.ToCommands(body.Items)), ct)));
}
