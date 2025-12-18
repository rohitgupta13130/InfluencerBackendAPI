using InternifyWebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InternifyWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private IConfiguration _config;
        public UserController(IConfiguration configuration) 
        {
            _config = configuration;
        }

        [HttpPost]
        [Route("Login")]
        public IActionResult Login(User argUser)
        {
            try
            {
                Log.Information("Login Method Called " + argUser.UserName + " " + argUser.Password);
                if (argUser.UserName == "Admin" && argUser.Password == "Admin")
                {
                    Log.Information("Login Method Called after if statement " + argUser.UserName + " " + argUser.Password);
                    var claims = new[]
                    {
                    new Claim(JwtRegisteredClaimNames.Sub, _config["Jwt:Subject"]),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim("UserId", "Admin"),
                    new Claim("Email","Admin@123")
                };

                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
                    var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                    var token = new JwtSecurityToken(
                        _config["Jwt:Issuer"],
                        _config["Jwt:Audience"],
                        claims,
                        expires: DateTime.UtcNow.AddMinutes(60),
                        signingCredentials: signIn
                        );

                    string tokenValue = new JwtSecurityTokenHandler().WriteToken(token);
                    Log.Information("Token " + tokenValue);
                    return Ok(new { Token = tokenValue });
                }
                Log.Information("Login Method Called ends");
                return Unauthorized("Invalid credentials");
            }
            catch (Exception ex)
            {
                Log.Information("Login Method with Exception " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
