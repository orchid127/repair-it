using RepairIT.Shared;

namespace RepairIT.SalesService;

public interface ISaleService
{
    Task<Sale> RegisterSaleAsync(int customerId, int userId, int computerId, decimal amount);
    Task<List<SalesHistoryRecord>> GetSalesHistoryAsync();
    Task<Sale?> FindSaleByIdAsync(int id);
    Task<decimal> GetRevenueAsync(DateTime? from = null, DateTime? to = null);
    Task<List<TopProductRecord>> GetTopProductsAsync(int top = 5);
    Task<SalesStatisticsRecord> GetSalesStatisticsAsync();
    Task<DashboardRecord> GetDashboardAsync(int recentCount = 10);
}
