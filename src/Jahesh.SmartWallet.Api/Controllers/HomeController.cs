using Jahesh.SmartWallet.Api.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jahesh.SmartWallet.Api.Controllers
{
    /// <summary>
    /// Welcome page
    /// </summary>
    [AllowAnonymous]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class HomeController : BaseController
    {
        [Route("/")]
        [HttpGet]
        public IActionResult Index()
        {
            return Ok("Hi, Welcome to smart wallet api center");
        }
    }
}