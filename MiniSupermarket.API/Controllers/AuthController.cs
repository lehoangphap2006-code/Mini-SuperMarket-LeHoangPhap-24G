using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly SupermarketDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AuthController(
            IConfiguration configuration,
            SupermarketDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Username)
                || string.IsNullOrEmpty(request.Password))
                return BadRequest(new { message = "Vui lòng nhập tài khoản và mật khẩu!" });

            var username = request.Username.Trim();
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Username == username);

            if (user == null || !user.IsActive || !VerifyPassword(user, request.Password))
                return Unauthorized(new
                {
                    success = false,
                    message = "Sai tài khoản, mật khẩu hoặc tài khoản đã bị khóa!"
                });

            return Ok(new
            {
                success = true,
                token = GenerateJwtToken(user.Username, user.Role),
                username = user.Username,
                fullName = user.FullName,
                role = user.Role
            });
        }

        private bool VerifyPassword(User user, string password)
        {
            if (user.PasswordHash.StartsWith("PBKDF2-SHA256$", StringComparison.Ordinal))
            {
                string[] parts = user.PasswordHash.Split('$');
                if (parts.Length != 4
                    || !int.TryParse(parts[1], out int iterations)
                    || iterations <= 0)
                    return false;

                try
                {
                    byte[] salt = Convert.FromBase64String(parts[2]);
                    byte[] expected = Convert.FromBase64String(parts[3]);
                    byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                        password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
                    return CryptographicOperations.FixedTimeEquals(actual, expected);
                }
                catch (FormatException)
                {
                    return false;
                }
            }

            if (user.PasswordHash.StartsWith("AQAAAA", StringComparison.Ordinal))
            {
                return _passwordHasher.VerifyHashedPassword(
                    user, user.PasswordHash, password)
                    != PasswordVerificationResult.Failed;
            }

            return string.Equals(user.PasswordHash, password, StringComparison.Ordinal);
        }

        private string GenerateJwtToken(string username, string role)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(
                _configuration["JwtSettings:Secret"]
                ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, role)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
        }
    }

    public class LoginRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
