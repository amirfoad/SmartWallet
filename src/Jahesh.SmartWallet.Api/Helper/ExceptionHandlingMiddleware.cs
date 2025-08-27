using System.Text.Json;
using Jahesh.SmartWallet.Application.Models.Common;

namespace Jahesh.SmartWallet.Api.Helper
{
    /// <summary>
    ///
    /// </summary>
    /// <param name="logger"></param>
    public class ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger) : IMiddleware
    {
        /// <summary>
        ///
        /// </summary>
        /// <param name="context"></param>
        /// <param name="next"></param>
        /// <returns></returns>
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception");

                var result = ServiceResult.Failure(ServiceResultError.InternalServerError(ex.Message));
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";
                var json = JsonSerializer.Serialize(result);
                await context.Response.WriteAsync(json);
            }
        }
    }
}