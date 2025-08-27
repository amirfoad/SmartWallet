using Asp.Versioning;

namespace Jahesh.SmartWallet.Api.Helper
{
    /// <summary>
    /// configure api versioning
    /// </summary>
    public static class ApiVersioningConfiguration
    {
        /// <summary>
        /// configure api versioning
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection ConfigureApiVersioning(this IServiceCollection services)
        {
            services.AddApiVersioning(options =>
              {
                  options.DefaultApiVersion = new ApiVersion(1);
                  options.ReportApiVersions = true;
                  options.AssumeDefaultVersionWhenUnspecified = true;
                  options.ApiVersionReader = ApiVersionReader.Combine(
                      new UrlSegmentApiVersionReader());
              })
             .AddApiExplorer(options =>
             {
                 options.GroupNameFormat = "'v'V";
                 options.SubstituteApiVersionInUrl = true;
             });
            return services;
        }
    }
}