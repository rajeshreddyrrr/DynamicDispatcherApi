using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

public class DynamicApiDocumentFilter : IDocumentFilter
{
    private readonly IActionRegistry _registry;

    public DynamicApiDocumentFilter(IActionRegistry registry)
    {
        _registry = registry;
    }

    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        foreach (var action in _registry.GetAll())
        {
            var path = $"/api/dynamic/{action.Class}/{action.Method}";
            swaggerDoc.Paths[path] = new OpenApiPathItem
            {
                Operations =
                {
                    [OperationType.Post] = new OpenApiOperation
                    {
                        Summary = $"{action.Class}.{action.Method}",
                        Responses = { ["200"] = new OpenApiResponse { Description = "Success" } }
                    }
                }
            };
        }
    }
}