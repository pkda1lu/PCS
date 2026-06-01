using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProductionMgmt.Models;

/// <summary>Продукт (изделие), производимое на предприятии.</summary>
public class Product
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>Технические характеристики в формате JSON.</summary>
    public string Specifications { get; set; } = "{}";

    public string Category { get; set; } = string.Empty;

    /// <summary>Минимальный необходимый запас на складе.</summary>
    public int MinimalStock { get; set; }

    /// <summary>Время производства одной единицы (в минутах).</summary>
    public int ProductionTimePerUnit { get; set; }

    public List<ProductMaterial> Materials { get; set; } = new();
}
