using Jahesh.SmartWallet.Application.Models.Common;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Jahesh.SmartWallet.Api.Helper.Swagger;

/// <summary>
/// Add a default 400 response and 500 response
/// </summary>
public class AddBadRequestResponseOperationFilter : IOperationFilter
{
    /// <summary>
    /// Add a default 400 response and 500 response
    /// </summary>
    /// <param name="operation"></param>
    /// <param name="context"></param>
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        //TODO;

        var schema = context.SchemaGenerator.GenerateSchema(typeof(ServiceCommandResult<>), context.SchemaRepository);

        // Add a default 400 response if not already present
        if (!operation.Responses.ContainsKey("400"))
        {
            operation.Responses.Add("400", new OpenApiResponse
            {
                Description = "Bad Request",
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    {
                        "application/json", new OpenApiMediaType
                        {
                            Schema = schema
                        }
                    }
                }
            });
        }
        if (!operation.Responses.ContainsKey("500"))
        {
            operation.Responses.Add("500", new OpenApiResponse
            {
                Description = "Bad Request",
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    {
                        "application/json", new OpenApiMediaType
                        {
                            Schema = schema
                        }
                    }
                }
            });
        }
    }
}