namespace BodeGo.API.Reporting.Application.Model.Queries;
public sealed record GetPurchasesSummaryQuery(DateOnly? From = null, DateOnly? To = null);
public sealed record GetWastesSummaryQuery(DateOnly? From = null, DateOnly? To = null, int Limit = 50);
public sealed record GetInventoryAgingQuery(int Limit = 50);
public sealed record GetExpiringLotsQuery(int Days = 7, int Limit = 50);
public sealed record GetSlowMovingProductsQuery(DateOnly? From = null, DateOnly? To = null, int MaxSoldUnits = 5, int Limit = 50);
public sealed record GetInventoryDiscrepanciesQuery(DateOnly? From = null, DateOnly? To = null, bool? Reconciled = null, int Limit = 50);
