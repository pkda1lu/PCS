using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionMgmt.Data;
using ProductionMgmt.Models;

namespace ProductionMgmt.Controllers;

[ApiController]
[Route("api/materials")]
public class MaterialsController : ControllerBase
{
    private readonly AppDbContext _db;
    public MaterialsController(AppDbContext db) => _db = db;

    /// <summary>GET /api/materials?low_stock=true — список материалов.</summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery(Name = "low_stock")] bool lowStock = false)
    {
        var query = _db.Materials.AsQueryable();
        var list = await query.OrderBy(m => m.Name).ToListAsync();

        if (lowStock)
            list = list.Where(m => m.IsLowStock).ToList();

        return Ok(list.Select(m => new
        {
            m.Id, m.Name, m.Quantity, unit = m.UnitOfMeasure,
            minStock = m.MinimalStock, isLowStock = m.IsLowStock
        }));
    }

    /// <summary>POST /api/materials — добавить новый материал.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMaterialDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new { error = "Название обязательно" });

        var material = new Material
        {
            Name = dto.Name,
            Quantity = dto.Quantity,
            UnitOfMeasure = dto.Unit,
            MinimalStock = dto.MinStock
        };
        _db.Materials.Add(material);
        await _db.SaveChangesAsync();
        return Ok(new { material.Id });
    }

    /// <summary>PUT /api/materials/{id}/stock — изменить количество на складе.</summary>
    [HttpPut("{id}/stock")]
    public async Task<IActionResult> ChangeStock(int id, [FromBody] StockChangeDto dto)
    {
        var material = await _db.Materials.FindAsync(id);
        if (material is null) return NotFound();

        material.Quantity += dto.Amount;
        if (material.Quantity < 0) material.Quantity = 0;
        await _db.SaveChangesAsync();
        return Ok(new { material.Id, material.Quantity });
    }
}
