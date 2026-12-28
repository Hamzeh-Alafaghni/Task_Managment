using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskManagement.DbContexts;
using TaskManagement.Dtos.Auth;
using TaskManagement.Models;

namespace TaskManagement.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly TaskManagementContext _dbContext;
        private readonly IConfiguration _configuration;

        public AuthController(TaskManagementContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _configuration = configuration;
        }

        [HttpPost("Signup")]
        public async Task<ActionResult<UserDto>> Signup([FromBody] SignupDto signupDto)
        {
            var emailExists = await _dbContext.Users
                .AnyAsync(x => x.Email.ToLower() == signupDto.Email.ToLower());

            if (emailExists)
                return BadRequest("Email is already registered.");

            var usernameExists = await _dbContext.Users
                .AnyAsync(x => x.Username.ToLower() == signupDto.Username.ToLower());

            if (usernameExists)
                return BadRequest("Username is already taken.");

            var user = new User
            {
                Username = signupDto.Username,
                Email = signupDto.Email,
                HashedPassword = BCrypt.Net.BCrypt.HashPassword(signupDto.Password)
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            return Ok(new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email
            });
        }

        [HttpPost("Login")]
        public async Task<ActionResult<TokenDto>> Login([FromBody] LoginDto loginDto)
        {
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(x => x.Email.ToLower() == loginDto.Email.ToLower());

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.HashedPassword))
                return Unauthorized("Invalid Email or Password.");

            var token = GenerateJwtToken(user);
            return Ok(token);
        }

        private TokenDto GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenSettings = new JwtSecurityToken(
                claims: claims,
                signingCredentials: creds,
                expires: DateTime.Now.AddDays(1)
            );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenSettings);
            return new TokenDto { Token = token };
        }
    }
}
