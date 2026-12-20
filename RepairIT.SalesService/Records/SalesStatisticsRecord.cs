namespace RepairIT.SalesService;

public record SalesStatisticsRecord(
    int TotalSalesCount,
    decimal TotalRevenue,
    decimal AverageSaleAmount,
    DateTime? FirstSaleDate,
    DateTime? LastSaleDate,
    TopProductRecord? BestSeller
);
