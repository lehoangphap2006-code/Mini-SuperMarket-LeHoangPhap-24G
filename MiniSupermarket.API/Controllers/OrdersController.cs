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

        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout(CheckoutRequest request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            if (request.Items.Any(item => item.ProductId <= 0 || item.Quantity <= 0))
                return BadRequest(new { message = "Sản phẩm và số lượng không hợp lệ!" });

            await using var transaction = await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);
            var phone = request.CustomerPhone?.Trim();
            var customer = string.IsNullOrWhiteSpace(phone)
                ? null
                : await _context.Customers.FirstOrDefaultAsync(item => item.PhoneNumber == phone);
            if (!string.IsNullOrWhiteSpace(phone) && customer == null)
                return BadRequest(new { message = "Không tìm thấy khách hàng theo số điện thoại đã nhập!" });

            var orderDetails = new List<OrderDetail>();
            decimal total = 0;
            int totalItems = 0;

            foreach (var item in request.Items.GroupBy(item => item.ProductId)
                .Select(group => new CheckoutItem(group.Key, group.Sum(item => item.Quantity))))
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(product => product.ProductId == item.ProductId);
                if (product == null)
                    return BadRequest(new { message = $"Không tìm thấy sản phẩm ID {item.ProductId}!" });
                if (product.StockQuantity < item.Quantity)
                    return Conflict(new { message = $"Sản phẩm {product.ProductName} không đủ tồn kho!" });

                product.StockQuantity -= item.Quantity;
                decimal lineTotal = product.Price * item.Quantity;
                total += lineTotal;
                totalItems += item.Quantity;
                orderDetails.Add(new OrderDetail
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    LineTotal = lineTotal
                });
            }

            int earnedPoints = customer == null ? 0 : (int)(total / 1000m);
            var order = new Order
            {
                OrderCode = $"HD-{DateTime.Now:yyyyMMddHHmmssfff}",
                CreatedDate = DateTime.Now,
                CashierUsername = User.Identity?.Name ?? string.Empty,
                CustomerId = customer?.CustomerId,
                TotalItems = totalItems,
                FinalAmount = total,
                RewardPoints = earnedPoints,
                OrderDetails = orderDetails
            };
            if (customer != null)
            {
                customer.RewardPoints += earnedPoints;
                customer.MembershipRank = customer.RewardPoints >= 500 ? "Bạch Kim"
                    : customer.RewardPoints >= 200 ? "Vàng"
                    : customer.RewardPoints >= 50 ? "Bạc" : "Chuẩn";
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok(new { order.OrderId, order.OrderCode, order.FinalAmount, order.TotalItems, order.RewardPoints });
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
    }

    public sealed record CheckoutItem(int ProductId, int Quantity);
    public sealed record CheckoutRequest(string? CustomerPhone, List<CheckoutItem> Items);
}
