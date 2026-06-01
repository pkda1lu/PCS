using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProductionMgmt.Data;
using ProductionMgmt.Models;

namespace ProductionMgmt.Services;

/// <summary>Результат проверки наличия материалов для заказа.</summary>
public class MaterialCheckResult
{
    public bool IsEnough { get; set; }
    public List<string> Shortages { get; set; } = new();
}

/// <summary>Расчёт времени производства и контроль материалов.</summary>
public class ProductionService
{
    private readonly AppDbContext _db;

    public ProductionService(AppDbContext db) => _db = db;

    /// <summary>
    /// Время производства в минутах:
    /// Время = (Количество × ВремяНаЕдиницу) / КоэффЭффективности.
    /// </summary>
    public double CalculateProductionMinutes(int productionTimePerUnit, int quantity, float efficiencyFactor)
    {
        if (efficiencyFactor <= 0) efficiencyFactor = 1.0f;
        return (double)quantity * productionTimePerUnit / efficiencyFactor;
    }

    /// <summary>Расчётная дата завершения от даты старта.</summary>
    public DateTime EstimateEndDate(DateTime start, int productionTimePerUnit, int quantity, float efficiencyFactor)
        => start.AddMinutes(CalculateProductionMinutes(productionTimePerUnit, quantity, efficiencyFactor));

    /// <summary>
    /// Проверяет, достаточно ли материалов на складе для производства
    /// указанного количества продукта.
    /// </summary>
    public MaterialCheckResult CheckMaterials(int productId, int quantity)
    {
        var result = new MaterialCheckResult { IsEnough = true };

        var needed = _db.ProductMaterials
            .Include(pm => pm.Material)
            .Where(pm => pm.ProductId == productId)
            .ToList();

        foreach (var pm in needed)
        {
            decimal required = pm.QuantityNeeded * quantity;
            decimal available = pm.Material?.Quantity ?? 0;
            if (available < required)
            {
                result.IsEnough = false;
                result.Shortages.Add(
                    $"{pm.Material?.Name}: требуется {required} {pm.Material?.UnitOfMeasure}, " +
                    $"в наличии {available} {pm.Material?.UnitOfMeasure}");
            }
        }

        return result;
    }
}
