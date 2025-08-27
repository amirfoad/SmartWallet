using Jahesh.SmartWallet.Application.Models.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Jahesh.SmartWallet.Api.Helper.Filters;

/// <summary>
/// This attribute is used to handle BadRequestResult.
/// </summary>
public class BadRequestResultFilterAttribute : ActionFilterAttribute
{
    /// <summary>
    /// This method is called before the action result is executed.
    /// </summary>
    /// <param name="context"></param>
    public override void OnResultExecuting(ResultExecutingContext context)
    {
        if (!(context.Result is BadRequestObjectResult badRequestObjectResult)) return;

        var modelState = context.ModelState;

        if (!modelState.IsValid)
        {
            var errors = new ValidationProblemDetails(modelState);
            var apiResult = ServiceResult.Failure(ServiceResultError.FromModelStateErrors(errors.Errors));
            context.Result = new JsonResult(apiResult) { StatusCode = StatusCodes.Status400BadRequest };
            return;
        }
    }
}