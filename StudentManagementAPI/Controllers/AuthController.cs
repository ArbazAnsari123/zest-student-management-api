using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Helpers;

namespace StudentManagementAPI.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]

    public class AuthController : ControllerBase
    
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginModel model)
        {
            if (model.Username == "admin"
                && model.Password == "admin123")
            {
                var token = JwtHelper.GenerateToken(
                    _configuration["Jwt:Key"]);

                return Ok(new
                {
                    Token = token
                });
            }

            return Unauthorized();
        }
    }
}
