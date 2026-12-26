using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Cashier,Warehouse")]
        public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll(
            [FromQuery] int? categoryId = null,
            [FromQuery] string? barcode = null)
        {
            var query = _context.Products.AsNoTracking().AsQueryable();
            if (categoryId.HasValue)
                query = query.Where(product => product.CategoryId == categoryId.Value);
            if (!string.IsNullOrWhiteSpace(barcode))
                query = query.Where(product => product.Barcode.Contains(barcode.Trim()));

            var products = await query
                .OrderBy(product => product.ProductId)
                .Select(product => new ProductResponse(
                    product.ProductId,
                    product.Barcode,
                    product.ProductName,
                    product.Price,
                    product.StockQuantity,
                    product.CategoryId,
                    product.Category!.CategoryName))
                .ToListAsync();
            return Ok(products);
        }

        [HttpGet("barcode/{barcode}")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<ActionResult<ProductResponse>> GetByBarcode(string barcode)
        {
            var product = await _context.Products.AsNoTracking()
                .Where(item => item.Barcode == barcode)
                .Select(item => new ProductResponse(
                    item.ProductId,
                    item.Barcode,
                    item.ProductName,
                    item.Price,
                    item.StockQuantity,
                    item.CategoryId,
                    item.Category!.CategoryName))
                .FirstOrDefaultAsync();
            return product == null ? NotFound(new { message = "Không tìm thấy mã vạch sản phẩm!" }) : Ok(product);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<ActionResult<ProductResponse>> Create(ProductRequest request)
        {
            var validation = Validate(request);
            if (validation != null)
                return BadRequest(new { message = validation });
            if (await _context.Products.AnyAsync(item => item.Barcode == request.Barcode.Trim()))
                return Conflict(new { message = "Mã vạch đã tồn tại!" });
            if (!await _context.Categories.AnyAsync(category => category.CategoryId == request.CategoryId))
                return BadRequest(new { message = "Danh mục không tồn tại!" });

            var product = new Product
            {
                Barcode = request.Barcode.Trim(),
                ProductName = request.ProductName.Trim(),
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                CategoryId = request.CategoryId
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetByBarcode), new { barcode = product.Barcode },
                await GetResponseAsync(product.ProductId));
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, ProductRequest request)
        {
            var validation = Validate(request);
            if (validation != null)
                return BadRequest(new { message = validation });
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            if (await _context.Products.AnyAsync(item => item.ProductId != id && item.Barcode == request.Barcode.Trim()))
                return Conflict(new { message = "Mã vạch đã tồn tại!" });
            if (!await _context.Categories.AnyAsync(category => category.CategoryId == request.CategoryId))
                return BadRequest(new { message = "Danh mục không tồn tại!" });

            product.Barcode = request.Barcode.Trim();
            product.ProductName = request.ProductName.Trim();
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;
            product.CategoryId = request.CategoryId;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            if (await _context.OrderDetails.AnyAsync(detail => detail.ProductId == id))
                return Conflict(new { message = "Không thể xóa sản phẩm đã có trong hóa đơn!" });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private async Task<ProductResponse?> GetResponseAsync(int id)
        {
            return await _context.Products.AsNoTracking()
                .Where(product => product.ProductId == id)
                .Select(product => new ProductResponse(product.ProductId, product.Barcode,
                    product.ProductName, product.Price, product.StockQuantity,
                    product.CategoryId, product.Category!.CategoryName))
                .FirstOrDefaultAsync();
        }

        private static string? Validate(ProductRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Barcode) || request.Barcode.Trim().Length > 50)
                return "Mã vạch không được trống và tối đa 50 ký tự!";
            if (string.IsNullOrWhiteSpace(request.ProductName) || request.ProductName.Trim().Length > 150)
                return "Tên sản phẩm không được trống và tối đa 150 ký tự!";
            if (request.Price < 0)
                return "Giá sản phẩm không thể âm!";
            if (request.StockQuantity < 0)
                return "Tồn kho không thể âm!";
            if (request.CategoryId <= 0)
                return "Vui lòng chọn danh mục hợp lệ!";
            return null;
        }
    }

    public sealed record ProductRequest(
        string Barcode,
        string ProductName,
        decimal Price,
        int StockQuantity,
        int CategoryId);

    public sealed record ProductResponse(
        int ProductId,
        string Barcode,
        string ProductName,
        decimal Price,
        int StockQuantity,
        int CategoryId,
        string CategoryName);
}
