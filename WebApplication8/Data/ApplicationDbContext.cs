using Microsoft.EntityFrameworkCore;
using WebApplication8.Models;

namespace WebApplication8.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<UserPurchase> UserPurchases { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.UserName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Login).IsRequired().HasMaxLength(50);

                entity.HasData(
                    new User { Id = 1, UserName = "Admin", Login = "admin" },
                    new User { Id = 2, UserName = "User1", Login = "user1" },
                    new User { Id = 3, UserName = "Customer", Login = "customer" }
                );
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);

                entity.HasData(
                    new Product { Id = 1, Name = "Laptop", Description = "Gaming laptop", Price = 999.99m, IsDeleted = false },
                    new Product { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 29.99m, IsDeleted = false },
                    new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 79.99m, IsDeleted = false },
                    new Product { Id = 4, Name = "Monitor", Description = "27 inch 4K monitor", Price = 399.99m, IsDeleted = false }
                );
            });

            modelBuilder.Entity<UserPurchase>(entity =>
            {
                entity.ToTable("UserPurchases");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.PurchaseDate).IsRequired();

                entity.HasOne(up => up.User)
                      .WithMany(u => u.Purchases)
                      .HasForeignKey(up => up.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(up => up.Product)
                      .WithMany(p => p.Purchases)
                      .HasForeignKey(up => up.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(up => up.UserId);
                entity.HasIndex(up => up.ProductId);
                entity.HasIndex(up => up.PurchaseDate);

                entity.HasData(
                    new UserPurchase { Id = 1, UserId = 1, ProductId = 1, Price = 999.99m, PurchaseDate = DateTime.UtcNow.AddDays(-5) },
                    new UserPurchase { Id = 2, UserId = 1, ProductId = 2, Price = 29.99m, PurchaseDate = DateTime.UtcNow.AddDays(-3) },
                    new UserPurchase { Id = 3, UserId = 2, ProductId = 3, Price = 79.99m, PurchaseDate = DateTime.UtcNow.AddDays(-1) }
                );
            });
        }
    }
}