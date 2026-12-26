using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public CustomersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ danh sách khách hàng từ SQL Server
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .OrderBy(customer => customer.CustomerId)
                .ToListAsync();
            return Ok(customers);
        }

        // 2. READ: Lấy chi tiết thông tin khách hàng theo mã định danh
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.CustomerId == id);
            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            return Ok(customer);
        }

        // 3. SEARCH: Tìm kiếm khách hàng theo tên hoặc số điện thoại
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword = null)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
            keyword = keyword.Trim();
            var customers = await _context.Customers
                .AsNoTracking()
                .Where(customer => customer.CustomerName.Contains(keyword)
                    || customer.PhoneNumber.Contains(keyword))
                .OrderBy(customer => customer.CustomerId)
                .ToListAsync();
            return Ok(customers);
        }

        // 4. CREATE: Thêm mới khách hàng thành viên vào CSDL
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer customer)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            customer.CustomerId = 0;
            customer.CustomerName = customer.CustomerName.Trim();
            customer.PhoneNumber = customer.PhoneNumber.Trim();
            customer.Address = customer.Address?.Trim();
            customer.MembershipRank = string.IsNullOrWhiteSpace(customer.MembershipRank)
                ? "Chuẩn"
                : customer.MembershipRank.Trim();
            if (await _context.Customers.AnyAsync(item => item.PhoneNumber == customer.PhoneNumber))
                return Conflict(new { message = "Số điện thoại đã tồn tại!" });
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
        }

        // 5. UPDATE: Cập nhật thông tin và hạng thẻ của khách hàng
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer input)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            input.PhoneNumber = input.PhoneNumber.Trim();
            if (await _context.Customers.AnyAsync(item =>
                item.PhoneNumber == input.PhoneNumber && item.CustomerId != id))
                return Conflict(new { message = "Số điện thoại đã tồn tại!" });
            customer.CustomerName = input.CustomerName.Trim();
            customer.PhoneNumber = input.PhoneNumber;
            customer.Address = input.Address?.Trim();
            customer.RewardPoints = input.RewardPoints;
            customer.MembershipRank = string.IsNullOrWhiteSpace(input.MembershipRank)
                ? "Chuẩn"
                : input.MembershipRank.Trim();
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Xóa khách hàng chưa phát sinh hóa đơn
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            if (await _context.Orders.AnyAsync(order => order.CustomerId == id))
                return Conflict(new { message = "Không thể xóa khách hàng đã phát sinh hóa đơn!" });

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
