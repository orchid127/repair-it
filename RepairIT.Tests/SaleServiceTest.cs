using Microsoft.EntityFrameworkCore;
using RepairIT.CatalogService;
using RepairIT.SalesService;
using RepairIT.Shared;

namespace RepairIT.Tests;

public class SaleServiceTest
{
    private RepairITDbContext CreateContext()
    {
        var options =
            new DbContextOptionsBuilder<RepairITDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new RepairITDbContext(options);
    }

    private Computer SeedComputer(RepairITDbContext context, int stock = 1)
    {
        Computer computer = new Computer { Name = "ThinkPad", Brand = "Lenovo", State = StateComputer.Running, Stock = stock };
        context.Computers.Add(computer);
        context.SaveChanges();
        return computer;
    }

    [Fact]
    public async Task RegisterSaleAsync_ReturnsNewSaleAndDecreasesStock()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        Computer computer = SeedComputer(context, stock: 2);
        SaleService service = new SaleService(context);

        // Act
        Sale newSale = await service.RegisterSaleAsync(customerId: 1, userId: 1, computerId: computer.Id, amount: 999.90m);

        // Assert
        Assert.NotNull(newSale);
        Assert.Contains(context.Sales, s => s.Id == newSale.Id);
        Assert.Equal(1, computer.Stock);
    }

    [Fact]
    public async Task RegisterSaleAsync_RejectsUnknownComputer()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        SaleService service = new SaleService(context);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.RegisterSaleAsync(1, 1, computerId: 42, amount: 100m));
    }

    [Fact]
    public async Task RegisterSaleAsync_RejectsOutOfStockComputer()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        Computer computer = SeedComputer(context, stock: 0);
        SaleService service = new SaleService(context);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.RegisterSaleAsync(1, 1, computer.Id, 100m));
    }

    [Fact]
    public async Task GetSalesHistoryAsync_ReturnsSalesOrderedByMostRecent()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        Computer computer = SeedComputer(context, stock: 5);
        SaleService service = new SaleService(context);

        Sale firstSale = await service.RegisterSaleAsync(1, 1, computer.Id, 100m);
        firstSale.SaleDate = DateTime.UtcNow.AddDays(-1);
        await context.SaveChangesAsync();
        Sale secondSale = await service.RegisterSaleAsync(1, 1, computer.Id, 200m);

        // Act
        List<Sale> history = await service.GetSalesHistoryAsync();

        // Assert
        Assert.Equal(2, history.Count);
        Assert.Equal(secondSale.Id, history.First().Id);
    }

    [Fact]
    public async Task GetRevenueAsync_SumsSaleAmountsWithinDateRange()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        Computer computer = SeedComputer(context, stock: 5);
        SaleService service = new SaleService(context);

        Sale oldSale = await service.RegisterSaleAsync(1, 1, computer.Id, 100m);
        oldSale.SaleDate = DateTime.UtcNow.AddDays(-30);
        await context.SaveChangesAsync();
        await service.RegisterSaleAsync(1, 1, computer.Id, 200m);

        // Act
        decimal totalRevenue = await service.GetRevenueAsync();
        decimal recentRevenue = await service.GetRevenueAsync(from: DateTime.UtcNow.AddDays(-1));

        // Assert
        Assert.Equal(300m, totalRevenue);
        Assert.Equal(200m, recentRevenue);
    }

    [Fact]
    public async Task GetTopProductsAsync_RanksComputersByQuantitySold()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        Computer bestSeller = SeedComputer(context, stock: 5);
        Computer other = new Computer { Name = "MacBook", Brand = "Apple", State = StateComputer.Running, Stock = 5 };
        context.Computers.Add(other);
        context.SaveChanges();

        SaleService service = new SaleService(context);
        await service.RegisterSaleAsync(1, 1, bestSeller.Id, 100m);
        await service.RegisterSaleAsync(1, 1, bestSeller.Id, 100m);
        await service.RegisterSaleAsync(1, 1, other.Id, 500m);

        // Act
        List<TopProductDto> topProducts = await service.GetTopProductsAsync(top: 1);

        // Assert
        Assert.Single(topProducts);
        Assert.Equal(bestSeller.Id, topProducts[0].ComputerId);
        Assert.Equal(2, topProducts[0].QuantitySold);
    }

    [Fact]
    public async Task GetSalesStatisticsAsync_ReturnsEmptyStatsWhenNoSales()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        SaleService service = new SaleService(context);

        // Act
        SalesStatisticsDto stats = await service.GetSalesStatisticsAsync();

        // Assert
        Assert.Equal(0, stats.TotalSalesCount);
        Assert.Equal(0m, stats.TotalRevenue);
        Assert.Null(stats.BestSeller);
    }

    [Fact]
    public async Task GetSalesStatisticsAsync_ComputesAverageAndBestSeller()
    {
        // Arrange
        RepairITDbContext context = CreateContext();
        Computer computer = SeedComputer(context, stock: 5);
        SaleService service = new SaleService(context);
        await service.RegisterSaleAsync(1, 1, computer.Id, 100m);
        await service.RegisterSaleAsync(1, 1, computer.Id, 300m);

        // Act
        SalesStatisticsDto stats = await service.GetSalesStatisticsAsync();

        // Assert
        Assert.Equal(2, stats.TotalSalesCount);
        Assert.Equal(400m, stats.TotalRevenue);
        Assert.Equal(200m, stats.AverageSaleAmount);
        Assert.NotNull(stats.BestSeller);
        Assert.Equal(computer.Id, stats.BestSeller!.ComputerId);
    }
}
