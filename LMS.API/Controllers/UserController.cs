
using LMS.Domain;
using LMS.Services.IServices;
using LMS.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Serilog;

namespace LMS.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _config;
        public UserController(IUserService userService, IConfiguration config)
        {
            _userService = userService;
            _config = config;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<User>>>> GetAll()
        {
            var data = await _userService.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<User>>(true, data));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<User>>> Get(int id)
        {
            var data = await _userService.GetByIdAsync(id);
            if (data == null) return NotFound(new ApiResponse<User>(false, null, "Not found"));
            return Ok(new ApiResponse<User>(true, data));
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<User>>> Post(User user)
        {
            var created = await _userService.AddAsync(user);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, new ApiResponse<User>(true, created));
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<User>>> Put(int id, User user)
        {
            if (id != user.Id) return BadRequest(new ApiResponse<User>(false, null, "ID mismatch"));
            var updated = await _userService.UpdateAsync(user);
            return Ok(new ApiResponse<User>(true, updated));
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            var result = await _userService.DeleteAsync(id);
            return Ok(new ApiResponse<bool>(result, result));
        }

        /// <summary>
        /// Login and get JWT token. Use the token with the Authorize button in Swagger.
        /// </summary>

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<string>>> Login([FromBody] LoginRequest request)
        {
            Log.Information("Login attempt for user: {Username}", request.Username);
            var user = (await _userService.GetAllAsync()).FirstOrDefault(u => u.Username == request.Username && u.PasswordHash == request.PasswordHash);
            if (user == null)
            {
                Log.Warning("Failed login for user: {Username}", request.Username);
                return Unauthorized(new ApiResponse<string>(false, null, "Invalid credentials"));
            }

            var token = GenerateJwtToken(user);
            Log.Information("User {Username} logged in successfully", user.Username);
            return Ok(new ApiResponse<string>(true, token));
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpiresInMinutes"]!)),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
