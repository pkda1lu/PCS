using Microsoft.EntityFrameworkCore;
using Shared;

namespace BlazorServer.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Ноутбук ASUS VivoBook", Description = "15.6\", Ryzen 5, 16 ГБ ОЗУ", Price = 54990m, Stock = 12, Category = "Ноутбуки" },
            new Product { Id = 2, Name = "Смартфон Samsung Galaxy A55", Description = "256 ГБ, 5G", Price = 32990m, Stock = 30, Category = "Смартфоны" },
            new Product { Id = 3, Name = "Наушники Sony WH-1000XM5", Description = "Беспроводные, с шумоподавлением", Price = 27990m, Stock = 8, Category = "Аудио" },
            new Product { Id = 4, Name = "Клавиатура Logitech MX Keys", Description = "Беспроводная, подсветка", Price = 8990m, Stock = 25, Category = "Аксессуары" }
        );
    }
}
