using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private static readonly string[] AllowedRoles = { "Admin", "Cashier", "Warehouse" };
        private readonly SupermarketDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserResponse>>> GetAll()
        {
            var users = await _context.Users.AsNoTracking()
                .OrderBy(user => user.UserId)
                .Select(user => new UserResponse(
                    user.UserId, user.Username, user.FullName, user.Role, user.IsActive))
                .ToListAsync();
            return Ok(users);
        }

        [HttpPost]
        public async Task<ActionResult<UserResponse>> Create(UserRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username)
                || request.Username.Trim().Length > 50
                || string.IsNullOrWhiteSpace(request.FullName)
                || request.FullName.Trim().Length > 100
                || string.IsNullOrWhiteSpace(request.Password)
                || request.Password.Length < 6
                || !AllowedRoles.Contains(request.Role, StringComparer.OrdinalIgnoreCase))
                return BadRequest(new { message = "Vui lòng nhập tài khoản, họ tên, mật khẩu tối thiểu 6 ký tự và vai trò hợp lệ!" });

            var username = request.Username.Trim();
            if (await _context.Users.AnyAsync(user => user.Username == username))
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });

            var user = new User
            {
                Username = username,
                FullName = request.FullName.Trim(),
                Role = AllowedRoles.First(role => role.Equals(request.Role, StringComparison.OrdinalIgnoreCase)),
                IsActive = true
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new UserResponse(
                user.UserId, user.Username, user.FullName, user.Role, user.IsActive));
        }

        [HttpPut("{id:int}/password")]
        public async Task<IActionResult> ResetPassword(int id, ResetPasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
                return BadRequest(new { message = "Mật khẩu mới phải có ít nhất 6 ký tự!" });
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            if (user.Username == User.Identity?.Name && user.IsActive)
                return Conflict(new { message = "Không thể tự khóa tài khoản đang đăng nhập!" });
            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Ok(new { user.IsActive });
        }
    }

    public sealed record UserRequest(string Username, string FullName, string Password, string Role);
    public sealed record ResetPasswordRequest(string Password);
    public sealed record UserResponse(int UserId, string Username, string FullName, string Role, bool IsActive);
}
