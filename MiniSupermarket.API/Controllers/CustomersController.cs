
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        // Dữ liệu khách hàng lưu trong RAM
        private static readonly List<Customer> _customers = new()
        {
            new Customer
            {
                CustomerId = 1,
                CustomerName = "Nguyễn Văn A",
                PhoneNumber = "0900000001",
                Address = "Thủ Đức",
                RewardPoints = 100,
                MembershipRank = "Bạc"
            },
            new Customer
            {
                CustomerId = 2,
                CustomerName = "Trần Thị B",
                PhoneNumber = "0900000002",
                Address = "Gò Vấp",
                RewardPoints = 500,
                MembershipRank = "Vàng"
            },
            new Customer
            {
                CustomerId = 3,
                CustomerName = "Lê Văn C",
                PhoneNumber = "0900000003",
                Address = "Quận 1",
                RewardPoints = 50,
                MembershipRank = "Thường"
            },
            new Customer
            {
                CustomerId = 4,
                CustomerName = "Phạm Thị D",
                PhoneNumber = "0900000004",
                Address = "Bình Thạnh",
                RewardPoints = 1000,
                MembershipRank = "Kim cương"
            },
            new Customer
            {
                CustomerId = 5,
                CustomerName = "Hoàng Văn E",
                PhoneNumber = "0900000005",
                Address = "Quận 3",
                RewardPoints = 200,
                MembershipRank = "Bạc"
            }
        };

        // 1. GET: Lấy tất cả khách hàng
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_customers);
        }

        // 2. GET: Lấy khách hàng theo ID
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng!"
                });
            }

            return Ok(customer);
        }

        // 3. GET: Tìm kiếm theo tên hoặc SĐT
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập từ khóa!"
                });
            }

            keyword = keyword.Trim();

            var result = _customers.Where(c =>
                c.CustomerName.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)
                || c.PhoneNumber.Contains(keyword))
                .ToList();

            return Ok(result);
        }

        // 4. POST: Thêm khách hàng
        [HttpPost]
        public IActionResult Create([FromBody] Customer newCustomer)
        {
            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName)
                || string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
            {
                return BadRequest(new
                {
                    message = "Tên và số điện thoại không được trống!"
                });
            }

            newCustomer.PhoneNumber =
                newCustomer.PhoneNumber.Trim();

            if (newCustomer.RewardPoints < 0)
            {
                return BadRequest(new
                {
                    message = "Điểm tích lũy không được âm!"
                });
            }

            // Kiểm tra trùng số điện thoại
            if (_customers.Any(c =>
                c.PhoneNumber == newCustomer.PhoneNumber))
            {
                return Conflict(new
                {
                    message = "Số điện thoại đã tồn tại!"
                });
            }

            newCustomer.CustomerId = _customers.Count > 0
                ? _customers.Max(c => c.CustomerId) + 1
                : 1;

            _customers.Add(newCustomer);

            return CreatedAtAction(
                nameof(GetById),
                new { id = newCustomer.CustomerId },
                newCustomer);
        }

        // 5. PUT: Cập nhật khách hàng
        [HttpPut("{id:int}")]
        public IActionResult Update(
            int id, [FromBody] Customer updateCustomer)
        {
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng!"
                });
            }

            if (string.IsNullOrWhiteSpace(updateCustomer.CustomerName)
                || string.IsNullOrWhiteSpace(updateCustomer.PhoneNumber))
            {
                return BadRequest(new
                {
                    message = "Tên và số điện thoại không được trống!"
                });
            }

            updateCustomer.PhoneNumber =
                updateCustomer.PhoneNumber.Trim();

            if (updateCustomer.RewardPoints < 0)
            {
                return BadRequest(new
                {
                    message = "Điểm tích lũy không được âm!"
                });
            }

            // Kiểm tra trùng SĐT với khách hàng khác
            if (_customers.Any(c =>
                c.PhoneNumber == updateCustomer.PhoneNumber
                && c.CustomerId != id))
            {
                return Conflict(new
                {
                    message = "Số điện thoại đã tồn tại!"
                });
            }

            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;

            return NoContent();
        }

        // 6. DELETE: Xóa khách hàng
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng!"
                });
            }

            _customers.Remove(customer);

            return NoContent();
        }
    }
}
