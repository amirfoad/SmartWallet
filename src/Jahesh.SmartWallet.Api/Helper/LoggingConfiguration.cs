using Microsoft.AspNetCore.HttpLogging;
using Serilog;
using Serilog.Core;

namespace Jahesh.SmartWallet.Api.Helper;

public static class LoggingConfiguration
{
    public static void ConfigureLogging(this WebApplicationBuilder builder, IConfiguration configuration)
    {
        builder
            .Services
            .AddHttpLogging(l =>
        {
            l.LoggingFields = HttpLoggingFields.RequestBody |
                              HttpLoggingFields.ResponseBody |
                              HttpLoggingFields.RequestHeaders |
                              HttpLoggingFields.ResponseHeaders;
        });

        Logger logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .CreateLogger();

        builder
            .Host
            .UseSerilog(logger);
    }

    public static void ConfigureLogging(this WebApplication app)
    {
        app.UseHttpLogging();
    }
}