namespace BodeGo.API.Inventory.Domain.Exceptions;
public sealed class InventoryMaintenanceException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
