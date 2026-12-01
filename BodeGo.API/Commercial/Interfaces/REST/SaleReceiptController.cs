using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Domain.Model.Queries;
using Microsoft.AspNetCore.Mvc;
namespace BodeGo.API.Commercial.Interfaces.REST;
public partial class CommercialReceiptController
{
    [HttpGet("sales/{id}/receipt")]
    [Microsoft.AspNetCore.Http.EndpointDescription("Comprobante interno de venta para Administrador o creador autenticado; ajeno responde 404. No constituye comprobante SUNAT.")]
    [ProducesResponseType<InternalReceiptResult>(200)]
    [ProducesResponseType<ProblemDetails>(400), ProducesResponseType<ProblemDetails>(404)]
    public Task<IActionResult> Sale(Guid id, CancellationToken ct) => Respond(() => queries.Handle(new GetSaleReceiptQuery(id), ct));
}
