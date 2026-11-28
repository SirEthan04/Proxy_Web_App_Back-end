using System.Security.Cryptography;
using System.Text.Json;
namespace BodeGo.API.Commercial.Application.Model.Results;
public static class CommercialRevision
{
    public static string For(PurchaseResult value) => Hash(value.Id, value.UserId, value.Status, value.Total, value.Items);
    public static string For(SaleResult value) => Hash(value.Id, value.UserId, value.Status, value.Total, value.Items);
    private static string Hash(Guid id, Guid userId, string status, decimal total, IReadOnlyList<CommercialItemResult> items) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new { id, userId, status, total, items = items.OrderBy(i => i.Id).ToArray() })));
    public static void Require(string expected, string current)
    {
        if (string.IsNullOrWhiteSpace(expected) || expected.Length != 64 || !expected.All(Uri.IsHexDigit))
            throw new ArgumentException("expectedRevision debe ser la revision obtenida al consultar el documento.");
        if (!string.Equals(expected, current, StringComparison.OrdinalIgnoreCase))
            throw new BodeGo.API.Commercial.Domain.Exceptions.CommercialConfirmationException(
                "El documento cambio. Consulte su revision actual y reintente.", BodeGo.API.Commercial.Domain.Exceptions.ConfirmationFailure.Conflict);
    }
}
