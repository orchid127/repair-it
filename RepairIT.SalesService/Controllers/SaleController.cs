using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using RepairIT.Shared;

namespace RepairIT.SalesService;

[ApiController]
[Route("api/sales")]
public class SaleController : ControllerBase
{
    private readonly ISaleService _saleService;
    private readonly ILogger<SaleController> _logger;
    private readonly IConfiguration _config;

    public SaleController(ISaleService saleService, ILogger<SaleController> logger, IConfiguration config)
    {
        _saleService = saleService;
        _logger = logger;
        _config = config;
    }

    [HttpPost]
    public async Task<IActionResult> RegisterSale(int customerId, int userId, int computerId, decimal amount)
    {
        Sale newSale;
        try
        {
            newSale = await _saleService.RegisterSaleAsync(customerId, userId, computerId, amount);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }

        _logger.LogInformation(
            "Sale #{SaleId} registered: computer #{ComputerId} sold to customer #{CustomerId} by user #{UserId} for {Amount}",
            newSale.Id, newSale.ComputerId, newSale.CustomerId, newSale.UserId, newSale.Amount);

        var location = Url.Action(nameof(GetSaleById), new { id = newSale.Id }) ?? $"/{newSale.Id}";
        return Created(location, newSale);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetSalesHistory()
    {
        var history = await _saleService.GetSalesHistoryAsync();
        _logger.LogInformation("Listing {Count} sale(s)", history.Count);
        return Ok(history);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSaleById(int id)
    {
        Sale? sale = await _saleService.FindSaleByIdAsync(id);
        return sale == null ? NotFound() : Ok(sale);
    }

    [HttpGet("revenue")]
    public async Task<IActionResult> GetRevenue([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
    {
        decimal revenue = await _saleService.GetRevenueAsync(from, to);
        _logger.LogInformation("Revenue computed: {Revenue} (from {From} to {To})", revenue, from, to);
        return Ok(new { revenue, from, to });
    }

    [HttpGet("revenue/export")]
    public async Task<IActionResult> ExportRevenue([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
    {
        decimal revenue = await _saleService.GetRevenueAsync(from, to);

        StringBuilder csv = new StringBuilder();
        csv.AppendLine("Debut,Fin,ChiffreAffaires");
        csv.AppendLine(string.Create(CultureInfo.InvariantCulture,
            $"{from:yyyy-MM-dd},{to:yyyy-MM-dd},{revenue}"));

        _logger.LogInformation("Revenue exported as CSV (from {From} to {To})", from, to);
        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "chiffre-affaires.csv");
    }

    [HttpGet("top-products")]
    public async Task<IActionResult> GetTopProducts([FromQuery] int top = 0)
    {
        int defaultTop = _config.GetValue("SalesSettings:DefaultTopProductsCount", 5);
        List<TopProductRecord> topProducts = await _saleService.GetTopProductsAsync(top > 0 ? top : defaultTop);
        return Ok(topProducts);
    }

    [HttpGet("top-products/export")]
    public async Task<IActionResult> ExportTopProducts([FromQuery] int top = 0)
    {
        int defaultTop = _config.GetValue("SalesSettings:DefaultTopProductsCount", 5);
        List<TopProductRecord> topProducts = await _saleService.GetTopProductsAsync(top > 0 ? top : defaultTop);

        StringBuilder csv = new StringBuilder();
        csv.AppendLine("OrdinateurId,Nom,QuantiteVendue,ChiffreAffaires");
        foreach (TopProductRecord product in topProducts)
        {
            csv.AppendLine(string.Create(CultureInfo.InvariantCulture,
                $"{product.ComputerId},{product.ComputerName},{product.QuantitySold},{product.Revenue}"));
        }

        _logger.LogInformation("Top {Count} products exported as CSV", topProducts.Count);
        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "top-produits.csv");
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        SalesStatisticsRecord statistics = await _saleService.GetSalesStatisticsAsync();
        return Ok(statistics);
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboardInfo()
    {
        DashboardRecord dashboard = await _saleService.GetDashboardAsync();
        return Ok(dashboard);
    }
}
