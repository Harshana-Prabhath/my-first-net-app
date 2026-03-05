

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace my_first_app.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        [HttpGet("dashboard-data")]
        public IActionResult GetDashboardData()
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return Ok(new
            {
                isSuccess = true,
                message = $"Welcome to the secure zone! Your email is {userEmail} and your ID is {userId}."
            });
        }
    }
    
}