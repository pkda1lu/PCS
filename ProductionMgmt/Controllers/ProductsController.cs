using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionMgmt.Data;
using ProductionMgmt.Models;

namespace ProductionMgmt.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;

    /// <summary>GET /api/products?category={category} — список продуктов с фильтром.</summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? category, [FromQuery] string? search)
    {
        var query = _db.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category == category);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search));

        var list = await query.OrderBy(p => p.Name).ToListAsync();
        return Ok(list.Select(p => new
        {
            p.Id, p.Name, p.Category, prodTime = p.ProductionTimePerUnit,
            p.Description, p.MinimalStock
        }));
    }

    /// <summary>GET /api/products/categories — список уникальных категорий.</summary>
    [HttpGet("categories")]
    public async Task<IActionResult> Categories()
    {
        var cats = await _db.Products.Select(p => p.Category).Distinct().ToListAsync();
        return Ok(cats);
    }

    /// <summary>GET /api/products/{id}/materials — материалы, нужные для продукта.</summary>
    [HttpGet("{id}/materials")]
    public async Task<IActionResult> Materials(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();

        var materials = await _db.ProductMaterials
            .Include(pm => pm.Material)
            .Where(pm => pm.ProductId == id)
            .Select(pm => new
            {
                pm.MaterialId,
                name = pm.Material!.Name,
                unit = pm.Material.UnitOfMeasure,
                quantityNeeded = pm.QuantityNeeded,
                inStock = pm.Material.Quantity
            })
            .ToListAsync();

        return Ok(materials);
    }

    /// <summary>POST /api/products — создать новый продукт.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new { error = "Название обязательно" });

        var product = new Product
        {
            Name = dto.Name,
            ProductionTimePerUnit = dto.ProdTime,
            Category = dto.Category,
            Description = dto.Description ?? string.Empty
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return Ok(new { product.Id });
    }

    /// <summary>POST /api/products/{id}/materials — привязать материал к продукту.</summary>
    [HttpPost("{id}/materials")]
    public async Task<IActionResult> AddMaterial(int id, [FromBody] ProductMaterialDto dto)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();

        _db.ProductMaterials.Add(new ProductMaterial
        {
            ProductId = id,
            MaterialId = dto.MaterialId,
            QuantityNeeded = dto.QuantityNeeded
        });
        await _db.SaveChangesAsync();
        return Ok();
    }
}

public record ProductMaterialDto(int MaterialId, decimal QuantityNeeded);
