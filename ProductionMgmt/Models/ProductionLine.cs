namespace ProductionMgmt.Models;

/// <summary>Производственная линия.</summary>
public class ProductionLine
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Текущий статус: "Active" / "Stopped".</summary>
    public string Status { get; set; } = "Stopped";

    /// <summary>Коэффициент эффективности (0.5–2.0, где 1.0 — нормальная скорость).</summary>
    public float EfficiencyFactor { get; set; } = 1.0f;

    /// <summary>ID текущего выполняемого заказа (может быть null).</summary>
    public int? CurrentWorkOrderId { get; set; }
}
