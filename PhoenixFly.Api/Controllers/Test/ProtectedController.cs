
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoenixFly.Api.Authorization;

namespace PhoenixFly.Api.Controllers.Test
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProtectedController : ControllerBase
    {
        [HttpGet("user-create")]
        [Authorize(Policy = "Permission.User.Create")]
        public IActionResult TestUserCreatePermission()
        {
            return Ok(new
            {
                message = "You have permission to create users!"
            });
        }
    }
}
