using Asp.Versioning.ApiExplorer;
using Jahesh.SmartWallet.Api.Helper.Swagger;
using Microsoft.OpenApi.Models;

namespace Jahesh.SmartWallet.Api.Helper;

/// <summary>
/// configure swagger
/// </summary>
public static class SwaggerConfiguration
{
    /// <summary>
    /// configure swagger
    /// </summary>
    /// <param name="services"></param>
    public static void ConfigureSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            //documentation
            c.SwaggerDoc("v1", new OpenApiInfo()
            {
                Version = "v1",
                Title = "Jahesh.SmartWallet v1",
                Description = "Wallet API."
            });
            c.SwaggerDoc("v2", new OpenApiInfo()
            {
                Version = "v2",
                Title = "Jahesh.SmartWallet v2",
                Description = "Wallet API."
            });

            //add xml comments
            var filePath = Path.Combine(AppContext.BaseDirectory, "Jahesh.SmartWallet.Api.xml");
            c.IncludeXmlComments(filePath);

            c.OperationFilter<AddBadRequestResponseOperationFilter>();
        });
    }

    /// <summary>
    /// configure swagger authentication basic
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddSwaggerGenWithBasicAuth(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("basic", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "basic",
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                Description = "Basic Authorization header using the Bearer scheme."
            });
            c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            {
                {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "basic"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
        return services;
    }

    /// <summary>
    /// configure swagger and swagger UI
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static WebApplication UseSwaggerAndUI(this WebApplication app)
    {
        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            foreach (var description in provider.ApiVersionDescriptions)
            {
                c.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json",
                    description.GroupName.ToUpperInvariant());
            }

            //c.InjectStylesheet("/css/swagger-dark-theme.css");
        });
        return app;
    }
}