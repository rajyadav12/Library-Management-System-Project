using Library_Management_System.DTOs;
using Library_Management_System.Helpers;
using Library_Management_System.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _config;

        public AuthController(IAuthService authService, IConfiguration config)
        {
            _authService = authService;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDto dto)
        {
            try
            {
                var user = await _authService.Register(dto.Username, dto.Password);
                return Ok(new { user.Id, user.Username });
            }
            catch (ApplicationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto dto)
        {
            var user = await _authService.Login(dto.Username, dto.Password);
            if (user == null)
                return Unauthorized(new { message = "Username or password is incorrect" });

            string token = JwtHelper.GenerateJwtToken(user,
                _config["Jwt:Secret"],
                _config["Jwt:Issuer"],
                _config["Jwt:Audience"]);

            return Ok(new { token });
        }
    }
}
