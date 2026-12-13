namespace RepairIT.SalesService;

public record TopProductDto(int ComputerId, string ComputerName, int QuantitySold, decimal Revenue);

public record SalesStatisticsDto(
    int TotalSalesCount,
    decimal TotalRevenue,
    decimal AverageSaleAmount,
    DateTime? FirstSaleDate,
    DateTime? LastSaleDate,
    TopProductDto? BestSeller
);
