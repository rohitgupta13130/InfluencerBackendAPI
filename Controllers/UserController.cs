using InternifyWebAPI.Data;
using InternifyWebAPI.Models;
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
        private readonly IConfiguration _config;
        private readonly IUserRepository _repository;

        public UserController(IConfiguration config, IUserRepository repository)
        {
            _config = config;
            _repository = repository;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Invalid request");

                Log.Information("Login attempt for {UserName}", request.UserName);

                var user = await _repository.AuthenticateUser(request.UserName, request.Password);

                if (user == null)
                {
                    Log.Warning("Invalid login attempt for {UserName}", request.UserName);
                    return Unauthorized("Invalid username or password");
                }

                // Claims for JWT
                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, _config["Jwt:Subject"]),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim("UserId", user.Id.ToString()),
                    new Claim("UserName", user.UserName),
                    new Claim("UserType", user.UserTypeName ?? "")
                };

                // Secret Key
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_config["Jwt:Key"])
                );

                var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // Token creation
                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(60),
                    signingCredentials: signIn
                );

                var tokenValue = new JwtSecurityTokenHandler().WriteToken(token);

                Log.Information("Token generated for {UserName}", user.UserName);

                return Ok(new
                {
                    token = tokenValue,
                    userId = user.Id,
                    userName = user.UserName,
                    userType = user.UserTypeName
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Login error occurred");
                return StatusCode(500, "Internal server error");
            }
        }


        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (request == null)
                return BadRequest("Invalid data");

            var result = await _repository.RegisterUser(request);

            if (result == -1)
                return BadRequest("User already exists");

            return Ok(new
            {
                message = "Registration successful",
                userId = result
            });
        }
    }
}