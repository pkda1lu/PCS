using System.ComponentModel.DataAnnotations;

namespace Shared;

/// <summary>Товар интернет-магазина.</summary>
public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите название")]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Цена не может быть отрицательной")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
    public int Stock { get; set; }

    public string Category { get; set; } = string.Empty;
}
