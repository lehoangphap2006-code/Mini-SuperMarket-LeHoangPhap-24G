using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/checkout")]
    [ApiController]
    public sealed class CheckoutController : ControllerBase
    {
        private const int PointsPerReward = 10_000;
        private const int MaximumRewardPoints = 1_000_000;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CheckoutController> _logger;

        public CheckoutController(
            IConfiguration configuration,
            ILogger<CheckoutController> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        [HttpPost]
        [HttpPost("/api/orders/checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> ProcessCheckout(
            [FromBody] CheckoutRequestDto request)
        {
            if (request.Items.Count == 0)
                return BadRequest(new { success = false, message = "Giỏ hàng rỗng, không thể thanh toán." });
            if (request.Items.Count > 100
                || request.Items.Any(item => item.ProductId <= 0
                    || item.Quantity is < 1 or > 1_000_000))
                return BadRequest(new { success = false, message = "Sản phẩm hoặc số lượng không hợp lệ." });

            var items = request.Items
                .GroupBy(item => item.ProductId)
                .Select(group => new CheckoutLine(
                    group.Key,
                    checked((int)group.Sum(item => (long)item.Quantity))))
                .ToList();
            if (items.Any(item => item.Quantity > 1_000_000))
                return BadRequest(new { success = false, message = "Số lượng cộng dồn của một sản phẩm vượt giới hạn." });

            string? cashierUsername = User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(cashierUsername))
                return Unauthorized(new { success = false, message = "Không xác định được tài khoản thu ngân." });
            if (!string.IsNullOrWhiteSpace(request.CashierUsername)
                && !string.Equals(request.CashierUsername.Trim(), cashierUsername,
                    StringComparison.OrdinalIgnoreCase))
                return Forbid();

            await using var connection = new SqlConnection(GetConnectionString());
            await connection.OpenAsync();
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(
                IsolationLevel.Serializable);

            try
            {
                var customer = await ResolveCustomerAsync(
                    connection, transaction, request.CustomerId, request.CustomerPhone);
                var productPrices = new Dictionary<int, ProductPrice>();
                foreach (var item in items.OrderBy(item => item.ProductId))
                {
                    var product = await GetProductPriceAsync(
                        connection, transaction, item.ProductId);
                    productPrices.Add(item.ProductId, product);
                }

                decimal finalAmount = items.Sum(item =>
                    productPrices[item.ProductId].Price * item.Quantity);
                int totalItems = checked(items.Sum(item => item.Quantity));
                int pointsToAdd = customer == null
                    ? 0
                    : (int)(finalAmount / PointsPerReward);
                if (customer != null
                    && customer.RewardPoints + pointsToAdd > MaximumRewardPoints)
                    throw new CheckoutException("Số điểm khách hàng vượt giới hạn cho phép.");

                string uniqueSuffix = Guid.NewGuid().ToString("N")[..29];
                string orderCode = $"HD-{DateTime.Now:yyyyMMddHHmmssfff}-{uniqueSuffix}";
                const string insertOrderSql = """
                    INSERT INTO dbo.Orders
                        (OrderCode, CreatedDate, CashierUsername, CustomerId,
                         TotalItems, FinalAmount, RewardPoints)
                    OUTPUT INSERTED.OrderId
                    VALUES
                        (@OrderCode, SYSDATETIME(), @CashierUsername, @CustomerId,
                         @TotalItems, @FinalAmount, @RewardPoints);
                    """;

                int orderId;
                await using (var command = new SqlCommand(
                    insertOrderSql, connection, transaction))
                {
                    command.Parameters.Add("@OrderCode", SqlDbType.VarChar, 50).Value = orderCode;
                    command.Parameters.Add("@CashierUsername", SqlDbType.NVarChar, 50).Value = cashierUsername;
                    command.Parameters.Add("@CustomerId", SqlDbType.Int).Value =
                        customer?.CustomerId is int customerId ? customerId : DBNull.Value;
                    command.Parameters.Add("@TotalItems", SqlDbType.Int).Value = totalItems;
                    AddDecimalParameter(command, "@FinalAmount", finalAmount);
                    command.Parameters.Add("@RewardPoints", SqlDbType.Int).Value = pointsToAdd;

                    object? generatedId = await command.ExecuteScalarAsync();
                    if (generatedId == null || generatedId == DBNull.Value)
                        throw new InvalidOperationException("SQL Server không trả về OrderId vừa tạo.");
                    orderId = Convert.ToInt32(generatedId);
                }

                foreach (var item in items)
                {
                    ProductStock product = await GetProductStockAsync(
                        connection, transaction, item.ProductId);
                    if (product.StockQuantity < item.Quantity)
                        throw new CheckoutException(
                            $"Sản phẩm '{product.ProductName}' (ID: {item.ProductId}) không đủ tồn kho! "
                            + $"(Tồn kho thực tế: {product.StockQuantity}, Số lượng yêu cầu mua: {item.Quantity})");

                    decimal unitPrice = productPrices[item.ProductId].Price;
                    decimal lineTotal = unitPrice * item.Quantity;
                    await InsertOrderDetailAsync(
                        connection, transaction, orderId, item, unitPrice, lineTotal);
                    await DecreaseStockAsync(
                        connection, transaction, item.ProductId, item.Quantity);
                }

                if (customer != null && pointsToAdd > 0)
                {
                    int updatedPoints = customer.RewardPoints + pointsToAdd;
                    await UpdateCustomerPointsAsync(
                        connection, transaction, customer.CustomerId,
                        updatedPoints, GetMembershipRank(updatedPoints));
                }

                await transaction.CommitAsync();
                return Ok(new
                {
                    success = true,
                    message = "Thanh toán hóa đơn POS thành công!",
                    orderId,
                    orderCode,
                    totalItems,
                    finalAmount,
                    rewardPointsAdded = pointsToAdd
                });
            }
            catch (Exception exception)
            {
                return await RollbackAndRespondAsync(
                    transaction, exception, "thanh toán");
            }
        }

        [HttpDelete("cancel/{orderId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            if (orderId <= 0)
                return BadRequest(new { success = false, message = "Mã hóa đơn không hợp lệ." });

            await using var connection = new SqlConnection(GetConnectionString());
            await connection.OpenAsync();
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(
                IsolationLevel.Serializable);

            try
            {
                OrderCancellation order = await GetOrderForCancellationAsync(
                    connection, transaction, orderId);
                var items = await GetOrderItemsAsync(connection, transaction, orderId);

                foreach (var item in items)
                    await RestoreStockAsync(
                        connection, transaction, item.ProductId, item.Quantity);

                if (order.CustomerId is int customerId && order.RewardPoints > 0)
                {
                    int currentPoints = await GetCustomerPointsAsync(
                        connection, transaction, customerId);
                    if (currentPoints < order.RewardPoints)
                        throw new CheckoutException(
                            "Không thể hủy hóa đơn vì khách hàng đã sử dụng một phần điểm thưởng.",
                            StatusCodes.Status409Conflict);

                    int remainingPoints = currentPoints - order.RewardPoints;
                    await UpdateCustomerPointsAsync(
                        connection, transaction, customerId,
                        remainingPoints, GetMembershipRank(remainingPoints));
                }

                await ExecuteOrderCommandAsync(
                    connection, transaction,
                    "DELETE FROM dbo.OrderDetails WHERE OrderId = @OrderId;", orderId);
                int deletedOrders = await ExecuteOrderCommandAsync(
                    connection, transaction,
                    "DELETE FROM dbo.Orders WHERE OrderId = @OrderId;", orderId);
                if (deletedOrders != 1)
                    throw new CheckoutException("Hóa đơn đã bị thay đổi hoặc không còn tồn tại.",
                        StatusCodes.Status409Conflict);

                await transaction.CommitAsync();
                return Ok(new
                {
                    success = true,
                    message = $"Đã hủy hóa đơn #{orderId}, hoàn kho và điều chỉnh điểm thành công."
                });
            }
            catch (Exception exception)
            {
                return await RollbackAndRespondAsync(
                    transaction, exception, "hủy hóa đơn");
            }
        }

        private async Task<CustomerInfo?> ResolveCustomerAsync(
            SqlConnection connection,
            SqlTransaction transaction,
            int? customerId,
            string? customerPhone)
        {
            string? phone = customerPhone?.Trim();
            if (customerId is null && string.IsNullOrWhiteSpace(phone))
                return null;

            const string sql = """
                SELECT CustomerId, PhoneNumber, RewardPoints
                FROM dbo.Customers WITH (UPDLOCK, HOLDLOCK)
                WHERE (@CustomerId IS NULL OR CustomerId = @CustomerId)
                  AND (@PhoneNumber IS NULL OR PhoneNumber = @PhoneNumber);
                """;
            await using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value =
                customerId is int id ? id : DBNull.Value;
            command.Parameters.Add("@PhoneNumber", SqlDbType.VarChar, 15).Value =
                string.IsNullOrWhiteSpace(phone) ? DBNull.Value : phone;
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);
            if (!await reader.ReadAsync())
            {
                if (!string.IsNullOrWhiteSpace(phone) || customerId.HasValue)
                    throw new CheckoutException("Không tìm thấy khách hàng theo thông tin đã nhập.");
                return null;
            }

            return new CustomerInfo(
                reader.GetInt32(reader.GetOrdinal("CustomerId")),
                reader.GetInt32(reader.GetOrdinal("RewardPoints")));
        }

        private static async Task<ProductPrice> GetProductPriceAsync(
            SqlConnection connection,
            SqlTransaction transaction,
            int productId)
        {
            const string sql = """
                SELECT ProductName, SellingPrice
                FROM dbo.Products WITH (UPDLOCK, HOLDLOCK)
                WHERE ProductId = @ProductId;
                """;
            await using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);
            if (!await reader.ReadAsync())
                throw new CheckoutException($"Không tìm thấy sản phẩm ID {productId}.");

            return new ProductPrice(
                reader.GetString(reader.GetOrdinal("ProductName")),
                reader.GetDecimal(reader.GetOrdinal("SellingPrice")));
        }

        private static async Task<ProductStock> GetProductStockAsync(
            SqlConnection connection,
            SqlTransaction transaction,
            int productId)
        {
            const string sql = """
                SELECT ProductName, StockQuantity
                FROM dbo.Products WITH (UPDLOCK, HOLDLOCK)
                WHERE ProductId = @ProductId;
                """;
            await using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);
            if (!await reader.ReadAsync())
                throw new CheckoutException($"Không tìm thấy sản phẩm ID {productId}.");

            return new ProductStock(
                reader.GetString(reader.GetOrdinal("ProductName")),
                reader.GetInt32(reader.GetOrdinal("StockQuantity")));
        }

        private static async Task InsertOrderDetailAsync(
            SqlConnection connection,
            SqlTransaction transaction,
            int orderId,
            CheckoutLine item,
            decimal unitPrice,
            decimal lineTotal)
        {
            const string sql = """
                INSERT INTO dbo.OrderDetails
                    (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                VALUES
                    (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal);
                """;
            await using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
            AddDecimalParameter(command, "@UnitPrice", unitPrice);
            AddDecimalParameter(command, "@LineTotal", lineTotal);
            await command.ExecuteNonQueryAsync();
        }

        private static async Task DecreaseStockAsync(
            SqlConnection connection,
            SqlTransaction transaction,
            int productId,
            int quantity)
        {
            const string sql = """
                UPDATE dbo.Products
                SET StockQuantity = StockQuantity - @Quantity
                WHERE ProductId = @ProductId AND StockQuantity >= @Quantity;
                """;
            await using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
            if (await command.ExecuteNonQueryAsync() != 1)
                throw new CheckoutException("Tồn kho đã thay đổi trong lúc thanh toán; vui lòng thử lại.");
        }

        private static async Task UpdateCustomerPointsAsync(
            SqlConnection connection,
            SqlTransaction transaction,
            int customerId,
            int rewardPoints,
            string membershipRank)
        {
            const string sql = """
                UPDATE dbo.Customers
                SET RewardPoints = @RewardPoints, MembershipRank = @MembershipRank
                WHERE CustomerId = @CustomerId;
                """;
            await using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@RewardPoints", SqlDbType.Int).Value = rewardPoints;
            command.Parameters.Add("@MembershipRank", SqlDbType.NVarChar, 50).Value = membershipRank;
            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
            if (await command.ExecuteNonQueryAsync() != 1)
                throw new CheckoutException("Không thể cập nhật điểm khách hàng.");
        }

        private static async Task<OrderCancellation> GetOrderForCancellationAsync(
            SqlConnection connection,
            SqlTransaction transaction,
            int orderId)
        {
            const string sql = """
                SELECT CustomerId, RewardPoints
                FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK)
                WHERE OrderId = @OrderId;
                """;
            await using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);
            if (!await reader.ReadAsync())
                throw new CheckoutException($"Không tìm thấy hóa đơn ID {orderId}.",
                    StatusCodes.Status404NotFound);

            int customerOrdinal = reader.GetOrdinal("CustomerId");
            return new OrderCancellation(
                reader.IsDBNull(customerOrdinal) ? null : reader.GetInt32(customerOrdinal),
                reader.GetInt32(reader.GetOrdinal("RewardPoints")));
        }

        private static async Task<List<CheckoutLine>> GetOrderItemsAsync(
            SqlConnection connection,
            SqlTransaction transaction,
            int orderId)
        {
            const string sql = """
                SELECT ProductId, SUM(Quantity) AS Quantity
                FROM dbo.OrderDetails WITH (UPDLOCK, HOLDLOCK)
                WHERE OrderId = @OrderId
                GROUP BY ProductId;
                """;
            var items = new List<CheckoutLine>();
            await using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                items.Add(new CheckoutLine(
                    reader.GetInt32(reader.GetOrdinal("ProductId")),
                    reader.GetInt32(reader.GetOrdinal("Quantity"))));
            return items;
        }

        private static async Task RestoreStockAsync(
            SqlConnection connection,
            SqlTransaction transaction,
            int productId,
            int quantity)
        {
            const string sql = """
                UPDATE dbo.Products
                SET StockQuantity = StockQuantity + @Quantity
                WHERE ProductId = @ProductId
                  AND StockQuantity <= 2147483647 - @Quantity;
                """;
            await using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
            if (await command.ExecuteNonQueryAsync() != 1)
                throw new CheckoutException(
                    $"Không thể hoàn kho sản phẩm ID {productId}; giao dịch hủy đơn đã được hoàn tác.");
        }

        private static async Task<int> GetCustomerPointsAsync(
            SqlConnection connection,
            SqlTransaction transaction,
            int customerId)
        {
            const string sql = """
                SELECT RewardPoints
                FROM dbo.Customers WITH (UPDLOCK, HOLDLOCK)
                WHERE CustomerId = @CustomerId;
                """;
            await using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
            object? points = await command.ExecuteScalarAsync();
            if (points == null || points == DBNull.Value)
                throw new CheckoutException("Không tìm thấy khách hàng của hóa đơn.");
            return Convert.ToInt32(points);
        }

        private static async Task<int> ExecuteOrderCommandAsync(
            SqlConnection connection,
            SqlTransaction transaction,
            string sql,
            int orderId)
        {
            await using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
            return await command.ExecuteNonQueryAsync();
        }

        private async Task<IActionResult> RollbackAndRespondAsync(
            SqlTransaction transaction,
            Exception exception,
            string operation)
        {
            try
            {
                await transaction.RollbackAsync();
            }
            catch (Exception rollbackException)
            {
                _logger.LogCritical(rollbackException,
                    "Rollback failed while {Operation}.", operation);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "Lỗi nghiêm trọng: SQL Server không hoàn tác được giao dịch. Cần kiểm tra database ngay."
                });
            }

            if (exception is CheckoutException checkoutException)
            {
                return StatusCode(checkoutException.StatusCode, new
                {
                    success = false,
                    message = "Giao dịch thất bại và đã được Rollback an toàn!",
                    errorDetail = checkoutException.Message
                });
            }

            _logger.LogError(exception, "Database error while {Operation}.", operation);
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                success = false,
                message = $"Lỗi cơ sở dữ liệu khi {operation}; giao dịch đã được Rollback nếu đang hoạt động."
            });
        }

        private string GetConnectionString() =>
            _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Thiếu cấu hình ConnectionStrings:DefaultConnection.");

        private static void AddDecimalParameter(
            SqlCommand command,
            string name,
            decimal value)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = 18;
            parameter.Scale = 2;
            parameter.Value = value;
        }

        private static string GetMembershipRank(int points) => points >= 500
            ? "Bạch Kim"
            : points >= 200 ? "Vàng" : points >= 50 ? "Bạc" : "Chuẩn";

        private sealed record CheckoutLine(int ProductId, int Quantity);
        private sealed record ProductPrice(string ProductName, decimal Price);
        private sealed record ProductStock(string ProductName, int StockQuantity);
        private sealed record CustomerInfo(int CustomerId, int RewardPoints);
        private sealed record OrderCancellation(int? CustomerId, int RewardPoints);

        private sealed class CheckoutException : Exception
        {
            public CheckoutException(
                string message,
                int statusCode = StatusCodes.Status400BadRequest)
                : base(message)
            {
                StatusCode = statusCode;
            }

            public int StatusCode { get; }
        }
    }
}
