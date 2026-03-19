using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TestCntroller.Abstractions.Providers;
using TestCntroller.Models;

namespace TestCntroller.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserProvider _userProvider;
        private readonly IConfiguration _config;

        public AuthController(IUserProvider userProvider, IConfiguration config)
        {
            _userProvider = userProvider;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            var result = await _userProvider.RegisterAsync(req.Username, req.Password);
            if (!result)
                return BadRequest(new ErrorMessage
                {
                    Message = "Користувач вже існує"
                });

            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var user = await _userProvider.LoginAsync(req.Username, req.Password);
            if (user == null) return Unauthorized(new ErrorMessage
            {
                Message = "Невірний логін або пароль" 
            });
            //Console.WriteLine("Id: " + user.Id);
            //Console.WriteLine("Username: " + (user.Username ?? "NULL"));
            //Console.WriteLine("Role: " + (user.Role ?? "NULL"));
            var token = GenerateJwt(user);
            return Ok(new { token });
        }

        private string GenerateJwt(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

            var claims = new[] {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                _config["Jwt:Issuer"],
                _config["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddHours(4),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}