using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace pr41.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(SymmetricSecurityKey key) : ControllerBase
    {
        // Единственная модель входных данных
        //public record LoginData(string Login, string Password);

        public class LoginData
        {
            public string Login { get; set; }
            public string Password { get; set; }
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody]LoginData user)
        {
            if (user.Login != "admin" || user.Password != "12345")
                return Unauthorized();

            var token = new JwtSecurityToken(
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256));

            return Ok(new
            {
                success = true,
                message = "Вход выполнен",
                data = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }

   

    
}
