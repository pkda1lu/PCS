namespace ProductionMgmt.Models;

// Запросы API (тела POST/PUT).

public record CreateMaterialDto(string Name, decimal Quantity, string Unit, decimal MinStock);
public record StockChangeDto(decimal Amount);

public record CreateProductDto(string Name, int ProdTime, string Category, string? Description);

public record StatusDto(string Status);
public record EfficiencyDto(float EfficiencyFactor);

public record CreateOrderDto(int ProductId, int Quantity, int? LineId);
public record ProgressDto(int Percent);

public record CalcProductionDto(int ProductId, int Quantity, int? LineId);
