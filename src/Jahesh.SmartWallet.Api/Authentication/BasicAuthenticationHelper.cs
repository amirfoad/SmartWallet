using System.Security.Claims;
using AspNetCore.Authentication.Basic;

namespace Jahesh.SmartWallet.Api.Authentication;

/// <summary>
/// Add Basic Authentication
/// </summary>
public static class BasicAuthenticationHelper
{
    /// <summary>
    /// Add Basic Authentication
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IServiceCollection AddBasicAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var basicAuthUsername = configuration.GetSection("BasicAuthentication")["username"];
        var basicAuthPassword = configuration.GetSection("BasicAuthentication")["password"];
        var basicAuthOwnerId = configuration.GetSection("BasicAuthentication")["ownerId"];

        services.AddAuthentication(defaultScheme: "Basic")
            .AddBasic(options =>
            {
                options.Realm = "SmartWallet";
                options.Events = new()
                {
                    OnValidateCredentials = context =>
                    {
                        if (!string.IsNullOrEmpty(basicAuthUsername) && !string.IsNullOrEmpty(basicAuthPassword)
                            && (context.Username == basicAuthUsername && context.Password == basicAuthPassword))
                        {
                            var claims = new[]
                            {
                                new Claim(ClaimTypes.NameIdentifier, context.Username),
                                new Claim(ClaimTypes.Name, context.Username),
                                new Claim("OwnerId", basicAuthOwnerId)
                            };
                            context.Principal = new ClaimsPrincipal(new ClaimsIdentity(claims, context.Scheme.Name));
                            context.Success();
                        }
                        else
                        {
                            context.Fail("Invalid username or password");
                        }
                        return Task.CompletedTask;
                    }
                };
            });
        return services;
    }
}