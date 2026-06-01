using System;

namespace ProductionMgmt.Models;

/// <summary>Производственный заказ.</summary>
public class WorkOrder
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    /// <summary>Назначенная производственная линия (может быть null).</summary>
    public int? ProductionLineId { get; set; }
    public ProductionLine? ProductionLine { get; set; }

    /// <summary>Количество единиц к производству.</summary>
    public int Quantity { get; set; }

    /// <summary>Плановая дата начала производства.</summary>
    public DateTime StartDate { get; set; } = DateTime.Now;

    /// <summary>Расчётная дата завершения.</summary>
    public DateTime EstimatedEndDate { get; set; }

    /// <summary>Статус: "Pending" / "InProgress" / "Completed" / "Cancelled".</summary>
    public string Status { get; set; } = "Pending";

    /// <summary>Прогресс выполнения, 0–100 %.</summary>
    public int ProgressPercent { get; set; }
}
