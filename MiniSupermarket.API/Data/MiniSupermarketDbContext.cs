using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class MiniSupermarketDbContext : DbContext
    {
        public MiniSupermarketDbContext(
            DbContextOptions<MiniSupermarketDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(category => category.CategoryId);
                entity.Property(category => category.CategoryName)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(category => category.Description)
                    .HasMaxLength(250);

                entity.HasData(
                    new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
                    new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
                    new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
                    new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
                    new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" });
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(product => product.ProductId);
                entity.Property(product => product.ProductCode)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(product => product.ProductName)
                    .IsRequired()
                    .HasMaxLength(150);
                entity.Property(product => product.Price)
                    .HasColumnType("decimal(18,2)");

                entity.HasOne(product => product.Category)
                    .WithMany(category => category.Products)
                    .HasForeignKey(product => product.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(customer => customer.CustomerId);
                entity.Property(customer => customer.CustomerName)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(customer => customer.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(10);
                entity.HasIndex(customer => customer.PhoneNumber)
                    .IsUnique();
                entity.Property(customer => customer.Address)
                    .HasMaxLength(250);
                entity.Property(customer => customer.MembershipRank)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasData(
                    new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0900123456", Address = "Quận 1, TP.HCM", RewardPoints = 150, MembershipRank = "Bạc" },
                    new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0911887766", Address = "Quận 3, TP.HCM", RewardPoints = 50, MembershipRank = "Bạc" },
                    new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0988334455", Address = "TP. Thủ Đức", RewardPoints = 10, MembershipRank = "Chuẩn" });
            });
        }
    }
}
