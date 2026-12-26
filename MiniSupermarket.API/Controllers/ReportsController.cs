using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/reports")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public sealed class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(
            IConfiguration configuration,
            ILogger<ReportsController> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        [HttpGet("revenue-by-cashier")]
        public async Task<IActionResult> GetRevenueByCashier()
        {
            var report = new List<CashierRevenueDto>();
            await using var connection = new SqlConnection(GetConnectionString());
            await using var command = new SqlCommand("dbo.sp_GetRevenueByCashier", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            try
            {
                await connection.OpenAsync();
                await using var reader = await command.ExecuteReaderAsync();
                int cashierOrdinal = reader.GetOrdinal("CashierUsername");
                int ordersOrdinal = reader.GetOrdinal("TotalOrders");
                int revenueOrdinal = reader.GetOrdinal("TotalRevenue");
                int pointsOrdinal = reader.GetOrdinal("TotalPointsAwarded");

                while (await reader.ReadAsync())
                {
                    report.Add(new CashierRevenueDto
                    {
                        CashierUsername = reader.IsDBNull(cashierOrdinal)
                            ? string.Empty
                            : reader.GetString(cashierOrdinal),
                        TotalOrders = reader.IsDBNull(ordersOrdinal)
                            ? 0
                            : reader.GetInt32(ordersOrdinal),
                        TotalRevenue = reader.IsDBNull(revenueOrdinal)
                            ? 0m
                            : reader.GetDecimal(revenueOrdinal),
                        TotalPointsAwarded = reader.IsDBNull(pointsOrdinal)
                            ? 0
                            : reader.GetInt32(pointsOrdinal)
                    });
                }
            }
            catch (SqlException exception)
            {
                _logger.LogError(exception,
                    "Unable to execute sp_GetRevenueByCashier.");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "Không thể đọc báo cáo doanh thu. Hãy kiểm tra đã chạy script Buoi5.sql trên đúng database chưa."
                });
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTimeOffset.Now,
                totalCashiers = report.Count,
                grandTotalRevenue = report.Sum(item => item.TotalRevenue),
                data = report
            });
        }

        [HttpGet("revenue-by-date-range")]
        public async Task<IActionResult> GetRevenueByDateRange(
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate)
        {
            if (fromDate == default || toDate == default || fromDate.Date > toDate.Date)
                return BadRequest(new
                {
                    message = "Khoảng ngày không hợp lệ. fromDate phải nhỏ hơn hoặc bằng toDate (yyyy-MM-dd)."
                });

            var report = new List<CashierDateRevenueDto>();
            await using var connection = new SqlConnection(GetConnectionString());
            await using var command = new SqlCommand("dbo.sp_GetRevenueByDateRange", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add("@FromDate", SqlDbType.DateTime2).Value = fromDate.Date;
            command.Parameters.Add("@ToDate", SqlDbType.DateTime2).Value = toDate.Date;

            try
            {
                await connection.OpenAsync();
                await using var reader = await command.ExecuteReaderAsync();
                int cashierOrdinal = reader.GetOrdinal("CashierUsername");
                int ordersOrdinal = reader.GetOrdinal("TotalOrders");
                int revenueOrdinal = reader.GetOrdinal("TotalRevenue");
                while (await reader.ReadAsync())
                {
                    report.Add(new CashierDateRevenueDto
                    {
                        CashierUsername = reader.IsDBNull(cashierOrdinal)
                            ? string.Empty
                            : reader.GetString(cashierOrdinal),
                        TotalOrders = reader.IsDBNull(ordersOrdinal)
                            ? 0
                            : reader.GetInt32(ordersOrdinal),
                        TotalRevenue = reader.IsDBNull(revenueOrdinal)
                            ? 0m
                            : reader.GetDecimal(revenueOrdinal)
                    });
                }
            }
            catch (SqlException exception)
            {
                _logger.LogError(exception,
                    "Unable to execute sp_GetRevenueByDateRange for {FromDate} - {ToDate}.",
                    fromDate, toDate);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "Không thể đọc báo cáo theo khoảng ngày. Hãy kiểm tra script Buoi5.sql."
                });
            }

            return Ok(new { fromDate = fromDate.Date, toDate = toDate.Date, data = report });
        }

        [HttpGet("top-selling-products")]
        public async Task<IActionResult> GetTopSellingProducts()
        {
            var products = new List<TopSellingProductDto>();
            await using var connection = new SqlConnection(GetConnectionString());
            await using var command = new SqlCommand("dbo.sp_GetTop5SellingProducts", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            try
            {
                await connection.OpenAsync();
                await using var reader = await command.ExecuteReaderAsync();
                int productIdOrdinal = reader.GetOrdinal("ProductId");
                int barcodeOrdinal = reader.GetOrdinal("Barcode");
                int nameOrdinal = reader.GetOrdinal("ProductName");
                int quantityOrdinal = reader.GetOrdinal("QuantitySold");
                int revenueOrdinal = reader.GetOrdinal("Revenue");
                while (await reader.ReadAsync())
                {
                    products.Add(new TopSellingProductDto
                    {
                        ProductId = reader.GetInt32(productIdOrdinal),
                        Barcode = reader.IsDBNull(barcodeOrdinal)
                            ? string.Empty
                            : reader.GetString(barcodeOrdinal),
                        ProductName = reader.GetString(nameOrdinal),
                        QuantitySold = reader.IsDBNull(quantityOrdinal)
                            ? 0
                            : reader.GetInt32(quantityOrdinal),
                        Revenue = reader.IsDBNull(revenueOrdinal)
                            ? 0m
                            : reader.GetDecimal(revenueOrdinal)
                    });
                }
            }
            catch (SqlException exception)
            {
                _logger.LogError(exception,
                    "Unable to execute sp_GetTop5SellingProducts.");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "Không thể đọc báo cáo sản phẩm bán chạy. Hãy kiểm tra script Buoi5.sql."
                });
            }

            return Ok(new { success = true, data = products });
        }

        private string GetConnectionString() =>
            _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Thiếu cấu hình ConnectionStrings:DefaultConnection.");
    }
}
