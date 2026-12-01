using BodeGo.API.Commercial.Application.Model.Results;
using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Commercial.Domain.Exceptions;
using BodeGo.API.Commercial.Domain.Model.Queries;
namespace BodeGo.API.Commercial.Application.Internal.QueryServices;
public partial class CommercialReceiptService(ICommercialReceiptRepository repository, BodeGo.API.IAM.Application.Services.ICurrentUser currentUser) : ICommercialReceiptService
{
    public async Task<InternalReceiptResult> Handle(GetPurchaseReceiptQuery query, CancellationToken ct)
    {
        if (query.Id == Guid.Empty) throw new ArgumentException("El identificador no puede estar vacio.");
        return await repository.Purchase(query.Id, CommercialReadScope.Owner(currentUser.User), ct)
            ?? throw new CommercialConfirmationException("No se encontro la compra.", ConfirmationFailure.NotFound);
    }
}
