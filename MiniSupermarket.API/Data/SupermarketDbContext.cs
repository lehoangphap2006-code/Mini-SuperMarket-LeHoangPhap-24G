using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(
            DbContextOptions<SupermarketDbContext> options)
            : base(options)
        {
        }

        // Khai báo các bảng dữ liệu ánh xạ từ Model
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
                .HasIndex(customer => customer.PhoneNumber)
                .IsUnique();

            // 1. SEEDER CATEGORIES (5 danh mục mẫu theo tài liệu Buổi 3)
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Bánh kẹo & Đồ ăn vặt",
                    Description = "Snack, bánh quy, kẹo dẻo"
                },
                new Category
                {
                    CategoryId = 2,
                    CategoryName = "Nước giải khát & Trà",
                    Description = "Nước ngọt, nước khoáng, trà"
                },
                new Category
                {
                    CategoryId = 3,
                    CategoryName = "Sữa & Sản phẩm từ sữa",
                    Description = "Sữa tươi, sữa chua, phô mai"
                },
                new Category
                {
                    CategoryId = 4,
                    CategoryName = "Mì gói & Thực phẩm ăn liền",
                    Description = "Mì ăn liền, phở khô, cháo gói"
                },
                new Category
                {
                    CategoryId = 5,
                    CategoryName = "Gia vị & Dầu ăn",
                    Description = "Nước mắm, hạt nêm, dầu thực vật"
                }
            );

            // 2. SEEDER PRODUCTS
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    Barcode = "8934567890001",
                    ProductName = "Bánh quy bơ 200g",
                    Price = 25000,
                    StockQuantity = 50,
                    CategoryId = 1
                },
                new Product
                {
                    ProductId = 2,
                    Barcode = "8934567890002",
                    ProductName = "Kẹo dẻo trái cây 150g",
                    Price = 18000,
                    StockQuantity = 80,
                    CategoryId = 1
                },
                new Product
                {
                    ProductId = 3,
                    Barcode = "8934567890003",
                    ProductName = "Nước suối 500ml",
                    Price = 6000,
                    StockQuantity = 100,
                    CategoryId = 2
                },
                new Product
                {
                    ProductId = 4,
                    Barcode = "8934567890004",
                    ProductName = "Trà xanh 455ml",
                    Price = 10000,
                    StockQuantity = 60,
                    CategoryId = 2
                },
                new Product
                {
                    ProductId = 5,
                    Barcode = "8934567890005",
                    ProductName = "Sữa tươi không đường 1L",
                    Price = 34000,
                    StockQuantity = 40,
                    CategoryId = 3
                },
                new Product
                {
                    ProductId = 6,
                    Barcode = "8934567890006",
                    ProductName = "Sữa chua có đường 100g",
                    Price = 7000,
                    StockQuantity = 120,
                    CategoryId = 3
                },
                new Product
                {
                    ProductId = 7,
                    Barcode = "8934567890007",
                    ProductName = "Mì ăn liền vị tôm 75g",
                    Price = 4500,
                    StockQuantity = 200,
                    CategoryId = 4
                },
                new Product
                {
                    ProductId = 8,
                    Barcode = "8934567890008",
                    ProductName = "Phở bò ăn liền 65g",
                    Price = 9000,
                    StockQuantity = 75,
                    CategoryId = 4
                },
                new Product
                {
                    ProductId = 9,
                    Barcode = "8934567890009",
                    ProductName = "Dầu ăn thực vật 1L",
                    Price = 45000,
                    StockQuantity = 30,
                    CategoryId = 5
                },
                new Product
                {
                    ProductId = 10,
                    Barcode = "8934567890010",
                    ProductName = "Nước mắm 500ml",
                    Price = 32000,
                    StockQuantity = 35,
                    CategoryId = 5
                }
            );

            // 3. SEEDER CUSTOMERS (3 khách hàng mẫu theo bài tập mở rộng Buổi 3)
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    CustomerId = 1,
                    CustomerName = "Nguyễn Văn A",
                    PhoneNumber = "0901122334",
                    Address = "Quận 1, TP.HCM",
                    RewardPoints = 150,
                    MembershipRank = "Vàng"
                },
                new Customer
                {
                    CustomerId = 2,
                    CustomerName = "Trần Thị B",
                    PhoneNumber = "0918877665",
                    Address = "Quận 3, TP.HCM",
                    RewardPoints = 50,
                    MembershipRank = "Bạc"
                },
                new Customer
                {
                    CustomerId = 3,
                    CustomerName = "Lê Văn C",
                    PhoneNumber = "0983344556",
                    Address = "TP. Thủ Đức",
                    RewardPoints = 10,
                    MembershipRank = "Chuẩn"
                }
            );
        }
    }
}
