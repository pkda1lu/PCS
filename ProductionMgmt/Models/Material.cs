using System.ComponentModel.DataAnnotations;

namespace ProductionMgmt.Models;

/// <summary>Материал (сырьё) на складе.</summary>
public class Material
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>Текущее количество на складе.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Единица измерения ("кг", "шт", "литр" и т.д.).</summary>
    public string UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>Минимальный запас для пополнения.</summary>
    public decimal MinimalStock { get; set; }

    /// <summary>Признак низкого запаса (для цветовой индикации).</summary>
    public bool IsLowStock => Quantity <= MinimalStock;
}
