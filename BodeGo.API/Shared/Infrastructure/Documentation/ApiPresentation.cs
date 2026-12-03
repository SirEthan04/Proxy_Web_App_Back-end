using Microsoft.AspNetCore.OpenApi;
namespace BodeGo.API.Shared.Infrastructure.Documentation;

// Solo presentacion del contrato; no cambia metadatos de autorizacion o ejecucion.
public static class ApiPresentation
{
    public static void Configure(OpenApiOptions options)
    {
        options.AddOperationTransformer((operation, context, ct) =>
        {
            var path = context.Description.RelativePath?.Split('?')[0] ?? "";
            var parts = path.Split('/').Skip(2).ToArray();
            var last = parts.LastOrDefault() ?? "";
            operation.Description = null;
            operation.Summary = null;
            if (operation.Parameters is not null)
                foreach (var parameter in operation.Parameters)
                {
                    // Completar ayuda ausente; respetar descripciones especificas existentes.
                    if (!string.IsNullOrWhiteSpace(parameter.Description)) continue;
                    parameter.Description = parameter.Name switch
                    {
                        "Idempotency-Key" => "GUID único de solicitud. Reutilice la misma clave solo para repetir el mismo contenido.",
                        "id" => "Identificador GUID del recurso.",
                        "limit" when path.Contains("reports/") => last == "top-products" ? "Máximo de productos: 1 a 100; predeterminado 10." : "Máximo de filas: 1 a 100; predeterminado 50. Revise el indicador de truncamiento.",
                        "from" or "to" when parts.FirstOrDefault() == "reports" => last is "sales-summary" or "top-products" ? "Fecha UTC yyyy-MM-dd, inclusiva; filtro opcional." : "Fecha UTC yyyy-MM-dd, inclusiva. Indique from y to juntos; defecto 30 días, máximo 366 días inclusivos.",
                        "days" => "Ventana inclusiva de vencimiento: 0 a 365 días; predeterminado 7. Día comercial de Perú.",
                        "maxSoldUnits" => "Umbral de unidades brutas vendidas: 0 a 1000000; predeterminado 5.",
                        "reconciled" => "true: conciliados; false: no conciliados; omitido: ambos.",
                        _ => parameter.Description
                    };
                }
            return Task.CompletedTask;
        });
    }
}