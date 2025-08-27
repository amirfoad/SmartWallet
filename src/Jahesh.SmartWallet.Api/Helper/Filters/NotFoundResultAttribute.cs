using Jahesh.SmartWallet.Application.Models.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Jahesh.SmartWallet.Api.Helper.Filters;

/// <summary>
/// This attribute is used to handle NotFoundResult and NotFoundObjectResult.
/// </summary>
public class NotFoundResultAttribute : ResultFilterAttribute
{
    /// <summary>
    /// This method is called before the action result is executed.
    /// </summary>
    /// <param name="context"></param>
    public override void OnResultExecuting(ResultExecutingContext context)
    {
        if ((context.Result is NotFoundResult) || (context.Result is NotFoundObjectResult))
        {
            var apiResult = ServiceResult.Failure(ServiceResultError.NotFound());
            context.Result = new JsonResult(apiResult) { StatusCode = StatusCodes.Status404NotFound };
        }
    }
}