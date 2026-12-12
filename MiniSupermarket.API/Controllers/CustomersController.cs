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
        private readonly MiniSupermarketDbContext _context;

        public CustomersController(MiniSupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _context.Customers
                .AsNoTracking().OrderBy(customer => customer.CustomerId).ToListAsync();
            return Ok(customers);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers.AsNoTracking()
                .FirstOrDefaultAsync(item => item.CustomerId == id);
            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            return Ok(customer);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
            keyword = keyword.Trim();
            var customers = await _context.Customers.AsNoTracking()
                .Where(customer => customer.CustomerName.Contains(keyword)
                    || customer.PhoneNumber.Contains(keyword)).ToListAsync();
            return Ok(customers);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer customer)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            customer.PhoneNumber = customer.PhoneNumber.Trim();
            if (await _context.Customers.AnyAsync(item => item.PhoneNumber == customer.PhoneNumber))
                return Conflict(new { message = "Số điện thoại đã tồn tại!" });
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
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
            customer.CustomerName = input.CustomerName;
            customer.PhoneNumber = input.PhoneNumber;
            customer.Address = input.Address;
            customer.RewardPoints = input.RewardPoints;
            customer.MembershipRank = input.MembershipRank;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
