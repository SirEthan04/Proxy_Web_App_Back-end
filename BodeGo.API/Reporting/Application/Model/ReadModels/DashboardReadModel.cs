using System.Text.Json.Serialization;
namespace BodeGo.API.Reporting.Application.Model.ReadModels;
public sealed record DashboardOperations(long ProductsCount,long ActiveProductsCount,long LowStockProductsCount,long OutOfStockProductsCount,
    long ActiveStockUnits,long PendingManagedAlerts,long AttendedActiveAlerts,long UnverifiedLegacyPendingAlerts,DateTime? LastEvaluationAt);
public sealed record DashboardFinancial(long ConfirmedSalesCount,decimal GrossSalesAmount,long ConfirmedPurchasesCount,decimal GrossPurchasesAmount);
public sealed record DashboardReadModel(DateOnly From,DateOnly To,string PeriodTimeZone,bool CanViewFinancialMetrics,DashboardOperations Operations,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] DashboardFinancial? Financial);