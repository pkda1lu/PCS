using Microsoft.AspNetCore.Mvc;
using ProductionMgmt.Data;
using ProductionMgmt.Models;
using ProductionMgmt.Services;

namespace ProductionMgmt.Controllers;

[ApiController]
[Route("api/calculate")]
public class CalculateController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ProductionService _production;

    public CalculateController(AppDbContext db, ProductionService production)
    {
        _db = db;
        _production = production;
    }

    /// <summary>POST /api/calculate/production — рассчитать время производства.</summary>
    [HttpPost("production")]
    public async Task<IActionResult> Production([FromBody] CalcProductionDto dto)
    {
        var product = await _db.Products.FindAsync(dto.ProductId);
        if (product is null) return NotFound(new { error = "Продукт не найден" });

        float efficiency = 1.0f;
        if (dto.LineId is int lineId)
        {
            var line = await _db.ProductionLines.FindAsync(lineId);
            if (line is not null) efficiency = line.EfficiencyFactor;
        }

        double minutes = _production.CalculateProductionMinutes(
            product.ProductionTimePerUnit, dto.Quantity, efficiency);

        var check = _production.CheckMaterials(dto.ProductId, dto.Quantity);

        return Ok(new
        {
            productId = dto.ProductId,
            quantity = dto.Quantity,
            efficiencyFactor = efficiency,
            productionMinutes = Math.Round(minutes, 1),
            productionHours = Math.Round(minutes / 60, 2),
            estimatedEnd = DateTime.Now.AddMinutes(minutes),
            materialsEnough = check.IsEnough,
            materialShortages = check.Shortages
        });
    }
}
