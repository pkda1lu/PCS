using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionMgmt.Data;
using ProductionMgmt.Models;

namespace ProductionMgmt.Controllers;

[ApiController]
[Route("api/lines")]
public class LinesController : ControllerBase
{
    private readonly AppDbContext _db;
    public LinesController(AppDbContext db) => _db = db;

    /// <summary>GET /api/lines?available=true — список линий (только доступные).</summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] bool available = false)
    {
        var lines = await _db.ProductionLines.OrderBy(l => l.Name).ToListAsync();

        // Доступная линия — без назначенного заказа.
        if (available)
            lines = lines.Where(l => l.CurrentWorkOrderId == null).ToList();

        var result = new List<object>();
        foreach (var l in lines)
        {
            string? productName = null;
            int? progress = null;
            if (l.CurrentWorkOrderId is int woId)
            {
                var wo = await _db.WorkOrders.Include(w => w.Product)
                    .FirstOrDefaultAsync(w => w.Id == woId);
                productName = wo?.Product?.Name;
                progress = wo?.ProgressPercent;
            }
            result.Add(new
            {
                l.Id, l.Name, l.Status, efficiency = l.EfficiencyFactor,
                currentWorkOrderId = l.CurrentWorkOrderId,
                currentProduct = productName, progress
            });
        }
        return Ok(result);
    }

    /// <summary>PUT /api/lines/{id}/status — изменить статус линии.</summary>
    [HttpPut("{id}/status")]
    public async Task<IActionResult> SetStatus(int id, [FromBody] StatusDto dto)
    {
        var line = await _db.ProductionLines.FindAsync(id);
        if (line is null) return NotFound();

        line.Status = dto.Status;
        // При остановке снимаем заказ с линии.
        if (dto.Status == "Stopped")
            line.CurrentWorkOrderId = null;
        await _db.SaveChangesAsync();
        return Ok(new { line.Id, line.Status });
    }

    /// <summary>PUT /api/lines/{id}/efficiency — регулировка коэффициента эффективности.</summary>
    [HttpPut("{id}/efficiency")]
    public async Task<IActionResult> SetEfficiency(int id, [FromBody] EfficiencyDto dto)
    {
        var line = await _db.ProductionLines.FindAsync(id);
        if (line is null) return NotFound();

        line.EfficiencyFactor = Math.Clamp(dto.EfficiencyFactor, 0.5f, 2.0f);
        await _db.SaveChangesAsync();
        return Ok(new { line.Id, efficiency = line.EfficiencyFactor });
    }

    /// <summary>GET /api/lines/{id}/schedule — расписание линии (назначенные заказы).</summary>
    [HttpGet("{id}/schedule")]
    public async Task<IActionResult> Schedule(int id)
    {
        var line = await _db.ProductionLines.FindAsync(id);
        if (line is null) return NotFound();

        var orders = await _db.WorkOrders.Include(w => w.Product)
            .Where(w => w.ProductionLineId == id && w.Status != "Cancelled" && w.Status != "Completed")
            .OrderBy(w => w.StartDate)
            .Select(w => new
            {
                w.Id, product = w.Product!.Name, w.Quantity, w.Status,
                start = w.StartDate, end = w.EstimatedEndDate, progress = w.ProgressPercent
            })
            .ToListAsync();

        return Ok(orders);
    }
}
