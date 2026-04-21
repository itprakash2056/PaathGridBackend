using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PaathGridSelfBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DebugController : ControllerBase
    {
        [HttpGet("ping")]
        [AllowAnonymous]
        public IActionResult Ping()
            => Ok(new { message = "API is alive" });

        [HttpGet("whoami")]
        [Authorize]
        public IActionResult WhoAmI() => Ok(new
        {
            isAuthenticated = User.Identity?.IsAuthenticated,
            email = User.FindFirst(ClaimTypes.Email)?.Value,
            role = User.FindFirst(ClaimTypes.Role)?.Value,
            schoolCode = User.FindFirst("SchoolCode")?.Value,
            mustChange = User.FindFirst("mustChange")?.Value
        });

        [HttpGet("superadmin")]
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult SuperAdminOnly()
            => Ok(new { message = "You are SuperAdmin!" });
    }
}