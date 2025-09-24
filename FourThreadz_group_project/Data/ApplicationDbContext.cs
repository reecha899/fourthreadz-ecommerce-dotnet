using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FourThreadz_group_project.Models;

namespace FourThreadz_group_project.Data
{
    /// <summary>
    /// Application database context for FourThreadz store
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for all models
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure relationships and constraints
            builder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithMany(u => u.Carts)
                .HasForeignKey(c => c.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Cart>()
                .HasOne(c => c.Product)
                .WithMany(p => p.Carts)
                .HasForeignKey(c => c.ProductID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Payment>()
                .HasOne(p => p.User)
                .WithMany(u => u.Payments)
                .HasForeignKey(p => p.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Payment>()
                .HasOne(p => p.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.OrderID)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data for categories
            builder.Entity<Category>().HasData(
                new Category { CategoryID = 1, CategoryName = "Men", Description = "Men's clothing and accessories", CreatedAt = new DateTime(2024, 1, 1) },
                new Category { CategoryID = 2, CategoryName = "Women", Description = "Women's clothing and accessories", CreatedAt = new DateTime(2024, 1, 1) },
                new Category { CategoryID = 3, CategoryName = "Children", Description = "Children's clothing and accessories", CreatedAt = new DateTime(2024, 1, 1) },
                new Category { CategoryID = 4, CategoryName = "Accessories", Description = "Fashion accessories for all", CreatedAt = new DateTime(2024, 1, 1) }
            );

            // Seed data for products
            builder.Entity<Product>().HasData(
                new Product { ProductID = 1, ProductName = "Classic White T-Shirt", ShortDescription = "Comfortable cotton t-shirt", LongDescription = "Premium cotton classic white t-shirt perfect for everyday wear", Price = 19.99m, StockQuantity = 100, CategoryID = 1, ImageURL = "/images/products/tshirt.jpg", DateAdded = new DateTime(2024, 1, 1), CreatedAt = new DateTime(2024, 1, 1) },
                new Product { ProductID = 2, ProductName = "Denim Jeans", ShortDescription = "Stylish denim jeans", LongDescription = "High-quality denim jeans with perfect fit and comfort", Price = 49.99m, StockQuantity = 75, CategoryID = 1, ImageURL = "/images/products/jeans.jpg", DateAdded = new DateTime(2024, 1, 1), CreatedAt = new DateTime(2024, 1, 1) },
                new Product { ProductID = 3, ProductName = "Summer Dress", ShortDescription = "Elegant summer dress", LongDescription = "Beautiful summer dress perfect for any occasion", Price = 39.99m, StockQuantity = 50, CategoryID = 2, ImageURL = "/images/products/dress.jpg", DateAdded = new DateTime(2024, 1, 1), CreatedAt = new DateTime(2024, 1, 1) },
                new Product { ProductID = 4, ProductName = "Kids Hoodie", ShortDescription = "Warm kids hoodie", LongDescription = "Comfortable and warm hoodie for children", Price = 29.99m, StockQuantity = 60, CategoryID = 3, ImageURL = "/images/products/hoodie.jpg", DateAdded = new DateTime(2024, 1, 1), CreatedAt = new DateTime(2024, 1, 1) },
                new Product { ProductID = 5, ProductName = "Leather Belt", ShortDescription = "Classic leather belt", LongDescription = "Premium leather belt with classic buckle design", Price = 24.99m, StockQuantity = 80, CategoryID = 4, ImageURL = "/images/products/belt.jpg", DateAdded = new DateTime(2024, 1, 1), CreatedAt = new DateTime(2024, 1, 1) }
            );

            // Seed admin user
            var adminUserId = Guid.NewGuid().ToString();
            builder.Entity<User>().HasData(
                new User
                {
                    Id = adminUserId,
                    UserName = "admin@fourthreadz.com",
                    NormalizedUserName = "ADMIN@FOURTHREADZ.COM",
                    Email = "admin@fourthreadz.com",
                    NormalizedEmail = "ADMIN@FOURTHREADZ.COM",
                    EmailConfirmed = true,
                    PasswordHash = "AQAAAAIAAYagAAAAELbXpFJgSdfgdfgdfgdfgdfgdfgdfgdfgdfgdfgdfgdfgdfgdfgdfgdfgdfgdfgdfg==", // This will be replaced by ASP.NET Identity
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                    PhoneNumberConfirmed = false,
                    TwoFactorEnabled = false,
                    LockoutEnabled = true,
                    AccessFailedCount = 0,
                    FullName = "Admin User",
                    Address = "123 Admin Street, Admin City",
                    Role = "Admin",
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );
        }
    }
} 