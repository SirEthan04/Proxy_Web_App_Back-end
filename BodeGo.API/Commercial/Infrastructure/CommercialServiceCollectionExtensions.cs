using BodeGo.API.Commercial.Application.Internal.CommandServices;
using BodeGo.API.Commercial.Application.Internal.QueryServices;
using BodeGo.API.Commercial.Application.Services;
using BodeGo.API.Commercial.Domain.Repositories;
using BodeGo.API.Commercial.Infrastructure.Persistence.EFC.Repositories;
using BodeGo.API.Commercial.Infrastructure.Persistence.EFC;
namespace BodeGo.API.Commercial.Infrastructure;
public static class CommercialServiceCollectionExtensions
{
    public static IServiceCollection AddCommercial(this IServiceCollection services)
    {
        Microsoft.Extensions.DependencyInjection.Extensions.ServiceCollectionDescriptorExtensions.TryAddSingleton<TimeProvider>(services, TimeProvider.System);
        services.AddScoped<ICommercialDraftSession, CommercialDraftSession>();
        services.AddScoped<ICommercialDraftService, CommercialDraftService>();
        services.AddScoped<ICommercialReceiptRepository, CommercialReceiptRepository>();
        services.AddScoped<ICommercialReceiptService, CommercialReceiptService>();
        services.AddScoped<ISaleReturnRepository, SaleReturnRepository>();
        services.AddScoped<ISaleReturnService, SaleReturnService>();
        services.AddScoped<ISaleReturnQueryService, SaleReturnQueryService>();
        services.AddScoped<ICommercialConfirmationSession, CommercialConfirmationSession>();
        services.AddScoped<IPurchaseConfirmationService, PurchaseConfirmationService>();
        services.AddScoped<ISaleConfirmationService, SaleConfirmationService>();
        services.AddScoped<IPurchaseRepository,PurchaseRepository>(); services.AddScoped<ISaleRepository,SaleRepository>();
        services.AddScoped<PurchaseCommandService>(); services.AddScoped<IPurchaseCommandService,PurchaseCommandService>(); services.AddScoped<ISaleCommandService,SaleCommandService>();
        services.AddScoped<IPurchaseQueryService,PurchaseQueryService>(); services.AddScoped<ISaleQueryService,SaleQueryService>(); return services;
    }
}
