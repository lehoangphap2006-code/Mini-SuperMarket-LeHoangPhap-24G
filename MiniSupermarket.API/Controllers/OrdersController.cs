using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet("report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetReport([FromQuery] DateOnly date)
        {
            var start = date.ToDateTime(TimeOnly.MinValue);
            var end = start.AddDays(1);
            var orders = _context.Orders.AsNoTracking()
                .Where(order => order.CreatedDate >= start && order.CreatedDate < end);
            var totalOrders = await orders.CountAsync();
            var totalRevenue = await orders.SumAsync(order => (decimal?)order.FinalAmount) ?? 0m;
            var bestSeller = await _context.OrderDetails.AsNoTracking()
                .Where(detail => detail.Order!.CreatedDate >= start && detail.Order.CreatedDate < end)
                .GroupBy(detail => new { detail.ProductId, detail.Product!.ProductName })
                .Select(group => new
                {
                    group.Key.ProductId,
                    ProductName = group.Key.ProductName,
                    QuantitySold = group.Sum(item => item.Quantity)
                })
                .OrderByDescending(item => item.QuantitySold)
                .FirstOrDefaultAsync();

            return Ok(new
            {
                Date = date,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                BestSeller = bestSeller?.ProductName ?? "Chưa có dữ liệu",
                BestSellerQuantity = bestSeller?.QuantitySold ?? 0
            });
        }

        [HttpGet("my-sales")]
        [Authorize(Roles = "Cashier")]
        public async Task<IActionResult> GetMySales(
            [FromQuery] DateOnly? fromDate = null,
            [FromQuery] DateOnly? toDate = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            if (page < 1 || pageSize is < 1 or > 100)
                return BadRequest(new { message = "Trang phải lớn hơn 0 và pageSize từ 1 đến 100." });
            if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
                return BadRequest(new { message = "Từ ngày phải nhỏ hơn hoặc bằng đến ngày." });

            string? cashierUsername = User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(cashierUsername))
                return Unauthorized(new { message = "Không xác định được tài khoản thu ngân." });

            var orders = _context.Orders
                .AsNoTracking()
                .Where(order => order.CashierUsername == cashierUsername);
            if (fromDate is DateOnly startDate)
            {
                var start = startDate.ToDateTime(TimeOnly.MinValue);
                orders = orders.Where(order => order.CreatedDate >= start);
            }
            if (toDate is DateOnly endDate)
            {
                var endExclusive = endDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
                orders = orders.Where(order => order.CreatedDate < endExclusive);
            }

            int totalOrders = await orders.CountAsync();
            int skip = (int)Math.Min((long)(page - 1) * pageSize, int.MaxValue);
            var data = await orders
                .OrderByDescending(order => order.CreatedDate)
                .ThenByDescending(order => order.OrderId)
                .Skip(skip)
                .Take(pageSize)
                .Select(order => new
                {
                    order.OrderId,
                    order.OrderCode,
                    order.CreatedDate,
                    CustomerName = order.Customer == null
                        ? "Khách lẻ"
                        : order.Customer.CustomerName,
                    order.TotalItems,
                    order.FinalAmount,
                    order.RewardPoints,
                    Items = order.OrderDetails.Select(detail => new
                    {
                        detail.ProductId,
                        ProductName = detail.Product!.ProductName,
                        detail.Quantity,
                        detail.UnitPrice,
                        detail.LineTotal
                    }).ToList()
                })
                .ToListAsync();

            return Ok(new
            {
                page,
                pageSize,
                totalOrders,
                data
            });
        }
    }

}
