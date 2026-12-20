namespace RepairIT.SalesService;

public record DashboardRecord(
    decimal TotalRevenue,
    List<TopProductRecord> TopProducts,
    List<SalesHistoryRecord> RecentSales,
    List<SalesHistoryRecord> AllSales,
    SalesStatisticsRecord Statistics);