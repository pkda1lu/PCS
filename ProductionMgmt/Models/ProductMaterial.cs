namespace ProductionMgmt.Models;

/// <summary>Связь продукта и материала (сколько материала нужно на единицу продукта).</summary>
public class ProductMaterial
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int MaterialId { get; set; }
    public Material? Material { get; set; }

    /// <summary>Необходимое количество материала для производства одной единицы продукта.</summary>
    public decimal QuantityNeeded { get; set; }
}
