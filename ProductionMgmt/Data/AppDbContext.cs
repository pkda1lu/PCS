using System;
using Microsoft.EntityFrameworkCore;
using ProductionMgmt.Models;

namespace ProductionMgmt.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<ProductMaterial> ProductMaterials => Set<ProductMaterial>();
    public DbSet<ProductionLine> ProductionLines => Set<ProductionLine>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<ProductMaterial>()
            .HasOne(pm => pm.Product).WithMany(p => p.Materials)
            .HasForeignKey(pm => pm.ProductId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<ProductMaterial>()
            .HasOne(pm => pm.Material).WithMany()
            .HasForeignKey(pm => pm.MaterialId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<WorkOrder>()
            .HasOne(w => w.Product).WithMany()
            .HasForeignKey(w => w.ProductId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<WorkOrder>()
            .HasOne(w => w.ProductionLine).WithMany()
            .HasForeignKey(w => w.ProductionLineId).OnDelete(DeleteBehavior.SetNull);

        // ----- Начальные данные -----
        b.Entity<Material>().HasData(
            new Material { Id = 1, Name = "Сталь листовая", Quantity = 1200m, UnitOfMeasure = "кг", MinimalStock = 500m },
            new Material { Id = 2, Name = "Пластик ABS", Quantity = 80m, UnitOfMeasure = "кг", MinimalStock = 150m },
            new Material { Id = 3, Name = "Краска порошковая", Quantity = 40m, UnitOfMeasure = "литр", MinimalStock = 30m },
            new Material { Id = 4, Name = "Болт М8", Quantity = 5000m, UnitOfMeasure = "шт", MinimalStock = 2000m },
            new Material { Id = 5, Name = "Подшипник 6204", Quantity = 120m, UnitOfMeasure = "шт", MinimalStock = 200m }
        );

        b.Entity<Product>().HasData(
            new Product
            {
                Id = 1, Name = "Шестерня редуктора", Description = "Стальная шестерня для редуктора",
                Specifications = "{\"diameter\":120,\"teeth\":24}", Category = "Механика",
                MinimalStock = 50, ProductionTimePerUnit = 15
            },
            new Product
            {
                Id = 2, Name = "Корпус насоса", Description = "Литой корпус центробежного насоса",
                Specifications = "{\"material\":\"steel\",\"weight\":8.5}", Category = "Корпуса",
                MinimalStock = 20, ProductionTimePerUnit = 45
            },
            new Product
            {
                Id = 3, Name = "Кронштейн крепёжный", Description = "Универсальный монтажный кронштейн",
                Specifications = "{\"load\":250}", Category = "Крепёж",
                MinimalStock = 100, ProductionTimePerUnit = 8
            }
        );

        b.Entity<ProductMaterial>().HasData(
            new ProductMaterial { Id = 1, ProductId = 1, MaterialId = 1, QuantityNeeded = 2.5m },
            new ProductMaterial { Id = 2, ProductId = 1, MaterialId = 5, QuantityNeeded = 1m },
            new ProductMaterial { Id = 3, ProductId = 2, MaterialId = 1, QuantityNeeded = 9m },
            new ProductMaterial { Id = 4, ProductId = 2, MaterialId = 3, QuantityNeeded = 0.4m },
            new ProductMaterial { Id = 5, ProductId = 3, MaterialId = 1, QuantityNeeded = 1.2m },
            new ProductMaterial { Id = 6, ProductId = 3, MaterialId = 4, QuantityNeeded = 4m }
        );

        b.Entity<ProductionLine>().HasData(
            new ProductionLine { Id = 1, Name = "Линия А (фрезерная)", Status = "Active", EfficiencyFactor = 1.2f, CurrentWorkOrderId = 1 },
            new ProductionLine { Id = 2, Name = "Линия Б (литьё)", Status = "Stopped", EfficiencyFactor = 1.0f, CurrentWorkOrderId = null },
            new ProductionLine { Id = 3, Name = "Линия В (сборка)", Status = "Active", EfficiencyFactor = 0.8f, CurrentWorkOrderId = null }
        );

        b.Entity<WorkOrder>().HasData(
            new WorkOrder
            {
                Id = 1, ProductId = 1, ProductionLineId = 1, Quantity = 100,
                StartDate = new DateTime(2026, 6, 1, 8, 0, 0),
                EstimatedEndDate = new DateTime(2026, 6, 1, 8, 0, 0).AddMinutes(100 * 15 / 1.2),
                Status = "InProgress", ProgressPercent = 35
            },
            new WorkOrder
            {
                Id = 2, ProductId = 3, ProductionLineId = null, Quantity = 300,
                StartDate = new DateTime(2026, 6, 2, 9, 0, 0),
                EstimatedEndDate = new DateTime(2026, 6, 2, 9, 0, 0).AddMinutes(300 * 8),
                Status = "Pending", ProgressPercent = 0
            }
        );
    }
}
