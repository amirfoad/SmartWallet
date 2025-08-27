using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jahesh.SmartWallet.Api.Helper
{
    /// <summary>
    /// Base controller for all API controllers.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/v{v:apiVersion}/[controller]")]
    public class BaseController : ControllerBase
    {
        /// <summary>
        /// Handles the operation result and returns appropriate HTTP response.
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        protected IActionResult OperationResult(dynamic result)
        {
            if (result is null)
                return BadRequest("something went wrong");

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result.Data);
        }
    }
}