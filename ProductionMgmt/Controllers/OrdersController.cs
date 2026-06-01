using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionMgmt.Data;
using ProductionMgmt.Models;
using ProductionMgmt.Services;

namespace ProductionMgmt.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ProductionService _production;

    public OrdersController(AppDbContext db, ProductionService production)
    {
        _db = db;
        _production = production;
    }

    /// <summary>GET /api/orders?status=active&amp;date=today — фильтрация заказов.</summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? status, [FromQuery] string? date)
    {
        var query = _db.WorkOrders.Include(w => w.Product).Include(w => w.ProductionLine).AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (status == "active")
                query = query.Where(w => w.Status == "Pending" || w.Status == "InProgress");
            else
                query = query.Where(w => w.Status == status);
        }

        if (date == "today")
        {
            var today = DateTime.Today;
            query = query.Where(w => w.StartDate.Date == today);
        }

        var list = await query.OrderByDescending(w => w.Id).ToListAsync();
        return Ok(list.Select(ToDto));
    }

    /// <summary>GET /api/orders/{id}/details — полная информация по заказу.</summary>
    [HttpGet("{id}/details")]
    public async Task<IActionResult> Details(int id)
    {
        var w = await _db.WorkOrders
            .Include(o => o.Product).Include(o => o.ProductionLine)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (w is null) return NotFound();

        var materials = _production.CheckMaterials(w.ProductId, w.Quantity);

        return Ok(new
        {
            w.Id, product = w.Product?.Name, line = w.ProductionLine?.Name,
            w.Quantity, w.Status, w.ProgressPercent,
            start = w.StartDate, end = w.EstimatedEndDate,
            productionMinutes = _production.CalculateProductionMinutes(
                w.Product?.ProductionTimePerUnit ?? 0, w.Quantity,
                w.ProductionLine?.EfficiencyFactor ?? 1.0f),
            materialsEnough = materials.IsEnough,
            materialShortages = materials.Shortages
        });
    }

    /// <summary>POST /api/orders — создать заказ с авторасчётом сроков и проверкой материалов.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        var product = await _db.Products.FindAsync(dto.ProductId);
        if (product is null) return BadRequest(new { error = "Продукт не найден" });
        if (dto.Quantity <= 0) return BadRequest(new { error = "Количество должно быть больше 0" });

        // Контроль материалов (автоматическая проверка при создании заказа).
        var check = _production.CheckMaterials(dto.ProductId, dto.Quantity);
        if (!check.IsEnough)
            return BadRequest(new { error = "Недостаточно материалов", shortages = check.Shortages });

        float efficiency = 1.0f;
        if (dto.LineId is int lineId)
        {
            var line = await _db.ProductionLines.FindAsync(lineId);
            if (line is not null) efficiency = line.EfficiencyFactor;
        }

        var start = DateTime.Now;
        var order = new WorkOrder
        {
            ProductId = dto.ProductId,
            ProductionLineId = dto.LineId,
            Quantity = dto.Quantity,
            StartDate = start,
            EstimatedEndDate = _production.EstimateEndDate(
                start, product.ProductionTimePerUnit, dto.Quantity, efficiency),
            Status = "Pending",
            ProgressPercent = 0
        };
        _db.WorkOrders.Add(order);
        await _db.SaveChangesAsync();

        return Ok(new { order.Id, start = order.StartDate, end = order.EstimatedEndDate });
    }

    /// <summary>PUT /api/orders/{id}/progress — обновить прогресс выполнения.</summary>
    [HttpPut("{id}/progress")]
    public async Task<IActionResult> UpdateProgress(int id, [FromBody] ProgressDto dto)
    {
        var order = await _db.WorkOrders.FindAsync(id);
        if (order is null) return NotFound();

        order.ProgressPercent = Math.Clamp(dto.Percent, 0, 100);
        if (order.ProgressPercent >= 100)
        {
            order.Status = "Completed";
            // Освобождаем линию.
            var line = await _db.ProductionLines.FirstOrDefaultAsync(l => l.CurrentWorkOrderId == id);
            if (line is not null) line.CurrentWorkOrderId = null;
        }
        else if (order.ProgressPercent > 0 && order.Status == "Pending")
        {
            order.Status = "InProgress";
        }
        await _db.SaveChangesAsync();
        return Ok(new { order.Id, order.Status, order.ProgressPercent });
    }

    /// <summary>POST /api/orders/{id}/start — запустить заказ в производство.</summary>
    [HttpPost("{id}/start")]
    public async Task<IActionResult> Start(int id)
    {
        var order = await _db.WorkOrders.FindAsync(id);
        if (order is null) return NotFound();
        if (order.ProductionLineId is null)
            return BadRequest(new { error = "Заказу не назначена линия" });

        // Списываем материалы со склада.
        var needed = await _db.ProductMaterials.Include(pm => pm.Material)
            .Where(pm => pm.ProductId == order.ProductId).ToListAsync();
        foreach (var pm in needed)
            if (pm.Material is not null)
                pm.Material.Quantity -= pm.QuantityNeeded * order.Quantity;

        order.Status = "InProgress";
        var line = await _db.ProductionLines.FindAsync(order.ProductionLineId);
        if (line is not null)
        {
            line.Status = "Active";
            line.CurrentWorkOrderId = order.Id;
        }
        await _db.SaveChangesAsync();
        return Ok(new { order.Id, order.Status });
    }

    /// <summary>POST /api/orders/{id}/cancel — отменить заказ.</summary>
    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = await _db.WorkOrders.FindAsync(id);
        if (order is null) return NotFound();

        order.Status = "Cancelled";
        var line = await _db.ProductionLines.FirstOrDefaultAsync(l => l.CurrentWorkOrderId == id);
        if (line is not null) line.CurrentWorkOrderId = null;
        await _db.SaveChangesAsync();
        return Ok(new { order.Id, order.Status });
    }

    /// <summary>PUT /api/orders/{id}/reschedule — перенос сроков (новая дата старта).</summary>
    [HttpPut("{id}/reschedule")]
    public async Task<IActionResult> Reschedule(int id, [FromBody] RescheduleDto dto)
    {
        var order = await _db.WorkOrders.Include(o => o.Product).Include(o => o.ProductionLine)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound();

        order.StartDate = dto.StartDate;
        order.EstimatedEndDate = _production.EstimateEndDate(
            dto.StartDate, order.Product?.ProductionTimePerUnit ?? 0, order.Quantity,
            order.ProductionLine?.EfficiencyFactor ?? 1.0f);
        await _db.SaveChangesAsync();
        return Ok(new { order.Id, start = order.StartDate, end = order.EstimatedEndDate });
    }

    private static object ToDto(WorkOrder w) => new
    {
        w.Id,
        product = w.Product?.Name,
        line = w.ProductionLine?.Name,
        w.Quantity,
        w.Status,
        w.ProgressPercent,
        start = w.StartDate,
        end = w.EstimatedEndDate
    };
}

public record RescheduleDto(DateTime StartDate);
