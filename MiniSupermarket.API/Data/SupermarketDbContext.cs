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
        public DbSet<User> Users => Set<User>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
        public DbSet<ProjectInfo> ProjectInfo => Set<ProjectInfo>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
                .HasIndex(customer => customer.PhoneNumber)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(user => user.Username)
                .IsUnique();
            modelBuilder.Entity<User>()
                .Property(user => user.IsActive)
                .HasDefaultValue(true);

            modelBuilder.Entity<Order>()
                .HasIndex(order => order.OrderCode)
                .IsUnique();
            modelBuilder.Entity<Order>()
                .Property(order => order.CreatedDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<Order>()
                .Property(order => order.RewardPoints)
                .HasDefaultValue(0);
            modelBuilder.Entity<Order>()
                .HasOne(order => order.Customer)
                .WithMany(customer => customer.Orders)
                .HasForeignKey(order => order.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .ToTable(table => table.HasCheckConstraint(
                    "CK_OrderDetails_Quantity_Positive", "[Quantity] > 0"));
            modelBuilder.Entity<OrderDetail>()
                .HasOne(detail => detail.Order)
                .WithMany(order => order.OrderDetails)
                .HasForeignKey(detail => detail.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrderDetail>()
                .HasOne(detail => detail.Product)
                .WithMany(product => product.OrderDetails)
                .HasForeignKey(detail => detail.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProjectInfo>().HasData(new ProjectInfo
            {
                ProjectInfoId = 1,
                ProjectTitle = "Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API — Siêu thị Mini Zen Mart"
            });

            // Danh mục mẫu cho các nhóm hàng của cửa hàng bán lẻ Zen Mart.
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
                },
                new Category { CategoryId = 6, CategoryName = "Thịt & Hải sản", Description = "Thịt tươi, cá và hải sản đông lạnh" },
                new Category { CategoryId = 7, CategoryName = "Rau củ quả", Description = "Rau củ tươi và trái cây" },
                new Category { CategoryId = 8, CategoryName = "Đồ dùng gia đình", Description = "Hóa phẩm vệ sinh và đồ dùng nhà bếp" },
                new Category { CategoryId = 9, CategoryName = "Chăm sóc cá nhân", Description = "Mỹ phẩm, kem đánh răng và dầu gội" },
                new Category { CategoryId = 10, CategoryName = "Đồ ăn chế biến", Description = "Thức ăn đông lạnh và đồ ăn đóng gói" },
                new Category { CategoryId = 11, CategoryName = "Bánh mì & Ngũ cốc", Description = "Bánh mì, ngũ cốc và yến mạch" },
                new Category { CategoryId = 12, CategoryName = "Trứng & Đậu hũ", Description = "Trứng gà, trứng vịt và các loại đậu hũ" },
                new Category { CategoryId = 13, CategoryName = "Cafe & Cacao", Description = "Cafe, cacao và bột uống" },
                new Category { CategoryId = 14, CategoryName = "Thực phẩm khô", Description = "Gạo, bún, miến và ngũ cốc khô" },
                new Category { CategoryId = 15, CategoryName = "Đồ dùng văn phòng", Description = "Giấy, bút và vật dụng văn phòng" }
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
                },
                new Product { ProductId = 11, Barcode = "8934567890011", ProductName = "Thịt heo ba rọi 500g", Price = 85000, StockQuantity = 25, CategoryId = 6 },
                new Product { ProductId = 12, Barcode = "8934567890012", ProductName = "Cá basa phi lê 500g", Price = 58000, StockQuantity = 30, CategoryId = 6 },
                new Product { ProductId = 13, Barcode = "8934567890013", ProductName = "Cải thảo 1kg", Price = 22000, StockQuantity = 45, CategoryId = 7 },
                new Product { ProductId = 14, Barcode = "8934567890014", ProductName = "Táo đỏ 1kg", Price = 65000, StockQuantity = 35, CategoryId = 7 },
                new Product { ProductId = 15, Barcode = "8934567890015", ProductName = "Nước lau sàn 1L", Price = 39000, StockQuantity = 40, CategoryId = 8 },
                new Product { ProductId = 16, Barcode = "8934567890016", ProductName = "Nước rửa chén 750ml", Price = 28000, StockQuantity = 45, CategoryId = 8 },
                new Product { ProductId = 17, Barcode = "8934567890017", ProductName = "Kem đánh răng bạc hà 180g", Price = 32000, StockQuantity = 50, CategoryId = 9 },
                new Product { ProductId = 18, Barcode = "8934567890018", ProductName = "Dầu gội thảo mộc 650ml", Price = 89000, StockQuantity = 30, CategoryId = 9 },
                new Product { ProductId = 19, Barcode = "8934567890019", ProductName = "Há cảo đông lạnh 500g", Price = 52000, StockQuantity = 28, CategoryId = 10 },
                new Product { ProductId = 20, Barcode = "8934567890020", ProductName = "Chả giò đông lạnh 400g", Price = 45000, StockQuantity = 32, CategoryId = 10 },
                new Product { ProductId = 21, Barcode = "8934567890021", ProductName = "Bánh mì sandwich 400g", Price = 22000, StockQuantity = 24, CategoryId = 11 },
                new Product { ProductId = 22, Barcode = "8934567890022", ProductName = "Yến mạch nguyên hạt 500g", Price = 58000, StockQuantity = 26, CategoryId = 11 },
                new Product { ProductId = 23, Barcode = "8934567890023", ProductName = "Trứng gà sạch hộp 10 quả", Price = 35000, StockQuantity = 40, CategoryId = 12 },
                new Product { ProductId = 24, Barcode = "8934567890024", ProductName = "Đậu hũ non 300g", Price = 12000, StockQuantity = 35, CategoryId = 12 },
                new Product { ProductId = 25, Barcode = "8934567890025", ProductName = "Cà phê rang xay 500g", Price = 105000, StockQuantity = 22, CategoryId = 13 },
                new Product { ProductId = 26, Barcode = "8934567890026", ProductName = "Bột cacao nguyên chất 200g", Price = 68000, StockQuantity = 20, CategoryId = 13 },
                new Product { ProductId = 27, Barcode = "8934567890027", ProductName = "Gạo thơm Jasmine 5kg", Price = 148000, StockQuantity = 30, CategoryId = 14 },
                new Product { ProductId = 28, Barcode = "8934567890028", ProductName = "Bún khô gạo lứt 500g", Price = 26000, StockQuantity = 34, CategoryId = 14 },
                new Product { ProductId = 29, Barcode = "8934567890029", ProductName = "Khăn giấy rút 2 lớp 10 gói", Price = 42000, StockQuantity = 38, CategoryId = 15 },
                new Product { ProductId = 30, Barcode = "8934567890030", ProductName = "Vở học sinh 96 trang", Price = 12000, StockQuantity = 60, CategoryId = 15 }
            );

            // 3. SEEDER CUSTOMERS (15 khách hàng mẫu theo dữ liệu yêu cầu)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Trần Văn Hoàng", PhoneNumber = "0903123456", Address = "123 Lê Lợi, Phường Bến Nghé, TP.HCM", RewardPoints = 120, MembershipRank = "Bạc" },
                new Customer { CustomerId = 2, CustomerName = "Nguyễn Thị Kim Loan", PhoneNumber = "0918234567", Address = "45 Điện Biên Phủ, Phường 25, TP.HCM", RewardPoints = 350, MembershipRank = "Vàng" },
                new Customer { CustomerId = 3, CustomerName = "Lê Minh Trí", PhoneNumber = "0977345678", Address = "88 Nam Kỳ Khởi Nghĩa, Phường Bến Thành, TP.HCM", RewardPoints = 45, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Quang Trung, Phường 10, TP.HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "15 Phan Xích Long, Phường 2, TP.HCM", RewardPoints = 80, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Phường 4, TP.HCM", RewardPoints = 210, MembershipRank = "Bạc" },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Phường 12, TP.HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Phường Tân Phong, TP.HCM", RewardPoints = 410, MembershipRank = "Vàng" },
                new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "79 Kinh Dương Vương, Phường An Lạc, TP.HCM", RewardPoints = 95, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Phường 2, TP.HCM", RewardPoints = 650, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "405 Lê Văn Khương, Phường Thới An, TP.HCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904345678", Address = "123 Nguyễn Phúc, Phường Long Thạnh Mỹ, TP. Thủ Đức", RewardPoints = 180, MembershipRank = "Bạc" },
                new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "67 Lũy Bán Bích, Phường 8, TP.HCM", RewardPoints = 290, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Phan Bích Thùy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Phường 4, TP.HCM", RewardPoints = 480, MembershipRank = "Vàng" },
                new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "89 An Dương Vương, Phường 4, TP.HCM", RewardPoints = 0, MembershipRank = "Chuẩn" }
            );

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin01", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjAx$iyem36Ele5EgctV7Ah6iLQPW25sYAp5GQLF3HlM6GwA=", FullName = "Nguyễn Minh Anh", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "cashier01", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjAy$28yZ303luvx44bh3FOFknWufqQ2xmtWYY/ApZZ9W7zA=", FullName = "Trần Thị Lan", Role = "Cashier", IsActive = true },
                new User { UserId = 3, Username = "cashier02", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjAz$1cJTlJAVged96u8b9LbxP7mmYot6bCKjQWaUR8qFyu4=", FullName = "Lê Văn Hùng", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier03", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjA0$SFHrEdwrLac+n67wi66cclSgFWaM8g4gYdzOCFKi+xg=", FullName = "Phạm Thu Hà", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier04", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjA1$czvvKY3qOCtFtqrI+trH1zE+tu0b7xgWUv7x9+CMc1M=", FullName = "Đỗ Quốc Bảo", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier05", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjA2$7uvhTT9RBY3/uAmbDAuCYJrRegkIsi8P7YZvZG3WD4c=", FullName = "Võ Ngọc Mai", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier06", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjA3$0gieEgT/McaScpaeuC+SBNeQ3KHUzrlHw73BLoCFRDY=", FullName = "Bùi Thanh Tùng", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier07", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjA4$5qo2IoMfhCVvgMEFiSGx+js+hU1ONruOMst0rXKQ5W0=", FullName = "Nguyễn Thị Hương", Role = "Cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier08", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjA5$yOhAHyV0X97bd5iXERX5XMKJQrO01kB+OGZgKZE0CXA=", FullName = "Trương Hoàng Nam", Role = "Cashier", IsActive = true },
                new User { UserId = 10, Username = "cashier09", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjEw$oEvMh7mHdxjXVBoIP1MsO2ZpcZo0mSg6fGVD/I3FmvY=", FullName = "Phan Mỹ Linh", Role = "Cashier", IsActive = true },
                new User { UserId = 11, Username = "cashier10", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjEx$5Ir7kOqEBfsIm/QX1Z3SR75zzBNxYP8I00JmXBzaft0=", FullName = "Đặng Đức Long", Role = "Cashier", IsActive = true },
                new User { UserId = 12, Username = "warehouse01", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjEy$m002KCTcfC7H5XfZmE2YMtwlgZARwxBMQp0GhnD/W+8=", FullName = "Hoàng Thị Yến", Role = "Warehouse", IsActive = true },
                new User { UserId = 13, Username = "warehouse02", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjEz$O6pnvbuhMauTuJfP3pKBJFVBG/GWEfPWMCXy9rU4kkA=", FullName = "Vũ Thành Đạt", Role = "Warehouse", IsActive = true },
                new User { UserId = 14, Username = "warehouse03", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjE0$IMaxAZVK8RaUDSmQxtgieaJZnm88u0iN6wwYnV1Epkc=", FullName = "Nguyễn Hải Đăng", Role = "Warehouse", IsActive = true },
                new User { UserId = 15, Username = "warehouse04", PasswordHash = "PBKDF2-SHA256$100000$TWluaVN1cGVybWFya2V0VXNlcjE1$fzcTRkCvRE9M5bbnIN9fpVbHQ1ZyNYdVE3S5vIS2jbo=", FullName = "Mai Thị Phương", Role = "Warehouse", IsActive = true }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD-20260607-001", CreatedDate = new DateTime(2026, 6, 7, 8, 15, 0), CashierUsername = "cashier01", CustomerId = 1, TotalItems = 2, FinalAmount = 50000m, RewardPoints = 5 },
                new Order { OrderId = 2, OrderCode = "HD-20260607-002", CreatedDate = new DateTime(2026, 6, 7, 8, 42, 0), CashierUsername = "cashier02", CustomerId = 2, TotalItems = 1, FinalAmount = 18000m, RewardPoints = 1 },
                new Order { OrderId = 3, OrderCode = "HD-20260607-003", CreatedDate = new DateTime(2026, 6, 7, 9, 10, 0), CashierUsername = "cashier03", CustomerId = 3, TotalItems = 4, FinalAmount = 24000m, RewardPoints = 2 },
                new Order { OrderId = 4, OrderCode = "HD-20260607-004", CreatedDate = new DateTime(2026, 6, 7, 9, 36, 0), CashierUsername = "cashier04", CustomerId = 1, TotalItems = 2, FinalAmount = 20000m, RewardPoints = 2 },
                new Order { OrderId = 5, OrderCode = "HD-20260607-005", CreatedDate = new DateTime(2026, 6, 7, 10, 5, 0), CashierUsername = "cashier05", CustomerId = 2, TotalItems = 1, FinalAmount = 34000m, RewardPoints = 3 },
                new Order { OrderId = 6, OrderCode = "HD-20260607-006", CreatedDate = new DateTime(2026, 6, 7, 10, 28, 0), CashierUsername = "cashier06", CustomerId = 3, TotalItems = 3, FinalAmount = 21000m, RewardPoints = 2 },
                new Order { OrderId = 7, OrderCode = "HD-20260607-007", CreatedDate = new DateTime(2026, 6, 7, 11, 2, 0), CashierUsername = "cashier07", CustomerId = 1, TotalItems = 5, FinalAmount = 22500m, RewardPoints = 2 },
                new Order { OrderId = 8, OrderCode = "HD-20260607-008", CreatedDate = new DateTime(2026, 6, 7, 11, 45, 0), CashierUsername = "cashier08", CustomerId = 2, TotalItems = 2, FinalAmount = 18000m, RewardPoints = 1 },
                new Order { OrderId = 9, OrderCode = "HD-20260607-009", CreatedDate = new DateTime(2026, 6, 7, 12, 12, 0), CashierUsername = "cashier09", CustomerId = 3, TotalItems = 1, FinalAmount = 45000m, RewardPoints = 4 },
                new Order { OrderId = 10, OrderCode = "HD-20260607-010", CreatedDate = new DateTime(2026, 6, 7, 13, 20, 0), CashierUsername = "cashier10", CustomerId = 1, TotalItems = 2, FinalAmount = 64000m, RewardPoints = 6 },
                new Order { OrderId = 11, OrderCode = "HD-20260607-011", CreatedDate = new DateTime(2026, 6, 7, 14, 3, 0), CashierUsername = "cashier01", CustomerId = 2, TotalItems = 1, FinalAmount = 25000m, RewardPoints = 2 },
                new Order { OrderId = 12, OrderCode = "HD-20260607-012", CreatedDate = new DateTime(2026, 6, 7, 14, 31, 0), CashierUsername = "cashier02", CustomerId = 3, TotalItems = 3, FinalAmount = 18000m, RewardPoints = 1 },
                new Order { OrderId = 13, OrderCode = "HD-20260607-013", CreatedDate = new DateTime(2026, 6, 7, 15, 7, 0), CashierUsername = "cashier03", CustomerId = 1, TotalItems = 2, FinalAmount = 68000m, RewardPoints = 6 },
                new Order { OrderId = 14, OrderCode = "HD-20260607-014", CreatedDate = new DateTime(2026, 6, 7, 15, 42, 0), CashierUsername = "cashier04", CustomerId = 2, TotalItems = 4, FinalAmount = 18000m, RewardPoints = 1 },
                new Order { OrderId = 15, OrderCode = "HD-20260607-015", CreatedDate = new DateTime(2026, 6, 7, 16, 18, 0), CashierUsername = "cashier05", CustomerId = 3, TotalItems = 1, FinalAmount = 32000m, RewardPoints = 3 }
            );

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 25000m, LineTotal = 50000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 18000m, LineTotal = 18000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 4, UnitPrice = 6000m, LineTotal = 24000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 2, UnitPrice = 10000m, LineTotal = 20000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 1, UnitPrice = 34000m, LineTotal = 34000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 3, UnitPrice = 7000m, LineTotal = 21000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 5, UnitPrice = 4500m, LineTotal = 22500m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 2, UnitPrice = 9000m, LineTotal = 18000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 1, UnitPrice = 45000m, LineTotal = 45000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 2, UnitPrice = 32000m, LineTotal = 64000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 1, Quantity = 1, UnitPrice = 25000m, LineTotal = 25000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 3, Quantity = 3, UnitPrice = 6000m, LineTotal = 18000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 5, Quantity = 2, UnitPrice = 34000m, LineTotal = 68000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 7, Quantity = 4, UnitPrice = 4500m, LineTotal = 18000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 10, Quantity = 1, UnitPrice = 32000m, LineTotal = 32000m }
            );
        }
    }
}
