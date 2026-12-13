using RepairIT.Shared;

namespace RepairIT.SalesService;

public interface ISaleService
{
    Task<Sale> RegisterSaleAsync(int customerId, int userId, int computerId, decimal amount);
    Task<List<Sale>> GetSalesHistoryAsync();
    Task<Sale?> FindSaleByIdAsync(int id);
    Task<decimal> GetRevenueAsync(DateTime? from = null, DateTime? to = null);
    Task<List<TopProductDto>> GetTopProductsAsync(int top = 5);
    Task<SalesStatisticsDto> GetSalesStatisticsAsync();
}
