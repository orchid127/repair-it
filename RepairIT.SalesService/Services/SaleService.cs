using Microsoft.EntityFrameworkCore;
using RepairIT.CatalogService;
using RepairIT.Shared;

namespace RepairIT.SalesService;

public class SaleService : ISaleService
{
    private readonly RepairITDbContext _context;

    public SaleService(RepairITDbContext context)
    {
        _context = context;
    }

    public async Task<Sale> RegisterSaleAsync(int customerId, int userId, int computerId, decimal amount)
    {
        Computer? computer = await _context.Computers.FindAsync(computerId);
        Customer? customer = await _context.Customers.FindAsync(customerId) ?? throw new ArgumentException($"Le client #{customerId} n'existe pas.", nameof(customerId));

        User? user = await _context.Users.FindAsync(userId) ?? throw new ArgumentException($"L'utilisateur #{userId} n'existe pas.", nameof(userId));

        if (computer == null)
        {
            throw new ArgumentException($"L'ordinateur #{computerId} n'existe pas.", nameof(computerId));
        }

        if (computer.Stock <= 0)
        {
            throw new InvalidOperationException($"L'ordinateur #{computerId} n'est plus en stock.");
        }

        Sale newSale = new Sale
        {
            Amount = amount,
            CustomerId = customerId,
            UserId = userId,
            ComputerId = computerId,
            Customer = customer,
            User = user,
            Computer = computer
        };

        computer.Stock -= 1;
        _context.Sales.Add(newSale);

        await _context.SaveChangesAsync();
        return newSale;
    }

    public async Task<List<SalesHistoryRecord>> GetSalesHistoryAsync()
    {
        return await _context.Sales
        .OrderByDescending(s => s.SaleDate)
        .Select(sale => new SalesHistoryRecord(
            sale.Id,
            sale.Amount,
            sale.SaleDate,
            sale.Computer != null ? sale.Computer.Name ?? "None" : "None",
            sale.Computer != null ? sale.Computer.Brand ?? "Unknown brand" : "Unknown brand",
            sale.Customer != null ? sale.Customer.FirstName ?? "Unknown customer" : "Unknown customer",
            sale.Customer != null ? sale.Customer.LastName ?? "Unknown customer" : "Unknown customer"
        ))
        .ToListAsync();
    }

    public async Task<Sale?> FindSaleByIdAsync(int id)
    {
        return await _context.Sales.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<decimal> GetRevenueAsync(DateTime? from = null, DateTime? to = null)
    {
        IQueryable<Sale> query = _context.Sales;

        if (from.HasValue)
        {
            query = query.Where(s => s.SaleDate >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(s => s.SaleDate <= to.Value);
        }

        return await query.SumAsync(s => (decimal?)s.Amount) ?? 0m;
    }

    public async Task<List<TopProductRecord>> GetTopProductsAsync(int top = 5)
    {
        List<Sale> sales = await _context.Sales.ToListAsync();
        Dictionary<int, string> computerNames = await _context.Computers
            .ToDictionaryAsync(c => c.Id, c => c.Name ?? "Inconnu");

        return sales
            .GroupBy(s => s.ComputerId)
            .Select(g => new TopProductRecord(
                g.Key,
                computerNames.GetValueOrDefault(g.Key, "Inconnu"),
                g.Count(),
                g.Sum(s => s.Amount)))
            .OrderByDescending(p => p.QuantitySold)
            .ThenByDescending(p => p.Revenue)
            .Take(top)
            .ToList();
    }

    public async Task<SalesStatisticsRecord> GetSalesStatisticsAsync()
    {
        List<Sale> sales = await _context.Sales.ToListAsync();

        if (sales.Count == 0)
        {
            return new SalesStatisticsRecord(0, 0m, 0m, null, null, null);
        }

        List<TopProductRecord> bestSellers = await GetTopProductsAsync(1);

        return new SalesStatisticsRecord(
            TotalSalesCount: sales.Count,
            TotalRevenue: sales.Sum(s => s.Amount),
            AverageSaleAmount: sales.Average(s => s.Amount),
            FirstSaleDate: sales.Min(s => s.SaleDate),
            LastSaleDate: sales.Max(s => s.SaleDate),
            BestSeller: bestSellers.FirstOrDefault());
    }

    public async Task<DashboardRecord> GetDashboardAsync(int recentAmount = 10)
    {
        decimal totalRevenue = await GetRevenueAsync();
        List<TopProductRecord> topProducts = await GetTopProductsAsync();
        List<SalesHistoryRecord> recentSales = (await GetSalesHistoryAsync()).Take(recentAmount).ToList();
        List<SalesHistoryRecord> allSales = (await GetSalesHistoryAsync()).ToList();
        SalesStatisticsRecord stats = await GetSalesStatisticsAsync();
        return new DashboardRecord(totalRevenue, topProducts, recentSales, allSales, stats);
    }
}
