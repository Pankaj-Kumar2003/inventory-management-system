using Microsoft.EntityFrameworkCore;
using StockFlow.Models;

namespace StockFlow.Data
{
    /// <summary>
    /// Entity Framework Core database context for the StockFlow application.
    /// Configures entity relationships, indexes, constraints, and seed data.
    /// </summary>
    public class StockFlowDbContext : DbContext
    {
        public StockFlowDbContext(DbContextOptions<StockFlowDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Warehouse> Warehouses => Set<Warehouse>();
        public DbSet<Inventory> Inventory => Set<Inventory>();
        public DbSet<StockMovement> StockMovements => Set<StockMovement>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── User configuration ──
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.Role).IsRequired().HasMaxLength(20);
            });

            // ── Product configuration ──
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(p => p.SKU).IsUnique();
                entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
                entity.Property(p => p.SKU).IsRequired().HasMaxLength(50);
                entity.Property(p => p.Description).HasMaxLength(500);
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)");
            });

            // ── Warehouse configuration ──
            modelBuilder.Entity<Warehouse>(entity =>
            {
                entity.Property(w => w.Name).IsRequired().HasMaxLength(100);
                entity.Property(w => w.Location).IsRequired().HasMaxLength(200);
            });

            // ── Inventory configuration ──
            modelBuilder.Entity<Inventory>(entity =>
            {
                // One inventory record per product per warehouse
                entity.HasIndex(i => new { i.ProductId, i.WarehouseId }).IsUnique();

                entity.HasOne(i => i.Product)
                      .WithMany(p => p.Inventories)
                      .HasForeignKey(i => i.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.Warehouse)
                      .WithMany(w => w.Inventories)
                      .HasForeignKey(i => i.WarehouseId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── StockMovement configuration ──
            modelBuilder.Entity<StockMovement>(entity =>
            {
                entity.HasOne(sm => sm.Product)
                      .WithMany(p => p.StockMovements)
                      .HasForeignKey(sm => sm.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(sm => sm.Warehouse)
                      .WithMany(w => w.StockMovements)
                      .HasForeignKey(sm => sm.WarehouseId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(sm => sm.User)
                      .WithMany(u => u.StockMovements)
                      .HasForeignKey(sm => sm.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Seed Data ──
            SeedData(modelBuilder);
        }

        private static void SeedData(ModelBuilder modelBuilder)
        {
            // Pre-computed BCrypt hashes for demo credentials
            // admin / Admin@123
            // employee / Employee@123
            var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
            var employeePasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123");

            var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // ── Users ──
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@stockflow.com",
                    PasswordHash = adminPasswordHash,
                    Role = "Admin",
                    CreatedAt = seedDate
                },
                new User
                {
                    Id = 2,
                    Username = "employee",
                    Email = "employee@stockflow.com",
                    PasswordHash = employeePasswordHash,
                    Role = "Employee",
                    CreatedAt = seedDate
                }
            );

            // ── Products ──
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Logitech Mouse", SKU = "SKU-MOUSE-001", Description = "Wireless ergonomic mouse", Price = 29.99m, MinimumStockLevel = 10, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Product { Id = 2, Name = "Mechanical Keyboard", SKU = "SKU-KB-002", Description = "RGB mechanical keyboard with Cherry MX switches", Price = 79.99m, MinimumStockLevel = 5, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Product { Id = 3, Name = "USB-C Hub", SKU = "SKU-HUB-003", Description = "7-in-1 USB-C hub with HDMI", Price = 49.99m, MinimumStockLevel = 8, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Product { Id = 4, Name = "Monitor Stand", SKU = "SKU-STAND-004", Description = "Adjustable aluminum monitor stand", Price = 34.99m, MinimumStockLevel = 3, CreatedAt = seedDate, UpdatedAt = seedDate },
                new Product { Id = 5, Name = "Webcam HD", SKU = "SKU-CAM-005", Description = "1080p HD webcam with built-in microphone", Price = 59.99m, MinimumStockLevel = 5, CreatedAt = seedDate, UpdatedAt = seedDate }
            );

            // ── Warehouses ──
            modelBuilder.Entity<Warehouse>().HasData(
                new Warehouse { Id = 1, Name = "Main Warehouse", Location = "New York, NY", CreatedAt = seedDate },
                new Warehouse { Id = 2, Name = "West Coast Hub", Location = "Los Angeles, CA", CreatedAt = seedDate },
                new Warehouse { Id = 3, Name = "Central Storage", Location = "Chicago, IL", CreatedAt = seedDate }
            );

            // ── Initial Inventory (some intentionally at/below MinimumStockLevel) ──
            modelBuilder.Entity<Inventory>().HasData(
                new Inventory { Id = 1, ProductId = 1, WarehouseId = 1, Quantity = 50, LastUpdated = seedDate },   // Logitech Mouse @ Main — OK
                new Inventory { Id = 2, ProductId = 1, WarehouseId = 2, Quantity = 8, LastUpdated = seedDate },    // Logitech Mouse @ West Coast — LOW (<=10)
                new Inventory { Id = 3, ProductId = 2, WarehouseId = 1, Quantity = 5, LastUpdated = seedDate },    // Mechanical Keyboard @ Main — LOW (<=5)
                new Inventory { Id = 4, ProductId = 3, WarehouseId = 3, Quantity = 20, LastUpdated = seedDate },   // USB-C Hub @ Central — OK
                new Inventory { Id = 5, ProductId = 4, WarehouseId = 2, Quantity = 2, LastUpdated = seedDate },    // Monitor Stand @ West Coast — LOW (<=3)
                new Inventory { Id = 6, ProductId = 5, WarehouseId = 1, Quantity = 15, LastUpdated = seedDate }    // Webcam HD @ Main — OK
            );
        }
    }
}
