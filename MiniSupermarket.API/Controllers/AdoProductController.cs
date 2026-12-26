using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/ado-products")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public sealed class AdoProductController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AdoProductController> _logger;

        public AdoProductController(
            IConfiguration configuration,
            ILogger<AdoProductController> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductLookupDto>>> GetAll()
        {
            const string sql = """
                SELECT ProductId, Barcode, ProductName,
                       SellingPrice AS Price, StockQuantity
                FROM dbo.Products
                ORDER BY ProductId;
                """;

            var products = new List<ProductLookupDto>();
            await using var connection = new SqlConnection(GetConnectionString());
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                products.Add(ReadProduct(reader));

            return Ok(products);
        }

        [HttpGet("count")]
        public async Task<ActionResult<object>> GetProductCount()
        {
            await using var connection = new SqlConnection(GetConnectionString());
            await connection.OpenAsync();
            await using var command = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Products;", connection);
            var result = await command.ExecuteScalarAsync();
            return Ok(new { totalProducts = Convert.ToInt32(result) });
        }

        [HttpGet("barcode/{barcode}")]
        public async Task<ActionResult<ProductLookupDto>> GetByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode) || barcode.Trim().Length > 50)
                return BadRequest(new { message = "Mã vạch không hợp lệ." });

            const string sql = """
                SELECT ProductId, Barcode, ProductName,
                       SellingPrice AS Price, StockQuantity
                FROM dbo.Products
                WHERE Barcode = @Barcode;
                """;

            await using var connection = new SqlConnection(GetConnectionString());
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Barcode", SqlDbType.VarChar, 50).Value = barcode.Trim();
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);
            if (!await reader.ReadAsync())
                return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode.Trim()}" });

            return Ok(ReadProduct(reader));
        }

        [HttpGet("disconnected-cache")]
        public ActionResult<object> GetDisconnectedCache()
        {
            const string sql = """
                SELECT ProductId, Barcode, ProductName,
                       SellingPrice AS Price, StockQuantity
                FROM dbo.Products
                ORDER BY ProductId;
                """;

            var table = new DataTable("Products");
            using (var connection = new SqlConnection(GetConnectionString()))
            using (var adapter = new SqlDataAdapter(sql, connection))
                adapter.Fill(table);

            var rows = table.AsEnumerable().Select(row => new ProductLookupDto
            {
                ProductId = row.Field<int>("ProductId"),
                Barcode = row.Field<string>("Barcode") ?? string.Empty,
                ProductName = row.Field<string>("ProductName") ?? string.Empty,
                Price = row.Field<decimal>("Price"),
                StockQuantity = row.Field<int>("StockQuantity")
            }).ToList();

            return Ok(new
            {
                totalLoaded = rows.Count,
                cachedAt = DateTimeOffset.Now,
                data = rows
            });
        }

        [HttpGet("filter-stock")]
        public async Task<ActionResult<IReadOnlyList<ProductLookupDto>>> FilterByStock(
            [FromQuery] int maxStock = 50)
        {
            if (maxStock < 0)
                return BadRequest(new { message = "Tồn kho lọc không thể âm." });

            const string sql = """
                SELECT ProductId, Barcode, ProductName,
                       SellingPrice AS Price, StockQuantity
                FROM dbo.Products
                WHERE StockQuantity <= @MaxStock
                ORDER BY StockQuantity, ProductId;
                """;

            var products = new List<ProductLookupDto>();
            await using var connection = new SqlConnection(GetConnectionString());
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@MaxStock", SqlDbType.Int).Value = maxStock;
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                products.Add(ReadProduct(reader));

            return Ok(products);
        }

        [HttpPut("stock/{productId:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> UpdateStock(
            int productId,
            [FromBody] UpdateStockRequest request)
        {
            if (productId <= 0 || request.StockQuantity < 0)
                return BadRequest(new { message = "Mã sản phẩm hoặc số lượng tồn kho không hợp lệ." });

            const string sql = """
                UPDATE dbo.Products
                SET StockQuantity = @StockQuantity
                WHERE ProductId = @ProductId;
                """;

            await using var connection = new SqlConnection(GetConnectionString());
            await connection.OpenAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@StockQuantity", SqlDbType.Int).Value = request.StockQuantity;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
            int rowsAffected = await command.ExecuteNonQueryAsync();
            if (rowsAffected == 0)
                return NotFound(new { message = $"Không tìm thấy sản phẩm ID {productId}." });

            return NoContent();
        }

        [HttpGet("category-summary")]
        public ActionResult<object> GetCategorySummary()
        {
            const string sql = """
                SELECT CategoryId, COUNT(*) AS TotalProducts
                FROM dbo.Products
                GROUP BY CategoryId
                ORDER BY CategoryId;
                """;

            var table = new DataTable("ProductCountsByCategory");
            using (var connection = new SqlConnection(GetConnectionString()))
            using (var adapter = new SqlDataAdapter(sql, connection))
                adapter.Fill(table);

            var rows = table.AsEnumerable().Select(row => new
            {
                CategoryId = row.Field<int>("CategoryId"),
                TotalProducts = row.Field<int>("TotalProducts")
            }).ToList();

            return Ok(new { data = rows });
        }

        private string GetConnectionString() =>
            _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Thiếu cấu hình ConnectionStrings:DefaultConnection.");

        private static ProductLookupDto ReadProduct(SqlDataReader reader) => new()
        {
            ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
            Barcode = reader.GetString(reader.GetOrdinal("Barcode")),
            ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
            Price = reader.GetDecimal(reader.GetOrdinal("Price")),
            StockQuantity = reader.GetInt32(reader.GetOrdinal("StockQuantity"))
        };
    }

    public sealed class ProductLookupDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }

    public sealed record UpdateStockRequest(int StockQuantity);
}
