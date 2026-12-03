using System.Text.Json.Nodes;
namespace BodeGo.API.Shared.Infrastructure.Documentation;

public static class FinalOpenApiJson
{
    public static void UseFinalOpenApiJson(this WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            if (context.Request.Path != "/openapi/v1.json") { await next(context); return; }
            var original = context.Response.Body;
            await using var buffer = new MemoryStream();
            context.Response.Body = buffer;
            try
            {
                await next(context);
                if (context.Response.StatusCode == 200 && context.Response.ContentType?.Contains("json", StringComparison.OrdinalIgnoreCase) == true)
                {
                    buffer.Position = 0;
                    var json = await JsonNode.ParseAsync(buffer, cancellationToken: context.RequestAborted);
                    Clean(json);
                    var bytes = System.Text.Encoding.UTF8.GetBytes(json!.ToJsonString());
                    context.Response.ContentLength = bytes.Length;
                    context.Response.Headers.Remove("ETag");
                    await original.WriteAsync(bytes, context.RequestAborted);
                }
                else { buffer.Position = 0; await buffer.CopyToAsync(original, context.RequestAborted); }
            }
            finally { context.Response.Body = original; }
        });
    }

    private static void Clean(JsonNode? node, bool dictionary = false)
    {
        if (node is JsonObject obj)
        {
            // Los nombres de propiedades de negocio (p.ej. Category.description)
            // son claves de un diccionario de esquemas, no texto descriptivo.
            if (!dictionary) { obj.Remove("description"); obj.Remove("summary"); }
            foreach (var entry in obj.ToArray())
            {
                if (entry.Key is "example" or "examples" or "default" or "enum") continue;
                Clean(entry.Value, entry.Key is "properties" or "schemas" or "paths" or "responses" or "securitySchemes" or "$defs" or "patternProperties");
            }
        }
        else if (node is JsonArray array)
            foreach (var item in array) Clean(item);
    }
}