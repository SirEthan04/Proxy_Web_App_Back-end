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
            var names = new Dictionary<string, string>
            {
                ["users"]="usuarios", ["roles"]="roles", ["products"]="productos",
                ["categories"]="categorías", ["purchases"]="compras", ["sales"]="ventas",
                ["wastes"]="mermas", ["inventory-counts"]="conteos físicos",
                ["inventory-movements"]="movimientos de inventario", ["alerts"]="alertas",
                ["alert-rules"]="reglas de alertas", ["auth"]="identidad"
            };
            var actions = new Dictionary<string, string>
            {
                ["login"]="Iniciar sesión", ["me"]="Consultar mi identidad",
                ["sales-summary"]="Consultar el resumen de ventas", ["top-products"]="Consultar los productos más vendidos",
                ["dashboard"]="Consultar el panel general", ["purchases-summary"]="Consultar el resumen de compras",
                ["wastes-summary"]="Consultar el resumen de mermas", ["inventory-aging"]="Consultar la antigüedad del inventario",
                ["expiring-lots"]="Consultar los lotes próximos a vencer", ["slow-moving-products"]="Consultar productos de baja rotación",
                ["inventory-discrepancies"]="Consultar diferencias de inventario", ["stock-card"]="Consultar el kardex del producto",
                ["low-stock"]="Consultar productos con stock bajo", ["lots"]="Consultar los lotes del producto"
            };
            var resource = names.GetValueOrDefault(parts.FirstOrDefault() ?? "", "registros");
            var last = parts.LastOrDefault() ?? "";
            var verb = context.Description.HttpMethod ?? "GET";
            var title = last switch
            {
                "confirm" => $"Confirmar {(resource == "compras" ? "la compra" : "la venta")}",
                "cancel" => $"Cancelar el borrador de {(resource == "compras" ? "compra" : "venta")}",
                "receipt" => $"Consultar el comprobante interno de {(resource == "compras" ? "compra" : "venta")}",
                "returns" => verb == "GET" ? "Consultar las devoluciones de la venta" : "Registrar una devolución de venta",
                "reconciliations" => verb == "GET" ? "Consultar conciliaciones del conteo" : "Conciliar el conteo físico",
                "evaluations" => "Evaluar las alertas de inventario", "attention" => "Marcar una alerta como atendida",
                "sale-price" => "Actualizar el precio de venta", "minimum-stock" => "Actualizar el stock mínimo",
                "status" => $"Cambiar el estado de {resource}",
                _ => actions.GetValueOrDefault(last) ?? (verb switch
                {
                    "POST" => $"Registrar {resource}", "PUT" => $"Actualizar {resource}",
                    "PATCH" => $"Modificar {resource}", "DELETE" => $"Eliminar {resource}",
                    _ => last.StartsWith('{') ? $"Consultar el detalle de {resource}" : $"Consultar {resource}"
                })
            };
            operation.Summary = title;
            operation.Description = last switch
            {
                "inventory-aging" => "Consulta las existencias actuales agrupadas por lote y antigüedad.",
                "slow-moving-products" => "Identifica productos con pocas ventas registradas; muestra las devoluciones por separado.",
                "expiring-lots" => "Consulta lotes vencidos, que vencen hoy o próximos a vencer.",
                "stock-card" => "Consulta movimientos y saldos reconstruidos con advertencias de integridad histórica.",
                "receipt" => "Consulta un comprobante interno; no constituye un comprobante tributario SUNAT.",
                _ => title + "."
            };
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